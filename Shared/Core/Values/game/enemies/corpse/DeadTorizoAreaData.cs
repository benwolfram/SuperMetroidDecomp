namespace Rebirth.Values;

/// <summary>An area of the dead Torizo that crumbles at a touch, by its edges from its place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DeadTorizoAreaData
{
    /// <summary>Its left edge.</summary>
    public int Left { get; set; }

    /// <summary>Its top edge.</summary>
    public int Top { get; set; }

    /// <summary>Its right edge.</summary>
    public int Right { get; set; }

    /// <summary>Its bottom edge.</summary>
    public int Bottom { get; set; }
}
