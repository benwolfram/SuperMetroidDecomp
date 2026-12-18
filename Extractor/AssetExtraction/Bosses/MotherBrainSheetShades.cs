using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Enemies.Corpses.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// The shades of Mother Brain's, the Baby Metroid's and the Zebetites' encounters (#1512, #1544), which the extractor pre-colours
/// their sprite sheets, her body layer and her room's pictures in, from each encounter's extracted colours over the rows
/// and colour groups its loads write: her brain's, attack's, legs' and the Baby's rows, her body layer's colours and her
/// room's. Each owner names only its own shades: her body layer's are not her room's.
/// </summary>
internal static partial class MotherBrainSheetShades
{
    /// <summary>
    /// The row each enemy whose shades this places draws in, as Mother Brain's encounter writes it: her brain's, her body's
    /// common row (her body's parts name their own rows), the Baby's, and the attack row the Baby Metroid and the Zebetites
    /// draw in.
    /// </summary>
    private static readonly Dictionary<EnemyDefinitionId, int> DrawRows = new()
    {
        [EnemyDefinitionId.MotherBrainHead] = BrainRow / Group,
        [EnemyDefinitionId.MotherBrainBody] = 0,
        [EnemyDefinitionId.BabyMetroidCutscene] = SeventhRow / Group,
        [EnemyDefinitionId.BabyMetroid] = AttackRow / Group,
        [EnemyDefinitionId.Zebetite] = AttackRow / Group,
    };

    /// <summary>
    /// Rejects a sheet whose enemy the graphics-set data places in another row than the one these shades recolour for it,
    /// as its shades would then recolour colours it does not draw in.
    /// </summary>
    /// <exception cref="InvalidDataException">The data places <paramref name="enemy"/> in another row, or it takes no such row.</exception>
    internal static void RequireDrawRow(EnemyDefinitionId enemy, int row)
    {
        int expected = DrawRows.TryGetValue(enemy, out int known) ? known
            : throw new InvalidDataException($"Mother Brain's encounter shades place no row for {enemy}.");
        if (row != expected)
            throw new InvalidDataException($"The graphics-set data draws {enemy} in row {row}, but Mother Brain's encounter writes its colours to row {expected}.");
    }

    /// <summary>The colours of one row or colour group.</summary>
    private const int Group = 16;

    /// <summary>The first colour each of her loads writes: colour zero is the transparent backdrop.</summary>
    private const int FirstColour = 1;

    /// <summary>The first ink of her brain's row, sprite row one.</summary>
    private const int BrainRow = 1 * Group;

    /// <summary>The first ink of her attack's row, sprite row two, where the Baby Metroid and the Zebetites draw.</summary>
    private const int AttackRow = 2 * Group;

    /// <summary>The first ink of her rear legs' and the glass shards' row, sprite row three.</summary>
    private const int LegsRow = 3 * Group;

    /// <summary>The colour of her legs' row the drain to grey starts at.</summary>
    private const int DrainedLegsFirstColour = 4;

    /// <summary>The first ink of the tube projectiles', the Baby's and the corpse's row, sprite row seven.</summary>
    private const int SeventhRow = 7 * Group;

    /// <summary>The first ink of her body's background colours, the third tile group.</summary>
    private const int BodyGroup = 4 * Group;

    /// <summary>The first inks of the room flash's three slices: the second, fourth and sixth tile groups' colour four, three and three.</summary>
    private static readonly int[] FlashFirstInks = [3 * Group + 4, 5 * Group + 3, 7 * Group + 3];

    /// <summary>The first inks of the room lights' two slices: the second and fourth tile groups' colour one.</summary>
    private static readonly int[] LightsFirstInks = [3 * Group + 1, 5 * Group + 1];

    /// <summary>The colours of the Baby Metroid's membrane its pulse recolours, from its row's colour five.</summary>
    private const int MembraneFirstColour = 5;

    /// <summary>The colours of the Zebetites' row their pulse recolours, from its colour twelve.</summary>
    private const int PulseFirstColour = 12;

    /// <summary>
    /// The shades of the sheets Mother Brain's encounter draws: her brain and neck, the Baby, and the objects she
    /// spawns, from her extracted colours in <paramref name="maps"/> and <paramref name="bosses"/>.
    /// </summary>
    internal static IReadOnlyList<SheetShade> Sprites(DecodedAreaMapPresentation maps, BossSourceArtwork bosses)
    {
        Ensure.NotNull(bosses);
        DecodedAreaMapPresentation presentation = Ensure.NotNull(maps);
        MotherBrainHealthPalettePresentation health = presentation.MotherBrainHealthPalette;
        MotherBrainRainbowPalette rainbow = presentation.MotherBrainRainbowColours;
        MotherBrainRoomColorPresentation room = presentation.MotherBrainRoomColors;
        MotherBrainDeathColorCatalog death = bosses.MotherBrainDeathColors;
        BabyMetroidCutsceneColorCatalog baby = bosses.BabyMetroidCutsceneColors;

        var shades = new List<SheetShade>([.. HealthSprites(health), .. RainbowSprites(rainbow)]);
        shades.AddRange(RoomSprites(room));
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.DeathBody, death.BodyFadeFrameCount))
        {
            shades.Add(BrainAndLegs(MotherBrainShades.Fade(image), LegsRow + FirstColour,
                Colours(MotherBrainDeathColorFormat.BodyColorCount, colour => death.BodyColor(image.Step, colour)),
                Colours(MotherBrainDeathColorFormat.BodyColorCount, colour => death.LegColor(image.Step, colour))));
        }
        // Her detached brain fades as a corpse over its own colours.
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.CorpseFade, death.CorpseFadeFrameCount))
        {
            shades.Add(SheetShade.Run(MotherBrainShades.Fade(image), BrainRow + FirstColour,
                Colours(MotherBrainDeathColorFormat.CorpseColorCount, colour => death.CorpseColor(image.Step, colour))));
        }
        shades.Add(SheetShade.Run(MotherBrainShades.BabyArrives, SeventhRow + FirstColour,
            Colours(BabyMetroidCutsceneColorFormat.InitialColorCount, baby.InitialColor)));
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.BabyFade, BabyMetroidCutsceneColorDefinitions.FadeFrameCount))
        {
            shades.Add(SheetShade.Run(MotherBrainShades.Fade(image), SeventhRow + FirstColour,
                Colours(BabyMetroidCutsceneColorFormat.FadeColorCount, colour => baby.FadeColor(image.Step, colour))));
        }
        return shades;
    }

    /// <summary>The shades of her body layer: her body's health bands, rainbow, grey and death fades.</summary>
    internal static IReadOnlyList<SheetShade> BodyLayer(DecodedAreaMapPresentation maps, BossSourceArtwork bosses)
    {
        Ensure.NotNull(maps);
        Ensure.NotNull(bosses);
        MotherBrainHealthPalettePresentation health = maps.MotherBrainHealthPalette;
        MotherBrainRainbowPalette rainbow = maps.MotherBrainRainbowColours;
        MotherBrainDeathColorCatalog death = bosses.MotherBrainDeathColors;
        var shades = new List<SheetShade>([.. HealthBackground(health), .. RainbowBackground(rainbow)]);
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.DeathBody, death.BodyFadeFrameCount))
            shades.Add(Body(MotherBrainShades.Fade(image), Colours(MotherBrainDeathColorFormat.BodyColorCount, colour => death.BodyColor(image.Step, colour))));
        return shades;
    }

    /// <summary>The shades her fight lays over her room's pictures: its flash and steady colours, and its lights going out and recovering.</summary>
    internal static IReadOnlyList<SheetShade> Room(DecodedAreaMapPresentation maps)
    {
        Ensure.NotNull(maps);
        return RoomBackground(maps.MotherBrainRoomColors);
    }

    /// <summary>The sprite shades of her health bands: her brain's and rear legs' colours in each.</summary>
    internal static List<SheetShade> HealthSprites(MotherBrainHealthPalettePresentation health)
    {
        Ensure.NotNull(health);
        var shades = new List<SheetShade>();
        foreach (MotherBrainHealthBand band in MotherBrainHealthBandDefinitions.HighestFirst)
        {
            shades.Add(BrainAndLegs(MotherBrainShades.Health(band), LegsRow + FirstColour,
                Colours(MotherBrainRainbowPaletteGeometry.ColorCount, colour => health.body.Colour(band, colour)),
                Colours(MotherBrainRainbowPaletteGeometry.ColorCount, colour => health.backLegs.Colour(band, colour))));
        }
        return shades;
    }

    /// <summary>
    /// The sprite shades of her rainbow colours: her brain's and rear legs' colours in each rainbow phase, restored, in
    /// each step of the drain to grey and the revival from it, and her brain's in each step of the fake death's fades.
    /// </summary>
    internal static List<SheetShade> RainbowSprites(MotherBrainRainbowPalette rainbow)
    {
        Ensure.NotNull(rainbow);
        var shades = new List<SheetShade>();
        foreach (MotherBrainRainbowImage image in Steps(MotherBrainRainbowImage.All, rainbow.rainbow.Length, "rainbow"))
            shades.Add(Phase(MotherBrainShades.Rainbow(image), rainbow.rainbow[image.Step]));
        shades.Add(Phase(MotherBrainShades.Restored, rainbow.normal));
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.DrainToGrey, rainbow.toGrey.Length))
        {
            shades.Add(BrainAndLegs(MotherBrainShades.Fade(image), LegsRow + DrainedLegsFirstColour,
                Colours(rainbow.toGrey.BodyCount, colour => rainbow.toGrey.Body(image.Step, colour)),
                Colours(rainbow.toGrey.LegCount, colour => rainbow.toGrey.Leg(image.Step, colour))));
        }
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.RevivalFromGrey, rainbow.fromGrey.Length))
        {
            shades.Add(BrainAndLegs(MotherBrainShades.Fade(image), LegsRow + DrainedLegsFirstColour,
                Colours(rainbow.fromGrey.BodyCount, colour => rainbow.fromGrey.Body(image.Step, colour)),
                Colours(rainbow.fromGrey.LegCount, colour => rainbow.fromGrey.Leg(image.Step, colour))));
        }
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.FakeDeathToGrey, MotherBrainFakeDeathFadeDefinitions.FrameCount))
        {
            shades.Add(SheetShade.Run(MotherBrainShades.Fade(image), BrainRow + FirstColour,
                Colours(MotherBrainRainbowPaletteGeometry.FakeDeathColors, colour => rainbow.fakeDeathToGrey.Body(image.Step, colour))));
        }
        // The fake death's return from grey shows the revival's first colours in her brain's three fading colours.
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.FakeDeathFromGrey, MotherBrainFakeDeathFadeDefinitions.FrameCount))
        {
            shades.Add(SheetShade.Run(MotherBrainShades.Fade(image), BrainRow + FirstColour,
                Colours(MotherBrainRainbowPaletteGeometry.FakeDeathColors, colour => rainbow.fromGrey.Body(image.Step, colour))));
        }
        return shades;

        SheetShade Phase(PictureShade shade, MotherBrainRainbowPalette.PaletteFrame phase) =>
            BrainAndLegs(shade, LegsRow + FirstColour, Colours(phase.Body.Length, colour => phase.Body[colour]), Colours(phase.LegCount, phase.Leg));
    }

    /// <summary>The background shades of her health bands: her body's colours in each.</summary>
    internal static List<SheetShade> HealthBackground(MotherBrainHealthPalettePresentation health)
    {
        Ensure.NotNull(health);
        var shades = new List<SheetShade>();
        foreach (MotherBrainHealthBand band in MotherBrainHealthBandDefinitions.HighestFirst)
            shades.Add(Body(MotherBrainShades.Health(band), Colours(MotherBrainRainbowPaletteGeometry.ColorCount, colour => health.body.Colour(band, colour))));
        return shades;
    }

    /// <summary>The background shades of her rainbow colours: her body's colours in each rainbow phase, restored, and in each step of the drain and revival.</summary>
    internal static List<SheetShade> RainbowBackground(MotherBrainRainbowPalette rainbow)
    {
        Ensure.NotNull(rainbow);
        var shades = new List<SheetShade>();
        foreach (MotherBrainRainbowImage image in Steps(MotherBrainRainbowImage.All, rainbow.rainbow.Length, "rainbow"))
        {
            MotherBrainRainbowPalette.PaletteFrame phase = rainbow.rainbow[image.Step];
            shades.Add(Body(MotherBrainShades.Rainbow(image), Colours(phase.Body.Length, colour => phase.Body[colour])));
        }
        shades.Add(Body(MotherBrainShades.Restored, Colours(rainbow.normal.Body.Length, colour => rainbow.normal.Body[colour])));
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.DrainToGrey, rainbow.toGrey.Length))
            shades.Add(Body(MotherBrainShades.Fade(image), Colours(rainbow.toGrey.BodyCount, colour => rainbow.toGrey.Body(image.Step, colour))));
        foreach (MotherBrainFadeImage image in Images(MotherBrainFadeDefinitions.RevivalFromGrey, rainbow.fromGrey.Length))
            shades.Add(Body(MotherBrainShades.Fade(image), Colours(rainbow.fromGrey.BodyCount, colour => rainbow.fromGrey.Body(image.Step, colour))));
        return shades;
    }

    /// <summary>The sprite shades of her room's colours: her phase-two attack and rear-leg colours and the room entry's glass and tubes.</summary>
    internal static IReadOnlyList<SheetShade> RoomSprites(MotherBrainRoomColorPresentation room)
    {
        Ensure.NotNull(room);
        return
        [
            Rows(MotherBrainShades.PhaseTwo,
                new ColourRun(AttackRow + FirstColour, Colours(MotherBrainRoomColorGeometry.PhaseTwoColors, room.phaseTwoAttack.Colour)),
                new ColourRun(LegsRow + FirstColour, Colours(MotherBrainRoomColorGeometry.PhaseTwoColors, room.phaseTwoRearLeg.Colour))),
            Rows(MotherBrainShades.RoomEntry,
                new ColourRun(LegsRow + FirstColour, Colours(MotherBrainRoomColorGeometry.InitialColors, room.initialGlassShard.Colour)),
                new ColourRun(SeventhRow + FirstColour, Colours(MotherBrainRoomColorGeometry.InitialColors, room.initialTubeProjectile.Colour))),
        ];
    }

    /// <summary>The background shades of her room's colours: each step of its flash, its steady grey, and its lights going out and recovering.</summary>
    internal static List<SheetShade> RoomBackground(MotherBrainRoomColorPresentation room)
    {
        Ensure.NotNull(room);
        var shades = new List<SheetShade>();
        foreach (MotherBrainRoomFlashImage image in Steps(MotherBrainRoomFlashImage.All, room.flash.RowCount, "room flash"))
            shades.Add(Flash(MotherBrainShades.Flash(image), colour => room.flash.Colour(image.Step, colour)));
        shades.Add(Flash(MotherBrainShades.FinalRoom, colour => room.finalRoom.Colour(colour)));
        shades.Add(Lights(MotherBrainShades.LightsOut, _ => RgbColor.Black));
        foreach (MotherBrainFadeImage lights in MotherBrainFadeDefinitions.RecoveryLights.Images)
            shades.Add(Lights(MotherBrainShades.Fade(lights), colour => room.recoveryLights.Colour(lights.Step, colour)));
        return shades;
    }

    /// <summary>The shades of the Baby Metroid's and its victim's sheets: its entry's colours and each phase of its membrane's pulse.</summary>
    internal static IReadOnlyList<SheetShade> BabyMetroid(BossSourceArtwork bosses)
    {
        Ensure.NotNull(bosses);
        BabyMetroidColorCatalog babyMetroid = bosses.BabyMetroidColors;
        var shades = new List<SheetShade>
        {
            Rows(TourianCorpseShades.BabyMetroidTargets,
                new ColourRun(BrainRow + FirstColour, Colours(Group - FirstColour, colour => babyMetroid.TargetColor(BabyMetroidColorTarget.Sidehopper, colour + FirstColour))),
                new ColourRun(AttackRow + FirstColour, Colours(Group - FirstColour, colour => babyMetroid.TargetColor(BabyMetroidColorTarget.BabyMetroid, colour + FirstColour)))),
        };
        foreach (BabyMetroidMembranePulse pulse in Steps(BabyMetroidMembranePulse.All, BabyMetroidColorDefinitions.NormalFrameCount, "membrane pulse"))
        {
            shades.Add(SheetShade.Run(BabyMetroidShades.Membrane(pulse), AttackRow + MembraneFirstColour,
                Colours(BabyMetroidColorDefinitions.NormalColorsPerFrame, colour => babyMetroid.NormalColor(pulse.Step, colour))));
        }
        return shades;
    }

    /// <summary>The shades of the Zebetites' sheets: each frame of their shared pulse.</summary>
    internal static IReadOnlyList<SheetShade> Zebetites(BossSourceArtwork bosses)
    {
        Ensure.NotNull(bosses);
        ZebetiteColorCatalog zebetites = bosses.ZebetiteColors;
        return [.. Steps(ZebetitePulse.All, ZebetiteColorFormat.FrameCount, "Zebetite pulse").Select(pulse => SheetShade.Run(ZebetiteShades.Pulse(pulse),
            AttackRow + PulseFirstColour, Colours(ZebetiteColorFormat.ColorsPerFrame, colour => zebetites.Resolve(pulse.Step, colour))))];
    }

    /// <summary>
    /// The steps of a cycle whose colours the assets hold <paramref name="extracted"/> rows of, one for each step and
    /// read at the step's own place in its cycle.
    /// </summary>
    /// <exception cref="InvalidDataException">The assets hold another number of rows than the cycle has steps.</exception>
    private static IReadOnlyList<T> Steps<T>(IReadOnlyList<T> steps, int installed, string cycle) => installed == steps.Count
        ? steps
        : throw new InvalidDataException($"Mother Brain's {cycle} shows {steps.Count} steps, but the installation holds {installed} rows of its colours.");

    /// <summary>
    /// <paramref name="fade"/>'s images, whose colours the assets hold <paramref name="extracted"/> rows of: one for
    /// each image the fade shows.
    /// </summary>
    /// <exception cref="InvalidDataException">The assets hold another number of rows than the fade has images.</exception>
    private static IReadOnlyList<MotherBrainFadeImage> Images(MotherBrainFade fade, int installed) => installed == fade.Images.Count
        ? fade.Images
        : throw new InvalidDataException($"Mother Brain's {fade} shows {fade.Images.Count} images, but the installation holds {installed} rows of its colours.");

    /// <summary>A load of the same colours into her brain's row and of <paramref name="legs"/> into her legs' row from <paramref name="legsFirstInk"/>.</summary>
    private static SheetShade BrainAndLegs(PictureShade shade, int legsFirstInk, RgbColor[] brain, RgbColor[] legs) =>
        Rows(shade, new ColourRun(BrainRow + FirstColour, brain), new ColourRun(legsFirstInk, legs));

    /// <summary>A load of her body's background colours.</summary>
    private static SheetShade Body(PictureShade shade, RgbColor[] body) => SheetShade.Run(shade, BodyGroup + FirstColour, body);

    /// <summary>A load of the room flash's three slices: twelve colours, then twelve more mirrored into the third slice.</summary>
    private static SheetShade Flash(PictureShade shade, Func<int, RgbColor> colour)
    {
        RgbColor[] first = Colours(MotherBrainRoomColorGeometry.SliceColors, colour);
        RgbColor[] second = Colours(MotherBrainRoomColorGeometry.SliceColors, index => colour(MotherBrainRoomColorGeometry.SliceColors + index));
        return Rows(shade, new ColourRun(FlashFirstInks[0], first), new ColourRun(FlashFirstInks[1], second), new ColourRun(FlashFirstInks[2], second));
    }

    /// <summary>A load of the room lights' two fourteen-colour slices.</summary>
    private static SheetShade Lights(PictureShade shade, Func<int, RgbColor> colour) =>
        Rows(shade, new ColourRun(LightsFirstInks[0], Colours(MotherBrainRoomColorGeometry.RecoveryLightsSliceColors, colour)),
            new ColourRun(LightsFirstInks[1], Colours(MotherBrainRoomColorGeometry.RecoveryLightsSliceColors,
                index => colour(MotherBrainRoomColorGeometry.RecoveryLightsSliceColors + index))));

    /// <summary>A shade of several runs of colours, each from its first ink, in rising order.</summary>
    private static SheetShade Rows(PictureShade shade, params ColourRun[] runs) =>
        SheetShade.Combined(shade, runs.Select(run => SheetShade.Run(shade, run.FirstInk, run.Colours)));

    /// <summary><paramref name="count"/> colours, each from <paramref name="colour"/>.</summary>
    private static RgbColor[] Colours(int count, Func<int, RgbColor> colour) => [.. Enumerable.Range(0, count).Select(colour)];

}
