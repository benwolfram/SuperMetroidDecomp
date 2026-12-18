namespace Rebirth.Values;

/// <summary>A room's terrain: its tiles, row by row, each a letter of its legend.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TerrainLayoutData
{
    /// <summary>The size of a tile, in pixels.</summary>
    public int TileSize { get; set; }

    /// <summary>The kind of tile each letter stands for.</summary>
    public Dictionary<string, TileData> Tiles { get; set; } = [];

    /// <summary>Its rows of tiles, each a letter a tile.</summary>
    public List<string> Rows { get; set; } = [];

    /// <summary>Its patches, each by its name.</summary>
    public Dictionary<string, TerrainPatchData>? Patches { get; set; }

    /// <summary>The colour behind it, as six hexadecimal digits.</summary>
    public string? Backdrop { get; set; }

    /// <summary>The tiles whose blocks are read halfway through.</summary>
    public List<HalfwayReadData>? Halfway { get; set; }

    /// <summary>Its graphics.</summary>
    public string? Graphics { get; set; }
}
