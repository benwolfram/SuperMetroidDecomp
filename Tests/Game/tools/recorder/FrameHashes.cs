using System.Buffers;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Game.Tools;

/// <summary>
/// The frames' hashes (<see cref="IFrameSink"/>): a line a frame, in order, <c>&lt;frame&gt; &lt;SHA-256&gt;</c>, the
/// hash of the frame's pixels, its colours alone (each word's unused top bits cleared). Two recordings of the same play
/// that draw every frame alike have the same lines: to tell whether a change altered anything drawn, and where.
/// </summary>
/// <remarks>
/// A frame is copied as it is taken and hashed on the thread pool, as many at once as half the processors, so hashing
/// keeps up with the drawing; the lines are written in the frames' order as their hashes come.
/// </remarks>
public sealed class FrameHashes : IFrameSink
{
    /// <summary>The ten-bit colours of a pixel's word, without its two unused bits.</summary>
    private const uint Colours = 0x3FFF_FFFF;

    /// <summary>The frames being hashed at once, most.</summary>
    private static readonly int AtOnce = Math.Max(1, Environment.ProcessorCount / 2);

    private readonly StreamWriter _lines;
    private readonly Queue<Task<string>> _hashing = new();
    private long _frames;

    /// <summary>Writes the hashes to <paramref name="file"/>, made anew.</summary>
    public FrameHashes(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        _lines = new StreamWriter(file, append: false) { NewLine = "\n" };
    }

    /// <inheritdoc/>
    public string Name => "SHA-256 a frame";

    /// <inheritdoc/>
    public void Take(nint frame, int bytes)
    {
        if (bytes % sizeof(uint) != 0)
            throw new InvalidDataException($"A frame of {bytes} bytes is not a whole number of pixels.");
        byte[] copy = ArrayPool<byte>.Shared.Rent(bytes);
        Marshal.Copy(frame, copy, 0, bytes);
        _hashing.Enqueue(Task.Run(() => Hash(copy, bytes)));
        while (_hashing.Count >= AtOnce)
            WriteNext();
    }

    /// <inheritdoc/>
    public void Finish()
    {
        while (_hashing.Count > 0)
            WriteNext();
        _lines.Dispose();
    }

    /// <summary>The hash of a frame's colours, the first <paramref name="bytes"/> of <paramref name="frame"/>, which it gives back to the pool.</summary>
    private static string Hash(byte[] frame, int bytes)
    {
        try
        {
            Span<uint> pixels = MemoryMarshal.Cast<byte, uint>(frame.AsSpan(0, bytes));
            for (int pixel = 0; pixel < pixels.Length; pixel++)
                pixels[pixel] &= Colours;
            return Convert.ToHexStringLower(SHA256.HashData(frame.AsSpan(0, bytes)));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(frame);
        }
    }

    /// <summary>Writes the line of the earliest frame still being hashed, waiting for its hash.</summary>
    private void WriteNext()
    {
        string hash = _hashing.Dequeue().GetAwaiter().GetResult();
        _lines.WriteLine(_frames.ToString(CultureInfo.InvariantCulture) + " " + hash);
        _frames++;
    }
}
