namespace SuperMetroid.Core.Enemies.Corpses;

/// <summary>The pacing every corpse's rot schedule shares (#1472): Mother Brain's, the dead Torizo's and every dead monster's.</summary>
internal static partial class CorpseRotScheduleDefinitions
{
    /// <summary>
    /// The AI updates a dead Torizo, dead sidehopper or other Tourian corpse waits, once Samus has stood on it, before it starts
    /// to rot.
    /// </summary>
    internal const int PreRotDelayUpdates = 16;
}
