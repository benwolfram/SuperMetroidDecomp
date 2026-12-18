
namespace SuperMetroid.AssetExtraction.World.Artwork;

/// <summary>
/// Stock identities for extracted enemy compositions. These are visual frame selections,
/// not editable instruction timers, AI callbacks, collision or hitbox definitions.
/// </summary>
internal static partial class EnemySpritemapDefinitions
{
    /// <summary>The schema-ordered stock frame catalog used to validate and bind extracted compositions.</summary>
    internal static EnemySpritemapFrameList Frames { get; } = new();
}
