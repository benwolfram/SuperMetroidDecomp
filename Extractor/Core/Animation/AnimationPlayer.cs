namespace SuperMetroid.Core.Animation;

/// <summary>
/// An owner's animation played one update at a time (#2359), as the menus, the maps, the title and the ending play their
/// pictures: the frame it shows, the updates that frame has left and where its play stands. Each update counts the shown
/// frame's updates down, and once they run out plays on to the next frame, raising the events it passes, and shows that
/// frame for its own duration. Once the animation rests, on a held frame or where it holds or stops, it shows its last frame
/// for good and counts no more.
/// </summary>
/// <typeparam name="TSegment">The segment identity.</typeparam>
/// <typeparam name="TFrame">The frame identity.</typeparam>
/// <typeparam name="TEvent">The events the owner reacts to.</typeparam>
internal sealed partial class AnimationPlayer<TSegment, TFrame, TEvent>
    where TSegment : struct
    where TFrame : struct
    where TEvent : notnull
{
    /// <summary>The segments the animation plays.</summary>
    internal AnimationSegments<TSegment, TFrame, TEvent> Segments { get; private set; }

    /// <summary>Starts <paramref name="animation"/> of <paramref name="segments"/>, showing nothing until its first update.</summary>
    private AnimationPlayer(AnimationSegments<TSegment, TFrame, TEvent> segments, Animation<TSegment> animation)
    {
        Segments = Ensure.NotNull(segments);
        Playback = new(Ensure.NotNull(animation), AnimationPlace.StartOfAnimation);
    }

    /// <summary>The animation playing and where its play stands.</summary>
    internal AnimationPlayback<TSegment> Playback { get; set; }

    /// <summary>The frame shown, or null before the animation shows its first.</summary>
    internal TFrame? Shown { get; set; }

    /// <summary>The updates the shown frame, or the pause, has left before the play moves on.</summary>
    internal int UpdatesLeft { get; set; } = 1;

    /// <summary>Whether the animation plays on, rests for good on a held frame or past its end, or has stopped (#2560).</summary>
    private AnimationMotion Motion { get; set; }

    /// <summary>Whether the animation rests for good: on a held frame, or past its end where it holds or stops.</summary>
    internal bool IsResting => Motion != AnimationMotion.Playing;

    /// <summary>Whether the animation has stopped: it played its last phase and ends there, showing nothing more.</summary>
    internal bool HasStopped => Motion == AnimationMotion.Stopped;

    /// <summary>
    /// Starts <paramref name="animation"/> showing nothing: its first update plays it to its first frame, as an animation
    /// whose first beat the owner's next update reads.
    /// </summary>
    internal static AnimationPlayer<TSegment, TFrame, TEvent> Starting(AnimationSegments<TSegment, TFrame, TEvent> segments, Animation<TSegment> animation) =>
        new(segments, animation);

    /// <summary>Starts <paramref name="animation"/> again showing nothing, as <see cref="Starting"/> does.</summary>
    internal void Start(Animation<TSegment> animation)
    {
        Playback = new(Ensure.NotNull(animation), AnimationPlace.StartOfAnimation);
        Shown = null;
        UpdatesLeft = 1;
        Motion = AnimationMotion.Playing;
    }

    /// <summary>Starts <paramref name="animation"/> again on its first frame.</summary>
    /// <returns>The first frame, which the animation now shows.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="firstFrameUpdates"/> is below one.</exception>
    /// <exception cref="InvalidOperationException">The animation raises an event or pauses before its first frame.</exception>
    internal TFrame Show(Animation<TSegment> animation, int firstFrameUpdates)
    {
        Start(animation);
        return ShowFirstFrame(firstFrameUpdates);
    }

    /// <summary>Starts <paramref name="animation"/> again on its first frame, for that frame's own updates (#2388).</summary>
    /// <returns>The first frame, which the animation now shows.</returns>
    /// <exception cref="InvalidOperationException">The animation raises an event or pauses before its first frame.</exception>
    internal TFrame Show(Animation<TSegment> animation)
    {
        Start(animation);
        return ShowFirstFrameForItsOwnUpdates();
    }

    /// <summary>Plays the animation to its first frame, which shows for its own updates, and returns it.</summary>
    private TFrame ShowFirstFrameForItsOwnUpdates() =>
        FirstFrame(Advance(raised => throw new InvalidOperationException($"The animation raised {raised} before its first frame.")));

    /// <summary>The frame an animation started anew plays to first: a frame or a held frame, never a pause, hold or end.</summary>
    /// <exception cref="InvalidOperationException">The animation pauses, holds or ends before showing a frame.</exception>
    private static TFrame FirstFrame(AnimationShown<TSegment, TFrame> first) => first switch
    {
        AnimationShown<TSegment, TFrame>.Frame frame => frame.Shown,
        AnimationShown<TSegment, TFrame>.HeldFrame held => held.Shown,
        _ => throw new InvalidOperationException("The animation shows no frame to start on."),
    };

    /// <summary>
    /// Starts <paramref name="animation"/> again at <paramref name="place"/>, showing at once the frame it plays to from
    /// there for <paramref name="firstFrameUpdates"/> updates (#2388): a particle restored partway through its animation
    /// shows the frame it stood on for the updates it had left.
    /// </summary>
    /// <returns>The frame the animation now shows.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="firstFrameUpdates"/> is below one.</exception>
    /// <exception cref="InvalidOperationException">The animation raises an event or pauses before the frame.</exception>
    internal TFrame ShowAt(Animation<TSegment> animation, AnimationPlace place, int firstFrameUpdates)
    {
        Start(animation);
        Playback = Playback with { Place = place };
        return ShowFirstFrame(firstFrameUpdates);
    }

    /// <summary>
    /// Runs one update of an animation that raises no event, as <c>Step()</c> does, and returns the frame the update
    /// shows anew (#2387): the next frame once the shown one has run its updates, even when it is the same frame again, or
    /// null while the shown frame holds, while the play pauses and once it rests. An owner that copies each frame it
    /// reaches, as Samus's colourings copy their shades, copies what this returns.
    /// </summary>
    /// <exception cref="InvalidOperationException">The animation raises an event, which this owner has nothing to act on.</exception>
    internal TFrame? StepToNewFrame() =>
        StepToNewFrame(raised => throw new InvalidOperationException($"The animation raised {raised} with no owner to act on it."));

    /// <summary>
    /// Runs one update as <c>StepToNewFrame(Action&lt;TEvent&gt;)</c> does, but the owner's reaction to an event it passes
    /// may continue the play elsewhere (#2487): in the animation and at the place <paramref name="react"/> returns, at once,
    /// as a Tourian statue that finds its area's boss dead goes on into its release on the same update.
    /// </summary>
    /// <exception cref="InvalidOperationException">The animation passes every beat without showing a frame.</exception>
    internal TFrame? StepToNewFrame(Func<TEvent, AnimationContinuation<TSegment>?> react)
    {
        Ensure.NotNull(react);
        return IsResting || --UpdatesLeft > 0 ? null : PlayOnReacting(react);
    }

    /// <summary>Plays the animation to its first frame, shows it for <paramref name="firstFrameUpdates"/> updates and returns it.</summary>
    private TFrame ShowFirstFrame(int firstFrameUpdates)
    {
        if (firstFrameUpdates < 1)
            throw new ArgumentOutOfRangeException(nameof(firstFrameUpdates), firstFrameUpdates, "A first frame shows for at least one update.");
        TFrame first = FirstFrame(Advance(raised => throw new InvalidOperationException($"The animation raised {raised} before its first frame.")));
        if (!IsResting)
            UpdatesLeft = firstFrameUpdates;
        return first;
    }

    /// <summary>
    /// Plays the animation on to its next frame, pause or rest, going on where <paramref name="react"/> continues it, and
    /// returns the frame it shows anew, if any.
    /// </summary>
    private TFrame? PlayOnReacting(Func<TEvent, AnimationContinuation<TSegment>?> react) => Advance(react) switch
    {
        AnimationShown<TSegment, TFrame>.Frame frame => frame.Shown,
        AnimationShown<TSegment, TFrame>.HeldFrame held => held.Shown,
        _ => null,
    };

    /// <summary>
    /// Plays the animation on to its next frame, pause or rest, going on where <paramref name="react"/> continues it, and
    /// returns what it reached.
    /// </summary>
    private AnimationShown<TSegment, TFrame> Advance(Func<TEvent, AnimationContinuation<TSegment>?> react)
    {
        Animation<TSegment> animation = Playback.Animation;
        AnimationPlace place = Playback.Place;
        AnimationShown<TSegment, TFrame> next = Segments.PlayToNextFrame(ref animation, ref place, react);
        Playback = new(animation, place);
        return next.Match(PlayOnCases, this);
    }

    /// <summary>
    /// What <see cref="Advance(Func{TEvent, AnimationContinuation{TSegment}?})"/> makes of each
    /// <see cref="AnimationShown{TSegment, TFrame}"/> it reaches, built once (#2553): the player takes on what it shows and
    /// the case is handed back.
    /// </summary>
    private static AnimationShownCases<TSegment, TFrame, AnimationPlayer<TSegment, TFrame, TEvent>, AnimationShown<TSegment, TFrame>> PlayOnCases { get; } = new(
        Frame: static (frame, player) =>
        {
            player.Shown = frame.Shown;
            player.UpdatesLeft = frame.Duration;
            return frame;
        },
        HeldFrame: static (held, player) =>
        {
            player.Shown = held.Shown;
            player.Motion = AnimationMotion.Resting;
            return held;
        },
        Paused: static (pause, player) =>
        {
            player.UpdatesLeft = pause.Duration;
            return pause;
        },
        Held: static (held, player) =>
        {
            player.Motion = AnimationMotion.Resting;
            return held;
        },
        Ended: static (ended, player) =>
        {
            player.Motion = AnimationMotion.Stopped;
            return ended;
        });
}
