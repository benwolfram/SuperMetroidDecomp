namespace Rebirth.Values;

/// <summary>One rumble of Crocomire's.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireRumbleData
{
    /// <summary>Where it returns to.</summary>
    public int Return { get; set; }

    /// <summary>Its extreme.</summary>
    public int Extreme { get; set; }

    /// <summary>How many times it repeats.</summary>
    public int Repeats { get; set; }

    /// <summary>Its speed.</summary>
    public int Speed { get; set; }
}
