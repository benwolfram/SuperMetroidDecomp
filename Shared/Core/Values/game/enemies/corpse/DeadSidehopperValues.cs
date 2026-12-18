namespace Rebirth.Values;

/// <summary>What the data file of a dead sidehopper gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DeadSidehopperValues : EnemyValues
{
    /// <summary>How many updates it pauses between hops.</summary>
    public int PauseUpdates { get; set; } = 65;

    /// <summary>How many updates each shade of its draining lasts.</summary>
    public int DrainStepUpdates { get; set; } = 8;

    /// <summary>How many rows of the husk there are to crumble: the height of its picture.</summary>
    public int Rows { get; set; } = 40;

    /// <summary>How many updates after Samus comes to rest against the husk that it starts to crumble.</summary>
    public int DisturbedUpdates { get; set; } = 16;

    /// <summary>The effect of the dust it crumbles into, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The sound of it crumbling, by name.</summary>
    public string DustSound { get; set; } = "";
    /// <summary>The steps of the colours of its drain, in order.</summary>
    public List<ColourChangeData> Drain { get; set; } = [];

    /// <summary>Its colours once drained.</summary>
    public ColourChangeData Drained { get; set; } = [];
}
