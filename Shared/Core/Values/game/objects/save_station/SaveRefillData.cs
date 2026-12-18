namespace Rebirth.Values;

/// <summary>One amount a save station fills before it asks to save, and by how much an update.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveRefillData
{
    /// <summary>The amount it fills, by its name in the inventory: "energy", "reserve_energy", "missiles" and so
    /// on.</summary>
    public string Amount { get; set; } = "";

    /// <summary>How much of it is filled on each update, no further than full; more than none.</summary>
    public int EachUpdate { get; set; }
}
