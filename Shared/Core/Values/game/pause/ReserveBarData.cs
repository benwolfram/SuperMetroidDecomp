namespace Rebirth.Values;

/// <summary>The bar of Samus's reserve tanks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReserveBarData
{
    /// <summary>A full tank.</summary>
    public string Full { get; set; } = "";

    /// <summary>The cap after the last tank.</summary>
    public string EndCap { get; set; } = "";

    /// <summary>A tank filled by each step.</summary>
    public List<string> Fills { get; set; } = [];

    /// <summary>The place of each tank.</summary>
    public List<PlaceData> Places { get; set; } = [];

    /// <summary>The energy a tank holds.</summary>
    public int EnergyPerTank { get; set; }

    /// <summary>The energy of a step of a tank.</summary>
    public int EnergyPerStep { get; set; }

    /// <summary>The steps below which a part-filled tank flickers.</summary>
    public int FlickerBelowSteps { get; set; }

    /// <summary>How many updates each flicker lasts.</summary>
    public int FlickerUpdates { get; set; }
}
