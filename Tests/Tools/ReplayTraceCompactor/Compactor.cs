using System.IO.Compression;
using System.Text.Json;

namespace SuperMetroid.ReplayTraceCompactor;

/// <summary>
/// Converts a private full native capture (<c>updates.json</c> plus <c>update-boundaries.wram.gz</c>, whose records
/// each hold the complete 128 KiB WRAM) into the committed compact trace:
/// <list type="bullet">
/// <item><c>updates.json.gz</c>: the converter's manifest, byte for byte, gzip-compressed;</item>
/// <item><c>initial.wram.gz</c>: the record at the manifest's <c>initialRecord</c>, header and complete WRAM;</item>
/// <item><c>expected.bin.gz</c>: every record in capture order, its header followed by the layout's payload XORed with
/// the previous record's payload (the first with zeros);</item>
/// <item><c>compact-manifest.json</c>: format, layout name and hash, record counts, the source movie and capture
/// hashes and each compact file's hash.</item>
/// </list>
/// After writing, every compact file is read back and every record's header and layout bytes are compared with the
/// full capture.
/// </summary>
internal static class Compactor
{
    /// <summary>Writes the compact trace, then verifies it record by record against the full capture.</summary>
    /// <param name="sourceDirectory">The full native capture directory.</param>
    /// <param name="destinationDirectory">The compact trace directory to create; must be absent or empty.</param>
    /// <param name="layouts">The layouts, one of which keeps the capture's movie.</param>
    public static CompactManifest Compact(string sourceDirectory, string destinationDirectory, IReadOnlyList<TraceLayout> layouts)
    {
        if (Directory.Exists(destinationDirectory) && Directory.EnumerateFileSystemEntries(destinationDirectory).Any())
            throw new IOException($"Compact trace destination {Path.GetFullPath(destinationDirectory)} is not empty; compaction never overwrites.");
        if (!Directory.Exists(sourceDirectory))
            throw new DirectoryNotFoundException($"Missing full native capture directory {Path.GetFullPath(sourceDirectory)}.");

        JsonElement updates;
        using (FileStream file = File.OpenRead(Path.Combine(sourceDirectory, TraceFiles.UpdatesJson)))
            updates = TraceFiles.ParseJson(file);
        string sourceCheckpointsSha256 = TraceFiles.HashFile(Path.Combine(sourceDirectory, TraceFiles.CheckpointStream));
        if (sourceCheckpointsSha256 != updates.GetProperty("checkpointsSha256").GetString())
            throw new InvalidDataException("Native checkpoint stream does not match the converted manifest.");
        string movieSha256 = updates.GetProperty("movieSha256").GetString()
            ?? throw new InvalidDataException($"{TraceFiles.UpdatesJson} names no movie.");
        int initialRecord = updates.GetProperty("initialRecord").GetInt32();
        TraceLayout layout = layouts.SingleOrDefault(candidate => candidate.Movies.Contains(movieSha256))
            ?? throw new InvalidDataException($"No layout of layouts.json keeps movie {movieSha256}; add it to the layout its trace is read by.");
        Directory.CreateDirectory(destinationDirectory);

        using (FileStream input = File.OpenRead(Path.Combine(sourceDirectory, TraceFiles.UpdatesJson)))
        using (var output = new GZipStream(File.Create(Path.Combine(destinationDirectory, TraceFiles.CompactUpdates)), CompressionLevel.SmallestSize))
            input.CopyTo(output);

        int recordCount = WriteRecords(sourceDirectory, destinationDirectory, layout, initialRecord);
        if (initialRecord < 0 || initialRecord >= recordCount)
            throw new InvalidDataException($"The full capture has {recordCount} records; its initial record {initialRecord} is missing.");

        var manifest = new CompactManifest(
            TraceFiles.CompactFormat, layout.Name, layout.Sha256, layout.PayloadByteCount, recordCount, initialRecord,
            movieSha256, sourceCheckpointsSha256,
            TraceFiles.HashFile(Path.Combine(destinationDirectory, TraceFiles.CompactUpdates)),
            TraceFiles.HashFile(Path.Combine(destinationDirectory, TraceFiles.CompactInitial)),
            TraceFiles.HashFile(Path.Combine(destinationDirectory, TraceFiles.CompactExpected)));
        File.WriteAllText(Path.Combine(destinationDirectory, TraceFiles.CompactManifest),
            JsonSerializer.Serialize(manifest, TraceFiles.ManifestJson) + "\n");
        VerifyRoundTrip(sourceDirectory, destinationDirectory, layout);
        return manifest;
    }

    /// <summary>Writes each full-capture record's layout payload XORed with the previous one; returns the record count.</summary>
    private static int WriteRecords(string sourceDirectory, string destinationDirectory, TraceLayout layout, int initialRecord)
    {
        using FileStream sourceFile = File.OpenRead(Path.Combine(sourceDirectory, TraceFiles.CheckpointStream));
        using var source = new GZipStream(sourceFile, CompressionMode.Decompress);
        using var expected = new GZipStream(File.Create(Path.Combine(destinationDirectory, TraceFiles.CompactExpected)), CompressionLevel.SmallestSize);
        var record = new byte[TraceFiles.HeaderBytes + TraceLayout.WorkRamByteCount];
        var payload = new byte[layout.PayloadByteCount];
        var previous = new byte[layout.PayloadByteCount];
        var delta = new byte[layout.PayloadByteCount];
        int count = 0;
        for (; TraceFiles.TryReadRecord(source, record); count++)
        {
            layout.Pack(record.AsSpan(TraceFiles.HeaderBytes), payload);
            for (int offset = 0; offset < delta.Length; offset++)
                delta[offset] = (byte)(payload[offset] ^ previous[offset]);
            expected.Write(record, 0, TraceFiles.HeaderBytes);
            expected.Write(delta);
            (previous, payload) = (payload, previous);
            if (count == initialRecord)
            {
                using var initial = new GZipStream(File.Create(Path.Combine(destinationDirectory, TraceFiles.CompactInitial)), CompressionLevel.SmallestSize);
                initial.Write(record);
            }
        }
        return count;
    }

    /// <summary>
    /// Confirms that the compact trace in <paramref name="compactDirectory"/> holds what its manifest says, the full
    /// capture's update manifest, its initial record whole, and for every record its header and every layout byte.
    /// </summary>
    private static void VerifyRoundTrip(string sourceDirectory, string compactDirectory, TraceLayout layout)
    {
        CompactManifest manifest = JsonSerializer.Deserialize<CompactManifest>(
            File.ReadAllText(Path.Combine(compactDirectory, TraceFiles.CompactManifest)), TraceFiles.ManifestJson)
            ?? throw new InvalidDataException($"Empty {TraceFiles.CompactManifest} in {compactDirectory}.");
        if (manifest.Format != TraceFiles.CompactFormat || manifest.Layout != layout.Name || manifest.LayoutSha256 != layout.Sha256 ||
            manifest.PayloadBytes != layout.PayloadByteCount)
            throw new InvalidDataException("The compact manifest does not name the layout the trace was packed with.");
        RequireHash(compactDirectory, TraceFiles.CompactUpdates, manifest.UpdatesSha256);
        RequireHash(compactDirectory, TraceFiles.CompactInitial, manifest.InitialSha256);
        RequireHash(compactDirectory, TraceFiles.CompactExpected, manifest.ExpectedSha256);

        using (FileStream original = File.OpenRead(Path.Combine(sourceDirectory, TraceFiles.UpdatesJson)))
        using (FileStream packedFile = File.OpenRead(Path.Combine(compactDirectory, TraceFiles.CompactUpdates)))
        using (var packed = new GZipStream(packedFile, CompressionMode.Decompress))
            RequireSameStream(original, packed);

        var record = new byte[TraceFiles.HeaderBytes + TraceLayout.WorkRamByteCount];
        var initial = new byte[record.Length];
        using (FileStream initialFile = File.OpenRead(Path.Combine(compactDirectory, TraceFiles.CompactInitial)))
        using (var initialStream = new GZipStream(initialFile, CompressionMode.Decompress))
        {
            initialStream.ReadExactly(initial);
            if (initialStream.ReadByte() != -1)
                throw new InvalidDataException($"{TraceFiles.CompactInitial} holds more than one checkpoint record.");
        }

        using FileStream sourceFile = File.OpenRead(Path.Combine(sourceDirectory, TraceFiles.CheckpointStream));
        using var source = new GZipStream(sourceFile, CompressionMode.Decompress);
        using FileStream compactFile = File.OpenRead(Path.Combine(compactDirectory, TraceFiles.CompactExpected));
        using var compact = new GZipStream(compactFile, CompressionMode.Decompress);
        var header = new byte[TraceFiles.HeaderBytes];
        var delta = new byte[layout.PayloadByteCount];
        var payload = new byte[layout.PayloadByteCount];
        var packedSource = new byte[layout.PayloadByteCount];
        int index = 0;
        for (; TraceFiles.TryReadRecord(source, record); index++)
        {
            if (index >= manifest.RecordCount)
                throw new InvalidDataException($"The full capture holds more than the manifest's {manifest.RecordCount} records.");
            compact.ReadExactly(header);
            compact.ReadExactly(delta);
            for (int offset = 0; offset < payload.Length; offset++)
                payload[offset] ^= delta[offset];
            if (!header.AsSpan().SequenceEqual(record.AsSpan(0, TraceFiles.HeaderBytes)))
                throw new InvalidDataException($"Compact record {index} header differs from the full capture.");
            layout.Pack(record.AsSpan(TraceFiles.HeaderBytes), packedSource);
            if (!packedSource.AsSpan().SequenceEqual(payload))
                throw new InvalidDataException($"Compact record {index} differs from the full capture in the layout's bytes.");
            if (index == manifest.InitialRecord && !initial.AsSpan().SequenceEqual(record))
                throw new InvalidDataException($"Compact initial record {index} is not the full capture's complete record.");
        }
        if (index != manifest.RecordCount)
            throw new InvalidDataException($"The full capture holds {index} records; the manifest says {manifest.RecordCount}.");
        if (compact.ReadByte() != -1)
            throw new InvalidDataException("The compact trace holds records the full capture does not.");
    }

    /// <summary>Requires a trace file to match its manifest digest.</summary>
    private static void RequireHash(string directory, string name, string expected)
    {
        if (TraceFiles.HashFile(Path.Combine(directory, name)) != expected)
            throw new InvalidDataException($"{name} in {directory} does not match its compact manifest.");
    }

    /// <summary>Requires two streams to hold identical bytes.</summary>
    private static void RequireSameStream(Stream expected, Stream actual)
    {
        var left = new byte[1 << 16];
        var right = new byte[left.Length];
        while (true)
        {
            int count = expected.ReadAtLeast(left, left.Length, throwOnEndOfStream: false);
            int wanted = Math.Max(count, 1);
            int actualCount = actual.ReadAtLeast(right.AsSpan(0, wanted), wanted, throwOnEndOfStream: false);
            if (actualCount != count || !left.AsSpan(0, count).SequenceEqual(right.AsSpan(0, count)))
                throw new InvalidDataException($"{TraceFiles.CompactUpdates} is not the full capture's {TraceFiles.UpdatesJson}.");
            if (count == 0)
                return;
        }
    }

    /// <summary>
    /// Checks every committed trace under <paramref name="tracesDirectory"/> against <paramref name="layouts"/>: its
    /// movie is kept by the layout its manifest names, with that layout's hash and payload size.
    /// </summary>
    /// <param name="tracesDirectory">The folder of committed compact traces, one per subfolder.</param>
    /// <param name="layouts">The layouts of <c>layouts.json</c>.</param>
    public static int CheckLayouts(string tracesDirectory, IReadOnlyList<TraceLayout> layouts)
    {
        int checkedTraces = 0;
        foreach (string trace in Directory.EnumerateDirectories(tracesDirectory).Order(StringComparer.Ordinal))
        {
            CompactManifest manifest = JsonSerializer.Deserialize<CompactManifest>(
                File.ReadAllText(Path.Combine(trace, TraceFiles.CompactManifest)), TraceFiles.ManifestJson)
                ?? throw new InvalidDataException($"Empty {TraceFiles.CompactManifest} in {trace}.");
            TraceLayout layout = layouts.SingleOrDefault(candidate => candidate.Name == manifest.Layout)
                ?? throw new InvalidDataException($"{trace} is kept in the layout {manifest.Layout}, which layouts.json does not hold.");
            if (layout.Sha256 != manifest.LayoutSha256 || layout.PayloadByteCount != manifest.PayloadBytes)
                throw new InvalidDataException($"{trace} was packed with {manifest.Layout} {manifest.LayoutSha256} ({manifest.PayloadBytes} bytes); " +
                    $"layouts.json gives {layout.Sha256} ({layout.PayloadByteCount} bytes).");
            if (!layout.Movies.Contains(manifest.MovieSha256))
                throw new InvalidDataException($"{trace} keeps movie {manifest.MovieSha256}, which layouts.json does not list under {layout.Name}.");
            Console.WriteLine($"{Path.GetFileName(trace)}: {layout.Name} {layout.Sha256}, {layout.PayloadByteCount} bytes a record");
            checkedTraces++;
        }
        return checkedTraces;
    }
}
