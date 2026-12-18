namespace Rebirth.Values;

/// <summary>The roll of Samus's ball.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BallRollData
{
    /// <summary>The look it rolls in.</summary>
    public string Look { get; set; } = "";

    /// <summary>Its radius.</summary>
    public int Radius { get; set; }
}
