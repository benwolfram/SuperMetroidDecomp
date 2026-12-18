namespace Rebirth.Values;

/// <summary>What the data file of a spark gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SparkValues : EnemyValues
{
    /// <summary>How many more updates a spell of being off lasts than one of being on.</summary>
    public int ExtraOffUpdates { get; set; } = 8;

    /// <summary>How far below itself it lets a falling spark go, in pixels.</summary>
    public int DripBelow { get; set; } = 8;
    /// <summary>The drifts across of its sparks; none when not given.</summary>
    public List<Pixels>? SparkDrifts { get; set; }
}
