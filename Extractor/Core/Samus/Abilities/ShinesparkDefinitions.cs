namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>Shared constants used by shinespark.</summary>
public static partial class ShinesparkDefinitions
{
    /// <summary>The shinespark end check's minimum energy to sustain a shinespark.</summary>
    public const int MinimumSustainingEnergy = 30;

    /// <summary>How long a stored shine lasts, in updates, before it fades unused.</summary>
    public const int StoredShineFrames = 180;

    /// <summary>The updates after a shine is stored at which its ready sound plays.</summary>
    public const int StoredShineSoundDelayFrames = 10;

    /// <summary>How long the windup holds Samus before she launches, in updates.</summary>
    public const int WindupFrames = 30;

    /// <summary>The acceleration a shinespark windup starts its upward motion with: seven pixels an update.</summary>
    internal static readonly SignedSixteenSixteen WindupInitialVerticalAcceleration = SignedSixteenSixteen.FromWholePixels(7);

    /// <summary>How long the shinesparking shade lasts from the windup's start if nothing renews it.</summary>
    public const int WindupShadeFrames = 60;

    /// <summary>How long the shinesparking shade outlasts each update that moves the spark or runs its crash.</summary>
    public const int SparkShadeFrames = 15;

    /// <summary>How long the shinesparking shade outlasts the crash's end: it fades on the next update.</summary>
    public const int FinishedShadeFrames = 1;

    /// <summary>How long the crash's echoes stay on Samus once its orbit has drawn in, in updates.</summary>
    public const int CrashHoldFrames = 30;

    /// <summary>The run speed the windup gives Samus, which the launch carries: eight pixels an update.</summary>
    public static readonly UnsignedSixteenSixteen WindupRunSpeed = UnsignedSixteenSixteen.FromWholePixels(8);

    /// <summary>The fastest a horizontal or diagonal spark runs: fifteen pixels an update, its fraction dropped there.</summary>
    public static readonly UnsignedSixteenSixteen MostRunSpeed = UnsignedSixteenSixteen.FromWholePixels(15);

    /// <summary>
    /// The most a vertical or diagonal spark rises in an update: fourteen whole pixels, its fraction kept; its speed keeps
    /// growing.
    /// </summary>
    public static readonly UnsignedSixteenSixteen MostRiseStep = UnsignedSixteenSixteen.FromWholePixels(14);

    /// <summary>The hurt-flash count a moving spark holds, past the flash's colours and its damage sound.</summary>
    public const int MovingSparkHurtFlashCount = 8;
}
