namespace Rebirth.Values;

/// <summary>What the data file of a mother brain baby gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainBabyValues : EnemyValues
{
    /// <summary>Its cry.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>The cry it gives now and then as it comes to Samus.</summary>
    public string RemorseCrySound { get; set; } = "";

    /// <summary>The sound of its death.</summary>
    public string DeathSound { get; set; } = "";

    /// <summary>The sound of the energy it gives Samus.</summary>
    public string HealSound { get; set; } = "";

    /// <summary>The sound of the blasts of its death.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>The effect of the dust it leaves as it lets go of Mother Brain.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the blasts of its death.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>How much of Mother Brain's rings it can take while it shields Samus.</summary>
    public int ShieldingHealth { get; set; } = 3200;
    /// <summary>Its colours as it comes and as it dies.</summary>
    public MotherBrainBabyColoursData Colours { get; set; } = new();
}
