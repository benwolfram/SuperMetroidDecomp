namespace SuperMetroid.Core.Enemies.Corpses;

/// <summary>Where the Baby Metroid's living victim, the sidehopper it drains, stands and hops in its room.</summary>
internal static partial class DeadSidehopperVictimDefinitions
{
    /// <summary>How long the victim rests after landing a hop before its next, in updates, the last the one it hops or drains on.</summary>
    internal const int PostLandingPause = 65;

    /// <summary>The updates each stage of the Baby Metroid's drain lasts on its victim.</summary>
    internal const int DrainUpdatesPerStage = 8;
}
