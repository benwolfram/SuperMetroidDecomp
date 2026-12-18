namespace Rebirth.Values;

/// <summary>The flash of Mother Brain's room as she seems to die.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainFlashData
{
    /// <summary>The images of the flash.</summary>
    public List<ColourChangeData> Images { get; set; } = [];

    /// <summary>How many updates each image lasts.</summary>
    public int ImageUpdates { get; set; }

    /// <summary>The room's colours grey.</summary>
    public ColourChangeData Grey { get; set; } = new();
}
