namespace Rebirth.Values;

/// <summary>What the data file of a corpse gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CorpseValues : EnemyValues
{
    /// <summary>The timeline it lies in.</summary>
    [Rebirth.Json.JsonName("look")]
    public string LiesIn { get; set; } = "corpse";

    /// <summary>How many rows of it there are to crumble: the height of its picture.</summary>
    public int Rows { get; set; } = 16;

    /// <summary>How many updates after Samus comes to rest against it that it starts to crumble.</summary>
    public int DisturbedUpdates { get; set; } = 16;

    /// <summary>The effect of the dust it crumbles into, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The sound of it crumbling, by name.</summary>
    public string DustSound { get; set; } = "";
}
