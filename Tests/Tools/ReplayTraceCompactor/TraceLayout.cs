using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SuperMetroid.ReplayTraceCompactor;

/// <summary>One contiguous span of native work RAM, as a byte offset into the 128 KiB <c>$7E:0000-$7F:FFFF</c> image.</summary>
/// <param name="Start">Offset of the first byte.</param>
/// <param name="Length">Number of bytes; positive.</param>
internal readonly record struct WorkRamRange(int Start, int Length)
{
    /// <summary>The offset just past the range.</summary>
    public int End => Start + Length;
}

/// <summary>
/// The fixed set of WRAM ranges a compact replay trace keeps from each native checkpoint, as <c>layouts.json</c> lists
/// them. A compact payload holds exactly these bytes, ranges in ascending address order, so a payload offset follows
/// from the layout alone. The layout's identity (<see cref="Sha256"/>) is recorded in every compact trace; changing the
/// ranges requires recompacting the traces kept in it.
/// </summary>
internal sealed class TraceLayout
{
    /// <summary>Bytes in a complete native WRAM image ($7E:0000-$7F:FFFF).</summary>
    public const int WorkRamByteCount = 0x20000;

    /// <summary>Normalized ranges in ascending address order.</summary>
    private readonly WorkRamRange[] ranges;
    /// <summary>Payload offset of each range's first byte.</summary>
    private readonly int[] payloadOffsets;

    /// <summary>Normalizes <paramref name="ranges"/> (sorted, overlapping or adjacent ranges merged).</summary>
    /// <param name="name">Stable layout name recorded in compact manifests.</param>
    /// <param name="movies">The SHA-256 of each movie whose trace is kept in this layout.</param>
    /// <param name="ranges">The WRAM ranges kept; any order, overlaps allowed.</param>
    private TraceLayout(string name, IReadOnlyList<string> movies, IEnumerable<WorkRamRange> ranges)
    {
        Name = name;
        Movies = movies;
        var merged = new List<WorkRamRange>();
        foreach (WorkRamRange range in ranges.OrderBy(range => range.Start))
        {
            if (range.Length <= 0 || range.Start < 0 || range.End > WorkRamByteCount)
                throw new InvalidDataException($"The layout {name} keeps WRAM range {range}, outside the 128 KiB image.");
            if (merged.Count != 0 && range.Start <= merged[^1].End)
                merged[^1] = new WorkRamRange(merged[^1].Start, Math.Max(merged[^1].End, range.End) - merged[^1].Start);
            else
                merged.Add(range);
        }
        this.ranges = merged.ToArray();
        payloadOffsets = new int[this.ranges.Length];
        int offset = 0;
        for (int index = 0; index < this.ranges.Length; index++)
        {
            payloadOffsets[index] = offset;
            offset += this.ranges[index].Length;
        }
        PayloadByteCount = offset;
        var description = new StringBuilder(name).Append('\n');
        foreach (WorkRamRange range in this.ranges)
            description.Append(CultureInfo.InvariantCulture, $"{range.Start}:{range.Length}\n");
        Sha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(description.ToString())));
    }

    /// <summary>The stable layout name recorded in compact manifests.</summary>
    public string Name { get; }

    /// <summary>The SHA-256 of each movie whose trace is kept in this layout.</summary>
    public IReadOnlyList<string> Movies { get; }

    /// <summary>The normalized ranges, ascending and disjoint, in payload order.</summary>
    public IReadOnlyList<WorkRamRange> Ranges => ranges;

    /// <summary>Bytes of WRAM in one compact checkpoint payload.</summary>
    public int PayloadByteCount { get; }

    /// <summary>SHA-256 of the layout name and normalized ranges; identifies the payload layout.</summary>
    public string Sha256 { get; }

    /// <summary>Reads every layout of <c>layouts.json</c>.</summary>
    /// <param name="path">The layouts file.</param>
    public static IReadOnlyList<TraceLayout> Load(string path)
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
        var layouts = new List<TraceLayout>();
        foreach (JsonElement layout in document.RootElement.GetProperty("layouts").EnumerateArray())
        {
            string name = layout.GetProperty("name").GetString() ?? throw new InvalidDataException($"A layout in {path} has no name.");
            string[] movies = layout.GetProperty("movies").EnumerateArray()
                .Select(movie => movie.GetString() ?? throw new InvalidDataException($"The layout {name} names a movie that is not a string."))
                .ToArray();
            WorkRamRange[] ranges = layout.GetProperty("ranges").EnumerateArray()
                .Select(range => new WorkRamRange(range[0].GetInt32(), range[1].GetInt32()))
                .ToArray();
            layouts.Add(new TraceLayout(name, movies, ranges));
        }
        return layouts;
    }

    /// <summary>Copies the layout's bytes of a full WRAM image into <paramref name="payload"/>.</summary>
    /// <param name="workRam">The complete 128 KiB native WRAM image.</param>
    /// <param name="payload">Destination of <see cref="PayloadByteCount"/> bytes.</param>
    public void Pack(ReadOnlySpan<byte> workRam, Span<byte> payload)
    {
        if (workRam.Length != WorkRamByteCount || payload.Length != PayloadByteCount)
            throw new ArgumentException("Packing requires a complete WRAM image and a payload of the layout's size.");
        for (int index = 0; index < ranges.Length; index++)
            workRam.Slice(ranges[index].Start, ranges[index].Length).CopyTo(payload[payloadOffsets[index]..]);
    }
}
