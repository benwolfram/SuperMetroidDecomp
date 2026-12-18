namespace Rebirth.Values;

/// <summary>A change to a layout's tiles in one place.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TerrainPatchData
{
    /// <summary>The column of its corner.</summary>
    public int Column { get; set; }

    /// <summary>The row of its corner.</summary>
    public int Row { get; set; }

    /// <summary>Its rows of tiles, each a letter a tile.</summary>
    public List<string> Rows { get; set; } = [];
}
