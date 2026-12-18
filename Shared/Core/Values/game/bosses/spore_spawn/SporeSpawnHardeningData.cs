namespace Rebirth.Values;

/// <summary>One step of Spore Spawn's hardening.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SporeSpawnHardeningData
{
    /// <summary>The shade it is shown in.</summary>
    public string Shade { get; set; } = "";

    /// <summary>The colours of its body.</summary>
    public ColourChangeData Body { get; set; } = new();

    /// <summary>The colours of its stalk.</summary>
    public ColourChangeData Stalk { get; set; } = new();

    /// <summary>The colours of the room.</summary>
    public ColourChangeData Room { get; set; } = new();
}
