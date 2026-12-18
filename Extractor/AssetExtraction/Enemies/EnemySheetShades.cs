using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Animals;
using SuperMetroid.Core.Enemies.Animals.Artwork;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Chozo.Artwork;
using SuperMetroid.Core.Enemies.Corpses;
using SuperMetroid.Core.Enemies.Corpses.Artwork;
using SuperMetroid.Core.Enemies.Drawing;
using SuperMetroid.Core.Enemies.FaceBlocks;
using SuperMetroid.Core.Enemies.FaceBlocks.Artwork;
using SuperMetroid.Core.Enemies.Gunship;
using SuperMetroid.Core.Enemies.Magdollite;
using SuperMetroid.Core.Enemies.Magdollite.Artwork;
using SuperMetroid.Core.Enemies.SpacePirates.Artwork;
using SuperMetroid.Core.Enemies.WorkRobots;
using SuperMetroid.Core.Enemies.WreckedShip;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.Core.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The shades the extractor pre-colours one graphics set's enemy and spawned-object sheets in (#1512), from the cartridge's
/// colour data for each effect: every enemy's hit flash, frozen look and enemy-projectile colours; each enemy's own
/// effects, which recolour the row it draws in (glows, the gunship's lights, the ghost's fade, the dead Sidehopper's drain); and the effects
/// that recolour fixed rows or select another row (the statue scenes, the Ninja Pirates' gold wall, the Ceres doors, the
/// drained corpses and the n00b tube's cracks).
/// </summary>
internal sealed partial class EnemySheetShades
{
    /// <summary>
    /// The palette row an enemy sheet draws a part in when neither the part nor its frame's draw chooses one: every
    /// enemy sheet is laid in the first row, with its family's palette bits ORed in.
    /// </summary>
    internal const int SheetRow = 0;

    /// <summary>Each catalogued frame colouring by the sheet frame name its frame takes.</summary>
    private static readonly Lazy<Dictionary<string, FrameColouring>> FrameColourings = new(() => new Dictionary<string, FrameColouring>(
        FrameColouringDefinitions.Projectiles.Select(entry => KeyValuePair.Create(EnemySheetDefinitions.ProjectileFrameName(entry.Key), entry.Value))
            .Concat(FrameColouringDefinitions.Frames.Select(entry => KeyValuePair.Create(EnemySheetDefinitions.FrameName(entry.Key), entry.Value))),
        StringComparer.Ordinal));

    /// <summary>The extracted artwork the effects' colours come from.</summary>
    private readonly EnemySheetInputs inputs;

    /// <summary>The colours the set's load leaves.</summary>
    private readonly LoadedSetColours colours;

    /// <summary>The placements the rooms drawing under the set place each enemy with, by enemy.</summary>
    private readonly IReadOnlyDictionary<EnemyDefinitionId, IReadOnlySet<EnemySpawnSettings>> placements;

    /// <summary>
    /// Each enemy's effects by shade, built once: a sheet's frame colourings look up one shade at a time, and building
    /// an enemy's effects composes every one of its shades (the Torizos' run to thousands of fades).
    /// </summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<EnemyDefinitionId, Lazy<Dictionary<PictureShade, SheetShade>>> effects = new();

    /// <summary>
    /// Builds the shades of a set whose load leaves <paramref name="colours"/> and whose rooms place each enemy with the
    /// <paramref name="placements"/> named for it.
    /// </summary>
    internal EnemySheetShades(EnemySheetInputs inputs, LoadedSetColours colours,
        IReadOnlyDictionary<EnemyDefinitionId, IReadOnlySet<EnemySpawnSettings>> placements)
    {
        this.inputs = Ensure.NotNull(inputs);
        this.colours = Ensure.NotNull(colours);
        this.placements = Ensure.NotNull(placements);
        ownRowEffects = OwnRowEffects();
        fixedEffects = FixedEffects();
        spawnedObjectEffects = SpawnedObjectEffects();
    }

    /// <summary>Each enemy's effects over the row it draws in (<see cref="OwnRowEffects"/>).</summary>
    private readonly Dictionary<EnemyDefinitionId, OwnRowShading> ownRowEffects;

    /// <summary>Each enemy's effects over fixed rows (<see cref="FixedEffects"/>).</summary>
    private readonly Dictionary<EnemyDefinitionId, Func<SheetShadeSet>> fixedEffects;

    /// <summary>Each enemy's spawned objects' encounter colours (<see cref="SpawnedObjectEffects"/>).</summary>
    private readonly Dictionary<EnemyDefinitionId, Func<IEnumerable<SheetShade>>> spawnedObjectEffects;

    /// <summary>
    /// The shades laid before <paramref name="enemy"/>'s frames first show under the set, in laying order: those its
    /// encounter lays (<see cref="EnemyFirstShownColourDefinitions.Shades"/>), or those its initialization lays for the
    /// placement the set's rooms place it with (<see cref="EnemyFirstShownColourDefinitions.ByPlacement"/>, #1642); none for
    /// an enemy that shows the colours the set's load leaves.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// The enemy is catalogued both by enemy and by placement, or the set's rooms place it so that its frames would first
    /// show in two colourings: with two placements the catalogue colours apart, or with one it colours and one it does not.
    /// Its sheet under the set holds one picture per frame.
    /// </exception>
    private PictureShade[] FirstShownShades(EnemyDefinitionId enemy)
    {
        IReadOnlySet<EnemySpawnSettings> placed = placements.TryGetValue(enemy, out IReadOnlySet<EnemySpawnSettings>? settings) ? settings
            : new HashSet<EnemySpawnSettings>();
        PictureShade[][] byPlacement = [.. placed.Where(EnemyFirstShownColourDefinitions.ByPlacement.ContainsKey)
            .Select(placement => EnemyFirstShownColourDefinitions.ByPlacement[placement])];
        if (EnemyFirstShownColourDefinitions.Shades.TryGetValue(enemy, out PictureShade[]? laid))
        {
            return byPlacement.Length == 0 ? laid
                : throw new InvalidDataException($"{enemy}'s first colouring is catalogued both by enemy and by placement.");
        }
        if (byPlacement.Length == 0)
            return [];
        if (byPlacement.Length != placed.Count || byPlacement.Any(shades => !shades.SequenceEqual(byPlacement[0])))
        {
            throw new InvalidDataException(
                $"The rooms of one graphics set place {enemy} as {string.Join(", ", placed)}, which first show it in different colourings; its sheet holds one picture per frame.");
        }
        return byPlacement[0];
    }

    /// <summary>
    /// The sprite colours a sheet drawing <paramref name="enemies"/> is coloured in (#1513): the set's colours with what
    /// the shades each enemy whose encounter or initialization sets colours in code lays before it first shows
    /// (<see cref="FirstShownShades"/>) leave in the rows they write, the colours the room holds there when its frames,
    /// and the objects drawn in those rows, first show. The shades are an enemy's own effects or its fixed ones, laid in
    /// order, so a later one wins.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// An enemy's effects lack a shade the catalogue names, an enemy's first colouring is not one (see
    /// <see cref="FirstShownShades"/>), or two enemies would leave one colour two colourings.
    /// </exception>
    internal RgbColor[] FirstShownColours(IEnumerable<EnemyDefinitionId> enemies)
    {
        Ensure.NotNull(enemies);
        RgbColor[] shown = [.. colours.SpriteColours];
        var recoloured = new Dictionary<int, RgbColor>();
        var recolouredBy = new Dictionary<int, EnemyDefinitionId>();
        foreach (EnemyDefinitionId enemy in enemies.Distinct())
        {
            PictureShade[] laid = FirstShownShades(enemy);
            if (laid.Length == 0)
                continue;
            var left = new Dictionary<int, RgbColor>();
            foreach (PictureShade name in laid)
            {
                foreach ((int ink, RgbColor colour) in EffectOf(enemy, name).InkColours)
                    left[ink] = colour;
            }
            foreach ((int ink, RgbColor colour) in left)
            {
                if (recoloured.TryGetValue(ink, out RgbColor other) && other != colour)
                    throw new InvalidDataException(
                        $"A sheet's enemies first show sprite colour {ink} in two colourings: {recolouredBy[ink]}'s and {enemy}'s.");
                recoloured[ink] = colour;
                recolouredBy[ink] = enemy;
                shown[ink] = colour;
            }
        }
        return shown;
    }

    /// <summary>
    /// <paramref name="sheetColours"/> with each of <paramref name="frames"/> coloured in the colouring it is drawn in
    /// (#1513): a frame whose family <see cref="FrameColouringDefinitions"/> names a colouring in that one; any other
    /// frame an enemy spawns onto a set's shared sheet with the room's graphics, which <paramref name="sharedSpawners"/>
    /// names, in each such spawner's first colouring under the set (<see cref="FirstShownShades"/>). A colouring's shades are
    /// laid over only the rows the frame's parts ink, its parts' own rows with <paramref name="paletteBits"/> ORed in, so
    /// two spawners whose colourings differ in rows their objects never ink colour one sheet. A frame neither names keeps
    /// the sheet's colours.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// A colouring names a shade its owner's effects lack, or two colourings of the sheet's frames, two spawners' of one
    /// frame among them, need one colour in two colours; the sheet holds one picture per frame, drawn in one colour per ink.
    /// </exception>
    internal RgbColor[] WithFrameColourings(RgbColor[] sheetColours, IEnumerable<FramePictures> frames, int paletteBits,
        SharedSpawnerFrames sharedSpawners)
    {
        Ensure.NotNull(sheetColours);
        Ensure.NotNull(frames);
        Ensure.NotNull(sharedSpawners);
        RgbColor[] shown = [.. sheetColours];
        var recoloured = new Dictionary<int, RgbColor>();
        var recolouredBy = new Dictionary<int, string>();
        foreach (FramePictures pictures in frames)
        {
            HashSet<int> rows = [.. pictures.Sources.SelectMany(source => source.Frame.Parts.Select(part => (part.Palette ?? source.Palette ?? SheetRow) | source.DrawRow | paletteBits))];
            if (FrameColourings.Value.TryGetValue(pictures.Name, out FrameColouring? colouring))
                Lay([.. colouring.Shades.Select(name => EffectOf(colouring.Owner, name))], rows, $"frame {pictures.Name}'s family colouring");
            else
            {
                foreach (EnemyDefinitionId spawner in sharedSpawners.SpawnersOf(pictures.Name))
                {
                    PictureShade[] firstShown = FirstShownShades(spawner);
                    if (firstShown.Length > 0)
                        Lay([.. firstShown.Select(name => EffectOf(spawner, name))], rows, $"frame {pictures.Name} as {spawner} first shows it");
                }
            }
        }
        return shown;

        // The shades are laid in order, so a later one wins, over the rows the frame inks only.
        void Lay(IReadOnlyList<SheetShade> laid, HashSet<int> rows, string colouredBy)
        {
            var left = new Dictionary<int, RgbColor>();
            foreach (SheetShade shade in laid)
            {
                foreach ((int ink, RgbColor colour) in shade.InkColours)
                {
                    if (rows.Contains(ink / LoadedSetColours.RowColours))
                        left[ink] = colour;
                }
            }
            foreach ((int ink, RgbColor colour) in left)
            {
                if (recoloured.TryGetValue(ink, out RgbColor other) && other != colour)
                    throw new InvalidDataException(
                        $"A sheet's frames are drawn with sprite colour {ink} in two colourings: {recolouredBy[ink]} and {colouredBy}.");
                recoloured[ink] = colour;
                recolouredBy[ink] = colouredBy;
                shown[ink] = colour;
            }
        }
    }

    /// <summary>
    /// The shade <paramref name="name"/> among <paramref name="enemy"/>'s effects: its own row's, its fixed ones and those
    /// of the objects it spawns.
    /// </summary>
    /// <exception cref="InvalidDataException">None of them is named so.</exception>
    private SheetShade EffectOf(EnemyDefinitionId enemy, PictureShade name)
    {
        return effects.GetOrAdd(enemy, key => new(() => EffectsOf(key))).Value.TryGetValue(name, out SheetShade? shade) ? shade
            : throw new InvalidDataException($"{enemy}'s effects have no shade {name.Key} to colour its frames in.");
    }

    /// <summary>
    /// <paramref name="enemy"/>'s effects by shade, in order: its own row's, its fixed ones and those of the objects it
    /// spawns, the first of any shade named twice standing for it.
    /// </summary>
    private Dictionary<PictureShade, SheetShade> EffectsOf(EnemyDefinitionId enemy)
    {
        var byShade = new Dictionary<PictureShade, SheetShade>();
        foreach (SheetShade shade in OwnRow(enemy, colours.RowOf(enemy)).Concat(Fixed(enemy).Inks).Concat(SpawnedBy(enemy).Inks))
            byShade.TryAdd(shade.Shade, shade);
        return byShade;
    }

    /// <summary>
    /// The selection shades every spawned-object sheet takes, and every enemy sheet whose enemy's draws select them
    /// (<see cref="SharedSelectedBy"/>): the hit flash, the frozen look and the enemy projectiles' colours.
    /// </summary>
    internal IReadOnlyList<SheetRowShade> Shared() =>
    [
        new(EnemyShades.HurtFlash, EnemySheetRowDefinitions.Common, colours.SpriteColours),
        new(EnemyShades.Frozen, EnemySheetRowDefinitions.Beams, colours.With(EnemySheetRowDefinitions.Beams, 0, FrozenColours())),
        new(EnemyShades.ProjectileLook, EnemySheetRowDefinitions.EnemyProjectiles, colours.SpriteColours),
    ];

    /// <summary>
    /// The selection shades <paramref name="enemy"/>'s sheets take (#1643): the shared ones (<see cref="Shared"/>) but those
    /// its draws never select (<see cref="EnemyUnselectedShadeDefinitions.NeverSelected"/>), which no draw of it shows.
    /// </summary>
    /// <exception cref="InvalidDataException">The catalogue names a shade for the enemy that is no shared one.</exception>
    internal IReadOnlyList<SheetRowShade> SharedSelectedBy(EnemyDefinitionId enemy)
    {
        IReadOnlyList<SheetRowShade> shared = Shared();
        if (!EnemyUnselectedShadeDefinitions.NeverSelected.TryGetValue(enemy, out PictureShade[]? unselected))
            return shared;
        foreach (PictureShade shade in unselected)
        {
            if (!shared.Any(entry => entry.Shade == shade))
                throw new InvalidDataException($"{enemy}'s draws are catalogued as never selecting shade {shade.Key}, which is no shared enemy shade.");
        }
        return [.. shared.Where(entry => !unselected.Contains(entry.Shade))];
    }

    /// <summary>
    /// The shades of the effects <paramref name="enemy"/> shows by recolouring the row it draws in, <paramref name="row"/>
    /// on the sheet: Dachora's colours, the face blocks', Magdollites' and Work Robots' glows, the ghost's fade and the
    /// Baby Metroid victim's drain.
    /// </summary>
    internal IReadOnlyList<SheetShade> OwnRow(EnemyDefinitionId enemy, int row) =>
    [
        .. ownRowEffects.TryGetValue(enemy, out OwnRowShading? shading) ? shading(enemy, row, row * LoadedSetColours.RowColours) : [],
        .. SharedRowGlow(enemy, row),
    ];

    /// <summary>
    /// The face blocks' glow over <paramref name="row"/> for another enemy drawing in the face blocks' row under a set that
    /// loads them (#2622): the game draws it in their colours, so their glow shows on it, as on the Morph Ball eye's pupil in
    /// their room; none for the face blocks themselves or an enemy drawing in another row.
    /// </summary>
    private IEnumerable<SheetShade> SharedRowGlow(EnemyDefinitionId enemy, int row) =>
        enemy != EnemyDefinitionId.FaceBlock && colours.Loads(EnemyDefinitionId.FaceBlock) && colours.RowOf(EnemyDefinitionId.FaceBlock) == row
            ? FaceBlockGlow(row * LoadedSetColours.RowColours)
            : [];

    /// <summary>The shades one enemy's effects lay over the row it draws in, <paramref name="row"/>, from its first ink <paramref name="first"/>.</summary>
    private delegate IEnumerable<SheetShade> OwnRowShading(EnemyDefinitionId enemy, int row, int first);

    /// <summary>
    /// Each enemy that shows effects over the row it draws in, with the shades of those effects; every other enemy shows
    /// none over its row.
    /// </summary>
    private Dictionary<EnemyDefinitionId, OwnRowShading> OwnRowEffects()
    {
        OwnRowShading gunshipGlow = (_, _, first) =>
            // The gunship's pieces show its lights' glow, which its placement starts, over their own row (#1733).
            PaletteFxSpriteShades.Of(GunshipLightDefinitions.Glow, ColourEffectColours.GunshipGlow,
                first, inputs.Maps.RoomPaletteFx);
        OwnRowShading ridleyEncounter = (_, _, _) =>
            // The Ridley encounters' colour loads over Ridley's, the doors', the container's and the Baby's rows (#1512).
            SuperMetroid.AssetExtraction.Bosses.RidleySheetShades.Sprites(inputs.Maps.CeresRidleyColors, inputs.Bosses);
        OwnRowShading motherBrainEncounter = (enemy, row, _) =>
        {
            // Mother Brain's encounter's colour loads over her brain's, attack's, legs' and the Baby's rows (#1512).
            SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.RequireDrawRow(enemy, row);
            return SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.Sprites(inputs.Maps, inputs.Bosses);
        };
        var effects = new Dictionary<EnemyDefinitionId, OwnRowShading>
        {
            [EnemyDefinitionId.Dachora] = (_, _, first) => DachoraColours(first),
            [EnemyDefinitionId.FaceBlock] = (_, _, first) => FaceBlockGlow(first),
            [EnemyDefinitionId.Magdollite] = (_, _, first) => MagdolliteGlow(first),
            [EnemyDefinitionId.WorkRobot] = (_, _, first) => WorkRobotGlow(first),
            // The first escape room's shutters show the escape's red flash over their own row.
            [EnemyDefinitionId.ShutterDestroyable] = (_, _, first) => PaletteFxSpriteShades.Of(ColourEffectId.TourianShutterRedFlashing,
                ColourEffectColours.TourianShutters, first, inputs.Maps.RoomPaletteFx),
            [EnemyDefinitionId.ShipTop] = gunshipGlow,
            [EnemyDefinitionId.ShipBottomEntrance] = gunshipGlow,
            [EnemyDefinitionId.Coven] = (_, _, first) => GhostFadeSteps().Select(step => SheetShade.Run(step.Shade, first, step.Colours)),
            // The Torizos' colourings over their own rows (#1512), each with its own belly glow.
            [EnemyDefinitionId.BombTorizo] = (_, _, _) => TorizoColourings(ColourEffectId.BombTorizoBelly),
            [EnemyDefinitionId.GoldenTorizo] = (_, _, _) => TorizoColourings(ColourEffectId.GoldenTorizoBelly),
            [EnemyDefinitionId.RidleyCeres] = ridleyEncounter,
            [EnemyDefinitionId.Ridley] = ridleyEncounter,
            [EnemyDefinitionId.RidleyBreakupPiece] = ridleyEncounter,
            [EnemyDefinitionId.CeresDoor] = ridleyEncounter,
            [EnemyDefinitionId.CeresRidleyRoomDoor] = ridleyEncounter,
            [EnemyDefinitionId.CeresElevatorDoor] = ridleyEncounter,
            [EnemyDefinitionId.CeresElevatorRoomWall] = ridleyEncounter,
            [EnemyDefinitionId.CeresGetawayChamberWall] = ridleyEncounter,
            [EnemyDefinitionId.MotherBrainHead] = motherBrainEncounter,
            [EnemyDefinitionId.MotherBrainBody] = motherBrainEncounter,
            [EnemyDefinitionId.BabyMetroidCutscene] = motherBrainEncounter,
            [EnemyDefinitionId.BabyMetroid] = (enemy, row, _) =>
            {
                SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.RequireDrawRow(enemy, row);
                return SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.BabyMetroid(inputs.Bosses);
            },
            [EnemyDefinitionId.Zebetite] = (enemy, row, _) =>
            {
                SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.RequireDrawRow(enemy, row);
                return SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.Zebetites(inputs.Bosses);
            },
            [EnemyDefinitionId.CorpseSidehopper] = (_, _, first) => SidehopperDrain(first),
        };
        // The bosses' own effects over the row they draw in (#1512).
        foreach (EnemyDefinitionId boss in SuperMetroid.AssetExtraction.Bosses.BossSheetShades.OwnRowEnemies)
            effects.Add(boss, (enemy, _, first) => SuperMetroid.AssetExtraction.Bosses.BossSheetShades.OwnRow(inputs.Bosses, enemy, first));
        return effects;
    }

    /// <summary>Dachora's colours over its row from <paramref name="first"/>: its default colouring and each frame of its speed and shine.</summary>
    private List<SheetShade> DachoraColours(int first)
    {
        DachoraColorCatalog dachora = inputs.Enemies.DachoraColors;
        var shades = new List<SheetShade>
        {
            SheetShade.Run(DachoraShades.Of(DachoraColourPhase.Default, 0), first, Frame(LoadedSetColours.RowColours, colour => dachora.Resolve(DachoraColourPhase.Default, 0, colour))),
        };
        for (int frame = 0; frame < DachoraColorDefinitions.AnimatedFrameCount; frame++)
        {
            int step = frame;
            shades.Add(SheetShade.Run(DachoraShades.Of(DachoraColourPhase.Speed, step), first, Frame(LoadedSetColours.RowColours, colour => dachora.Resolve(DachoraColourPhase.Speed, step, colour))));
            shades.Add(SheetShade.Run(DachoraShades.Of(DachoraColourPhase.Shine, step), first, Frame(LoadedSetColours.RowColours, colour => dachora.Resolve(DachoraColourPhase.Shine, step, colour))));
        }
        return shades;
    }

    /// <summary>The face blocks' glow over their row from <paramref name="first"/>: one shade a level.</summary>
    private IEnumerable<SheetShade> FaceBlockGlow(int first)
    {
        EnemyAuxiliaryColorCatalog auxiliary = inputs.Enemies.AuxiliaryColors;
        // The cartridge's colour records are the glow's steps in the order the glow shows them. The steps that show
        // one level show it in one colouring, so each level installs one shade (#2477).
        return [.. FaceBlockGlowAnimations.Levels.Select(level =>
            SheetShade.Run(FaceBlockShades.Glow(level), first + EnemySheetRowDefinitions.GlowFirstColour, FaceBlockGlowColours(auxiliary, level)))];
    }

    /// <summary>The Magdollites' glow over their row from <paramref name="first"/>: one shade a glow frame.</summary>
    private List<SheetShade> MagdolliteGlow(int first)
    {
        MagdollitePaletteCycle cycle = inputs.Enemies.MagdollitePaletteCycle;
        // The cartridge's glow colour rows are the glow's frames in the order the glow shows them; each frame installs
        // one shade named by the frame (#2474).
        var shades = new List<SheetShade>();
        for (int glowRow = 0; glowRow < MagdolliteGlowAnimations.Cycle.Count; glowRow++)
        {
            int colours = glowRow;
            shades.Add(SheetShade.Run(MagdolliteShades.Glow(MagdolliteGlowAnimations.Cycle[glowRow]), first + MagdollitePaletteCycle.FirstAnimatedColor,
                Frame(MagdollitePaletteCycle.AnimatedColorCount, colour => cycle.Resolve(colours, colour))));
        }
        return shades;
    }

    /// <summary>The Work Robots' glow over their row from <paramref name="first"/>: one shade a place.</summary>
    private IEnumerable<SheetShade> WorkRobotGlow(int first)
    {
        WorkRobotPaletteCycle cycle = inputs.Enemies.WorkRobotPaletteCycle;
        // The cartridge's colour records are the glow's steps in the order the glow shows them. The steps that show
        // one place show it in one colouring, so each place installs one shade (#2393).
        return [.. WorkRobotGlowAnimations.Places.Select(place => cycle.GlowShade(place, first))];
    }

    /// <summary>A Torizo's colourings over its own rows (#1512), with <paramref name="belly"/>, its belly's glow.</summary>
    private IEnumerable<SheetShade> TorizoColourings(ColourEffectId belly) =>
        SuperMetroid.AssetExtraction.Bosses.TorizoSheetShades.Of(inputs.Enemies.AuxiliaryColors,
            inputs.Maps.RoomPaletteFx, belly);

    /// <summary>
    /// The Baby Metroid's victim's colours over its row from <paramref name="first"/>: the encounter's entry colours before
    /// it is drained, then each shaded stage of its drain (#1512).
    /// </summary>
    private List<SheetShade> SidehopperDrain(int first)
    {
        var shades = new List<SheetShade>(SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.BabyMetroid(inputs.Bosses));
        EnemyAuxiliaryColorCatalog auxiliary = inputs.Enemies.AuxiliaryColors;
        foreach (SidehopperDrainStage stage in SidehopperDrainStage.Shaded)
        {
            int step = stage.ShadeStep;
            shades.Add(SheetShade.Run(TourianCorpseShades.SidehopperDrain(stage), first + EnemySheetRowDefinitions.SidehopperDrainFirstColour,
                Frame(LoadedSetColours.RowColours - EnemySheetRowDefinitions.SidehopperDrainFirstColour,
                    colour => auxiliary.Resolve(EnemyAuxiliaryPalette.DeadSidehopper, step, colour))));
        }
        return shades;
    }

    /// <summary>
    /// The shades of the effects <paramref name="enemy"/> shows by recolouring fixed rows, by ink, and by selecting another
    /// row, which hold wherever its sheets lie: the Chozo statues', the drained corpses', the Ninja Pirates' gold wall and
    /// the Ceres doors'.
    /// </summary>
    internal SheetShadeSet Fixed(EnemyDefinitionId enemy) =>
        fixedEffects.TryGetValue(enemy, out Func<SheetShadeSet>? shades) ? shades() : new SheetShadeSet([], []);

    /// <summary>
    /// Each enemy that shows effects over fixed rows or by selecting another row, with their shades; every other enemy
    /// shows none.
    /// </summary>
    private Dictionary<EnemyDefinitionId, Func<SheetShadeSet>> FixedEffects()
    {
        Func<SheetShadeSet> drained = () => new([], [DrainedCorpses()]);
        Func<SheetShadeSet> goldWall = () => new([], [new(NinjaSpacePirateShades.GoldWall, EnemySheetRowDefinitions.NinjaGoldWall,
            colours.With(EnemySheetRowDefinitions.NinjaGoldWall, 0, inputs.Enemies.PaletteOf(EnemyDefinitionId.PirateGoldWall).Colours))]);
        Func<SheetShadeSet> ceresDoors = () => new([], CeresDoorLooks());
        var effects = new Dictionary<EnemyDefinitionId, Func<SheetShadeSet>>
        {
            [EnemyDefinitionId.Chozo] = () => new(ChozoStatues(), []),
            [EnemyDefinitionId.CorpseSidehopper] = drained,
            [EnemyDefinitionId.PirateGoldNinja] = goldWall,
            [EnemyDefinitionId.PirateSilverNinja] = goldWall,
            [EnemyDefinitionId.CeresDoor] = ceresDoors,
            [EnemyDefinitionId.CeresRidleyRoomDoor] = ceresDoors,
            [EnemyDefinitionId.CeresElevatorDoor] = ceresDoors,
            [EnemyDefinitionId.CeresElevatorRoomWall] = ceresDoors,
            [EnemyDefinitionId.CeresGetawayChamberWall] = ceresDoors,
        };
        foreach (EnemyDefinitionId corpse in DeadTourianCorpseSpeciesDefinitions.Species.Keys)
            effects.Add(corpse, drained);
        return effects;
    }

    /// <summary>The Chozo statues' colourings, by ink: the Wrecked Ship's and Lower Norfair's.</summary>
    private SheetShade[] ChozoStatues()
    {
        ChozoAndTubeColorCatalog chozo = inputs.Enemies.ChozoAndTubeColors;
        return [SheetShade.Run(ChozoAndTubeShades.WreckedShipStatue, EnemySheetRowDefinitions.ChozoAndTubeFirst * LoadedSetColours.RowColours,
                Frame(ChozoAndTubeColorDefinitions.ColorCount, colour => chozo.ResolveStatue(ChozoStatuePalette.WreckedShip, colour))),
            SheetShade.Run(ChozoAndTubeShades.LowerNorfairStatue, EnemySheetRowDefinitions.ChozoAndTubeFirst * LoadedSetColours.RowColours,
                Frame(ChozoAndTubeColorDefinitions.ColorCount, colour => chozo.ResolveStatue(ChozoStatuePalette.LowerNorfair, colour)))];
    }

    /// <summary>The drained corpses' row, in the Baby Metroid's drained colours.</summary>
    private SheetRowShade DrainedCorpses()
    {
        BabyMetroidColorCatalog babyMetroid = inputs.Bosses.BabyMetroidColors;
        return new(TourianCorpseShades.Drained, EnemySheetRowDefinitions.DrainedCorpses, colours.With(EnemySheetRowDefinitions.DrainedCorpses, 0,
            Frame(BabyMetroidColorDefinitions.TargetColorCount, colour => babyMetroid.TargetColor(BabyMetroidColorTarget.DeadSidehopper, colour))));
    }

    /// <summary>
    /// The shades of the objects <paramref name="enemy"/> spawns (#1513): the colours the bosses' fights lay over their
    /// objects' rows (Kraid's rocks, Botwoon's, Draygon's and Spore Spawn's sprites, Crocomire's wall and projectiles), and
    /// the Ridleys' and Mother Brain's sprite colours, which their objects draw in; and the Tourian statue scene's looks, which
    /// the entrance statue's decorations and sprite statues show on the shared sheet they spawn onto (#1534); none for any
    /// other enemy.
    /// </summary>
    internal SheetShadeSet SpawnedBy(EnemyDefinitionId enemy)
    {
        IEnumerable<SheetShade> inks = SuperMetroid.AssetExtraction.Bosses.BossSheetShades.SpawnedObjects(inputs.Bosses, enemy);
        if (spawnedObjectEffects.TryGetValue(enemy, out Func<IEnumerable<SheetShade>>? spawned))
            inks = inks.Concat(spawned());
        return new SheetShadeSet([.. inks], SuperMetroid.AssetExtraction.Bosses.BossSheetShades.SpawnedRows(inputs.Bosses, colours, enemy));
    }

    /// <summary>
    /// Each enemy whose spawned objects show its encounter's sprite colours on the sheets they spawn onto, with those shades:
    /// the Tourian statue scene's looks, the Ridleys' sprite colours, Mother Brain's and the n00b tube's crack colours; the
    /// objects every other enemy spawns show only the bosses' own objects' shades.
    /// </summary>
    private Dictionary<EnemyDefinitionId, Func<IEnumerable<SheetShade>>> SpawnedObjectEffects()
    {
        Func<IEnumerable<SheetShade>> ridley = RidleySprites;
        Func<IEnumerable<SheetShade>> motherBrain = () => SuperMetroid.AssetExtraction.Bosses.MotherBrainSheetShades.Sprites(inputs.Maps, inputs.Bosses);
        return new Dictionary<EnemyDefinitionId, Func<IEnumerable<SheetShade>>>
        {
            [EnemyDefinitionId.TourianStatue] = TourianStatueScene,
            [EnemyDefinitionId.Ridley] = ridley,
            [EnemyDefinitionId.RidleyCeres] = ridley,
            [EnemyDefinitionId.RidleyBreakupPiece] = ridley,
            [EnemyDefinitionId.MotherBrainBody] = motherBrain,
            [EnemyDefinitionId.MotherBrainHead] = motherBrain,
            [EnemyDefinitionId.MotherBrainTubes] = motherBrain,
            [EnemyDefinitionId.BabyMetroidCutscene] = motherBrain,
            [EnemyDefinitionId.NoobTubeCrack] = () => [TubeCracks()],
        };
    }

    /// <summary>The n00b tube's crack colours, which its cracks, shards and released air show.</summary>
    private SheetShade TubeCracks()
    {
        ChozoAndTubeColorCatalog tube = inputs.Enemies.ChozoAndTubeColors;
        return SheetShade.Run(ChozoAndTubeShades.TubeCracks, EnemySheetRowDefinitions.ChozoAndTubeFirst * LoadedSetColours.RowColours,
            Frame(ChozoAndTubeColorDefinitions.ColorCount, tube.ResolveTubeCracks));
    }

    /// <summary>
    /// The shades the objects of a common spawner show on the shared sheet (#1513), as its presence names them: the Ceres
    /// elevator concealer's cleared colour, the Ceres doors' looks the escape's falling tiles show, and Ridley's sprite
    /// colours.
    /// </summary>
    internal SheetShadeSet Common(IEnumerable<CommonSpawnerShades> named)
    {
        Ensure.NotNull(named);
        var inks = new List<SheetShade>();
        var rows = new List<SheetRowShade>();
        foreach (CommonSpawnerShades shades in named)
        {
            switch (shades)
            {
                case CommonSpawnerShades.CeresElevatorConcealer:
                    // A new game clears the enemy projectiles' last colour, the Ceres elevator concealer's solid pixels.
                    inks.Add(SheetShade.Run(CeresElevatorShades.ConcealerCleared,
                        EnemySheetRowDefinitions.EnemyProjectiles * LoadedSetColours.RowColours + CeresConcealerColour, [RgbColor.Black]));
                    break;
                case CommonSpawnerShades.CeresDoorLooks:
                    rows.AddRange(CeresDoorLooks());
                    break;
                case CommonSpawnerShades.RidleySprites:
                    inks.AddRange(RidleySprites());
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(named), shades, "Undefined common spawner shades.");
            }
        }
        return new SheetShadeSet(inks, rows);
    }

    /// <summary>The Ridley encounters' sprite colours.</summary>
    private IReadOnlyList<SheetShade> RidleySprites() =>
        SuperMetroid.AssetExtraction.Bosses.RidleySheetShades.Sprites(inputs.Maps.CeresRidleyColors, inputs.Bosses);

    /// <summary>The enemy projectiles' colour the Ceres elevator concealer's solid pixels show.</summary>
    private const int CeresConcealerColour = 15;

    /// <summary>The Ceres doors' normal and escaping looks: their colours one to fifteen in the active doors' row.</summary>
    private SheetRowShade[] CeresDoorLooks()
    {
        CeresDoorVisuals door = inputs.Areas.CeresDoorVisual;
        int row = EnemySheetRowDefinitions.CeresDoorActive;
        return
        [
            new(CeresDoorShades.Normal, row, colours.With(row, 1, Frame(CeresDoorVisualDefinitions.SetupColorCount, door.NormalColor))),
            new(CeresDoorShades.Escaping, row, colours.With(row, 1, Frame(CeresDoorVisualDefinitions.SetupColorCount, door.EscapeColor))),
        ];
    }

    /// <summary>
    /// The Tourian statue scene's shades: its entrance colours in the statue and base rows, each boss's eye glow over the
    /// base's colours nine to twelve, and the sprite statues' blacked-out eyes and greys; the statues drawn in the room's
    /// tiles show theirs over the room's pictures instead.
    /// </summary>
    private IEnumerable<SheetShade> TourianStatueScene()
    {
        TourianStatuePalettes statue = inputs.Areas.TourianStatueColors;
        int body = EnemySheetRowDefinitions.TourianStatueBody * LoadedSetColours.RowColours;
        int decoration = EnemySheetRowDefinitions.TourianStatueBase * LoadedSetColours.RowColours;
        int ridley = EnemySheetRowDefinitions.TourianStatueRidley * LoadedSetColours.RowColours;
        yield return SheetShade.Combined(TourianStatueShades.Entrance,
        [
            SheetShade.Run(TourianStatueShades.Entrance, body, Frame(LoadedSetColours.RowColours, statue.StatueColor)),
            SheetShade.Run(TourianStatueShades.Entrance, decoration, Frame(LoadedSetColours.RowColours, statue.BaseColor)),
        ]);
        foreach (SuperMetroid.Core.Areas.Tourian.TourianStatue boss in TourianStatueColorDefinitions.EyeGlowOrder)
        {
            yield return SheetShade.Run(Ensure.Listed(TourianStatueColorDefinitions.EyeGlows, boss), decoration + 9,
                Frame(TourianStatueColorDefinitions.EyeColorCount, colour => statue.ResolveEye(boss, colour)));
        }
        yield return SheetShade.Run(TourianStatueShades.PhantoonCleared, body + 12, Frame(3, _ => RgbColor.Black));
        yield return SheetShade.Run(TourianStatueShades.PhantoonGrey, body, Frame(TourianStatueColorDefinitions.GreyColorCount, statue.GreyColor));
        yield return SheetShade.Run(TourianStatueShades.RidleyCleared, ridley + 9, Frame(3, _ => RgbColor.Black));
        yield return SheetShade.Run(TourianStatueShades.RidleyGrey, ridley, Frame(TourianStatueColorDefinitions.GreyColorCount, statue.GreyColor));
        // The sprite statues grey out through palette-FX records over their own rows, Ridley's and the statue body's.
        IPaletteFxColorSource paletteFx = inputs.Maps.RoomPaletteFx;
        foreach (SheetShade greyOut in PaletteFxSpriteShades.Of(ColourEffectId.GreyOutTourianStatueRidley, ColourEffectColours.RidleyStatue,
                     ridley, paletteFx))
            yield return greyOut;
        foreach (SheetShade greyOut in PaletteFxSpriteShades.Of(ColourEffectId.GreyOutTourianStatuePhantoon, ColourEffectColours.PhantoonStatue,
                     body, paletteFx))
            yield return greyOut;
    }

    /// <summary>
    /// Each step's colours the Wrecked Ship ghost's fade passes through, by its shade: run along the ghost's one path,
    /// darkened, brightened, materialized, vanished and materialized again from white, as its AI drives it.
    /// </summary>
    /// <exception cref="InvalidDataException">A step's shade names two different colourings.</exception>
    internal static IReadOnlyList<ShadeColours> GhostFadeSteps()
    {
        var steps = new Dictionary<PictureShade, RgbColor[]>();
        WreckedShipGhostFade fade = WreckedShipGhostFade.Dark;
        Record(steps, fade);
        for (WreckedShipGhostFadeStep step = fade.Brightened(); step.Changes != 0; step = fade.Brightened())
        {
            fade = step.Next;
            Record(steps, fade);
        }
        for (int cycle = 0; cycle < 2; cycle++)
        {
            fade = fade.Materializing(WreckedShipGhostFade.GhostColours);
            fade = RecordFade(steps, fade);
            fade = fade.Vanishing();
            fade = RecordFade(steps, fade);
        }
        return [.. steps.Select(step => new ShadeColours(step.Key, step.Value))];
    }

    /// <summary>Steps <paramref name="fade"/> toward its target until a step moves nothing, recording each step's colours.</summary>
    /// <returns>The fade at its target.</returns>
    private static WreckedShipGhostFade RecordFade(Dictionary<PictureShade, RgbColor[]> steps, WreckedShipGhostFade fade)
    {
        for (WreckedShipGhostFadeStep step = fade.SteppedTowardTarget(); step.Changes != 0; step = fade.SteppedTowardTarget())
        {
            fade = step.Next;
            Record(steps, fade);
        }
        return fade;
    }

    /// <summary>Records the fade's colours under its shade.</summary>
    private static void Record(Dictionary<PictureShade, RgbColor[]> steps, WreckedShipGhostFade fade)
    {
        RgbColor[] shown = [.. fade.Shown];
        PictureShade shade = WreckedShipGhostFadeShade.Of(fade);
        if (steps.TryGetValue(shade, out RgbColor[]? known) && !known.SequenceEqual(shown))
            throw new InvalidDataException($"Wrecked Ship ghost shade {shade.Key} names two colourings.");
        steps[shade] = shown;
    }

    /// <summary>The ice beam's colours, which a frozen enemy shows.</summary>
    private RgbColor[] FrozenColours()
    {
        BeamPaletteSet beams = inputs.BeamPalettes;
        return Frame(LoadedSetColours.RowColours, colour => beams.ColourOf(SamusBeamCombination.Ice, colour));
    }

    /// <summary><paramref name="count"/> colours, colour after colour.</summary>
    private static RgbColor[] Frame(int count, Func<int, RgbColor> colour) => [.. Enumerable.Range(0, count).Select(colour)];

    /// <summary>
    /// The colours of face-block glow level <paramref name="level"/> (#2477): those of every colour record of a step showing
    /// it, which must agree.
    /// </summary>
    /// <exception cref="InvalidDataException">The records of the steps showing the level differ.</exception>
    private static RgbColor[] FaceBlockGlowColours(EnemyAuxiliaryColorCatalog auxiliary, FaceBlockGlowLevel level)
    {
        RgbColor[][] showing = [.. Enumerable.Range(0, FaceBlockGlowAnimations.Cycle.Count)
            .Where(step => FaceBlockGlowAnimations.Cycle[step] == level)
            .Select(step => Frame(4, colour => auxiliary.Resolve(EnemyAuxiliaryPalette.FaceBlock, step, colour)))];
        if (showing.Any(colours => !colours.SequenceEqual(showing[0])))
            throw new InvalidDataException($"The face-block glow colour records for {level} differ; each level has one colouring.");
        return showing[0];
    }
}
