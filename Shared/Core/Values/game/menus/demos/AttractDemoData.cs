namespace Rebirth.Values;

/// <summary>A demo the title plays: a recording, where it starts and what Samus and the game have.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AttractDemoData : DemoRecordingData
{
    /// <summary>Where and how Samus starts.</summary>
    public AttractStartData Start { get; set; } = new();

    /// <summary>Where the view starts.</summary>
    public PlaceData View { get; set; } = new();

    /// <summary>How many updates it plays.</summary>
    public int LastsUpdates { get; set; }

    /// <summary>The equipment Samus has.</summary>
    public List<string>? Equipment { get; set; }

    /// <summary>The equipment she has switched off.</summary>
    public List<string>? Off { get; set; }

    /// <summary>The capacity of each amount, by the amount.</summary>
    public Dictionary<string, int>? Capacities { get; set; }

    /// <summary>What she holds of each amount, by the amount.</summary>
    public Dictionary<string, int>? Amounts { get; set; }

    /// <summary>The screens whose scrolling it sets.</summary>
    public List<AttractScreenData>? Screens { get; set; }

    /// <summary>How long Kraid waits before rising, in place of his own wait.</summary>
    public int? KraidWaitsUpdates { get; set; }

    /// <summary>What has already happened.</summary>
    public List<string>? Facts { get; set; }
}
