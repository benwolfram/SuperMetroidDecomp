namespace Rebirth.Values;

/// <summary>What the data file of an intro mother brain gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class IntroMotherBrainValues : EnemyValues
{
    /// <summary>The effect of a ring, by the data file of its timeline.</summary>
    [Rebirth.Json.JsonName("ring")]
    public string RingEffect { get; set; } = "";

    /// <summary>The effect of a small blast.</summary>
    [Rebirth.Json.JsonName("small_explosion")]
    public string SmallExplosionEffect { get; set; } = "";

    /// <summary>The effect of a big blast.</summary>
    [Rebirth.Json.JsonName("big_explosion")]
    public string BigExplosionEffect { get; set; } = "";
}
