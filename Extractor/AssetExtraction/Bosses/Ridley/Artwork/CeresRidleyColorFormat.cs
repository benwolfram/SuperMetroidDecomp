namespace SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

/// <summary>The shape of Ceres Ridley's and the Baby's colour tables.</summary>
public static partial class CeresRidleyColorFormat
{
    /// <summary>The colours Ceres Ridley's initialization loads: the door and Baby container colours and the Baby's initial colours.</summary>
    public const int StartColorCount = 32;

    /// <summary>The colours of one Baby shade, excluding the transparent colour zero.</summary>
    public const int BabyColorCount = 15;

    /// <summary>The eye shades, traversed from the last to the first and then held at the first.</summary>
    public const int EyeFadeShadeCount = 16;

    /// <summary>The eye colours of one eye-fade shade.</summary>
    public const int EyeFadeColorCount = 3;

    /// <summary>The body colours of one body-fade shade, leaving the eye colours alone.</summary>
    public const int BodyFadeColorCount = 11;

    /// <summary>The colours of one health band's damage shade.</summary>
    public const int HealthColorCount = 14;

    /// <summary>The self-destruct alarm's EMERGENCY-text steps, one at each alarm step, cycling.</summary>
    public const int AlarmStepCount = 16;

    /// <summary>The text colours of one alarm step, excluding the transparent colour.</summary>
    public const int AlarmColorCount = 3;

    /// <summary>The getaway backdrop's colours one to fifteen, extracted when Ridley's real retreat begins.</summary>
    public const int RetreatBgColorCount = 15;

    /// <summary>The retreat colours shared by the getaway's background and Ridley's sprite palette.</summary>
    public const int RetreatSharedColorCount = 8;

    /// <summary>The colours of one getaway zoom step, leaving colour zero alone.</summary>
    public const int GetawayZoomColorCount = 15;
}
