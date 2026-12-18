namespace Rebirth.Values;

/// <summary>Where and how Samus starts a demo.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AttractStartData : PlaceData
{
    /// <summary>The way she faces: "left" or "right".</summary>
    public string Facing { get; set; } = "";

    /// <summary>What she starts as.</summary>
    public string As { get; set; } = "";
}
