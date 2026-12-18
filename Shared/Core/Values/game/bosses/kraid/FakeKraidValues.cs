namespace Rebirth.Values;

/// <summary>What the data file of a fake kraid gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FakeKraidValues : EnemyValues
{
    /// <summary>How far each step carries it, in pixels.</summary>
    public int StepPixels { get; set; } = 4;

    /// <summary>How many things it scatters when killed.</summary>
    public int DeathDrops { get; set; } = 4;

    /// <summary>Its cry, by name.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>The sound of a spike flying, by name.</summary>
    public string SpikeSound { get; set; } = "";
}
