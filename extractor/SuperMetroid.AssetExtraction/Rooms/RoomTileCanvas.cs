using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// One picture as it is painted from a background's tiles, one at a time (#1392): the ink of each pixel, the colour group and
/// colour it is painted in (<see cref="ComposedInk"/>), and whether it is painted from a front tile, which decides the part of
/// the picture it is extracted in (#1634, <see cref="PaintedPictures"/>).
/// </summary>
/// <param name="size">The picture's size.</param>
internal sealed partial class RoomTileCanvas(Extent16<ImagePixels> size)
{
    /// <summary>Colours in one palette row.</summary>
    internal const int RowColours = 16;

    /// <summary>Pixels along a character's side.</summary>
    internal const int CharacterPixels = 8;

    /// <summary>Bytes in one four-bpp character.</summary>
    internal const int CharacterBytes = 32;

    /// <summary>Colours in one two-bit palette row.</summary>
    internal const int TwoBppRowColours = 4;

    /// <summary>Bytes in one two-bit character.</summary>
    internal const int TwoBppCharacterBytes = 16;

    /// <summary>A canvas <paramref name="columns"/> characters across and <paramref name="rows"/> down.</summary>
    internal static RoomTileCanvas OfCharacters(int columns, int rows) =>
        new(new Extent16<ImagePixels>(checked((ushort)(columns * CharacterPixels)), checked((ushort)(rows * CharacterPixels))));

    /// <summary>The picture's size.</summary>
    internal Extent16<ImagePixels> Size { get; } = size;

    /// <summary>Each pixel's ink: the colour group and colour it is painted in, <see cref="ComposedInk.None"/> where transparent.</summary>
    internal ComposedInk[] Inks { get; } = new ComposedInk[size.X * size.Y];

    /// <summary>Whether each pixel is painted from one of its layer's front tiles.</summary>
    internal bool[] FrontTiles { get; } = new bool[size.X * size.Y];

    /// <summary>
    /// Paints <paramref name="tile"/> over <paramref name="character"/>'s 32 bytes with its top-left pixel at
    /// (<paramref name="left"/>, <paramref name="top"/>).
    /// </summary>
    internal void PaintTile(int left, int top, BackgroundTile tile, ReadOnlySpan<byte> character) =>
        PaintTile(left, top, new SnesBgTilemapWord(BackgroundTileWords.ToWord(tile)), character);

    /// <summary>
    /// Paints tile word <paramref name="word"/> over <paramref name="character"/>'s 32 bytes with its top-left pixel at
    /// (<paramref name="left"/>, <paramref name="top"/>).
    /// </summary>
    internal void PaintTile(int left, int top, SnesBgTilemapWord word, ReadOnlySpan<byte> character)
    {
        Ensure.LengthEqual(character, CharacterBytes);
        for (int y = 0; y < CharacterPixels; y++)
        {
            int row = word.FlipVertically ? CharacterPixels - 1 - y : y;
            for (int x = 0; x < CharacterPixels; x++)
            {
                int bit = 7 - (word.FlipHorizontally ? CharacterPixels - 1 - x : x);
                int colour = (character[row * 2] >> bit & 1) | (character[row * 2 + 1] >> bit & 1) << 1
                    | (character[16 + row * 2] >> bit & 1) << 2 | (character[17 + row * 2] >> bit & 1) << 3;
                if (colour == 0)
                    continue;
                int pixel = (top + y) * Size.X + left + x;
                Inks[pixel] = new ComposedInk(word.PaletteIndex, colour);
                FrontTiles[pixel] = word.HasPriority;
            }
        }
    }

    /// <summary>
    /// Paints two-bit <paramref name="tile"/> over <paramref name="character"/>'s 16 bytes with its top-left pixel at
    /// (<paramref name="left"/>, <paramref name="top"/>), as <see cref="PaintTwoBppTile(int, int, SnesBgTilemapWord, ReadOnlySpan{byte})"/>
    /// paints its word.
    /// </summary>
    internal void PaintTwoBppTile(int left, int top, BackgroundTile tile, ReadOnlySpan<byte> character) =>
        PaintTwoBppTile(left, top, new SnesBgTilemapWord(BackgroundTileWords.ToWord(tile)), character);

    /// <summary>
    /// Paints two-bit tile word <paramref name="word"/> over <paramref name="character"/>'s 16 bytes with its top-left pixel
    /// at (<paramref name="left"/>, <paramref name="top"/>), keeping each pixel's four-colour group and colour, colour
    /// zero included, as BG3's pictures do.
    /// </summary>
    internal void PaintTwoBppTile(int left, int top, SnesBgTilemapWord word, ReadOnlySpan<byte> character)
    {
        Ensure.LengthEqual(character, TwoBppCharacterBytes);
        for (int y = 0; y < CharacterPixels; y++)
        {
            int row = word.FlipVertically ? CharacterPixels - 1 - y : y;
            for (int x = 0; x < CharacterPixels; x++)
            {
                int bit = 7 - (word.FlipHorizontally ? CharacterPixels - 1 - x : x);
                int colour = (character[row * 2] >> bit & 1) | (character[row * 2 + 1] >> bit & 1) << 1;
                int pixel = (top + y) * Size.X + left + x;
                Inks[pixel] = new ComposedInk(word.PaletteIndex, colour);
                FrontTiles[pixel] = word.HasPriority;
            }
        }
    }

    /// <summary>
    /// Paints one pixel of colour <paramref name="index"/> at <paramref name="at"/>, as a Mode 7 tile
    /// names its colours directly from all 256; colour zero is transparent.
    /// </summary>
    internal void PaintIndex(Position16<ImagePixels> at, int index) =>
        Inks[at.Y * Size.X + at.X] = ComposedInk.AtPlace(index, SpriteImageColours.FullPalette);

    /// <summary>What is painted here from pixel row <paramref name="row"/> down, as a picture of its own.</summary>
    internal RoomTileCanvas Below(int row)
    {
        var below = new RoomTileCanvas(new Extent16<ImagePixels>(Size.X, checked((ushort)(Size.Y - row))));
        Inks.AsSpan(row * Size.X).CopyTo(below.Inks);
        FrontTiles.AsSpan(row * Size.X).CopyTo(below.FrontTiles);
        return below;
    }
}
