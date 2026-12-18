namespace Rebirth.Values;

/// <summary>A flashback of the opening: a recording, and what Samus has as it plays.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FlashbackDemoData : DemoRecordingData
{
    /// <summary>The equipment she has.</summary>
    public List<string>? Equipment { get; set; }

    /// <summary>What she holds of each amount, by the amount.</summary>
    public Dictionary<string, int>? Amounts { get; set; }

    /// <summary>What she has selected.</summary>
    public string? Selected { get; set; }
}
