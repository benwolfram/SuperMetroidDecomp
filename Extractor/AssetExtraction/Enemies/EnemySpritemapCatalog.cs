using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Extracted enemy OAM compositions keyed by native visual identity, which the extractor composes the enemy sheets'
/// pictures from (#1463).
/// </summary>
public sealed partial class EnemySpritemapCatalog
{
    /// <summary>The compiled frame compositions and display selections.</summary>
    internal readonly EnemySpritemapSelection selection;

    /// <summary>Retains validated frame compositions and display selections.</summary>
    internal EnemySpritemapCatalog(Dictionary<EnemyFrameId, EnemySpritemapParts> frames,
        Dictionary<EnemyFrameId, EnemyFrameId> displayFrames) =>
        selection = new(frames, displayFrames);

    /// <summary>
    /// Resolves an editable presentation binding without changing the frame retained by enemy AI, hitbox selection, or
    /// instruction timing.
    /// </summary>
    /// <param name="frame">The frame gameplay shows.</param>
    /// <param name="parts">Extracted OAM composition selected by the binding, or <see cref="EnemySpritemapParts.Empty"/> when no bound frame is extracted.</param>
    /// <returns>True when both a display binding and its selected composition exist.</returns>
    public bool TryGetDisplay(EnemyFrameId frame, out EnemySpritemapParts parts) => EnemySpritemaps.TryGetDisplay(this, frame, out parts);
}
