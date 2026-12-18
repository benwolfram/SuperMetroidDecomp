namespace Rebirth.Values;

/// <summary>One step of a run of colours.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ColourStepData
{
    /// <summary>How many updates it lasts; at least one.</summary>
    public int Updates { get; set; }

    /// <summary>The colours shown.</summary>
    public ColourChangeData Colours { get; set; } = new();

    /// <summary>The sound heard as it begins.</summary>
    public string? Sound { get; set; }
}
