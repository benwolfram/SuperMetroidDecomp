using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>The extracted Mother Brain fake-death room flash, steady room, phase-two and room-entry colors, kept as extracted.</summary>
public sealed partial class MotherBrainRoomColorPresentation
{
    /// <summary>The extracted timed room-color flash.</summary>
    internal readonly ColourRows flash;
    /// <summary>The extracted steady gray room colors used after the fake-death flash ends.</summary>
    internal readonly ColourRows finalRoom;
    /// <summary>The extracted phase-two attack sprite colors.</summary>
    internal readonly ColourRows phaseTwoAttack;
    /// <summary>The extracted phase-two rear-leg colors.</summary>
    internal readonly ColourRows phaseTwoRearLeg;
    /// <summary>The extracted room-entry glass-shard colors.</summary>
    internal readonly ColourRows initialGlassShard;
    /// <summary>The extracted room-entry tube-projectile colors.</summary>
    internal readonly ColourRows initialTubeProjectile;
    /// <summary>The extracted room lights' recovery frames.</summary>
    internal readonly ColourRows recoveryLights;

    /// <summary>Keeps every complete extracted colour set.</summary>
    /// <param name="colours">Every set's colours, as extracted.</param>
    /// <exception cref="InvalidDataException">A set is missing a frame or a colour.</exception>
    internal MotherBrainRoomColorPresentation(MotherBrainRoomColours colours)
    {
        flash = new ColourRows(colours.Flash, MotherBrainRoomFlashDefinitions.FlashFrameCount,
            MotherBrainRoomColorGeometry.SliceColors * 2, "Mother Brain room flash");
        finalRoom = new ColourRows(colours.FinalRoom, MotherBrainRoomColorGeometry.SliceColors * 2, "Mother Brain final room");
        phaseTwoAttack = new ColourRows(colours.PhaseTwoAttack, MotherBrainRoomColorGeometry.PhaseTwoColors,
            "Mother Brain phase-two attack");
        phaseTwoRearLeg = new ColourRows(colours.PhaseTwoRearLeg, MotherBrainRoomColorGeometry.PhaseTwoColors,
            "Mother Brain phase-two rear leg");
        initialGlassShard = new ColourRows(colours.InitialGlassShard, MotherBrainRoomColorGeometry.InitialColors,
            "Mother Brain room-entry glass shard");
        initialTubeProjectile = new ColourRows(colours.InitialTubeProjectile, MotherBrainRoomColorGeometry.InitialColors,
            "Mother Brain room-entry tube projectile");
        recoveryLights = new ColourRows(colours.RecoveryLights, MotherBrainRoomColorDefinitions.RecoveryLightsFrames,
            MotherBrainRoomColorGeometry.RecoveryLightsSliceColors * 2, "Mother Brain room-light recovery");
    }
}
