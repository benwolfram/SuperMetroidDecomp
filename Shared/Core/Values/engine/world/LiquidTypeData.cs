namespace Rebirth.Values;

/// <summary>A kind of liquid: how it slows and harms, and how it is drawn.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class LiquidTypeData
{
    /// <summary>Its name.</summary>
    public string Name { get; set; } = "";

    /// <summary>What speed in it is multiplied by; 1 when not given.</summary>
    public int? SpeedTimes { get; set; }

    /// <summary>What speed in it is divided by; 1 when not given.</summary>
    public int? SpeedOver { get; set; }

    /// <summary>The equipment that cancels its slowing.</summary>
    public List<string>? SlowingCancelledBy { get; set; }

    /// <summary>The damage it does each update, in hundredths.</summary>
    public int? DamageHundredths { get; set; }

    /// <summary>The equipment that cancels its damage.</summary>
    public List<string>? DamageCancelledBy { get; set; }

    /// <summary>Its surface.</summary>
    public TimelineData? Surface { get; set; }

    /// <summary>Its body.</summary>
    public TimelineData? Body { get; set; }

    /// <summary>How it is blended; mixed when not given.</summary>
    public OverlayBlend? Blend { get; set; }

    /// <summary>How far it drifts each update.</summary>
    public Pixels? Drift { get; set; }

    /// <summary>The effect of a splash into it.</summary>
    public string? Splash { get; set; }

    /// <summary>The sound of a splash into it.</summary>
    public string? SplashSound { get; set; }

    /// <summary>The sound of a splash out of it.</summary>
    public string? SplashOutSound { get; set; }
}
