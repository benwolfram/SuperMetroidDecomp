using System.Collections.Frozen;

namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>
/// Where Kraid's fight plays and how long its stages last (#2216): his rise through the floor and the screen he holds
/// Samus on, where his parts sit on his body, his small form's lunge, his growth, his lints' and fingernails' paths, his
/// hurt flash, and his sinking death's sound, shake and drops.
/// </summary>
internal static partial class KraidArenaDefinitions
{
    /// <summary>The updates Kraid waits below the floor, with Samus held on the first screen, before he rises.</summary>
    internal const int RiseWaitUpdates = 300;

    /// <summary>Where Kraid's arm hangs from his body.</summary>
    internal static readonly Offset16<RoomPixels> ArmOffset = new(0, -44);

    /// <summary>Where Kraid's foot stands below his body.</summary>
    internal static readonly Offset16<RoomPixels> FootOffset = new(0, 100);

    /// <summary>
    /// The updates his small form's foot waits between lunges: from the end of the rise, and from each retreat's return.
    /// </summary>
    internal const int LungeDelayUpdates = 300;

    /// <summary>
    /// The updates each step of his hurt flash lasts (<see cref="KraidHurtFlashAnimations"/>), and the wait before its first,
    /// counting the hit's own update.
    /// </summary>
    internal const int HurtFlashStepUpdates = 2;

    /// <summary>
    /// The updates a fingernail waits before its first launch; once Kraid grows, each later fingernail waits this much
    /// longer than the one before.
    /// </summary>
    internal const int NailLaunchDelayUpdates = 64;

    /// <summary>How far below his arm a fingernail launches from his body's side.</summary>
    internal const int NailLaunchBelowArm = 128;

    /// <summary>The pixels a lint travels out of his body before it charges.</summary>
    internal const int LintEmergePixels = 32;

    /// <summary>The updates a lint charges, flashing, before it fires.</summary>
    internal const int LintChargeUpdates = 30;

    /// <summary>The X left of which a fired lint no longer touches Samus.</summary>
    internal const int LintIntangibleX = 56;

    /// <summary>The X left of which a fired lint is hidden and returns to his body.</summary>
    internal const int LintReturnX = 32;

    /// <summary>The updates a returned lint waits before it emerges again.</summary>
    internal const int LintReloadUpdates = 300;

    /// <summary>
    /// The heights at which Kraid's sinking body crumbles a platform block (#1889, #2300), and the block each crumbles; he
    /// crumbles nothing at any other height.
    /// </summary>
    internal static readonly FrozenDictionary<int, KraidSinkStep> SinkCrumbles = new Dictionary<int, KraidSinkStep>
    {
        [304] = KraidSinkStep.CrumbleLeftPlatformLeft,
        [328] = KraidSinkStep.CrumbleRightPlatformMiddle,
        [352] = KraidSinkStep.CrumbleRightPlatformLeft,
        [384] = KraidSinkStep.CrumbleLeftPlatformRight,
        [408] = KraidSinkStep.CrumbleLeftPlatformMiddle,
        [432] = KraidSinkStep.CrumbleRightPlatformRight,
    }.ToFrozenDictionary();

    /// <summary>Where his spit rock leaves his body: right of it and high up, at his mouth.</summary>
    internal static readonly Offset16<RoomPixels> SpitRockOffset = new(16, -96);

    /// <summary>The speed his spit rock rises at as it leaves his mouth.</summary>
    internal static readonly SignedEightEight SpitRockRise = SignedEightEight.FromPixels(-4);

    /// <summary>The updates of one step of his thinking delay.</summary>
    internal const int ThinkingDelayStepUpdates = 64;

    /// <summary>The drops Kraid's death scatters over his floor.</summary>
    internal const int DeathDropCount = 16;
}
