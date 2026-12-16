namespace Rebirth.Values;

/// <summary>A piece of equipment: what it lets the player do.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EquipmentData
{
    /// <summary>Each ability it grants, by name, as true: a mod laid over the file adds one, or takes one away by giving it as false.</summary>
    public Dictionary<string, bool> Grants { get; set; } = [];
}
