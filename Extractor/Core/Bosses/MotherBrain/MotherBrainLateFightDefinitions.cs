namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The waits, reaches and limits of Mother Brain's late fight (#2254): her rainbow beam, her revival and the Baby's last
/// attacks, her third phase's walks and recoils, and her third-phase death through the escape's start. Each wait is the
/// updates it lasts, its last being the update it runs out on (#2311).
/// </summary>
internal static partial class MotherBrainLateFightDefinitions
{
    /// <summary>The energy at or above which Samus can stand as the rainbow beam takes her.</summary>
    internal const int SamusStandsInBeamHealth = 700;

    /// <summary>The energy below which Samus, after a rainbow beam, is finished off.</summary>
    internal const int FinishOffSamusHealth = 400;

    /// <summary>The updates each step of her dying body's fade lasts.</summary>
    internal const int BodyFadeStepUpdates = 17;

    /// <summary>The updates before the escape's subtitle or text starts.</summary>
    internal const int EscapeTextDelayUpdates = 33;
}
