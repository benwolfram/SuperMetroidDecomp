using SuperMetroid.Core.Enemies.Drawing;

namespace SuperMetroid.Core.Enemies.Artwork;

/// <summary>
/// Every extracted enemy frame as gameplay draws it (#1463, #1513, #1603): which frames are extracted, which of them have a
/// picture on the extracted enemy sheets, and the frame displayed for each frame an enemy shows. Each pictured frame is one
/// whole picture; hitboxes stay the game's.
/// </summary>
public sealed partial class EnemyFrameDisplays
{
    /// <summary>Every extracted frame.</summary>
    private readonly HashSet<EnemyFrameId> _frames;

    /// <summary>The extracted frames with a picture on the enemy sheets.</summary>
    private readonly HashSet<EnemyFrameId> _pictured;

    /// <summary>The frame displayed for each frame an enemy shows, where the extracted bindings name one.</summary>
    private readonly Dictionary<EnemyFrameId, EnemyFrameId> _displayFrames;

    /// <summary>
    /// Retains the extracted frames, the frames with a picture and the display bindings the extractor validated.
    /// Every binding displays an extracted frame (#1627): the assets are complete, so no frame falls back to
    /// displaying itself in place of the frame its binding names.
    /// </summary>
    /// <exception cref="InvalidDataException">A binding names a frame the assets do not hold.</exception>
    internal EnemyFrameDisplays(HashSet<EnemyFrameId> frames, HashSet<EnemyFrameId> pictured,
        Dictionary<EnemyFrameId, EnemyFrameId> displayFrames)
    {
        _frames = Ensure.NotNull(frames);
        _pictured = Ensure.NotNull(pictured);
        _displayFrames = Ensure.NotNull(displayFrames);
        foreach ((EnemyFrameId shown, EnemyFrameId displayed) in _displayFrames)
        {
            if (!_frames.Contains(displayed))
                throw new InvalidDataException($"The installed enemy frame binding displays enemy frame {shown} as frame {displayed}, which is not installed.");
        }
    }
}
