using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Drawing;

/// <summary>
/// What the empty frame means for an enemy showing it: it draws nothing, and an enemy that collides by its frames'
/// hitboxes still collides at the single point at its origin while it shows it.
/// </summary>
internal static partial class CommonEnemyEmptyFrames
{
    /// <summary>Whether an actor showing <paramref name="frame"/> draws nothing: no frame yet, or the empty frame.</summary>
    internal static bool DrawsNothing(EnemyFrameId? frame) => frame is not { } shown || IsEmpty(shown);

    /// <summary>Whether <paramref name="frame"/> is an empty frame, which draws nothing.</summary>
    internal static bool IsEmpty(EnemyFrameId frame) => CommonEnemyEmptyFrameDefinitions.EmptyFrames.Contains(frame);
}
