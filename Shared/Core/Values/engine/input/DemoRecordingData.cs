namespace Rebirth.Values;

/// <summary>A recorded demo: the room it is played in, and what is held through it.</summary>
[Rebirth.Json.JsonSerializable]
public partial class DemoRecordingData
{
    /// <summary>The room it is played in.</summary>
    public string Room { get; set; } = "";

    /// <summary>The way into the room it begins at.</summary>
    public string EntryPoint { get; set; } = "";

    /// <summary>Its stretches, in order.</summary>
    public List<DemoStretchData> Inputs { get; set; } = [];

    /// <summary>How it ends: "holding" its last stretch, or "stopping"; stopping when not given.</summary>
    public string? Ends { get; set; }
}
