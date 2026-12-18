using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// Composes the ending's background picture sheets (#1467): the extractor executes the ending's character and map loads once
/// and paints each picture the ending's scenes select, the credits roll's staff lines, the waiting backdrop, the logo, the
/// result and copyright panels, the typed glyphs, the wavy Samus and the explosion's maps, each pre-coloured under the
/// palette its scene loads and each extracted whole (#1634).
/// </summary>
internal static partial class EndingPictureSheetComposer
{
    /// <summary>Pixels along each side of a character.</summary>
    private const int CharacterPixels = RoomTileCanvas.CharacterPixels;

    /// <summary>Characters across a screen and its maps.</summary>
    private const int ScreenCells = EndingObjectArtworkFormat.MapCellCount / EndingTextDefinitions.TilemapWidth;

    /// <summary>The pixels of one screen.</summary>
    private static readonly Extent16<ImagePixels> ScreenSize = new(ScreenCells * CharacterPixels, ScreenCells * CharacterPixels);

    /// <summary>The rows of each explosion map that lie above the screen's top as the explosion shows the map.</summary>
    private const int ExplosionRowsAboveScreen = 1;

    /// <summary>The character numbers a background's map words name.</summary>
    private const int CharacterNumbers = SnesBgTilemapWord.CharacterIndices;

    /// <summary>Each ending picture sheet: how it is composed and the frames it holds.</summary>
    internal static readonly IReadOnlyDictionary<SpriteSheetId, PictureSheet> PictureSheets = new Dictionary<SpriteSheetId, PictureSheet>
    {
        [SpriteSheetId.EndingCreditsRows] = new(ComposeCredits, () => CreditsRollLines.Lines.Select(line => line.Picture), [EndingScenery.CreditsRows]),
        [SpriteSheetId.EndingPostCreditsPictures] = new(ComposePostCredits, () =>
            [EndingPictureNames.WaitingBackdrop, EndingPictureNames.Logo, EndingPictureNames.ResultPanel, EndingPictureNames.CopyrightPanel,
                EndingPictureNames.JapaneseSubtitle, .. Glyphs().Select(glyph => glyph.Name)],
            [EndingScenery.WaitingBackdrop, EndingScenery.LogoPicture, EndingScenery.PostCreditsText]),
        [SpriteSheetId.EndingWavySamusPicture] = new(ComposeWavySamus, () => [EndingPictureNames.WavySamus], [EndingScenery.WavySamus]),
        [SpriteSheetId.EndingExplosionPictures] = new(ComposeExplosion, () => EndingObjectArtworkFormat.ExplosionPictures.Select(EndingPictureNames.ExplosionPicture),
            [EndingScenery.ExplosionPictures]),
    };

    /// <summary>The ending's picture sheets.</summary>
    internal static IEnumerable<SpriteSheetId> Sheets => PictureSheets.Keys;

    /// <summary>
    /// Composes ending picture sheet <paramref name="sheet"/> from the extracted artwork <paramref name="sources"/> read,
    /// shaded over its background colours in every ending shade authored for its pictures' scenery (#1512, #1544).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The sheet is not an ending picture sheet.</exception>
    internal static ComposedSpriteSheet Compose(SpriteSheetId sheet, ScreenTileSources sources)
    {
        PictureSheet pictures = Ensure.Listed(PictureSheets, sheet);
        ComposedSpriteSheet composed = pictures.Compose(Ensure.NotNull(sources));
        IReadOnlyList<SheetShade> shades = EndingScreenShades.Pictures(EndingScreenShades.Screen(sources.EndingPalettes, sources.Maps.RoomPaletteFx),
            pictures.Scenery);
        return composed with { Manifest = composed.Manifest with { Shades = SheetShade.Documents(shades) } };
    }

    /// <summary>
    /// The typed glyphs and the item percentage's digits and percent sign: each glyph's name and its one or two map words,
    /// top first.
    /// </summary>
    private static IEnumerable<Glyph> Glyphs()
    {
        foreach (EndingTextStyle style in (EndingTextStyle[])[EndingTextStyle.PercentageSmall, EndingTextStyle.FinalLarge])
        {
            for (char letter = 'A'; letter <= 'Z'; letter++)
                yield return new Glyph(EndingPictureNames.Glyph(style, letter), EndingTextPresentation.IsLarge(style)
                    ? [EndingTextGlyphs.CompileGlyph(letter, style), EndingTextGlyphs.CompileGlyph(letter, style, bottom: true)]
                    : [EndingTextGlyphs.CompileGlyph(letter, style)]);
        }
        for (int digit = 0; digit < EndingPercentageGlyphDefinitions.Digits; digit++)
            yield return new Glyph(EndingPictureNames.PercentDigit(digit), [Offset(EndingPercentageGlyphDefinitions.DigitTop, digit),
                Offset(EndingPercentageGlyphDefinitions.DigitBottom, digit)]);
        yield return new Glyph(EndingPictureNames.PercentSign, [EndingPercentageGlyphDefinitions.PercentTop, EndingPercentageGlyphDefinitions.PercentBottom]);

        static BackgroundTile Offset(BackgroundTile zero, int digit) => zero with { Tile = zero.Tile + digit };
    }

    /// <summary>The credits roll's staff lines, one picture each as high as the line, under the credits palette.</summary>
    private static ComposedSpriteSheet ComposeCredits(ScreenTileSources sources)
    {
        DecodedAreaMapPresentation maps = sources.Maps;
        CreditsPresentation credits = maps.StaffCredits;
        ReadOnlySpan<byte> font = maps.EndingFont.Characters.Span[..EndingTransferExtentDefinitions.FontCharacterBytes];
        RequireBlank(font);
        var characters = new Characters(RoomTileCanvas.CharacterBytes);
        characters.Load(EndingTextLayerDefinitions.FontFirstCharacter, font);
        var pictures = new PaintedPictures(SpriteImageColours.Background);
        // Lines writing the same tiles, such as two lines naming one person, are one picture (#1513).
        foreach (CreditsRollLine line in CreditsRollLines.Lines)
        {
            BackgroundTile[][] rows = RowsOf(credits, line);
            var canvas = RoomTileCanvas.OfCharacters(ScreenCells, rows.Length);
            for (int row = 0; row < rows.Length; row++)
            for (int column = 0; column < rows[row].Length; column++)
                characters.Paint(canvas, column * CharacterPixels, row * CharacterPixels, rows[row][column]);
            pictures.Add(line.Picture, canvas);
        }
        return pictures.ToSheet(Colours(sources, EndingPaletteId.Credits));
    }

    /// <summary>The cartridge's credits rows <paramref name="line"/> covers on the roll, top first.</summary>
    private static BackgroundTile[][] RowsOf(CreditsPresentation credits, CreditsRollLine line)
    {
        int first = CreditsPresentation.RowsOf(line.Top);
        var rows = new BackgroundTile[CreditsPresentation.RowsOf(line.Height)][];
        for (int row = 0; row < rows.Length; row++)
            rows[row] = credits.GetRow(first + row).ToArray();
        return rows;
    }

    /// <summary>
    /// The post-credits pictures under the post-credits palette: the waiting backdrop over the waiting characters, the logo
    /// over its characters, the panels over the text page's characters as they are when each shows, then the typed glyphs.
    /// </summary>
    private static ComposedSpriteSheet ComposePostCredits(ScreenTileSources sources)
    {
        DecodedEndingObjectArtwork objects = sources.EndingObjects;
        EndingTextPresentation text = sources.Maps.EndingTextPresentation;
        ReadOnlySpan<byte> font = sources.Maps.EndingFont.Characters.Span;
        RequireBlank(font);
        // The waiting layer shows the waiting characters; the logo layer, the logo's.
        var waiting = new Characters(RoomTileCanvas.CharacterBytes);
        waiting.Load(EndingTextLayerDefinitions.WaitingFirstCharacter, objects.WaitingSamus.Characters.Span[..EndingTransferExtentDefinitions.WaitingCharacterBytes]);
        var logo = new Characters(RoomTileCanvas.CharacterBytes);
        logo.Load(EndingTextLayerDefinitions.LogoFirstCharacter, objects.PostShotLogoTiles.Characters.Span);
        // The text layer holds the credits font and the waiting characters, then the post-shot's subtitle and logo.
        var textBefore = new Characters(RoomTileCanvas.CharacterBytes);
        textBefore.Load(EndingTextLayerDefinitions.FontFirstCharacter, font[..EndingTransferExtentDefinitions.FontCharacterBytes]);
        textBefore.Load(EndingTextLayerDefinitions.TextWaitingFirstCharacter, objects.WaitingSamus.Characters.Span[..EndingTransferExtentDefinitions.WaitingCharacterBytes]);
        Characters textAfter = textBefore.Copy();
        textAfter.Load(EndingTextLayerDefinitions.SubtitleFirstCharacter,
            font.Slice(EndingPostShotUploadDefinitions.SubtitleFontOffset, EndingPostShotUploadDefinitions.SubtitleLength));
        textAfter.Load(EndingTextLayerDefinitions.TextLogoFirstCharacter, objects.PostShotLogoTiles.Characters.Span);

        var pictures = new PaintedPictures(SpriteImageColours.Background);
        Paint(EndingPictureNames.WaitingBackdrop, objects.WaitingTilemap.Tiles.Span, ScreenCells, waiting);
        Paint(EndingPictureNames.Logo, objects.PostShotLogoMap.Tiles.Span, ScreenCells, logo);
        // The result and copyright panels show before the post-shot's loads; the subtitle, after them.
        Paint(EndingPictureNames.ResultPanel, text.BuildResultPanel(), EndingTextDefinitions.ResultPanelRows, textBefore);
        Paint(EndingPictureNames.CopyrightPanel, text.BuildCopyrightPanel(), EndingTextDefinitions.CopyrightRows, textBefore);
        Paint(EndingPictureNames.JapaneseSubtitle, [.. text.JapaneseSubtitle], EndingTextDefinitions.JapaneseSubtitleRows, textAfter);
        foreach (Glyph glyph in Glyphs())
        {
            var canvas = RoomTileCanvas.OfCharacters(1, glyph.Words.Length);
            for (int row = 0; row < glyph.Words.Length; row++)
                textAfter.Paint(canvas, 0, row * CharacterPixels, glyph.Words[row]);
            pictures.Add(glyph.Name, canvas);
        }
        return pictures.ToSheet(Colours(sources, EndingPaletteId.PostCredits));

        // Paints the `rows`-row picture `name` from `words` over `characters`.
        void Paint(string name, ReadOnlySpan<BackgroundTile> words, int rows, Characters characters)
        {
            if (words.Length != rows * EndingTextDefinitions.TilemapWidth)
                throw new InvalidDataException($"The ending's {name} is not {rows} whole rows.");
            var canvas = RoomTileCanvas.OfCharacters(ScreenCells, rows);
            PaintMap(canvas, words, characters);
            pictures.Add(name, canvas);
        }
    }

    /// <summary>The wavy Samus transformation's map over its four-colour characters under the post-credits palette.</summary>
    private static ComposedSpriteSheet ComposeWavySamus(ScreenTileSources sources)
    {
        DecodedEndingObjectArtwork objects = sources.EndingObjects;
        var characters = new Characters(RoomTileCanvas.TwoBppCharacterBytes);
        characters.Load(0, objects.TransformationCharacters.Characters.Span[..EndingTransferExtentDefinitions.TransformationCharacterBytes]);
        var canvas = new RoomTileCanvas(ScreenSize);
        PaintMap(canvas, objects.TransformationMap.Tiles.Span, characters);
        var pictures = new PaintedPictures(SpriteImageColours.TwoBppBackground);
        pictures.Add(EndingPictureNames.WavySamus, canvas);
        return pictures.ToSheet(Colours(sources, EndingPaletteId.PostCredits));
    }

    /// <summary>The explosion's four maps over the explosion characters under the explosion palette.</summary>
    private static ComposedSpriteSheet ComposeExplosion(ScreenTileSources sources)
    {
        DecodedEndingObjectArtwork objects = sources.EndingObjects;
        var characters = new Characters(RoomTileCanvas.CharacterBytes);
        characters.Load(0, objects.Explosion.Characters.Span[..EndingTransferExtentDefinitions.ExplosionObjectBytes]);
        EndingExplosionPicture[] maps = [.. Ensure.EveryMemberOnce(EndingObjectArtworkFormat.ExplosionPictures)];
        var pictures = new PaintedPictures(SpriteImageColours.Background);
        foreach (EndingExplosionPicture map in maps)
        {
            var canvas = new RoomTileCanvas(ScreenSize);
            PaintMap(canvas, objects.Fragment(map).Tiles.Span, characters);
            // Each picture starts at the map's row the screen's top shows, so Core places it whole at the top-left (#1626).
            pictures.Add(EndingPictureNames.ExplosionPicture(map), canvas.Below(ExplosionRowsAboveScreen));
        }
        return pictures.ToSheet(Colours(sources, EndingPaletteId.Explosion));
    }

    /// <summary>Paints <paramref name="words"/>, rows of a screen's width, from the top of <paramref name="canvas"/>.</summary>
    private static void PaintMap(RoomTileCanvas canvas, ReadOnlySpan<BackgroundTile> words, Characters characters)
    {
        for (int cell = 0; cell < words.Length; cell++)
            characters.Paint(canvas, cell % ScreenCells * CharacterPixels, cell / ScreenCells * CharacterPixels, words[cell]);
    }

    /// <summary>The ending palette <paramref name="palette"/>'s background colours, as the screen tile sheets are coloured.</summary>
    private static RgbColor[] Colours(ScreenTileSources sources, EndingPaletteId palette) =>
        ScreenPaletteColours.EndingColours(sources.EndingPalettes, palette)[..ImageColourGroup.HalfColours].ToArray();

    /// <summary>Requires the font's blank glyph to show nothing, as the pages leave its cells without a picture.</summary>
    /// <exception cref="InvalidDataException">The blank glyph has a pixel of another colour than colour zero.</exception>
    private static void RequireBlank(ReadOnlySpan<byte> font)
    {
        if (font.Slice(EndingTextLayerDefinitions.BlankGlyphCharacter * RoomTileCanvas.CharacterBytes, RoomTileCanvas.CharacterBytes).ContainsAnyExcept((byte)0))
            throw new InvalidDataException("The ending font's blank glyph shows pixels; the ending's pages leave it unpictured.");
    }

    /// <summary>
    /// A background layer's characters as the ending's loads leave them: each character number's bytes, or none where no
    /// load placed one, which a map word then shows nothing of.
    /// </summary>
    /// <param name="bytes">The bytes of one character.</param>
    private sealed partial class Characters(int bytes)
    {
        /// <summary>Each character number's bytes.</summary>
        private readonly byte[] data = new byte[CharacterNumbers * bytes];

        /// <summary>Which character numbers a load placed a character at.</summary>
        private readonly bool[] loaded = new bool[CharacterNumbers];

        /// <summary>Loads <paramref name="characters"/> at consecutive numbers from <paramref name="first"/>; those past the last number are not loaded.</summary>
        internal void Load(int first, ReadOnlySpan<byte> characters)
        {
            int count = Math.Min(characters.Length / bytes, CharacterNumbers - first);
            characters[..(count * bytes)].CopyTo(data.AsSpan(first * bytes));
            loaded.AsSpan(first, count).Fill(true);
        }

        /// <summary>A copy, which later loads leave this one unchanged.</summary>
        internal Characters Copy()
        {
            var copy = new Characters(bytes);
            data.CopyTo(copy.data, 0);
            loaded.CopyTo(copy.loaded, 0);
            return copy;
        }

        /// <summary>Paints <paramref name="word"/> at (<paramref name="left"/>, <paramref name="top"/>), or nothing where its character is not loaded.</summary>
        internal void Paint(RoomTileCanvas canvas, int left, int top, BackgroundTile word)
        {
            if (!loaded[word.Tile])
                return;
            ReadOnlySpan<byte> character = data.AsSpan(word.Tile * bytes, bytes);
            if (bytes == RoomTileCanvas.TwoBppCharacterBytes)
                canvas.PaintTwoBppTile(left, top, word, character);
            else
                canvas.PaintTile(left, top, word, character);
        }
    }

    /// <summary>
    /// An ending picture sheet: how it is composed from the extracted artwork, the frames it holds, and the scenery its
    /// pictures are, whose colour effects it is pre-coloured in (#1544).
    /// </summary>
    /// <param name="Compose">Composes the sheet.</param>
    /// <param name="Frames">The sheet's frame names.</param>
    /// <param name="Scenery">The scenery its pictures are.</param>
    internal sealed partial record PictureSheet(Func<ScreenTileSources, ComposedSpriteSheet> Compose, Func<IEnumerable<string>> Frames,
        EndingScenery[] Scenery);

    /// <summary>A typed glyph's picture.</summary>
    /// <param name="Name">The glyph's picture name.</param>
    /// <param name="Words">Its one or two map words, top first.</param>
    private sealed partial record Glyph(string Name, BackgroundTile[] Words);
}
