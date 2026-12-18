namespace Rebirth.Values;

/// <summary>A step of a plant's chewing.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PlantChewData
{
    /// <summary>The patch it shows.</summary>
    public string Look { get; set; } = "";

    /// <summary>How many updates it shows for.</summary>
    public int Updates { get; set; }

    /// <summary>Whether it hurts her.</summary>
    public bool Bites { get; set; }

    /// <summary>Whether the chewing is heard.</summary>
    public bool Sound { get; set; }
}
