using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// One picture of a converted sheet (#1633): the picture as it was composed, and its sheet's colours, from which its pixels
/// and regions are made when they are read. Nothing holds them between one reading and the next (#4898).
/// </summary>
internal sealed partial class ConvertedPicture
{
    /// <summary>The picture as it was composed.</summary>
    private readonly InkedPicture picture;

    /// <summary>What each place in the sheet's list of colours shows.</summary>
    private readonly ConvertedColours colours;

    /// <summary>The places in the sheet's list of colours that some pixel of the picture is painted at, each once.</summary>
    private readonly int[] places;

    /// <summary>The picture <paramref name="picture"/>, painted at <paramref name="places"/> of <paramref name="colours"/>.</summary>
    internal ConvertedPicture(InkedPicture picture, ConvertedColours colours, int[] places)
    {
        this.picture = Ensure.NotNull(picture);
        this.colours = Ensure.NotNull(colours);
        this.places = Ensure.NotNull(places);
        ShowsAnything = places.Any(place => colours.Shown[place] != default);
    }

    /// <summary>The picture's width and height; zero for an empty picture.</summary>
    internal Extent16<ImagePixels> Size => picture.Size;

    /// <summary>Whether a pixel of the picture is anything but clear black. A picture that shows nothing is written nowhere.</summary>
    internal bool ShowsAnything { get; }

    /// <summary>
    /// The picture's pixels, row by row from the top: an opaque pixel in its colour, and a clear one with the colour it keeps
    /// of its own, or black.
    /// </summary>
    internal RgbaPixel[] Pixels() => Pixels(colours.Shown);

    /// <summary>
    /// The picture's pixels as <see cref="Pixels()"/> gives them, each opaque one whose colour, in the region it lies in,
    /// <paramref name="recoloured"/> lists shown in the colour it lists.
    /// </summary>
    internal RgbaPixel[] Pixels(IReadOnlyDictionary<(int Colour, int Region), RgbaPixel> recoloured)
    {
        Ensure.NotNull(recoloured);
        var shown = (RgbaPixel[])colours.Shown.Clone();
        foreach (int place in places)
        {
            RgbaPixel pixel = shown[place];
            if (pixel.A != 0 && recoloured.TryGetValue((ColourOf(pixel), colours.RegionOf(place)), out RgbaPixel other))
                shown[place] = other with { A = pixel.A };
        }
        return Pixels(shown);
    }

    /// <summary>
    /// The region of each pixel, row by row from the top, zero for a clear one; null where the sheet tells no pixels apart by
    /// region.
    /// </summary>
    internal int[]? Regions()
    {
        if (colours.Regions is null)
            return null;
        ReadOnlySpan<ComposedInk> inks = picture.Inks;
        var regions = new int[inks.Length];
        for (int pixel = 0; pixel < regions.Length; pixel++)
            regions[pixel] = colours.RegionOf(inks[pixel].PlaceIn(colours.Palette));
        return regions;
    }

    /// <summary>Each colour an opaque pixel of the picture shows, as red, green and blue in one number, with the region it is shown in.</summary>
    internal IEnumerable<(int Colour, int Region)> ColoursShown() => places.Where(place => colours.Shown[place].A != 0)
        .Select(place => (ColourOf(colours.Shown[place]), colours.RegionOf(place)));

    /// <summary>
    /// A digest of everything the picture shows: its size, and each pixel's colour, region and whether it blends. Pictures of
    /// one digest are the same picture, whatever each was composed from.
    /// </summary>
    internal string Digest()
    {
        ReadOnlySpan<ComposedInk> inks = picture.Inks;
        const int pixelBytes = 7;
        var content = new byte[2 * sizeof(ushort) + inks.Length * pixelBytes];
        Span<byte> rest = content;
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(rest, Size.X);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(rest[sizeof(ushort)..], Size.Y);
        rest = rest[(2 * sizeof(ushort))..];
        foreach (ComposedInk ink in inks)
        {
            int place = ink.PlaceIn(colours.Palette);
            RgbaPixel shown = colours.Shown[place];
            (rest[0], rest[1], rest[2], rest[3]) = (shown.R, shown.G, shown.B, shown.A);
            System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(rest[4..], checked((ushort)colours.RegionOf(place)));
            rest[6] = colours.Blends[place] ? (byte)1 : (byte)0;
            rest = rest[pixelBytes..];
        }
        return Convert.ToHexString(Sha256Hash.HashData(content));
    }

    /// <summary>The picture's pixels, each as <paramref name="shown"/> shows the place it is painted at.</summary>
    private RgbaPixel[] Pixels(RgbaPixel[] shown)
    {
        ReadOnlySpan<ComposedInk> inks = picture.Inks;
        var pixels = new RgbaPixel[inks.Length];
        for (int pixel = 0; pixel < pixels.Length; pixel++)
            pixels[pixel] = shown[inks[pixel].PlaceIn(colours.Palette)];
        return pixels;
    }

    /// <summary>A pixel's colour as red, green and blue in one number.</summary>
    private static int ColourOf(RgbaPixel pixel) => (pixel.R << 16) | (pixel.G << 8) | pixel.B;
}
