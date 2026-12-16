using SuperMetroid.Core.Assets;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Writes pre-coloured artwork: 8-bit RGBA PNG images, non-interlaced. A pixel with zero alpha is transparent. Maps of
/// one value a pixel (a picture's map of regions) are 8-bit greyscale. The codec owns the file's byte-wide filter bytes,
/// channel samples and chunk checksums.
/// </summary>
public static partial class RgbaPng
{
    /// <summary>The eight-byte PNG signature.</summary>
    internal static ReadOnlySpan<byte> Signature => [137, 80, 78, 71, 13, 10, 26, 10];

    /// <summary>The colour type of 8-bit-per-channel RGBA.</summary>
    internal const byte RgbaColourType = 6;

    /// <summary>The colour type of greyscale, one channel.</summary>
    internal const byte GreyColourType = 0;

    /// <summary>Bytes per RGBA pixel.</summary>
    internal const int PixelBytes = 4;

    /// <summary>
    /// Encodes an RGBA image as a PNG file's bytes: the header chunk, every row filtered by whichever of the five filters
    /// leaves the least sum of its bytes' sizes (each taken as signed: the standard choice, which leaves the most runs of
    /// small values for the compression; see <see cref="BestFilter"/>), compressed as one zlib stream at the smallest size in one data chunk, and the
    /// end chunk. The rows and their compressed stream are laid out in <paramref name="buffers"/>, which the caller reuses
    /// from one image to the next, so encoding allocates only the finished file once the buffers have grown to the
    /// image's size. The pixels read back are exactly those given, whatever the filters.
    /// </summary>
    /// <param name="size">The image's width and height; both are positive.</param>
    /// <param name="pixels">Width times height pixels, row by row from the top.</param>
    /// <param name="buffers">The working buffers of the thread encoding the image.</param>
    /// <returns>The whole PNG file.</returns>
    /// <exception cref="ArgumentException">A dimension is zero or the pixel count does not match.</exception>
    internal static byte[] Encode(Extent16<ImagePixels> size, ReadOnlySpan<RgbaPixel> pixels, RgbaPngBuffers buffers)
    {
        Ensure.NotNull(buffers);
        if (size.X == 0 || size.Y == 0 || pixels.Length != size.X * size.Y)
            throw new ArgumentException($"A {size.X}x{size.Y} image needs {size.X * size.Y} pixels, not {pixels.Length}.", nameof(pixels));
        // A pixel's four channels are laid out in the order the file stores them.
        return EncodeRows(size, MemoryMarshal.AsBytes(pixels), PixelBytes, RgbaColourType, buffers);
    }

    /// <summary>The PNG file of an image of <paramref name="channels"/> bytes a pixel, of the colour type given.</summary>
    internal static byte[] EncodeRows(Extent16<ImagePixels> size, ReadOnlySpan<byte> image, int channels, byte colourType, RgbaPngBuffers buffers)
    {
        int stride = size.X * channels;
        Span<byte> raw = buffers.Scanlines(size.Y * (stride + 1));
        // The row above the first is taken as zeros.
        ReadOnlySpan<byte> zeros = buffers.Zeros(stride);
        for (int row = 0; row < size.Y; row++)
        {
            Span<byte> line = raw.Slice(row * (stride + 1), stride + 1);
            ReadOnlySpan<byte> here = image.Slice(row * stride, stride);
            ReadOnlySpan<byte> above = row > 0 ? image.Slice((row - 1) * stride, stride) : zeros;
            PngRowFilter filter = BestFilter(here, above, channels);
            // The reused buffer still holds the previous image's rows, so each row's filter byte is written too.
            line[0] = (byte)filter;
            ApplyFilter(filter, here, above, line[1..], channels);
        }
        MemoryStream compressed = buffers.EmptyCompressed();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.SmallestSize, leaveOpen: true))
            zlib.Write(raw);
        ReadOnlySpan<byte> data = compressed.GetBuffer().AsSpan(0, checked((int)compressed.Length));
        var file = new byte[Signature.Length + ChunkBytes(HeaderLength) + ChunkBytes(data.Length) + ChunkBytes(0)];
        Signature.CopyTo(file);
        Span<byte> header = stackalloc byte[HeaderLength];
        BinaryPrimitives.WriteUInt32BigEndian(header, size.X);
        BinaryPrimitives.WriteUInt32BigEndian(header[4..], size.Y);
        header[8] = 8;
        header[9] = colourType;
        Span<byte> rest = WriteChunk(file.AsSpan(Signature.Length), "IHDR"u8, header);
        rest = WriteChunk(rest, "IDAT"u8, data);
        WriteChunk(rest, "IEND"u8, []);
        buffers.Encoded();
        return file;
    }

    /// <summary>The bytes of a chunk's type name.</summary>
    private const int ChunkTypeLength = 4;

    /// <summary>The bytes a chunk of <paramref name="dataLength"/> data bytes takes with its length, type and CRC.</summary>
    private static int ChunkBytes(int dataLength) => sizeof(uint) + ChunkTypeLength + dataLength + sizeof(uint);

    /// <summary>The bytes of a PNG header chunk.</summary>
    internal const int HeaderLength = 13;

    /// <summary>The PNG Paeth predictor.</summary>
    internal static int Paeth(int left, int up, int upLeft)
    {
        int estimate = left + up - upLeft;
        int toLeft = Math.Abs(estimate - left), toUp = Math.Abs(estimate - up), toUpLeft = Math.Abs(estimate - upLeft);
        return toLeft <= toUp && toLeft <= toUpLeft ? left : toUp <= toUpLeft ? up : upLeft;
    }

    /// <summary>Writes one chunk with its length and CRC at the start of <paramref name="destination"/>.</summary>
    /// <returns>The rest of <paramref name="destination"/>, after the chunk.</returns>
    private static Span<byte> WriteChunk(Span<byte> destination, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        BinaryPrimitives.WriteUInt32BigEndian(destination, (uint)data.Length);
        type.CopyTo(destination[sizeof(uint)..]);
        data.CopyTo(destination[(sizeof(uint) + type.Length)..]);
        BinaryPrimitives.WriteUInt32BigEndian(destination[(sizeof(uint) + type.Length + data.Length)..], Crc(type, data));
        return destination[ChunkBytes(data.Length)..];
    }

    /// <summary>The PNG CRC-32 of a chunk's type and data.</summary>
    internal static uint Crc(ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in type) crc = Step(crc, value);
        foreach (byte value in data) crc = Step(crc, value);
        return ~crc;

        static uint Step(uint crc, byte value) => CrcOfByte[unchecked((byte)(crc ^ value))] ^ (crc >> 8);
    }

    /// <summary>
    /// The CRC-32 remainder of each byte value, shifted out bit by bit through <see cref="ReflectedPolynomial"/>, so a
    /// CRC advances a whole byte at a time.
    /// </summary>
    private static readonly uint[] CrcOfByte = CrcRemainders();

    /// <summary>Computes <see cref="CrcOfByte"/>.</summary>
    private static uint[] CrcRemainders()
    {
        var remainders = new uint[byte.MaxValue + 1];
        for (int value = 0; value <= byte.MaxValue; value++)
        {
            uint crc = (uint)value;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ ReflectedPolynomial : crc >> 1;
            remainders[value] = crc;
        }
        return remainders;
    }

    /// <summary>The CRC-32 polynomial PNG uses, bit-reversed.</summary>
    private const uint ReflectedPolynomial = 0xedb88320;
}
