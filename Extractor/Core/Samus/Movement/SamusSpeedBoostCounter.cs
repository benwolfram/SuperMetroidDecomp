namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's Speed Booster progress (#1470): the boost stage, zero through <see cref="FullStage"/>, and the countdown of
/// runs, one per run the running animation completes, to the next stage. How a run counted off an empty countdown takes
/// the boost down a stage is <c>BoostRestartAfterEcho</c>'s.
/// </summary>
public readonly partial record struct SamusSpeedBoostCounter
{
    /// <summary>The full boost stage: active boosting for blocks, contact and the echo, and enough to store a shinespark.</summary>
    internal const int FullStage = 4;

    /// <summary>The authored boost stages, zero through <see cref="FullStage"/>.</summary>
    public const int AuthoredStages = FullStage + 1;

    /// <summary>The boost stage, zero through <see cref="FullStage"/>.</summary>
    public int Stage { get; }

    /// <summary>Runs the running animation completes before the next stage.</summary>
    internal int Countdown { get; }
}
