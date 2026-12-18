namespace Rebirth.Values;

/// <summary>One stage of the breaking of Mother Brain's glass.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GlassStageData
{
    /// <summary>The patch shown at it.</summary>
    public string Patch { get; set; } = "";

    /// <summary>The cells of the glass it shows broken.</summary>
    public List<Point> Cells { get; set; } = [];

    /// <summary>How many hits it takes.</summary>
    public int Hits { get; set; }

    /// <summary>The shards that burst first at it; none when not given.</summary>
    public List<int>? First { get; set; }

    /// <summary>The shards that burst second at it; none when not given.</summary>
    public List<int>? Second { get; set; }
}
