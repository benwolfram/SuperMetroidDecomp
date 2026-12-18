using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>
/// Pre-assembles and pre-colours a frontend screen's pictures (#1467): each subject's tiles painted once from the screen's
/// characters under the screen's standard palette, in each tile's colour variant and mirroring. Each picture is extracted whole: a screen draws every tile of it in one pass, so no tile lies in front of
/// another (#1634). Each frame's origin is the page's corner, so the game places a page's pictures at the page's
/// corner and each lands where the cartridge's page shows it.
/// </summary>
internal static partial class ScreenPictureSheetComposer
{
    /// <summary>Pixels along a tile's side.</summary>
    private const int TilePixels = RoomTileCanvas.CharacterPixels;

    /// <summary>Composes the sheet picturing <paramref name="subjects"/> over <paramref name="characters"/> under <paramref name="palette"/>.</summary>
    /// <exception cref="InvalidDataException">Two subjects share a name.</exception>
    internal static ComposedSpriteSheet Compose(IReadOnlyList<ScreenPictureSubject> subjects, ScreenCharacters characters, ReadOnlySpan<RgbColor> palette)
    {
        Ensure.NotNull(subjects);
        Ensure.NotNull(characters);
        // Subjects that paint the same pixels share one picture, each frame placing it at its own offset, as the reserve
        // digits share one picture per digit (#1513).
        var pictures = new PaintedPictures(characters.Colours);
        foreach (ScreenPictureSubject subject in subjects)
        {
            var canvas = RoomTileCanvas.OfCharacters(subject.Size.X, subject.Size.Y);
            for (int cell = 0; cell < subject.Tiles.Length; cell++)
            {
                if (subject.Tiles[cell] is not { } tile || !characters.TryCharacter(tile.Tile, out ReadOnlySpan<byte> character))
                    continue;
                int left = cell % subject.Size.X * TilePixels, top = cell / subject.Size.X * TilePixels;
                if (characters.Depth == TileInkDepth.SixteenColours)
                    canvas.PaintTile(left, top, tile, character);
                else
                    canvas.PaintTwoBppTile(left, top, tile, character);
            }
            pictures.Add(subject.Name, canvas,
                new Offset16<ImagePixels>(checked((short)-(subject.Offset.X * TilePixels)), checked((short)-(subject.Offset.Y * TilePixels))));
        }
        return pictures.ToSheet(palette[..ImageColourGroup.HalfColours].ToArray());
    }

    /// <summary>
    /// Composes the sheet picturing <paramref name="subjects"/> as <see cref="Compose"/> does, except that a subject painting
    /// no pixel over <paramref name="characters"/> shows nothing: the sheet holds it without a picture, and the screen draws
    /// nothing for it (#1513). Whether a subject shows anything follows from the extracted page data and characters, so
    /// the extractor decides it here.
    /// </summary>
    /// <exception cref="InvalidDataException">Two subjects share a name.</exception>
    internal static ComposedSpriteSheet ComposeHoldingBlanks(IReadOnlyList<ScreenPictureSubject> subjects, ScreenCharacters characters,
        ReadOnlySpan<RgbColor> palette)
    {
        Ensure.NotNull(subjects);
        Ensure.NotNull(characters);
        var pictured = new List<ScreenPictureSubject>(subjects.Count);
        var blank = new List<string>();
        foreach (ScreenPictureSubject subject in subjects)
        {
            if (ShowsAnything(subject, characters))
                pictured.Add(subject);
            else
                blank.Add(subject.Name);
        }
        ComposedSpriteSheet sheet = Compose(pictured, characters, palette);
        return blank.Count == 0 ? sheet : sheet with { Manifest = sheet.Manifest with { Blank = [.. blank] } };
    }

    /// <summary>Whether any cell of <paramref name="subject"/> paints a pixel other than colour zero over <paramref name="characters"/>.</summary>
    internal static bool ShowsAnything(ScreenPictureSubject subject, ScreenCharacters characters)
    {
        foreach (BackgroundTile? cell in subject.Tiles)
        {
            if (cell is { } tile && characters.TryCharacter(tile.Tile, out ReadOnlySpan<byte> character) && character.IndexOfAnyExcept((byte)0) >= 0)
                return true;
        }
        return false;
    }
}
