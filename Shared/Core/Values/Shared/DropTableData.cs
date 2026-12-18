namespace Rebirth.Values;

/// <summary>What something leaves behind when it is destroyed: the chance of each pickup, and of nothing.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DropTableData
{
    /// <summary>What every chance is out of; the sum of the chances when not given.</summary>
    public int? OutOf { get; set; }

    /// <summary>The chance of nothing.</summary>
    public int? Nothing { get; set; }

    /// <summary>The minor pickups, which share out what the offered major ones leave.</summary>
    public Dictionary<string, int>? Minor { get; set; }

    /// <summary>The major pickups, which keep exactly the chances given them.</summary>
    public Dictionary<string, int>? Major { get; set; }

    /// <summary>The need the table follows; none when it follows none.</summary>
    public DropNeedData? Need { get; set; }
}
