namespace Rebirth.Values;

/// <summary>Spore Spawn's colours from a health down.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SporeSpawnShadeData
{
    /// <summary>The health they are shown from.</summary>
    public int Health { get; set; }

    /// <summary>The colours of its body.</summary>
    public ColourChangeData Body { get; set; } = new();

    /// <summary>The colours of its stalk.</summary>
    public ColourChangeData Stalk { get; set; } = new();
}
