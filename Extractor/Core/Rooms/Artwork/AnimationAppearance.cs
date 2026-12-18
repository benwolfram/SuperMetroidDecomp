using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// The frame an animation shows (#1406, #1466): a room's lava, a treadmill, a statue or a boss's melt. The blocks, cells
/// and cells it paints have a picture for each of its frames, and for the room's load before it selects one.
/// </summary>
/// <param name="Animation">The animation.</param>
public sealed partial record AnimationAppearance(ArtworkAnimation Animation) : AppearanceInput
{
    /// <summary>The animation.</summary>
    public ArtworkAnimation Animation { get; } = Animation;

    /// <inheritdoc />
    public override string Token { get; } = AppearanceInputTokens.AnimationPrefix + Animation.Name;

    /// <summary>How a picture's name spells <paramref name="frame"/> showing.</summary>
    public static string ValueOf(ArtworkFrame frame) => frame.Name;
}
