namespace Rebirth.Values;

/// <summary>A kind of tile a layout's letter stands for.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TileData
{
    /// <summary>What kind of tile it is.</summary>
    public TileKind Kind { get; set; }

    /// <summary>Its picture.</summary>
    public string? Picture { get; set; }

    /// <summary>For a slope, how many pixels are solid in each column of its width.</summary>
    public List<int>? Solid { get; set; }

    /// <summary>For a slope, the edge its solid columns are measured from; the bottom when not given.</summary>
    public SlopeAnchor? From { get; set; }

    /// <summary>For a slope, the 256ths of a move along it that get through; all when not given.</summary>
    public int? Share { get; set; }

    /// <summary>For a slope that holds things up by their middle, "middle".</summary>
    public string? Holds { get; set; }

    /// <summary>For a slope, the pixels of each step its shape is cut in; 1 when not given.</summary>
    public int? Step { get; set; }

    /// <summary>For a block, the data file of its kind.</summary>
    public string? Block { get; set; }

    /// <summary>For a block, how many tiles wide it is; 1 when not given.</summary>
    public int? Width { get; set; }

    /// <summary>For a block, how many tiles tall it is; 1 when not given.</summary>
    public int? Height { get; set; }

    /// <summary>For a tile that moves as it is looked at, its pictures in turn.</summary>
    public List<string>? Pictures { get; set; }

    /// <summary>For a tile that moves as it is looked at, how many updates each picture shows.</summary>
    public int? Updates { get; set; }

    /// <summary>Whether its glow lights the room about it.</summary>
    public bool? Lights { get; set; }

    /// <summary>Its picture to a revealing ability.</summary>
    public string? Seen { get; set; }

    /// <summary>For an open tile that continues another, its two steps, across and down, to that tile.</summary>
    public List<int>? Continues { get; set; }
}
