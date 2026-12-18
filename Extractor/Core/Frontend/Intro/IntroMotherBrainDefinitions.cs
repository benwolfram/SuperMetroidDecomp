namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>Fixed actor and explosion-layout definitions for the intro Mother Brain scene.</summary>
internal static partial class IntroMotherBrainDefinitions
{
    /// <summary>The intro Mother Brain's first animation.</summary>
    public static CinematicActorDefinition<IntroMotherBrainAnimation> MotherBrain =>
        new(IntroMotherBrainAnimation.Pulsing);

    /// <summary>A large explosion's first animation.</summary>
    public static CinematicActorDefinition<IntroMotherBrainExplosionAnimation> BigExplosionActor =>
        new(IntroMotherBrainExplosionAnimation.Big);

    /// <summary>A small explosion's first animation.</summary>
    public static CinematicActorDefinition<IntroMotherBrainExplosionAnimation> SmallExplosionActor =>
        new(IntroMotherBrainExplosionAnimation.Small);

    /// <summary>The room pixel a missile flying left strikes the brain on passing: left of it, it hits (#2280).</summary>
    public const int MissileImpactLine = 84;

    /// <summary>Where Mother Brain starts in the cinematic.</summary>
    public static Offset16<ScreenPixels> MotherBrainOrigin => new(56, 111);
}
