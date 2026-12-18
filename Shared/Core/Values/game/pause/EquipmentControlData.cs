namespace Rebirth.Values;

/// <summary>A control of the equipment page: a piece of equipment it switches.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EquipmentControlData : PlaceData
{
    /// <summary>The side of the page it lies on.</summary>
    public string Side { get; set; } = "";

    /// <summary>Whether it is a beam, which the hyper beam closes.</summary>
    public bool Beam { get; set; }

    /// <summary>The column it is in.</summary>
    public string Group { get; set; } = "";

    /// <summary>Its picture switched on.</summary>
    public string On { get; set; } = "";

    /// <summary>The words written over it switched on, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> OnWords { get; set; } = [];

    /// <summary>Its picture switched off.</summary>
    public string Off { get; set; } = "";

    /// <summary>The words written over it switched off, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> OffWords { get; set; } = [];

    /// <summary>Where the selector rests on it.</summary>
    public PlaceData Selector { get; set; } = new();
}
