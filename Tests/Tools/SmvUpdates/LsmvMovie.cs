using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace SmvUpdates;

/// <summary>
/// An lsnes movie's controller-1 frames as SNES $4218 words: one line per emulated frame, lsnes answering every poll inside
/// a frame with that line. Anything the power-on capture model cannot reproduce faithfully is refused.
/// </summary>
public static class LsmvMovie
{
    private const string CorePrefix = "bsnes v085";

    /// <summary>The movie's per-frame input words, after checking the movie against the ROM.</summary>
    public static List<ushort> ReadFrames(string moviePath, byte[] romBytes)
    {
        using ZipArchive archive = ZipFile.OpenRead(moviePath);
        string Read(string name)
        {
            using Stream stream = (archive.GetEntry(name) ?? throw new InvalidDataException($"The movie has no member {name}.")).Open();
            using var reader = new StreamReader(stream, new UTF8Encoding(false, throwOnInvalidBytes: true));
            return reader.ReadToEnd();
        }
        string Member(string name) => Read(name).Trim();

        if (Member("systemid") != "lsnes-rr1")
            throw new InvalidDataException("Not an lsnes rr1 movie");
        if (Member("gametype") != "snes_ntsc")
            throw new InvalidDataException("Only NTSC SNES movies are supported");
        if (!Member("coreversion").StartsWith(CorePrefix, StringComparison.Ordinal))
            throw new InvalidDataException($"Movie core '{Member("coreversion")}' is not the bsnes v085 the adapter builds");
        // Non-default core settings, savestate starts and initial SRAM change power-on state or poll timing; the adapter
        // models only lsnes's defaults from power-on.
        foreach (string unsupported in new[] { "settings", "savestate", "moviesram", "anchorsave", "rtc.second" })
        {
            foreach (string name in archive.Entries.Select(entry => entry.FullName))
            {
                if (name == unsupported || name.StartsWith(unsupported + ".", StringComparison.Ordinal))
                    throw new InvalidDataException($"Movie member '{name}' is not supported by the power-on adapter");
            }
        }
        if (Member("rom.sha256").ToLowerInvariant() != Convert.ToHexStringLower(SHA256.HashData(romBytes)))
            throw new InvalidDataException("The movie was recorded with a different ROM");

        // lsnes gamepad field order is B Y Select Start Up Down Left Right A X L R, the libsnes joypad ids 0..11; in the
        // $4218 word id n is bit 15 - n.
        var words = new List<ushort>();
        string[] lines = Read("input").Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
        int count = lines.Length > 0 && lines[^1].Length == 0 ? lines.Length - 1 : lines.Length;
        for (int number = 0; number < count; number++)
        {
            string line = lines[number];
            if (!line.StartsWith('F'))
                throw new InvalidDataException($"Input line {number} is a subframe; subframe polls are not modelled");
            int bar = line.IndexOf('|');
            string system = bar < 0 ? line : line[..bar];
            string pad = bar < 0 ? "" : line[(bar + 1)..];
            if (bar < 0 || pad.Contains('|') || pad.Length != 12)
                throw new InvalidDataException($"Input line {number} is not exactly one 12-button gamepad");
            string[] fields = system.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (fields is not ["F.", "0", "0"])
                throw new InvalidDataException($"Input line {number} requests a reset; resets are not modelled");
            int word = 0;
            for (int index = 0; index < pad.Length; index++)
            {
                if (pad[index] != '.')
                    word |= 1 << (15 - index);
            }
            words.Add((ushort)word);
        }
        if (words.Count == 0)
            throw new InvalidDataException("The movie has no frames");
        return words;
    }
}
