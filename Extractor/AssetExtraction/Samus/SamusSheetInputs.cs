using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The stock artwork Samus's projectile, grapple, body and overlay sheets compose from (#1392), loaded once for all of
/// them, with the colour tables every one of her sheets is pre-coloured from (#1512): the cartridge data's characters and
/// colour rows, which only the extractor reads, laid out at the sprite colour rows the cartridge loads them to so the
/// composed sheets' inks match the cartridge's; the assets keep only the composed pictures and their shades by colour.
/// </summary>
/// <param name="Projectiles">Compositions, beam palettes, trail and grapple appearances, and the beam, trail and grapple characters.</param>
/// <param name="StandardObjects">The standard OBJ sheet as a page.</param>
/// <param name="Palettes">The starting and common sprite colours a room load copies.</param>
/// <param name="Intro">The intro's characters and palette.</param>
/// <param name="SamusBody">Samus's body characters, bound to the body's frame selections and spritemaps as the extractor reads them.</param>
/// <param name="DeathTiles">The characters of Samus's suit explosion.</param>
/// <param name="ArmCannonCover">The arm cannon's cover characters, bound to its extracted placement.</param>
/// <param name="ShadeSources">The colour tables her shades are pre-coloured from.</param>
/// <param name="ShownFrames">The extracted frames her body can show in each pose and the picture each draws, which decide the frames the body sheet pictures (#2048).</param>
internal sealed partial record SamusSheetInputs(DecodedProjectileArtwork Projectiles, SpriteArtwork StandardObjects,
    GameplayBasePalette Palettes, DecodedIntroCinematicArtwork Intro, SamusBodyCharacterArtwork SamusBody,
    SamusDeathTileAtlas DeathTiles, SamusArmCannonCoverCharacters ArmCannonCover, SamusShadeSources ShadeSources,
    SuperMetroid.Core.Samus.Drawing.SamusShownFrames ShownFrames)
{
    /// <summary>The stock artwork and colour tables, from the cartridge's decoded parts.</summary>
    internal static SamusSheetInputs Load(DecodedCartridge cartridge)
    {
        Ensure.NotNull(cartridge);
        SamusBodyDecode samusBody = cartridge.SamusBody;
        DecodedProjectileArtwork projectiles = cartridge.Projectiles;
        GameplayBasePalette palettes = cartridge.GameplayBasePalettes;
        DecodedIntroCinematicArtwork intro = cartridge.Intro;
        DecodedAreaMapPresentation maps = cartridge.Maps;
        SamusMapColourTables tables = maps.SamusColours;
        var sources = new SamusShadeSources(
            palettes.Starting,
            [.. intro.Palette.SpriteColours],
            tables.Suits,
            tables.Charge,
            tables.HyperBeam,
            tables.FullBodyCycles,
            tables.Hurt,
            tables.Visor,
            projectiles.BeamPalettes,
            tables.CrystalFlash,
            projectiles.HyperBeamFxColors,
            samusBody.DeathPalettes,
            maps.RoomPaletteFx,
            cartridge.Cartridge);
        return new(
            projectiles,
            LoadStandardObjects(cartridge),
            palettes,
            intro,
            samusBody.Characters,
            samusBody.DeathTiles,
            samusBody.ArmCannonCover,
            sources,
            samusBody.Binding.ShownFrames);
    }

    /// <summary>The standard OBJ sheet extracted under <paramref name="content"/>, as a page, from its cartridge data (#1636).</summary>
    internal static SpriteArtwork LoadStandardObjects(DecodedCartridge cartridge) =>
        ObjCharacterPage.Create(new SpriteArtworkId(SpriteArtworkKind.StandardObjects), Ensure.NotNull(cartridge).StandardObjects.Characters.Span);

    /// <summary>
    /// The shades every one of Samus's sheets is pre-coloured in (#1512), with where the cartridge holds the colours each
    /// reads from her palettes (#4757), computed once.
    /// </summary>
    internal IReadOnlyList<SamusShadeReading> Readings => field ??= ShadeSources.Readings();

    /// <summary>The shades every one of Samus's sheets is pre-coloured in (#1512).</summary>
    internal IReadOnlyList<SheetShade> Shades => field ??= [.. Readings.Select(reading => reading.Shade)];

    /// <summary>
    /// The sprite colours Samus is drawn with in the Power Suit with the power beam; the other suits and her colour
    /// effects show through the sheet's shades.
    /// </summary>
    internal RgbColor[] SuitedColours() =>
        WithBeams(WithRun(RoomLoadSpriteColours(), SamusSheetInks.Suit,
            [.. Enumerable.Range(0, SamusColourSets.ColoursPerSet).Select(colour => ShadeSources.Suits.Resolve(SamusSuit.Power, colour))]),
            SamusBeamCombination.Power);

    /// <summary><paramref name="colours"/>, sprite colours, with <paramref name="combination"/>'s beam colours in her beams' place.</summary>
    internal RgbColor[] WithBeams(RgbColor[] colours, SamusBeamCombination combination) =>
        WithRun(colours, SamusSheetInks.Beams, SamusBeamColours.Of(combination, ShadeSources.BeamPalettes));

    /// <summary>The sprite colours as a room load leaves them: the starting colours with the common and enemy-projectile groups.</summary>
    internal RgbColor[] RoomLoadSpriteColours() => RoomLoadPalettes.SpriteColours(Palettes);

    /// <summary><paramref name="colours"/> with <paramref name="run"/> laid from ink <paramref name="first"/>.</summary>
    private static RgbColor[] WithRun(RgbColor[] colours, int first, ReadOnlySpan<RgbColor> run)
    {
        run.CopyTo(colours.AsSpan(first, run.Length));
        return colours;
    }
}
