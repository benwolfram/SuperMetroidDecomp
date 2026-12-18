namespace Rebirth.Values;

/// <summary>Ridley's colours as he shows himself.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyColoursData
{
    /// <summary>His colours hidden.</summary>
    public ColourChangeData Hidden { get; set; } = new();

    /// <summary>His eyes' colours at each step of their showing.</summary>
    public List<ColourChangeData> Eyes { get; set; } = [];

    /// <summary>His body's colours at each step of its showing but the last.</summary>
    public List<ColourChangeData> Body { get; set; } = [];

    /// <summary>His own colours aboard Ceres.</summary>
    public ColourChangeData? Own { get; set; }
}
