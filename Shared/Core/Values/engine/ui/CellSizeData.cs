namespace Rebirth.Values;

/// <summary>The size of a cell, in pixels.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CellSizeData
{
    /// <summary>Its width.</summary>
    public int Width { get; set; }

    /// <summary>Its height.</summary>
    public int Height { get; set; }
}
