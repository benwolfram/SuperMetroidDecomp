namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// Where the Tourian Baby Metroid's scene plays and how long its stages last (#2254): its arena and invisible walls, its
/// entrance, where it latches and flies, how it locks onto Samus, how it drains her, how a shot pushes it back, and the
/// pace of its membrane's pulse and cries.
/// </summary>
internal static partial class BabyMetroidFightDefinitions
{
    /// <summary>The invisible wall columns its scene raises and clears, in the order they are requested.</summary>
    internal static IReadOnlyList<Position16<RoomBlocks>> WallBlocks { get; } = [new(48, 3), new(31, 3)];

    /// <summary>The updates each phase of its membrane's pulse shows for while it is calm.</summary>
    internal const int CalmPulsePhaseUpdates = 11;

    /// <summary>The updates each phase of its membrane's pulse shows for while it is latched on and feeding.</summary>
    internal const int FeedingPulsePhaseUpdates = 2;

    /// <summary>The cry pulses that pass between its cries.</summary>
    internal const int PulsesPerCry = 4;
}
