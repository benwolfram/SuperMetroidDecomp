using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>Reads the pictures the extractor carries in itself.</summary>
public static partial class RgbaPng
{
    /// <summary>The pixels of a PNG file, row by row from the top, and its size: one of 8-bit RGBA, not interlaced, as the project's own are kept.</summary>
    /// <exception cref="InvalidDataException">It is no such file.</exception>
    internal static (RgbaPixel[] Pixels, int Width, int Height) Decode(ReadOnlySpan<byte> file)
    {
        if (!file.StartsWith(Signature))
            throw new InvalidDataException("It is not a PNG file.");
        int width = 0, height = 0;
        using var packed = new MemoryStream();
        for (int at = Signature.Length; at < file.Length;)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(file[at..]);
            ReadOnlySpan<byte> type = file.Slice(at + 4, 4), data = file.Slice(at + 8, length);
            at += length + 12;
            if (type.SequenceEqual("IHDR"u8))
            {
                (width, height) = (BinaryPrimitives.ReadInt32BigEndian(data), BinaryPrimitives.ReadInt32BigEndian(data[4..]));
                if (data[8] != 8 || data[9] != RgbaColourType || data[12] != 0)
                    throw new InvalidDataException($"It is of {data[8]} bits, colour type {data[9]} and interlacing {data[12]}, not 8-bit RGBA with none.");
            }
            else if (type.SequenceEqual("IDAT"u8))
            {
                packed.Write(data);
            }
        }

        packed.Position = 0;
        using var rows = new ZLibStream(packed, CompressionMode.Decompress);
        int stride = width * PixelBytes;
        var pixels = new RgbaPixel[width * height];
        Span<byte> image = MemoryMarshal.AsBytes(pixels.AsSpan());
        for (int row = 0; row < height; row++)
        {
            int filter = rows.ReadByte();
            Span<byte> line = image.Slice(row * stride, stride);
            rows.ReadExactly(line);
            for (int at = 0; at < stride; at++)
            {
                int left = at < PixelBytes ? 0 : line[at - PixelBytes], up = row == 0 ? 0 : image[(row - 1) * stride + at];
                int upLeft = at < PixelBytes || row == 0 ? 0 : image[(row - 1) * stride + at - PixelBytes];
                line[at] += unchecked((byte)(filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => up,
                    3 => (left + up) / 2,
                    4 => Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException($"Its row {row} is filtered by {filter}, which no PNG's is."),
                }));
            }
        }

        return (pixels, width, height);
    }
}
