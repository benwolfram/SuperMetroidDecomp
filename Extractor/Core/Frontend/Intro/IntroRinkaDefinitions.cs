namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>The intro Rinkas: their actor, the two waves of launches, and their drift.</summary>
internal static partial class IntroRinkaDefinitions
{
    /// <summary>The intro Rinka's actor: the Rinka animation. The Rinka holds still until the animation starts it moving.</summary>
    /// <remarks>
    /// The animation shows the Rinka's pictures in turn, then starts it moving, then loops the second, first, second and
    /// third pictures. Its movement begins on the update after it starts moving,
    /// since the Rinka moves before its animation steps.
    /// </remarks>
    public static CinematicActorDefinition<IntroRinkaAnimation> RinkaActor =>
        new(IntroRinkaAnimation.Rinka);
}
