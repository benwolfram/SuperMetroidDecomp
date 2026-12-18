namespace Rebirth.Values;

/// <summary>What a piece of equipment adds to a weapon's hit.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WeaponPropertyData
{
    /// <summary>The equipment.</summary>
    public string Equipment { get; set; } = "";

    /// <summary>The kinds of hit it adds.</summary>
    public List<string>? Kinds { get; set; }

    /// <summary>The damage it adds.</summary>
    public int? Damage { get; set; }
}
