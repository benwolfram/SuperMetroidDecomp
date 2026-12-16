using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Composes Samus's projectile sheets (#1392) from the extracted stock artwork: each projectile and bomb composition the
/// sheet's beam combination shows (#1513), each flare composition, trail pose and the unshown trail, and the burst her hit
/// shows at an enemy (#1713), over the OBJ page the beam combination binds, coloured from the sprite rows as a room load and
/// the combination's beam palette leave them.
/// </summary>
internal static partial class ProjectileSheetComposer
{
    /// <summary>
    /// The combinations with a sheet: every one with beam artwork of its own. Spazer with Plasma, with or without Ice
    /// and Wave, has none; its projectiles show the sheet of the shot its uncharged beam fires
    /// (<see cref="ProjectileSheetDefinitions.Sheets"/>, #1586).
    /// </summary>
    internal static IReadOnlyList<SamusBeamCombination> Combinations { get; } =
    [
        SamusBeamCombination.Power, SamusBeamCombination.Wave, SamusBeamCombination.Ice, SamusBeamCombination.IceWave,
        SamusBeamCombination.Spazer, SamusBeamCombination.SpazerWave, SamusBeamCombination.SpazerIce, SamusBeamCombination.SpazerIceWave,
        SamusBeamCombination.Plasma, SamusBeamCombination.PlasmaWave, SamusBeamCombination.PlasmaIce, SamusBeamCombination.PlasmaIceWave,
        SamusBeamCombination.SpazerPlasmaWave, SamusBeamCombination.SpazerPlasmaIce,
    ];

    /// <summary>Each projectile sheet with the beam combination whose projectiles it shows.</summary>
    private static readonly IReadOnlyDictionary<SpriteSheetId, SamusBeamCombination> BeamsOf = Combinations.ToDictionary(ProjectileSheetFrames.For);

    /// <summary>Every projectile sheet this composer builds.</summary>
    internal static IEnumerable<SpriteSheetId> Sheets => BeamsOf.Keys;

    /// <summary>The trail poses a projectile sheet holds, in its order, each listed once (#2567).</summary>
    internal static readonly IReadOnlyList<ProjectileTrailFrame> TrailFrames = Ensure.EveryMemberOnce(ProjectileSheetDefinitions.TrailFrames);

    /// <summary>The flare compositions a projectile sheet holds: every flare and spark composition.</summary>
    internal static IEnumerable<ProjectileSpriteId> FlareCompositions => ChargeFlareSpriteDefinitions.All;

    /// <summary>
    /// The compositions <paramref name="beams"/>'s projectiles show, in storage order: those of every record the
    /// combination's programs reach, as <paramref name="bindings"/> bind them; an unpictured record draws none.
    /// </summary>
    internal static IEnumerable<ProjectileSpriteId> Compositions(SamusBeamCombination beams, ProjectileFrameBindings bindings)
    {
        Ensure.NotNull(bindings);
        HashSet<ProjectileSpriteId> shown = [.. EquippedBeamProjectilePrograms.Records(beams).Select(bindings.Resolve).OfType<ProjectileSpriteId>()];
        return ProjectileSpriteDefinitions.All.Where(shown.Contains);
    }

    /// <summary>What one projectile sheet composes: its named frames over the context's OBJ page, and the sprite rows' colours.</summary>
    /// <param name="inputs">The extracted stock artwork the sheet composes from.</param>
    /// <param name="sheet">A projectile sheet.</param>
    internal static SpriteSheetSources Sources(SamusSheetInputs inputs, SpriteSheetId sheet)
    {
        Ensure.NotNull(inputs);
        DecodedProjectileArtwork artwork = inputs.Projectiles;
        SamusBeamCombination beams = BeamsOf[sheet];
        RgbColor[] colours = inputs.WithBeams(inputs.RoomLoadSpriteColours(), beams);
        SpriteArtwork page = new ProjectileObjectPages(inputs.StandardObjects, artwork.BeamTiles, artwork.TrailTiles).For(beams);

        var frames = new List<SheetFrameSource>();
        var blank = new List<string>();
        foreach (ProjectileSpriteId composition in Compositions(beams, artwork.FrameBindings))
        {
            // A composition inking no pixel over the combination's page shows nothing: it has no picture, and the
            // projectile showing it draws nothing (#1513). The glitched combinations' pages leave their shots' compositions
            // without a character that inks anything.
            var frame = new SheetFrameSource(ProjectileSheetFrames.ProjectileFrame(composition), artwork.Compositions.Sprites.Frame(composition), page);
            if (frame.ShowsAnything())
                frames.Add(frame);
            else
                blank.Add(frame.Name);
        }
        foreach (ProjectileSpriteId composition in FlareCompositions)
        {
            frames.Add(new(ProjectileSheetFrames.FlareFrame(composition), artwork.Compositions.Flares.Frame(composition), page));
        }
        // A trail sparkle's picture is placed by its centre, where the sparkle is (#2573).
        foreach (ProjectileTrailFrame pose in TrailFrames)
            frames.Add(new(ProjectileSheetFrames.TrailFrame(pose), SpritePartFrames.CentredSmallObject(artwork.Compositions.Trails.Resolve(pose), 0), page));
        // The burst is one of Samus's weapon effects: it is pictured over the combination's page in her beams' colours, and
        // shows her beams' current colouring through the sheet's shades as her other beam pictures do.
        foreach (ProjectileSpriteId composition in HitBurstSpriteDefinitions.All)
            frames.Add(new(ProjectileSheetFrames.HitBurstFrame(composition), artwork.Compositions.HitBursts.Frame(composition), page));
        return new SpriteSheetSources(frames, colours, ObjectSelectionCodec.GameplaySizes, Shades: inputs.Shades, Blank: blank);
    }
}
