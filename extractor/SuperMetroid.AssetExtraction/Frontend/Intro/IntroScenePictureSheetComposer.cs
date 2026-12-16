using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.Core.Fx.ColourEffects;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// Composes the opening cinematic's scene pictures once (#1467): each scene page, Samus's portrait and each eye frame, over
/// the scene characters under the cinematic's palette, each extracted whole (#1634). A tile naming a
/// character past those the cinematic loads shows nothing, as the scene planes showed nothing there. The sheet holds a shade
/// for every cross-fade level of each faded colour group (#1512) and for every record the old Mother Brain fight's background
/// lights show (#1733).
/// </summary>
internal static partial class IntroScenePictureSheetComposer
{
    /// <summary>The scene pages in the sheet's order (#2567), top to bottom.</summary>
    internal static readonly IReadOnlyList<IntroScenePage> Pages = Ensure.EveryMemberOnce<IntroScenePage>(
    [
        IntroScenePage.MotherBrainRoom,
        IntroScenePage.BabyDiscoveryRoom,
        IntroScenePage.ScientistDelivery,
        IntroScenePage.ScientistExamination,
    ]);

    /// <summary>The eye frames in the sheet's order (#2567), left to right: open, half open, closed, deadpan.</summary>
    internal static readonly IReadOnlyList<IntroEyeFrame> Eyes = Ensure.EveryMemberOnce<IntroEyeFrame>(
    [
        IntroEyeFrame.Open,
        IntroEyeFrame.HalfOpen,
        IntroEyeFrame.Closed,
        IntroEyeFrame.Deadpan,
    ]);

    /// <summary>Pixels along each side of a character.</summary>
    private const int CharacterPixels = RoomTileCanvas.CharacterPixels;

    /// <summary>Composes the sheet from the extracted intro artwork, the fight lights' records coloured from <paramref name="paletteFx"/>.</summary>
    /// <exception cref="InvalidDataException">A fight lights record has no extracted colour, or writes past the lights' set.</exception>
    internal static ComposedSpriteSheet Compose(DecodedIntroCinematicArtwork intro, IPaletteFxColorSource paletteFx)
    {
        Ensure.NotNull(intro);
        Ensure.NotNull(paletteFx);
        byte[] characters = intro.BackgroundCharacters.Characters.Span[..IntroArtworkExtentDefinitions.BackgroundCharacterBytes].ToArray();
        RgbColor[] colours = [.. intro.Palette.BackgroundColours];
        int cells = IntroArtworkExtentDefinitions.PlaneCells;
        int planeCells = cells * cells;
        var pictures = new PaintedPictures(SpriteImageColours.Background);
        ReadOnlySpan<BackgroundTile> pageTiles = intro.BackgroundPages.Span;
        foreach (IntroScenePage page in Pages)
        {
            int stored = Ensure.Listed(IntroCinematicArtworkFormat.BackgroundPageOf, page);
            pictures.Add(IntroScenePictures.Page(page), Painted(cells, pageTiles.Slice(stored * planeCells, planeCells), characters));
        }
        pictures.Add(IntroScenePictures.Portrait, Painted(cells, intro.PortraitTilemap.Span[..planeCells], characters));
        foreach (IntroEyeFrame eye in Eyes)
            pictures.Add(IntroScenePictures.Eye(eye), Painted(IntroEyeTilemapFormat.Columns, intro.EyeFrames.FrameTiles(eye), characters));
        // The scene pictures show every cross-fade level of the colour groups the opening fades (#1512), and the Mother Brain
        // room each record its fight's background lights show over the colours they recolour (#1733).
        return ShadedSheets.With(pictures.ToSheet(colours), [.. IntroSheetShades.Scene(colours),
            .. PaletteFxScreenShades.Of([IntroCinematicDefinitions.FightLights], ColourEffectColours.OldMotherBrainBackgroundLights,
                IntroSheetInks.FightLights, paletteFx)]);
    }

    /// <summary>The picture of <paramref name="tiles"/>, rows of <paramref name="columns"/> cells, over <paramref name="characters"/>.</summary>
    private static RoomTileCanvas Painted(int columns, ReadOnlySpan<BackgroundTile> tiles, byte[] characters)
    {
        var canvas = RoomTileCanvas.OfCharacters(columns, tiles.Length / columns);
        for (int cell = 0; cell < tiles.Length; cell++)
        {
            int start = tiles[cell].Tile * RoomTileCanvas.CharacterBytes;
            if (start + RoomTileCanvas.CharacterBytes <= characters.Length)
                canvas.PaintTile(cell % columns * CharacterPixels, cell / columns * CharacterPixels, tiles[cell], characters.AsSpan(start, RoomTileCanvas.CharacterBytes));
        }
        return canvas;
    }
}
