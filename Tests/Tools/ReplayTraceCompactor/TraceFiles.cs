using System.Security.Cryptography;
using System.Text.Json;

namespace SuperMetroid.ReplayTraceCompactor;

/// <summary>
/// The two forms a movie's trace is kept in: the private full capture (<c>updates.json</c> and
/// <c>update-boundaries.wram.gz</c>, each record the header and the complete WRAM) and the committed compact trace
/// (<c>compact-manifest.json</c>, <c>updates.json.gz</c>, <c>initial.wram.gz</c> and <c>expected.bin.gz</c>).
/// </summary>
internal static class TraceFiles
{
    /// <summary>The converter's update manifest in a full capture directory.</summary>
    public const string UpdatesJson = "updates.json";
    /// <summary>The full capture's gzip checkpoint stream.</summary>
    public const string CheckpointStream = "update-boundaries.wram.gz";
    /// <summary>The compact trace's identity manifest.</summary>
    public const string CompactManifest = "compact-manifest.json";
    /// <summary>The converter's unchanged update manifest, gzip-compressed.</summary>
    public const string CompactUpdates = "updates.json.gz";
    /// <summary>The initial record, header and complete WRAM, gzip-compressed.</summary>
    public const string CompactInitial = "initial.wram.gz";
    /// <summary>Every record's header and delta-coded layout payload, gzip-compressed.</summary>
    public const string CompactExpected = "expected.bin.gz";
    /// <summary>The compact trace format written.</summary>
    public const string CompactFormat = "super-metroid-compact-replay-trace-v1";
    /// <summary>Bytes before each record's WRAM: little-endian source-frame and boundary-PC words.</summary>
    public const int HeaderBytes = 2 * sizeof(int);

    /// <summary>Property naming of the compact manifest.</summary>
    public static readonly JsonSerializerOptions ManifestJson = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };

    /// <summary>SHA-256 of a file, as upper-case hexadecimal.</summary>
    /// <param name="path">The file to hash.</param>
    public static string HashFile(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    /// <summary>Parses a JSON document and returns a detached copy of its root.</summary>
    /// <param name="stream">The document.</param>
    public static JsonElement ParseJson(Stream stream)
    {
        using JsonDocument document = JsonDocument.Parse(stream);
        return document.RootElement.Clone();
    }

    /// <summary>Reads one whole record; false at a clean end of stream, and throws on a truncated record.</summary>
    /// <param name="stream">The record stream.</param>
    /// <param name="record">Storage of exactly one record.</param>
    public static bool TryReadRecord(Stream stream, byte[] record)
    {
        int read = stream.ReadAtLeast(record, record.Length, throwOnEndOfStream: false);
        if (read == 0)
            return false;
        return read == record.Length ? true : throw new InvalidDataException("The stream ends inside a checkpoint record.");
    }
}

/// <summary>
/// Identity of a compact replay trace directory (<c>compact-manifest.json</c>): its format, the layout it was packed
/// with, the source capture it came from and the SHA-256 of each compact file.
/// </summary>
/// <param name="Format">Always <see cref="TraceFiles.CompactFormat"/>.</param>
/// <param name="Layout">The layout name.</param>
/// <param name="LayoutSha256">The layout's <see cref="TraceLayout.Sha256"/>.</param>
/// <param name="PayloadBytes">Bytes of WRAM in each record's payload.</param>
/// <param name="RecordCount">Checkpoint records, the initial and terminal records included.</param>
/// <param name="InitialRecord">Index of the record kept whole in <c>initial.wram.gz</c>.</param>
/// <param name="MovieSha256">The source movie's SHA-256, as in <c>updates.json</c>.</param>
/// <param name="SourceCheckpointsSha256">SHA-256 of the full capture stream the trace was compacted from.</param>
/// <param name="UpdatesSha256">SHA-256 of <c>updates.json.gz</c>.</param>
/// <param name="InitialSha256">SHA-256 of <c>initial.wram.gz</c>.</param>
/// <param name="ExpectedSha256">SHA-256 of <c>expected.bin.gz</c>.</param>
internal sealed record CompactManifest(
    string Format, string Layout, string LayoutSha256, int PayloadBytes, int RecordCount, int InitialRecord,
    string MovieSha256, string SourceCheckpointsSha256, string UpdatesSha256, string InitialSha256, string ExpectedSha256);
