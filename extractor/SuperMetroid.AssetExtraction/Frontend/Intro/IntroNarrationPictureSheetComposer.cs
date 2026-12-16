using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// Composes the opening narration's pictures once (#1467) from the narration font under the cinematic's palette, each
/// extracted whole (#1634): the first card over the whole font, as the cinematic shows it before the first
/// illustrated page; the final line and each letter, with a shade for each colour variant the letters' typing or glow gives
/// them (#1512), over the font with its Japanese glyphs blanked, as
/// <c>BlankOut_JapanText_Tiles</c> leaves it for the pages. A tile naming a character the font does not hold shows nothing.
/// </summary>
internal static partial class IntroNarrationPictureSheetComposer
{
    /// <summary>Each letter the narration types: its alphabet without the space, which types none.</summary>
    internal static IEnumerable<char> Letters => IntroNarrationGlyphs.Alphabet.Where(static letter => letter != ' ');

    /// <summary>Pixels along each side of a character.</summary>
    private const int CharacterPixels = RoomTileCanvas.CharacterPixels;

    /// <summary>Bytes in one two-bit font character.</summary>
    private const int CharacterBytes = IntroFontAtlasFormat.ByteCount / IntroFontAtlasFormat.TileCount;

    /// <summary>Composes the sheet from the extracted intro artwork and narration font.</summary>
    internal static ComposedSpriteSheet Compose(DecodedIntroCinematicArtwork intro, IntroFontCharacters font)
    {
        Ensure.NotNull(intro);
        byte[] whole = new byte[IntroTileSetDefinitions.FontFirstTile * CharacterBytes + IntroFontAtlasFormat.ByteCount];
        Ensure.NotNull(font).Characters.Span[..IntroFontAtlasFormat.ByteCount].CopyTo(whole.AsSpan(IntroTileSetDefinitions.FontFirstTile * CharacterBytes));
        byte[] blanked = Blanked(whole);
        RgbColor[] colours = [.. intro.Palette.BackgroundColours];
        int cells = IntroArtworkExtentDefinitions.PlaneCells;
        var pictures = new PaintedPictures(SpriteImageColours.TwoBppBackground);
        pictures.Add(IntroNarrationPictures.FirstCard, Painted(cells, intro.InitialNarrationTilemap.Span[..IntroArtworkExtentDefinitions.NarrationTilemapCells], whole));
        pictures.Add(IntroNarrationPictures.FinalLine, Painted(cells, intro.FinalLine.Tiles.Span[..IntroFinalLineTilemapFormat.CellCount], blanked));
        // Each letter is composed in the first colour variant; the variant its typing or glow gives it is a shade (#1512).
        foreach (char letter in Letters)
            pictures.Add(IntroNarrationPictures.Letter(letter), Painted(1, [IntroNarrationGlyphTiles.CompileGlyph(letter) with { ColourVariant = 0 }], blanked));
        return ShadedSheets.With(pictures.ToSheet(colours), [.. IntroSheetShades.Scene(colours), .. IntroSheetShades.Glow(colours)]);
    }

    /// <summary>
    /// <paramref name="font"/> with each Japanese glyph replaced by the font's own blank glyph, as
    /// <c>BlankOut_JapanText_Tiles</c> repeats it over them.
    /// </summary>
    private static byte[] Blanked(byte[] font)
    {
        byte[] blanked = (byte[])font.Clone();
        ReadOnlySpan<byte> blank = font.AsSpan(IntroTileSetDefinitions.FontFirstTile * CharacterBytes + IntroArtworkExtentDefinitions.JapaneseBlankSourceOffset, CharacterBytes);
        int first = IntroTileSetDefinitions.JapaneseBlankFirstTile * CharacterBytes;
        for (int offset = 0; offset < IntroArtworkExtentDefinitions.JapaneseBlankCharactersByteCount; offset += CharacterBytes)
        {
            if (first + offset + CharacterBytes > blanked.Length)
                throw new InvalidDataException($"The narration font ends before the Japanese glyph at byte {first + offset} it blanks.");
            blank.CopyTo(blanked.AsSpan(first + offset));
        }
        return blanked;
    }

    /// <summary>The picture of <paramref name="tiles"/>, rows of <paramref name="columns"/> cells, over <paramref name="characters"/>.</summary>
    private static RoomTileCanvas Painted(int columns, ReadOnlySpan<BackgroundTile> tiles, byte[] characters)
    {
        var canvas = RoomTileCanvas.OfCharacters(columns, tiles.Length / columns);
        for (int cell = 0; cell < tiles.Length; cell++)
        {
            int start = tiles[cell].Tile * CharacterBytes;
            if (start + CharacterBytes <= characters.Length)
                canvas.PaintTwoBppTile(cell % columns * CharacterPixels, cell / columns * CharacterPixels, tiles[cell], characters.AsSpan(start, CharacterBytes));
        }
        return canvas;
    }
}
