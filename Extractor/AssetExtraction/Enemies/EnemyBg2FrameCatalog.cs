using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// One boss's extended BG2 frames: each frame's ordered tilemap writes (Phantoon, Draygon, Crocomire's fight body and Mother
/// Brain's body). The cartridge's instruction selector still determines the frame shown.
/// </summary>
public sealed partial class EnemyBg2FrameCatalog
{
    /// <summary>The ordered BG2 writes keyed by the extended frame that selects them.</summary>
    internal readonly Dictionary<EnemyFrameId, EnemyBg2TilemapWrite[]> frames;

    /// <summary>Keeps the writes of one boss's frames.</summary>
    internal EnemyBg2FrameCatalog(Dictionary<EnemyFrameId, EnemyBg2TilemapWrite[]> frames) =>
        this.frames = frames;

    /// <summary>Every frame's ordered tilemap writes.</summary>
    internal IEnumerable<KeyValuePair<EnemyFrameId, EnemyBg2TilemapWrite[]>> Frames => frames;
}
