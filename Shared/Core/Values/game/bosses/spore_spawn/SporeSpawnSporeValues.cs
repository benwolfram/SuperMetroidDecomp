namespace Rebirth.Values;

/// <summary>What the data file of a spore spawn spore gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SporeSpawnSporeValues
{
    /// <summary>How far below where it started it is gone, in pixels.</summary>
    public int FallDistance { get; set; } = 248;

    /// <summary>The timeline of its burst when it is shot, by its data file.</summary>
    public string BurstTimeline { get; set; } = "";
    /// <summary>The steps of its drift, each how far it moves; at least one.</summary>
    public List<Point> Drift { get; set; } = [];
}
