namespace Rebirth.Values;

/// <summary>What the data file of a hud gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudValues
{
    /// <summary>
    /// The folder, within the assets tree, of the files of the areas' maps: one a file, named for its area.
    /// </summary>
    public string AreaFolder { get; set; } = "areas";
    /// <summary>Its template picture.</summary>
    public string Template { get; set; } = "";

    /// <summary>The pictures of its ten digits.</summary>
    public List<string> Digits { get; set; } = [];

    /// <summary>The pictures of the ten digits of ammunition.</summary>
    public List<string> AmmoDigits { get; set; } = [];

    /// <summary>The picture of a full energy tank.</summary>
    public string TankFull { get; set; } = "";

    /// <summary>The picture of an empty energy tank.</summary>
    public string TankEmpty { get; set; } = "";

    /// <summary>The places of the energy tanks.</summary>
    public List<Point> TankPlaces { get; set; } = [];

    /// <summary>Where the energy lies.</summary>
    public Point EnergyAt { get; set; } = new();

    /// <summary>The counters of each amount, by the amount.</summary>
    public Dictionary<string, HudCounterData> Counters { get; set; } = [];

    /// <summary>The counters of the most of each amount, by the amount.</summary>
    public Dictionary<string, HudCounterData> MaxCounters { get; set; } = [];

    /// <summary>The pictures of the ten digits of the most of an amount.</summary>
    public List<string> MaxDigits { get; set; } = [];

    /// <summary>The pictures of the ten digits of the most of an amount selected.</summary>
    public List<string> SelectedMaxDigits { get; set; } = [];

    /// <summary>Its icons, by what each selects.</summary>
    public Dictionary<string, HudIconData> Icons { get; set; } = [];

    /// <summary>Its mark of the reserve tanks' auto refill.</summary>
    public HudReserveData AutoReserve { get; set; } = new();

    /// <summary>Where the minimap lies.</summary>
    public Point MinimapAt { get; set; } = new();

    /// <summary>The picture behind the minimap.</summary>
    public string MinimapBacking { get; set; } = "";

    /// <summary>Its timer.</summary>
    public HudTimerData Timer { get; set; } = new();
}
