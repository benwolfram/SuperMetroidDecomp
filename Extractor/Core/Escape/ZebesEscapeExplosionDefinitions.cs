using SuperMetroid.Core.Enemies.EffectActors;

namespace SuperMetroid.Core.Escape;

/// <summary>The Zebes escape's explosions: the ones a random draw names, and the kinds a draw that names none leaves to the explosion's place.</summary>
internal static partial class ZebesEscapeExplosionDefinitions
{
    /// <summary>A small explosion that makes no sound.</summary>
    internal static readonly ZebesEscapeExplosionDefinition SilentSmallExplosion =
        new(RoomEffectActorKind.SmallExplosion, null);

    /// <summary>A small dust cloud, which makes no sound.</summary>
    internal static readonly ZebesEscapeExplosionDefinition SmallDustCloud =
        new(RoomEffectActorKind.SmokePuff, null);

    /// <summary>A smoke cloud that makes no sound.</summary>
    internal static readonly ZebesEscapeExplosionDefinition SilentSmoke =
        new(RoomEffectActorKind.Smoke, null);

    /// <summary>A short big dust cloud, which makes no sound.</summary>
    internal static readonly ZebesEscapeExplosionDefinition ShortBigDustCloud =
        new(RoomEffectActorKind.ShortBigDustCloud, null);

    /// <summary>The kind an indoor explosion shows when its draw leaves the kind open: a small explosion.</summary>
    internal static readonly RoomEffectActorKind IndoorKindLeftOpen = SilentSmallExplosion.SpriteKind;

    /// <summary>
    /// The kinds an outdoor explosion shows when its draw leaves the kind open, by the column phase of the block it goes off
    /// over, the phases repeating every four columns: a small explosion, a small dust cloud, a smoke cloud and a short big
    /// dust cloud.
    /// </summary>
    internal static readonly RoomEffectActorKind[] OutdoorKindsLeftOpenByColumnPhase =
    [
        SilentSmallExplosion.SpriteKind,
        SmallDustCloud.SpriteKind,
        SilentSmoke.SpriteKind,
        ShortBigDustCloud.SpriteKind,
    ];
}
