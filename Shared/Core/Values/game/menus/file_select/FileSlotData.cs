namespace Rebirth.Values;

/// <summary>Where a saved game's fields lie on a page of the choice of saved game.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FileSlotData
{
    /// <summary>The word for energy.</summary>
    public PlaceData Energy { get; set; } = new();

    /// <summary>The energy's digits.</summary>
    public PlaceData Health { get; set; } = new();

    /// <summary>The mark of an empty saved game.</summary>
    public PlaceData NoData { get; set; } = new();

    /// <summary>The play time.</summary>
    public PlaceData Time { get; set; } = new();

    /// <summary>Where the cursor rests on it.</summary>
    public PlaceData Cursor { get; set; } = new();

    /// <summary>Where its helmet stands, on the main page.</summary>
    public PlaceData? Helmet { get; set; }
}
