using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Fx;

/// <summary>
/// Plays the looping block animations (<see cref="BlockAnimationLoopDefinitions"/>, #1406, #1988, #2422): each is an
/// animation that loops its one idle segment, played by the shared animation player. A pass of a playing loop counts the
/// frame shown down and, when its time is up, shows the loop's next frame for that frame's duration, returning from the
/// last frame to the first; a loop starts due on its first pass. Also resolves the animation a room effect's type shows on
/// the effect overlay and the treadmill a Wrecked Ship entrance door starts. An undefined animation, effect type or
/// direction is rejected.
/// </summary>
/// <remarks>
/// Lava, acid, rain, and spores do not show pictures of the room tileset's. Their effect starts one looping animation,
/// each with its own named frames and durations. Playing the whole loop matters: showing one convenient frame would make
/// the first still image look plausible while discarding the game's cadence and preventing replacement graphics from
/// following the same frames.
/// </remarks>
public static partial class BlockAnimationLoops
{
    /// <summary>The idle segments of every animation with a loop.</summary>
    internal static AnimationSegments<BlockAnimation, ArtworkFrame, NoAnimationCue> Segments { get; } =
        new(OwnTimedFrames(BlockAnimationLoopDefinitions.IdleLoops), BlockAnimationLoopDefinitions.IdleLoops.Keys.ToHashSet());

    /// <summary>
    /// <paramref name="loops"/>, each of which shows at least one frame, every one of its own animation's and shown for at
    /// least one pass.
    /// </summary>
    /// <exception cref="ArgumentException">A loop shows no frame, or a frame belongs to another animation or is shown for no pass.</exception>
    private static IReadOnlyDictionary<BlockAnimation, AnimationBeat<ArtworkFrame, NoAnimationCue>[]> OwnTimedFrames(
        IReadOnlyDictionary<BlockAnimation, AnimationBeat<ArtworkFrame, NoAnimationCue>[]> loops)
    {
        foreach ((BlockAnimation animation, AnimationBeat<ArtworkFrame, NoAnimationCue>[] beats) in loops)
        {
            if (beats.Length == 0)
                throw new ArgumentException($"The {animation} loop shows at least one frame.", nameof(loops));
            foreach (AnimationBeat<ArtworkFrame, NoAnimationCue> beat in beats)
            {
                if (beat is not AnimationBeat<ArtworkFrame, NoAnimationCue>.Frame { Duration: > 0 } frame
                    || frame.Shown.Animation != BlockAnimationFrames.Of(animation))
                    throw new ArgumentException($"The {animation} loop shows {beat}, not a frame of its own shown for a pass or more.", nameof(loops));
            }
        }
        return loops;
    }

    /// <summary>Whether <paramref name="animation"/> has a loop: the Tourian statues and no animation have none.</summary>
    public static bool HasLoop(BlockAnimation animation) => BlockAnimationLoopDefinitions.IdleLoops.ContainsKey(animation);

    /// <summary>
    /// The frames the loop of <paramref name="animation"/> shows, in order, each with the passes it is shown for: what the
    /// import pictures under each frame's name.
    /// </summary>
    /// <remarks>Every beat of a loop is a timed frame, as <see cref="OwnTimedFrames"/> checks once when the segments are built.</remarks>
    /// <exception cref="InvalidOperationException"><paramref name="animation"/> is undefined or has no loop.</exception>
    public static IReadOnlyList<TimedArtworkFrame> Frames(BlockAnimation animation) =>
        [.. Segments.Beats(Require(animation)).OfType<AnimationBeat<ArtworkFrame, NoAnimationCue>.Frame>()
            .Select(frame => new TimedArtworkFrame(frame.Shown))];

    /// <summary>The animation a room effect of <paramref name="type"/> shows on the effect overlay, or null for one that shows none.</summary>
    public static BlockAnimation? OnEffectOverlay(RoomFxType type) =>
        EffectOverlayLoops.TryGetValue(type, out BlockAnimation animation) ? animation : null;

    /// <summary>
    /// The animation each room effect type shows on the effect overlay, each checked once, as the loops are built, to have a
    /// loop, so no effect's animation is checked again as it starts (#2553).
    /// </summary>
    /// <exception cref="InvalidOperationException">An effect's animation has no loop.</exception>
    private static Dictionary<RoomFxType, BlockAnimation> EffectOverlayLoops { get; } =
        BlockAnimationLoopDefinitions.EffectOverlayAnimations.ToDictionary(entry => entry.Key, entry => Require(entry.Value));

    /// <summary><paramref name="animation"/>, which must have a loop.</summary>
    /// <exception cref="InvalidOperationException"><paramref name="animation"/> is undefined or has no loop.</exception>
    private static BlockAnimation Require(BlockAnimation animation) => HasLoop(animation)
        ? animation
        : throw new InvalidOperationException($"{animation} has no block animation loop.");
}
