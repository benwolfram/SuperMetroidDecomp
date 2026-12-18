using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Projectiles;
using K = SuperMetroid.Core.Areas.Tourian.TourianStatueProjectileCueKind;
using P = SuperMetroid.Core.Areas.Tourian.TourianStatueProjectileSegment;
using static SuperMetroid.Core.DefinitionRun;

namespace SuperMetroid.Core.Areas.Tourian;

/// <summary>The Tourian statue projectile animations (#641).</summary>
internal static partial class TourianStatueProjectileAnimations
{
    /// <summary>How many particles an eye glow releases as it ends, one spawn cue each.</summary>
    private const int ParticlesReleased = 4;

    /// <summary>Every segment's beats.</summary>
    internal static HidingUnpausedAnimationSegments<TourianStatueProjectileSegment, EnemyProjectileFrameId, TourianStatueProjectileCue> Segments { get; } = new(
        new Dictionary<TourianStatueProjectileSegment, IUnpausedHidingAnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>[]>
    {
        [P.Splash] =
        [
            Show(EnemyProjectileFrameId.TourianStatueSplashLow, 8),
            Show(EnemyProjectileFrameId.TourianStatueSplashRising, 8),
            Show(EnemyProjectileFrameId.TourianStatueSplashScattering, 8),
            Show(EnemyProjectileFrameId.TourianStatueSplashFading, 8),
            Cue(new TourianStatueProjectileCue.Signal(K.Delete)),
        ],
        [P.EyeGlow] =
        [
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowRingFaint, 8),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowRing, 8),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowRingCrossed, 8),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowStreak, 7),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowCrossRinged, 7),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowSparkle, 7),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowSparkleSmall, 6),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowStreakSmall, 6),
            Show(EnemyProjectileFrameId.TourianStatueEyeGlowDot, 5),
            Hide(48),
            Cue(new TourianStatueProjectileCue.Signal(K.PlayReleaseSound)),
            Cue(new TourianStatueProjectileCue.Signal(K.Earthquake)),
            .. Repeated(Cue(new TourianStatueProjectileCue.Signal(K.SpawnParticle)), ParticlesReleased),
            Cue(new TourianStatueProjectileCue.Signal(K.Delete)),
        ],
        [P.Particle] =
        [
            Show(EnemyProjectileFrameId.TourianStatueParticleTurned0, 3),
            Show(EnemyProjectileFrameId.TourianStatueParticleTurned90, 3),
            Cue(new TourianStatueProjectileCue.Signal(K.SpawnTail)),
            Show(EnemyProjectileFrameId.TourianStatueParticleTurned180, 3),
            Show(EnemyProjectileFrameId.TourianStatueParticleTurned270, 3),
        ],
        [P.Tail] =
        [
            Show(EnemyProjectileFrameId.TourianStatueTailBright, 4),
            Cue(new TourianStatueProjectileCue.MoveDown(Pixels: 8)),
            Show(EnemyProjectileFrameId.TourianStatueTailSparkles, 4),
            Cue(new TourianStatueProjectileCue.MoveDown(Pixels: 4)),
            Show(EnemyProjectileFrameId.TourianStatueTailDim, 4),
            Cue(new TourianStatueProjectileCue.MoveDown(Pixels: 2)),
            Show(EnemyProjectileFrameId.TourianStatueTailFaint, 4),
            Cue(new TourianStatueProjectileCue.Signal(K.Delete)),
        ],
        [P.Soul] =
        [
            Show(EnemyProjectileFrameId.TourianStatueSoulMouthClosed, 8),
            Show(EnemyProjectileFrameId.TourianStatueSoulMouthOpen, 8),
        ],
        [P.BaseDecoration] =
        [
            Show(EnemyProjectileFrameId.TourianStatueBaseDecoration, 128),
            Cue(new TourianStatueProjectileCue.Signal(K.FollowReveal)),
            Hold(EnemyProjectileFrameId.TourianStatueBaseDecoration),
        ],
        [P.Ridley] =
        [
            Hold(EnemyProjectileFrameId.TourianStatueRidley),
        ],
        [P.Phantoon] =
        [
            Hold(EnemyProjectileFrameId.TourianStatuePhantoon),
        ],
    });

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    private static AnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>.Unpaused Show(EnemyProjectileFrameId frame, int duration) => new AnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>.Frame(frame, duration);

    /// <summary>Shows nothing for <paramref name="duration"/> updates (#2558): the projectile is hidden until its next frame.</summary>
    private static AnimationHiddenBeat<EnemyProjectileFrameId, TourianStatueProjectileCue> Hide(int duration) =>
        new AnimationHiddenBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>(duration);

    /// <summary>Shows <paramref name="frame"/> for good (#2068): a statue and the base's decoration rest on their picture.</summary>
    private static AnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>.Unpaused Hold(EnemyProjectileFrameId frame) => new AnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>.HeldFrame(frame);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    private static AnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>.Unpaused Cue(TourianStatueProjectileCue cue) => new AnimationBeat<EnemyProjectileFrameId, TourianStatueProjectileCue>.Event(cue);
}
