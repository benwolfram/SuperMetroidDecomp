namespace Rebirth.Values;

/// <summary>Where the visor's mark about the item selected lies on the strip.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudMarkerData
{
    /// <summary>Its top row.</summary>
    public int Top { get; set; }

    /// <summary>Its bottom row about an item with no count.</summary>
    public int Bottom { get; set; }

    /// <summary>Its bottom row about an item with a count under it.</summary>
    public int CountedBottom { get; set; }
}
