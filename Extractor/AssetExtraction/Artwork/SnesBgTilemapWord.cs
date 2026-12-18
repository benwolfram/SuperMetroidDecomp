using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// A lossless view over one cartridge background tilemap entry: the packed word the extractor decodes into a
/// <see cref="SuperMetroid.AssetExtraction.Artwork.BackgroundTile"/>.
/// </summary>
/// <param name="Raw">The complete 16-bit entry, including character, palette, priority, and flip fields.</param>
public readonly partial record struct SnesBgTilemapWord(ushort Raw)
{
    /// <summary>Bits 0 through 9 address one of 1024 background characters.</summary>
    private const ushort CharacterMask = 0x03ff;
    /// <summary>The character numbers an entry can name, each relative to the background's character base.</summary>
    internal const int CharacterIndices = CharacterMask + 1;
    /// <summary>The background palette field begins immediately after the character number.</summary>
    private const int PaletteShift = 10;
    /// <summary>Each background tile selects one of eight palette groups.</summary>
    private const ushort PaletteMask = 0x0007;
    /// <summary>Bit 13 raises this tile above the background's lower priority tier.</summary>
    internal const ushort PriorityMask = 0x2000;
    /// <summary>Bit 14, the horizontal-mirror flag.</summary>
    internal const ushort HorizontalFlipMask = 0x4000;

    /// <summary>Bit 15, the vertical-mirror flag.</summary>
    internal const ushort VerticalFlipMask = 0x8000;

    /// <summary>Gets the ten-bit character number, from 0 through 1023, relative to the background's character base.</summary>
    public int CharacterIndex => Raw & CharacterMask;
    /// <summary>Gets the three-bit background palette selector, from 0 through 7.</summary>
    public int PaletteIndex => (Raw >> PaletteShift) & PaletteMask;
    /// <summary>Gets whether bit 13 selects this background tile's higher priority tier.</summary>
    public bool HasPriority => (Raw & PriorityMask) != 0;
    /// <summary>Gets the horizontal and vertical reflection bits in their original packed positions.</summary>
    internal PictureFlip FlipFlags =>
        ((Raw & HorizontalFlipMask) != 0 ? PictureFlip.Horizontal : PictureFlip.None) |
        ((Raw & VerticalFlipMask) != 0 ? PictureFlip.Vertical : PictureFlip.None);
    /// <summary>Gets whether pixels are reflected across the tile's horizontal axis of traversal.</summary>
    public bool FlipHorizontally => (FlipFlags & PictureFlip.Horizontal) != 0;
    /// <summary>Gets whether rows are drawn in reverse vertical order.</summary>
    public bool FlipVertically => (FlipFlags & PictureFlip.Vertical) != 0;

    /// <summary>Encodes every documented SNES BG tilemap field into one lossless word.</summary>
    public static SnesBgTilemapWord Create(
        int characterIndex,
        int paletteIndex,
        bool priority,
        PictureFlip flips = PictureFlip.None)
    {
        if ((uint)characterIndex > CharacterMask)
            throw new ArgumentOutOfRangeException(nameof(characterIndex));
        if ((uint)paletteIndex > PaletteMask)
            throw new ArgumentOutOfRangeException(nameof(paletteIndex));
        ValidateFlips(flips);

        return new(unchecked((ushort)(
            characterIndex |
            (paletteIndex << PaletteShift) |
            (priority ? PriorityMask : 0) |
            FlipBits(flips))));
    }

    /// <summary>The entry bits that store <paramref name="flips"/>.</summary>
    private static int FlipBits(PictureFlip flips) =>
        ((flips & PictureFlip.Horizontal) != 0 ? HorizontalFlipMask : 0) |
        ((flips & PictureFlip.Vertical) != 0 ? VerticalFlipMask : 0);

    /// <summary>Rejects flags outside the two reflection bits before packing a background word.</summary>
    private static void ValidateFlips(PictureFlip flips)
    {
        if ((flips & ~(PictureFlip.Horizontal | PictureFlip.Vertical)) != 0)
            throw new ArgumentOutOfRangeException(nameof(flips));
    }
}
