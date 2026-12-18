namespace Rebirth.Values;

/// <summary>What the data file of a mother brain glass gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainGlassValues : EnemyValues
{
    /// <summary>How far below its place shards fly from, in pixels.</summary>
    public int ShardDrop { get; set; } = 32;

    /// <summary>The sound of a pane bursting, by name.</summary>
    public string ShatterSound { get; set; } = "";

    /// <summary>How many updates pass between the two throws of shards of one burst.</summary>
    public int BurstUpdates { get; set; } = 4;

    /// <summary>How many updates the shattered tank shows before the glass is gone for good.</summary>
    public int ShatterUpdates { get; set; } = 48;

    /// <summary>The terrain patch that is the tank with its glass gone.</summary>
    public string ShatteredPatch { get; set; } = "";

    /// <summary>How many arcs of the turn it has a shard's shot for.</summary>
    public int ShardArcs { get; set; } = 16;
    /// <summary>The stages of its breaking, in order; the last of them bursts.</summary>
    public List<GlassStageData> Stages { get; set; } = [];
}
