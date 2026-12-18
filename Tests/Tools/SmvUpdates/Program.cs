using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SmvUpdates;

/// <summary>
/// Converts an unchanged SMV or lsnes movie plus an instrumented native trace to port input updates:
/// <code>dotnet run --project Tests/Tools/SmvUpdates -- &lt;movie&gt; &lt;trace folder&gt; --rom &lt;rom&gt; --output &lt;updates.json&gt; [--start-frame N]</code>
/// </summary>
/// <remarks>
/// --start-frame is the movie frame whose update a replay begins at, from the cartridge's whole memory as that update
/// began: the updates before it are left out, and the trace's initial record is the one its update reads its input at.
/// </remarks>
internal static partial class Program
{
    private const string RomSha256 = "12B77C4BC9C1832CEE8881244659065EE1D84C70C3D29E6EAF92E6798CC2CA72";
    private const int CheckpointSize = 131080;

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Win32 SetErrorMode: keeps Windows from putting up a dialog over a failure.</summary>
    [LibraryImport("kernel32.dll")]
    private static partial uint SetErrorMode(uint errorMode);

    private static int Main(string[] args)
    {
        try
        {
            if (OperatingSystem.IsWindows())
                _ = SetErrorMode(0x0001 | 0x0002 | 0x8000);
            return Run(args);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    private static string Digest(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    /// <summary>The rows of a CSV file with a header, each by the header's names.</summary>
    private static IEnumerable<IReadOnlyDictionary<string, string>> Rows(string path)
    {
        using var reader = new StreamReader(path, new UTF8Encoding(false));
        string[]? header = null;
        while (reader.ReadLine() is { } line)
        {
            List<string> fields = Fields(line);
            if (header is null)
            {
                header = [.. fields];
                continue;
            }
            if (fields.Count == 0 || (fields.Count == 1 && fields[0].Length == 0))
                continue;
            var row = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int at = 0; at < header.Length; at++)
                row[header[at]] = at < fields.Count ? fields[at] : "";
            yield return row;
        }
    }

    private static List<string> Fields(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        bool quoted = false;
        for (int at = 0; at < line.Length; at++)
        {
            char c = line[at];
            if (quoted)
            {
                if (c == '"' && at + 1 < line.Length && line[at + 1] == '"')
                    field.Append(line[++at]);
                else if (c == '"')
                    quoted = false;
                else
                    field.Append(c);
            }
            else if (c == '"')
                quoted = true;
            else if (c == ',')
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
                field.Append(c);
        }
        fields.Add(field.ToString());
        return fields;
    }

    private static int Run(string[] args)
    {
        string? moviePath = null, traceFolder = null, romPath = null, outputPath = null;
        int? startFrame = null;
        var positional = new List<string>();
        for (int at = 0; at < args.Length; at++)
        {
            switch (args[at])
            {
                case "--rom": romPath = args[++at]; break;
                case "--output": outputPath = args[++at]; break;
                case "--start-frame": startFrame = int.Parse(args[++at], CultureInfo.InvariantCulture); break;
                default: positional.Add(args[at]); break;
            }
        }
        if (positional.Count == 2)
            (moviePath, traceFolder) = (positional[0], positional[1]);
        if (moviePath is null || traceFolder is null || romPath is null || outputPath is null)
            throw new ArgumentException("usage: dotnet run --project Tests/Tools/SmvUpdates -- <movie> <trace folder> --rom <rom> --output <updates.json> [--start-frame N]");

        byte[] movie = File.ReadAllBytes(moviePath);
        int frames;
        int[] inputs;
        bool fromReset;
        List<int> resetFrames;
        string nativeCapture;
        if (movie.Length >= 4 && movie.AsSpan(0, 4).SequenceEqual("PK\u0003\u0004"u8))
        {
            // lsnes movie: one input line per emulated frame, always from power-on. The bsnes v085 adapter labels each read
            // with the line the controller latched, and runs one frame past the movie so the game reads its last line, as
            // Snes9x reads an SMV's trailing word: the line count is the source frame count plus one.
            List<ushort> words = LsmvMovie.ReadFrames(moviePath, File.ReadAllBytes(romPath));
            frames = words.Count - 1;
            inputs = [.. words.Select(word => (int)word)];
            fromReset = true;
            resetFrames = [];
            nativeCapture = "bsnes v085 (lsnes compatibility core, debugger option); instrumented J/U input boundaries and MessageBox_Routine entry and return";
        }
        else
        {
            if (movie.Length < 32 || !movie.AsSpan(0, 4).SequenceEqual("SMV\u001A"u8))
                throw new ConversionException("Not an SMV or lsnes movie");
            uint version = BinaryPrimitives.ReadUInt32LittleEndian(movie.AsSpan(4));
            frames = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(movie.AsSpan(16)));
            int offset = checked((int)BinaryPrimitives.ReadUInt32LittleEndian(movie.AsSpan(28)));
            if (version is not (1 or 4 or 5) || movie[20] != 1)
                throw new ConversionException("Only one-controller SMV versions 1, 4 and 5 are supported");
            if (offset < 32 || (long)offset + 2L * (frames + 1) > movie.Length)
                throw new ConversionException("Truncated SMV controller stream");
            inputs = [.. Enumerable.Range(0, frames + 1).Select(frame => (int)BinaryPrimitives.ReadUInt16LittleEndian(movie.AsSpan(offset + 2 * frame)))];
            // SMV v4/v5 option bit 0: the recording starts at power-on (with SRAM) rather than from an embedded snapshot,
            // so the native boot prelude precedes gameplay.
            fromReset = version is 4 or 5 && (movie[21] & 1) != 0;
            // Snes9x records a console reset press as the controller word $FFFF.
            resetFrames = [.. Enumerable.Range(0, inputs.Length).Where(frame => inputs[frame] == 0xFFFF)];
            nativeCapture = "Snes9x 1.60 913b75d07c6e8d54e966e2c4a79d7c55428007df; instrumented J/U input boundaries and MessageBox_Routine entry and return";
        }
        string romHash = Digest(romPath);
        if (romHash != RomSha256)
            throw new ConversionException("Trace addresses require the pinned J/U Super Metroid ROM");
        string eventsPath = Path.Combine(traceFolder, "input-events.csv");
        string boundariesPath = Path.Combine(traceFolder, "update-boundaries.wram.gz");
        string output = Path.GetFullPath(outputPath);
        if (new[] { moviePath, romPath, eventsPath, boundariesPath }.Select(Path.GetFullPath).Any(input => string.Equals(input, output, StringComparison.OrdinalIgnoreCase)))
            throw new ConversionException("The output must not overwrite an input");
        (List<JsonObject> updates, int reads) = Conversion.CollectInputUpdates(Rows(eventsPath), inputs, frames, fromReset);
        for (int index = 0; index < updates.Count; index++)
        {
            JsonObject update = updates[index];
            int dispatches = Conversion.Int(update["mainLoopDispatches"]);
            if (dispatches is not (0 or 1))
                throw new ConversionException("Multiple main-loop dispatches require a richer replay format");
            update.Remove("mainLoopDispatches");
            update["kind"] = dispatches != 0 ? "main-loop" : "nmi-continuation";
            update["consoleReset"] = false;
            update["update"] = index + 1;
            JsonObject? following = index + 1 < updates.Count ? updates[index + 1] : null;
            // The checkpoint completing this update is the one captured at the next read. A dispatch that jumped straight
            // into the boot clear has none: no read followed it.
            update["expectedRecord"] = following is not null ? following["inputRecord"]?.DeepClone() : reads;
            update["endSourceFrame"] = following is not null ? following["sourceFrame"]?.DeepClone() : frames;
        }
        // Check every private checkpoint, not just the JSON count. The final record is captured after the original movie
        // ends; it is not an early checkpoint. These are the pinned J/U WRAM owners, not inferred durations. IRQ scrolling
        // can continue while the CPU uploads data; neither accepted NMI nor an active APU upload alone proves a gameplay
        // update or a disposable video refresh.
        const int apuUploading = 0x0617, doorScrollCounter = 0x0925;
        // Enemy.ID of each of the 32 enemy slots ($0F78 + $40 * slot).
        const int enemyId = 0x0F78, enemySlotSize = 0x40, enemySlots = 32;
        // Initialise_Enemies zeroes $0E4E on entry and stores the enemy count on exit.
        const int initialisedEnemyCount = 0x0E4E;
        var recordTiming = new List<(int Upload, int Scroll)>();
        var recordLoading = new List<(int State, int Function, bool Finished)>();
        var recordEnemyIds = new List<(int[] Ids, int Initialised)>();
        List<int> readFrames = [.. updates.Where(update => update["inputRecord"] is not null).Select(update => Conversion.Int(update["sourceFrame"]))];
        using (FileStream file = File.OpenRead(boundariesPath))
        using (var source = new GZipStream(file, CompressionMode.Decompress))
        {
            var record = new byte[CheckpointSize];
            int Word(int at) => BinaryPrimitives.ReadUInt16LittleEndian(record.AsSpan(8 + at));
            for (int index = 0; index <= reads; index++)
            {
                if (source.ReadAtLeast(record, CheckpointSize, throwOnEndOfStream: false) != CheckpointSize)
                    throw new ConversionException($"Truncated native checkpoint {index}");
                uint frame = BinaryPrimitives.ReadUInt32LittleEndian(record);
                uint pc = BinaryPrimitives.ReadUInt32LittleEndian(record.AsSpan(4));
                int expectedFrame = index < reads ? readFrames[index] : frames;
                recordTiming.Add((Word(apuUploading), Word(doorScrollCounter)));
                recordLoading.Add((Word(0x0998), Word(0x099c), (Word(0x0931) & 0x8000) != 0));  // GameState, DoorTransitionFunction
                recordEnemyIds.Add(([.. Enumerable.Range(0, enemySlots).Select(slot => Word(enemyId + enemySlotSize * slot))], Word(initialisedEnemyCount)));
                if (frame != expectedFrame || pc != (index < reads ? Conversion.ReadEnter : 0))
                    throw new ConversionException($"Checkpoint {index} disagrees with its input boundary");
            }
            if (source.ReadByte() >= 0)
                throw new ConversionException("Unexpected trailing native checkpoints");
        }
        // Every update starts at a boundary: its read's checkpoint or, entering a dispatch straight out of
        // CommonBootSection, the cleared bank $7E those owners then hold.
        List<int?> starts = [.. updates.Select(update => update["inputRecord"] is null ? (int?)null : Conversion.Int(update["inputRecord"])), reads];
        List<(int Upload, int Scroll)> boundaryTiming = [.. starts.Select(at => at is { } record ? recordTiming[record] : (0, 0))];
        List<(int State, int Function, bool Finished)> boundaryLoading = [.. starts.Select(at => at is { } record ? recordLoading[record] : (0, 0, false))];
        List<(int[] Ids, int Initialised)> boundaryEnemyIds = [.. starts.Select(at => at is { } record ? recordEnemyIds[record] : (new int[enemySlots], 0))];
        List<int?> loaderProgress = Conversion.DoorLoaderEnemyProgress(boundaryLoading, boundaryEnemyIds);
        for (int index = 0; index < updates.Count; index++)
        {
            JsonObject update = updates[index];
            (int upload, int scroll) = boundaryTiming[index];
            (int nextUpload, int nextScroll) = boundaryTiming[index + 1];
            update["timingEvidence"] = new JsonObject
            {
                ["apuUploadActiveAtInput"] = upload != 0,
                ["apuUploadActiveAtNextBoundary"] = nextUpload != 0,
                ["doorScrollCounterBefore"] = scroll,
                ["doorScrollCounterAfter"] = nextScroll,
                ["nativeGameState"] = boundaryLoading[index].State,
                ["nativeDoorFunction"] = boundaryLoading[index].Function,
                ["doorScrollFinished"] = boundaryLoading[index].Finished,
                ["doorLoaderCompletedEnemySlots"] = loaderProgress[index + 1],
            };
            update["timingClass"] = Conversion.ClassifyTiming(Conversion.Text(update["kind"]), upload != 0, scroll, nextScroll,
                index > 0 ? Conversion.Text(updates[index - 1]["timingClass"]) : null);
        }
        var timingCounts = new JsonObject();
        foreach (string name in new[] { "main-loop", "door-scroll-continuation", "apu-upload-continuation", "apu-upload-tail-continuation", "other-continuation" })
            timingCounts[name] = updates.Count(update => Conversion.Text(update["timingClass"]) == name);
        int sourceFrames = updates.Select(update => Conversion.Int(update["sourceFrame"])).Distinct().Count();
        int acceptedInputCount = updates.Count;
        int prelude = fromReset ? Conversion.BootPreludeLength(updates) : 0;
        (HashSet<int> resetPrelude, List<JsonObject> consoleResets) = Conversion.ConsoleResetPreludes(updates, resetFrames);
        (List<JsonObject> normalized, List<JsonObject> excluded) = Conversion.NormalizeUploadIntervals(updates, inputs[0], prelude, resetPrelude);
        foreach (JsonObject reset in consoleResets)
        {
            reset["firstUpdate"] = normalized.First(update => Conversion.Flag(update["consoleReset"])
                                                              && Conversion.Int(update["sourceFrame"]) > Conversion.Int(reset["resetFrame"]))["update"]!.DeepClone();
        }
        JsonNode? initialRecord = prelude;
        if (startFrame is { } start)
        {
            // A replay begun later than the movie: from the update that reads its input at the start frame, on the
            // cartridge's whole memory as it began. That update must be gameplay's own, after any reset.
            int first = normalized.FindIndex(update => Conversion.Int(update["sourceFrame"]) == start);
            if (first < 0)
                throw new ConversionException($"No update reads its input at SMV frame {start}");
            if (Conversion.Text(normalized[first]["kind"]) != "main-loop" || normalized[first]["inputRecord"] is null
                || consoleResets.Any(reset => Conversion.Int(reset["resetFrame"]) >= start))
                throw new ConversionException($"The update at SMV frame {start} is not a main-loop update with a record of its own after every console reset");
            initialRecord = normalized[first]["inputRecord"]!.DeepClone();
            normalized = normalized.GetRange(first, normalized.Count - first);
        }
        var manifest = new JsonObject
        {
            ["format"] = "super-metroid-gameplay-updates-v8",
            ["startsFromReset"] = fromReset,
            ["initialRecord"] = initialRecord,
            ["startFrame"] = startFrame,
            ["bootPreludeInputsExcluded"] = prelude,
            ["movieSha256"] = Convert.ToHexString(SHA256.HashData(movie)),
            ["romSha256"] = romHash,
            ["nativeCapture"] = nativeCapture,
            ["eventsSha256"] = Digest(eventsPath),
            ["checkpointsSha256"] = Digest(boundariesPath),
            ["sourceFrameCount"] = frames,
            ["initialInput"] = inputs[0],
            ["updateCount"] = normalized.Count,
            ["timingCounts"] = timingCounts,
            ["acceptedInputCount"] = acceptedInputCount,
            ["hardwareUploadNormalizationComplete"] = true,
            ["hardwareUploadInputsExcluded"] = excluded.Count,
            ["excludedUploadInputs"] = new JsonArray([.. excluded]),
            ["consoleResets"] = new JsonArray([.. consoleResets]),
            ["hardwareLagRefreshesExcluded"] = frames - sourceFrames,
            ["mainLoopUpdates"] = normalized.Count(update => Conversion.Text(update["kind"]) == "main-loop"),
            ["continuationUpdates"] = normalized.Count(update => Conversion.Text(update["kind"]) == "nmi-continuation"),
            ["updates"] = new JsonArray([.. normalized]),
        };
        Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        File.WriteAllText(output, manifest.ToJsonString(Indented) + "\n", new UTF8Encoding(false));
        var summary = new JsonObject();
        foreach ((string key, JsonNode? value) in manifest)
        {
            if (key is not ("updates" or "excludedUploadInputs" or "consoleResets"))
                summary[key] = value?.DeepClone();
        }
        Console.WriteLine(summary.ToJsonString(Indented));
        foreach (JsonObject reset in consoleResets)
            Console.WriteLine($"console reset at SMV frame {reset["resetFrame"]}: {reset["preludeInputs"]!.AsArray().Count} boot prelude inputs excluded; port reboots before update {reset["firstUpdate"]}");
        return 0;
    }
}
