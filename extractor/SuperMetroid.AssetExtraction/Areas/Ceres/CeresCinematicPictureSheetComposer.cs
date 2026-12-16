using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.CeresCinematics;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>
/// Composes the Ceres cinematics' background pictures once (#1467): each SPACE COLONY caption letter and the katakana
/// caption over the flight's object characters, and the Zebes planet over the characters the destruction leaves once the
/// reveal loads its own, all under the flight's palette, each extracted whole (#1634).
/// </summary>
internal static partial class CeresCinematicPictureSheetComposer
{
    /// <summary>The katakana caption's width in characters: an eight-by-two block below SPACE COLONY.</summary>
    internal const int JapaneseWidth = 8;

    /// <summary>The caption character visible letter <paramref name="index"/> draws.</summary>
    internal static char CaptionCharacter(int index) => SpaceColonyCaptionDefinitions.Text[SpaceColonyCaption.TextIndex(index)];

    /// <summary>Pixels along each side of a character.</summary>
    private const int CharacterPixels = RoomTileCanvas.CharacterPixels;

    /// <summary>The cells along each side of the Zebes planet's map.</summary>
    private const int PlanetCells = 32;

    /// <summary>
    /// Composes the sheet from the extracted intro artwork. Every picture shows its own colours (#1544): the gunship
    /// engine's flicker shades only the gunship's floor.
    /// </summary>
    /// <exception cref="InvalidDataException">A picture's tile names a character the scene never loads.</exception>
    internal static ComposedSpriteSheet Compose(DecodedIntroCinematicArtwork intro) =>
        Compose(Ensure.NotNull(intro).FlightCharacters, intro);

    /// <summary>
    /// Composes the sheet from the flight artwork <paramref name="ceresFlight"/> and the rest of <paramref name="intro"/>'s
    /// artwork, as an extraction whose flight artwork is replaced composes it.
    /// </summary>
    /// <exception cref="InvalidDataException">A picture's tile names a character the scene never loads.</exception>
    internal static ComposedSpriteSheet Compose(CeresFlightCharacters ceresFlight, DecodedIntroCinematicArtwork intro)
    {
        Ensure.NotNull(ceresFlight);
        Ensure.NotNull(intro);
        byte[] flight = ceresFlight.ObjectCharacters.Span[..CeresFlightArtworkFileFormat.ObjectByteCount].ToArray();
        // The destruction loads the shared cinematic sheet over the start of the flight's objects; the reveal its own over them.
        byte[] zebes = (byte[])flight.Clone();
        intro.IntroObjectCharacters.Characters.Span[..CeresFlightArtworkFileFormat.SharedObjectCharacterBytes].CopyTo(zebes);
        intro.ZebesReveal.Characters.Characters.Span[..ZebesRevealArtworkFormat.CharacterByteCount].CopyTo(zebes);
        int letters = SpaceColonyCaptionDefinitions.LetterCount;
        int japaneseRows = SpaceColonyCaptionTileDefinitions.JapaneseTiles.Length / JapaneseWidth;
        var pictures = new PaintedPictures(SpriteImageColours.Background);
        // Each letter of the caption shows its glyph; letters of one glyph show one picture (#1513).
        for (int letter = 0; letter < letters; letter++)
        {
            var glyph = RoomTileCanvas.OfCharacters(1, 1);
            Paint(glyph, 0, 0, Ensure.Listed(SpaceColonyCaptionTileDefinitions.Glyphs, CaptionCharacter(letter)), flight);
            pictures.Add(CeresCinematicPictures.CaptionLetter(letter), glyph);
        }
        pictures.Add(CeresCinematicPictures.JapaneseCaption, Painted(SpaceColonyCaptionTileDefinitions.JapaneseTiles, JapaneseWidth, japaneseRows, flight));
        ReadOnlySpan<BackgroundTile> planet = intro.ZebesReveal.Map.Tiles.Span[..(ZebesRevealArtworkFormat.MapByteCount / sizeof(ushort))];
        pictures.Add(CeresCinematicPictures.ZebesPlanet, Painted(planet, PlanetCells, planet.Length / PlanetCells, zebes));
        return pictures.ToSheet(ScreenPaletteColours.FlightColours(intro)[..ImageColourGroup.HalfColours].ToArray());
    }

    /// <summary>The picture of <paramref name="tiles"/>, rows of <paramref name="columns"/>, over <paramref name="characters"/>.</summary>
    /// <exception cref="InvalidDataException">A tile names a character past those loaded.</exception>
    private static RoomTileCanvas Painted(ReadOnlySpan<BackgroundTile> tiles, int columns, int rows, byte[] characters)
    {
        var canvas = RoomTileCanvas.OfCharacters(columns, rows);
        for (int cell = 0; cell < tiles.Length; cell++)
            Paint(canvas, cell % columns * CharacterPixels, cell / columns * CharacterPixels, tiles[cell], characters);
        return canvas;
    }

    /// <summary>Paints <paramref name="tile"/> at (<paramref name="left"/>, <paramref name="top"/>) from <paramref name="characters"/>.</summary>
    /// <exception cref="InvalidDataException">The tile names a character past those loaded.</exception>
    private static void Paint(RoomTileCanvas canvas, int left, int top, BackgroundTile tile, byte[] characters)
    {
        int start = tile.Tile * RoomTileCanvas.CharacterBytes;
        if (start + RoomTileCanvas.CharacterBytes > characters.Length)
            throw new InvalidDataException($"A Ceres cinematic picture names character {tile.Tile}, which the scene never loads.");
        canvas.PaintTile(left, top, tile, characters.AsSpan(start, RoomTileCanvas.CharacterBytes));
    }
}
