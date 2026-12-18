namespace Rebirth.Values;

/// <summary>What each piece of a game's equipment lets the player do.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EquipmentListData
{
    /// <summary>Each piece of equipment, by its name.</summary>
    public Dictionary<string, EquipmentData> Equipment { get; set; } = [];
}
