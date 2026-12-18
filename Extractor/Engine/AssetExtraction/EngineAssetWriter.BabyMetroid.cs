using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Corpses.Artwork;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The giant Metroid of Tourian: its pulses, its cries, its membrane's colours and the walls of its arena.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the giant Metroid of Tourian and the patches that wall its arena in and open it again.</summary>
    private void WriteBabyMetroid()
    {
        var baby = Enemy<BabyMetroidValues>("enemies/baby_metroid.json", EnemyDefinitionId.BabyMetroid);

        // Its walls: two columns of blocks that become solid, and air again, and look as they did throughout.
        const string wallsUp = "walls_up", wallsDown = "walls_down";
        var origin = new Position16<RoomBlocks>(0, 0);
        foreach ((RoomDefinition room, RoomStateSettings state) in StatesHolding(EnemyDefinitionId.BabyMetroid))
        {
            foreach ((string patch, BabyMetroidWallMutation mutation) in new[]
                     {
                         (wallsUp, BabyMetroidWallMutation.Create), (wallsDown, BabyMetroidWallMutation.Clear),
                     })
            {
                Layouts.Patch(room, state, patch, origin, BabyMetroidFightDefinitions.WallBlocks.SelectMany(wall =>
                    Layouts.CellsKeepingPictures(room, state, wall, BabyMetroidWallMutationDefinitions.Shapes[mutation])));
            }
        }

        // Its pulses. The end of its remorse may start the remorse again.
        static string? Cue(BabyMetroidCue cue) => cue switch
        {
            BabyMetroidCue.MaybeRemorseCry => "maybe_cry",
            _ => throw new InvalidDataException($"The giant Metroid's pulse raises {cue}, which this does not know."),
        };
        string Picture(BabyMetroidFrame frame) => baby.Picture(BabyMetroidVisualDefinitions.ShownFrames.Of(frame));
        foreach ((string name, BabyMetroidSegment segment) in new[]
                 {
                     ("normal", BabyMetroidSegment.Normal), ("latched_on", BabyMetroidSegment.LatchedOn),
                     ("finish_draining", BabyMetroidSegment.FinishDraining), ("remorse", BabyMetroidSegment.Remorse),
                 })
        {
            baby.Timeline(name, EngineTimelines.Of(BabyMetroidAnimations.Segments, BabyMetroidAnimations.StartingAt[segment], Picture, Cue));
        }

        // Its pictures at each beat of its membrane, in the colours its room gives it with the beat's laid over them.
        foreach (BabyMetroidMembranePulse pulse in BabyMetroidMembranePulse.All)
            baby.ShadedSet(MembraneSet(pulse), $"{TourianCorpseShades.BabyMetroidTargets.Key}+{BabyMetroidShades.Membrane(pulse).Key}");

        baby.BodyColliders("Body", "Hurtbox")
            .With(v => v.WallsUpPatch = wallsUp)
            .With(v => v.WallsDownPatch = wallsDown)
            .With(v => v.CrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.DrainCry))
            .With(v => v.FeedingCrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.QuickDrainCry))
            .With(v => v.FlyAwayCrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.FlyAwayCry))
            .With(v => v.RemorseCrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.RemorseCry))
            .With(v => v.CalmPulseUpdates = BabyMetroidFightDefinitions.CalmPulsePhaseUpdates)
            .With(v => v.FeedingPulseUpdates = BabyMetroidFightDefinitions.FeedingPulsePhaseUpdates)
            .With(v => v.PulseBeats = BabyMetroidMembranePulse.All.Count)
            .With(v => v.CryBeat = BabyMetroidMembranePulse.CryPhase.Step)
            .With(v => v.BeatsACry = BabyMetroidFightDefinitions.PulsesPerCry)
            .PictureSets("{shade}")
            .Write();
    }

    /// <summary>The name of the set of the giant Metroid's pictures that shows one beat of its membrane.</summary>
    private static string MembraneSet(BabyMetroidMembranePulse pulse) => $"_{pulse.Step}";
}
