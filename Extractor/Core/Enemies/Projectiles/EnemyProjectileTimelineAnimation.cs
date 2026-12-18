using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// A projectile animation that plays a family's typed timeline (#1600): frames with durations, frames held for good
/// (#1607), repeated phases and a hold. A timeline that raises events is an <c>EnemyProjectileTypedAnimation&lt;TSegment,
/// TFrame, TEvent&gt;</c>, whose events go to the cue runner its owner bound; one that raises none is an
/// <see cref="EnemyProjectileSilentAnimation{TSegment, TFrame}"/>, which has no runner (#2571). Repeated phases count their
/// plays in the playback (#2006).
/// </summary>
/// <typeparam name="TSegment">The family's segment identity.</typeparam>
/// <typeparam name="TFrame">The family's frame identity.</typeparam>
/// <typeparam name="TEvent">The family's events.</typeparam>
internal abstract partial class EnemyProjectileTimelineAnimation<TSegment, TFrame, TEvent> : EnemyProjectileAnimation
    where TSegment : struct
    where TFrame : struct
    where TEvent : notnull
{
    /// <summary>Starts <paramref name="animation"/>, which starts at <paramref name="startsAt"/>, before its first play.</summary>
    /// <param name="startsAt">
    /// The segment the animation starts at: the one the family's table keys it by, or the first phase's of an animation an
    /// owner builds for itself (the n00b tube's shard flights, #2044, Torizo's forming drools, the Tourian Chozo's dust, a
    /// death's run, the save station's electricity).
    /// </param>
    /// <param name="animation">The animation to play.</param>
    private protected EnemyProjectileTimelineAnimation(TSegment startsAt, Animation<TSegment> animation) => Start(startsAt, animation);

    /// <summary>The animation playing and where it stands.</summary>
    internal AnimationPlayback<TSegment> Playback { get; set; }

    /// <summary>The segment the playing animation starts at, which its owner names as it starts it.</summary>
    private TSegment StartedAt { get; set; }

    /// <summary>Starts <paramref name="animation"/>, which starts at <paramref name="startsAt"/>, before its first play.</summary>
    private protected void Start(TSegment startsAt, Animation<TSegment> animation)
    {
        StartedAt = startsAt;
        Playback = new AnimationPlayback<TSegment>(Ensure.NotNull(animation), AnimationPlace.StartOfAnimation);
    }
}
