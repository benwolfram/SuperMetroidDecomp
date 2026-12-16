namespace Rebirth.Values;

/// <summary>What the data file of a save station gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveStationValues : StationValues
{
    /// <summary>
    /// What it fills of the player's amounts before it asks to save, holding them while it does, each by its own step
    /// an update: the cartridge's station fills nothing and asks at once ($84:AFEE). With any given it asks on the
    /// first update that finds them all full, and the save written on a yes keeps them full.
    /// </summary>
    public List<SaveRefillData> FillsBeforeAsking { get; set; } = [];
}
