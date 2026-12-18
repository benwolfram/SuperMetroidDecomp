namespace Rebirth.Values;

/// <summary>What the data file of a walking pirate gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WalkingPirateValues : SpacePirateValues
{
    /// <summary>How far it walks each update to the left, as a number of pixels.</summary>
    public double WalkSpeedLeft { get; set; } = 0.2187652587890625;

    /// <summary>How far it walks each update to the right, as a number of pixels.</summary>
    public double WalkSpeedRight { get; set; } = 0.21875;

    /// <summary>How near Samus's height must be to its own, in pixels, for it to fire.</summary>
    public int FiringBand { get; set; } = 16;

    /// <summary>How near a shot must come, in pixels across and down, to make it flinch.</summary>
    public int FlinchReach { get; set; } = 32;

    /// <summary>How far ahead of itself it feels for floor walking left, in pixels.</summary>
    public int LedgeReachLeft { get; set; } = 17;

    /// <summary>How far ahead of itself it feels for floor walking right, in pixels.</summary>
    public int LedgeReachRight { get; set; } = 16;

    /// <summary>How far in front of its middle its lasers leave from, in pixels.</summary>
    public int MuzzleAhead { get; set; } = 24;
}
