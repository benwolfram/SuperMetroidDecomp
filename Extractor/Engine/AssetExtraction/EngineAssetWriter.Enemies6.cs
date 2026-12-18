using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Corpses;
using SuperMetroid.Core.Enemies.Corpses.Artwork;
using SuperMetroid.Core.Enemies.FaceBlocks;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.WreckedShip;
using WreckedShipGhostShades = SuperMetroid.Core.Enemies.WreckedShip.Artwork.WreckedShipGhostShades;
using SoundRequestPriority = SuperMetroid.Core.Compatibility.SoundRequestPriority;
using WreckedShipGhostFade = SuperMetroid.Core.Compatibility.WreckedShipGhostFade;
using WreckedShipGhostFadeStep = SuperMetroid.Core.Compatibility.WreckedShipGhostFadeStep;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The dead things of Tourian, which crumble when they are disturbed.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the corpses and the Sidehopper the baby Metroid drains.</summary>
    private void WriteCorpses()
    {
        static string? CorpseCue(DeadTourianCue cue) => cue.Kind == DeadTourianCueKind.EndHop
            ? "end_hop"
            : throw new InvalidDataException($"A corpse's animation raises {cue.Kind}, which this does not know.");

        // Each corpse lies in one look, and has so many rows to crumble. The dust of a row joins only a queue holding
        // at most two.
        foreach ((string file, EnemyDefinitionId id, DeadTourianCorpseDefinition corpse) in new[]
                 {
                     ("zoomer_on_its_back", EnemyDefinitionId.CorpseZoomer, DeadTourianCorpseDefinitions.ZoomerOnItsBack),
                     ("zoomer_upright", EnemyDefinitionId.CorpseZoomer, DeadTourianCorpseDefinitions.ZoomerUpright),
                     ("ripper_level", EnemyDefinitionId.CorpseRipper, DeadTourianCorpseDefinitions.RipperLevel),
                     ("ripper_tilted", EnemyDefinitionId.CorpseRipper, DeadTourianCorpseDefinitions.RipperTilted),
                     ("skree", EnemyDefinitionId.CorpseSkree, DeadTourianCorpseDefinitions.Skree),
                 })
        {
            // Each lies in the drained colours the cartridge draws the room's dead in (#4436), its pictures cut in them.
            Enemy<CorpseValues>($"enemies/corpse_{file}.json", id).BodyColliders("Body", "Hurtbox", "Solid")
                .PictureSets(DrainedSet)
                .ShadedSet(DrainedSet, TourianCorpseShades.Drained.Key)
                .With(v => v.LiesIn = "corpse")
                .With(v => v.Rows = corpse.RowCount)
                .With(v => v.DisturbedUpdates = CorpseRotScheduleDefinitions.PreRotDelayUpdates)
                .With(v => v.DustEffect = DustFile(DustExplosionAnimation.CorpseDustCloud))
                .With(v => v.DustSound = EngineNames.Sound(EnemySound.LiquidDamage, SoundRequestPriority.Low))
                .Timeline("corpse", DeadTourianAnimations.Segments, DeadTourianAnimations.StartingWith(corpse.InitialAnimation), CorpseCue)
                .Write();
        }

        // The Sidehopper shows the colours of the giant Metroid's room as it lives; each step of its drain, a change of its
        // colours, from the stage after the Metroid latches on, the last leaving it a husk; and one placed already dead
        // lies in the drained colours the room's other dead lie in (#4436).
        var sidehopper = Enemy<DeadSidehopperValues>("enemies/dead_sidehopper.json", EnemyDefinitionId.CorpseSidehopper).BodyColliders("Body", "Hurtbox", "Solid")
            .With(v => v.PauseUpdates = DeadSidehopperVictimDefinitions.PostLandingPause)
            .With(v => v.DrainStepUpdates = DeadSidehopperVictimDefinitions.DrainUpdatesPerStage)
            .With(v => v.Rows = DeadSidehopperCorpseDefinitions.RowCount)
            .With(v => v.DisturbedUpdates = CorpseRotScheduleDefinitions.PreRotDelayUpdates)
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.CorpseDustCloud))
            .With(v => v.DustSound = EngineNames.Sound(EnemySound.LiquidDamage, SoundRequestPriority.Low))
            .Looks(DeadTourianAnimations.Segments, DeadTourianAnimations.StartingWith, CorpseCue,
                ("idle", DeadTourianSegment.SidehopperIdle), ("hopping", DeadTourianSegment.SidehopperHopping),
                ("corpse", DeadTourianSegment.SidehopperCorpse), ("initially_dead", DeadTourianSegment.SidehopperInitiallyDead));
        const string family = SheetFamilies.AssetFamilyNames.EnemySheetDirectoryName;
        sidehopper.Data.Drain = EngineNames.List(SidehopperDrainStage.Shaded.Select(stage =>
            ShadeChange(TourianCorpseShades.SidehopperDrain(stage).Key, family, sidehopper.Places)));
        sidehopper.Data.Drained = ShadeChange(TourianCorpseShades.Drained.Key, family, sidehopper.Places);
        sidehopper.Write();
    }

    /// <summary>The set of a corpse's pictures cut in the drained colours.</summary>
    private const string DrainedSet = "_drained";

    /// <summary>Writes the Covern and the face block, which show themselves by more than their pictures.</summary>
    private void WriteGlowingEnemies()
    {
        // The Covern: the steps of its flicker as it comes and goes, each so long, and whether each leaves it shown.
        // Its colours as it starts, dark, and on each step of its brightening, of its fade into its own colours and of
        // its fade to white, in the old game's own shades of it, each a change of its pictures' colours. How many steps
        // each takes is what the old game's colours take, along the one way they go: brightening from dark to white,
        // then into its own colours, then to white.
        const string ghostFamily = SheetFamilies.AssetFamilyNames.EnemySheetDirectoryName;
        var ghostPlaces = new Dictionary<string, IReadOnlyList<string>>
        {
            ["enemies/covern"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.Coven))],
        };
        List<ColourChangeData> GhostSteps(string effect, int steps) =>
            EngineNames.List(Enumerable.Range(1, steps).Select(step => ShadeChange($"{effect}/{step}", ghostFamily, ghostPlaces)));
        WreckedShipGhostFade ghostFade = WreckedShipGhostFade.Dark;
        int StepsTaken(Func<WreckedShipGhostFade, WreckedShipGhostFadeStep> step)
        {
            int taken = 0;
            for (WreckedShipGhostFadeStep next = step(ghostFade); next.Changes > 0; next = step(ghostFade))
            {
                ghostFade = next.Next;
                taken++;
            }

            return taken;
        }

        int brighteningSteps = StepsTaken(fade => fade.Brightened());
        ghostFade = ghostFade.Materializing(WreckedShipGhostFade.GhostColours);
        int materialisingSteps = StepsTaken(fade => fade.SteppedTowardTarget());
        ghostFade = ghostFade.Vanishing();
        int vanishingSteps = StepsTaken(fade => fade.SteppedTowardTarget());

        Enemy<CovernValues>("enemies/covern.json", EnemyDefinitionId.Coven).BodyColliders("Hurtbox")
            .With(v => v.ReappearanceDelay = WreckedShipGhostAppearanceDefinitions.ReappearanceDelay)
            .With(v => v.FirstExtraDelay = WreckedShipGhostAppearanceDefinitions.InitialDelay - WreckedShipGhostAppearanceDefinitions.ReappearanceDelay)
            .With(v => v.VisibleUpdates = WreckedShipGhostAppearanceDefinitions.VisibleDuration)
            .With(v => v.StillUpdates = WreckedShipGhostAppearanceDefinitions.StillPositionDuration)
            .With(v => v.SteadyCourseUpdates = WreckedShipGhostAppearanceDefinitions.SteadyFacingDuration)
            // How far ahead of Samus it appears: what the old table gives for one moving down and to the right.
            .With(v => v.LeadDistance = (int)WreckedShipGhostAppearanceDefinitions.SpawnOffsets[new(SamusAxisMotion.TowardLarger, SamusAxisMotion.TowardLarger)].X)
            .With(v => v.BobStartSpeed = EngineNames.Number(WreckedShipGhostAppearanceDefinitions.BobStartSpeed))
            .With(v => v.BobQuickening = EngineNames.Number(WreckedShipGhostAppearanceDefinitions.BobAcceleration))
            .With(v => v.Flicker = EngineNames.List(WreckedShipGhostAppearanceDefinitions.FlickerTimings.Select(step => new CovernFlickerData
            {
                Updates = step.Duration,
                Shows = step.Visibility == WreckedShipGhostFlickerVisibility.Shown,
            })))
            .With(v => v.Dark = ShadeChange($"{WreckedShipGhostShades.DarkEffect}/0", ghostFamily, ghostPlaces))
            .With(v => v.Brightening = GhostSteps(WreckedShipGhostShades.BrighteningEffect, brighteningSteps))
            .With(v => v.Materialising = GhostSteps(WreckedShipGhostShades.MaterializingEffect, materialisingSteps))
            .With(v => v.Vanishing = GhostSteps(WreckedShipGhostShades.VanishingEffect, vanishingSteps))
            .Looks(WreckedShipGhostAnimations.Segments, WreckedShipGhostAnimations.StartingWith, ("floating", WreckedShipGhostSegment.Floating))
            .Write();

        // The face block: its glow recolours the whole face, a change of its pictures' colours for each level in the
        // order the glow goes through them, written for each look of the room's own it is drawn in. It is the
        // block's own: the Morph Ball eye, which shares the block's colours on the cartridge and so changes with them
        // there, glows by a glow of its own (WriteMorphBallEye).
        // The old game places every face block solid to Samus, by the size its definition gives it; what of hers meets
        // it is answered by the block's own reaction, which only her grapple's line is stopped by.
        var face = Enemy<FaceBlockValues>("enemies/face_block.json", EnemyDefinitionId.FaceBlock)
            .BodyColliders("Solid", "Hurtbox")
            .With(v => v.WakesWith = "morph_ball")
            .With(v => v.GlowUpdates = FaceBlockGlowDefinitions.FrameDuration)
            .Looks(BlueBrinstarFaceBlockAnimations.Segments, BlueBrinstarFaceBlockAnimations.StartingWith,
                ("looking_ahead", BlueBrinstarFaceBlockSegment.LookingAhead), ("samus_left", BlueBrinstarFaceBlockSegment.SamusLeft),
                ("samus_right", BlueBrinstarFaceBlockSegment.SamusRight));
        const string glowFamily = SheetFamilies.AssetFamilyNames.EnemySheetDirectoryName;
        var glow = new List<ColourChangeData>();
        foreach (FaceBlockGlowLevel level in FaceBlockGlowAnimations.Cycle)
            glow.Add(ShadeChange($"face-block-glow-{level}/0", glowFamily, face.Places));

        face.Data.Glow = glow;
        face.Write();
    }

    /// <summary>Writes the Zebetites of Mother Brain's room and the fake Kraid.</summary>
    private void WriteBarriersAndFakeKraid()
    {
        // The Zebetites: one enemy that stands as each barrier in turn, a single column or a pair, and shows how drained it is.
        static List<ZebetitePictureData> HealthPictures(EngineEnemy<ZebetiteValues> zebetite, ZebetiteBarrierForm form) =>
            EngineNames.List(ZebetiteHealthPictureDefinitions.ByForm[form].Select(shown => new ZebetitePictureData
            {
                Health = shown.MinimumHealth,
                Picture = zebetite.Picture(shown.Picture),
            }));
        var zebetite = Enemy<ZebetiteValues>("enemies/zebetite.json", EnemyDefinitionId.Zebetite).BodyColliders("Hurtbox", "Solid")
            .With(v => v.PairOffset = ZebetiteDefinitions.SplitHalfOffset)
            .With(v => v.ShotSound = EngineNames.Sound(ZebetiteDefinitions.ShotSound))
            // Each column goes with the small explosion of an enemy's death.
            .With(v => v.FallEffect = DeathFile(EnemyDeathExplosion.Small))
            .With(v => v.Barriers = EngineNames.List(ZebetiteDefinitions.Generations.Select(barrier => new ZebetiteBarrierData
            {
                X = barrier.X,
                Y = barrier.CentreY,
                HalfHeight = barrier.HalfHeight,
                Pair = barrier.Form == ZebetiteBarrierForm.SplitPair,
            })));
        zebetite.With(v => v.HealthPictures = HealthPictures(zebetite, ZebetiteBarrierForm.Single))
            .With(v => v.PairHealthPictures = HealthPictures(zebetite, ZebetiteBarrierForm.SplitPair))
            .Write();

        // The fake Kraid: its gobs of spit are thrown up and fall, and its spikes fly level; both end on what they meet.
        Enemy<FakeKraidValues>("enemies/fake_kraid.json", EnemyDefinitionId.FakeKraid).BodyColliders(Ordinary)
            .With(v => v.StepPixels = FakeKraidProjectileDefinitions.StepPixels)
            .With(v => v.DeathDrops = FakeKraidProjectileDefinitions.DeathDropCount)
            .With(v => v.CrySound = EngineNames.Sound(KraidSoundDefinitions.FakeKraidCry))
            .With(v => v.SpikeSound = EngineNames.Sound(KraidSoundDefinitions.FakeKraidSpikeLaunch))
            .Looks(FakeKraidAnimations.Segments, FakeKraidAnimations.StartingWith,
                static (FakeKraidCue cue) => cue switch
                {
                    FakeKraidCue.Move => "move",
                    FakeKraidCue.ChooseAction => "choose",
                    FakeKraidCue.Spit => "spit",
                    FakeKraidCue.PlayCrySound => "cry",
                    _ => throw new InvalidDataException($"The fake Kraid's animation raises {cue}, which this does not know."),
                },
                ("step_forwards_left", FakeKraidSegment.StepForwardsFacingLeft), ("step_forwards_right", FakeKraidSegment.StepForwardsFacingRight),
                ("step_backwards_left", FakeKraidSegment.StepBackwardsFacingLeft), ("step_backwards_right", FakeKraidSegment.StepBackwardsFacingRight),
                ("fire_spit_left", FakeKraidSegment.FireSpitFacingLeft), ("fire_spit_right", FakeKraidSegment.FireSpitFacingRight))
            .Shot("spit", RoomEnemyProjectileKind.FakeKraidSpit, static (kraid, _, projectile) =>
            {
                projectile.Timeline = kraid.SpawnedPicture("spit", FakeKraidProjectileAnimation.ShownProjectileFrames[FakeKraidProjectilePose.Spit]);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.Motion = ProjectileMoves.Falling;
                projectile.Acceleration = EngineNames.Distance(FakeKraidProjectileDefinitions.SpitGravity);
                projectile.SpeedLimit = EngineNames.Distance(FakeKraidProjectileDefinitions.SpitMaximumFallSpeed);
            })
            .Shot("spike", RoomEnemyProjectileKind.FakeKraidSpike, static (kraid, shot, projectile) =>
            {
                shot.Speed = EngineNames.Distance(FakeKraidProjectileDefinitions.SpikeSpeed);
                kraid.SpawnedPicture("spike_left", FakeKraidProjectileAnimation.ShownProjectileFrames[FakeKraidProjectilePose.SpikeLeft]);
                kraid.SpawnedPicture("spike_right", FakeKraidProjectileAnimation.ShownProjectileFrames[FakeKraidProjectilePose.SpikeRight]);
                projectile.Timeline = $"{kraid.Folder}/spike_{{side}}.json";
                projectile.PictureOffset = EngineEnemy.NoOffset();
            })
            .Write();
    }
}
