namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// How long Mother Brain's waits last through her fake death, her rise, her second phase's laser and her finishing Samus
/// off (#2311): each is the updates it lasts, its last being the update it runs out on (<see cref="BossCountdown.LastFor"/>).
/// </summary>
internal static partial class MotherBrainWaitDefinitions
{
    /// <summary>The updates each step of her fake death's fade to grey lasts.</summary>
    internal const int FakeDeathGreyStepUpdates = 9;

    /// <summary>The updates each step of her colours' return from grey lasts, once she has risen.</summary>
    internal const int FromGreyStepUpdates = 5;
}
