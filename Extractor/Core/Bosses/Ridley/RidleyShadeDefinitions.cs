namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// The steps the colours of both Ridleys pass through as they fade in (#1413, #2229). The colours themselves, and their
/// shapes, are the extractor's.
/// </summary>
public static partial class RidleyShadeDefinitions
{
    /// <summary>The black-to-visible body shades, each shown for <see cref="BodyFadeShadeUpdates"/> of his body fade.</summary>
    public const int BodyFadeShadeCount = 16;

    /// <summary>
    /// The updates of each body shade (#2409): it shows on the second of them, the first of its updates only waiting, and
    /// the last shade ends the fade as it shows.
    /// </summary>
    public const int BodyFadeShadeUpdates = 2;

    /// <summary>The updates both Ridleys wait after their last body shade; on the last they begin their opening roar.</summary>
    public const int BeforeRoarUpdates = 5;
}
