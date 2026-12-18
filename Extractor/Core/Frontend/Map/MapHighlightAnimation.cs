using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.Core.Frontend.Map;

/// <summary>
/// The map highlight cycle shared by the pause and file-select maps (#1512, #1597, #2359), played by the shared animation
/// player: each extracted step shows for its extracted hold, and past the last the cycle starts again from the first,
/// which requests the map's highlight-loop sound. The highlighted sprites always show the shade of the step shown, which
/// the extractor pre-colours the map sprite sheet in. Only the highlighted sprites show the cycle (#1544): the pause screen's
/// other sprites show their own colours.
/// </summary>
public sealed partial class MapHighlightAnimation
{
    /// <summary>The cycle as it plays.</summary>
    internal readonly ShowingAnimationPlayer<MapHighlightSegment, MapHighlightFrame, MapHighlightCue> player;

    /// <summary>Starts the highlight cycle at its first step, one update from its next, over the extracted cycle's timing.</summary>
    /// <param name="cycle">The extracted cycle's timing.</param>
    public MapHighlightAnimation(MapHighlightCycle cycle)
    {
        AnimationSegments<MapHighlightSegment, MapHighlightFrame, MapHighlightCue> segments = Segments(cycle);
        player = ShowingAnimationPlayer<MapHighlightSegment, MapHighlightFrame, MapHighlightCue>.StartShowing(segments, Cycling(segments), 1);
    }

    /// <summary>The cycle's segments: its steps, each for its hold, and the wrap that starts it again.</summary>
    private static AnimationSegments<MapHighlightSegment, MapHighlightFrame, MapHighlightCue> Segments(MapHighlightCycle cycle)
    {
        Ensure.NotNull(cycle);
        return new(new Dictionary<MapHighlightSegment, AnimationBeat<MapHighlightFrame, MapHighlightCue>[]>
        {
            [MapHighlightSegment.Steps] =
                [.. cycle.Frames.Select(frame => new AnimationBeat<MapHighlightFrame, MapHighlightCue>.Frame(frame, cycle.Duration(frame)))],
            [MapHighlightSegment.Wrap] = [new AnimationBeat<MapHighlightFrame, MapHighlightCue>.Event(MapHighlightCue.Wrapped)],
        });
    }

    /// <summary>The cycle played over and over, each pass ending in its wrap.</summary>
    private static Animation<MapHighlightSegment> Cycling(AnimationSegments<MapHighlightSegment, MapHighlightFrame, MapHighlightCue> segments) =>
        Animation<MapHighlightSegment>.Looping([segments.Whole(MapHighlightSegment.Steps), segments.Whole(MapHighlightSegment.Wrap)]);
}
