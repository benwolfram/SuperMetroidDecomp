namespace Rebirth.Values;

/// <summary>The sizes of Draygon's colliders facing each way, each by its name.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonFacingCollidersData
{
    /// <summary>Their sizes facing left.</summary>
    public Dictionary<string, Box> Left { get; set; } = [];

    /// <summary>Their sizes facing right.</summary>
    public Dictionary<string, Box> Right { get; set; } = [];
}
