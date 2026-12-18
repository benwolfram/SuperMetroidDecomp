namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Appearance-bearing timed records in the four bank-$90 trail lists, excluding commands and terminators: every record
/// of one frame holds the same appearance (#2348), so the extractor's document holds one appearance per trail frame, keyed
/// by the frame's written key (#2556).
/// </summary>
public static partial class ProjectileTrailVisualDefinitions
{
    /// <summary>The number of trail records.</summary>
    public const int RecordCount = 42;
}
