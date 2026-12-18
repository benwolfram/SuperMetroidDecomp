namespace Rebirth.Values;

/// <summary>A stretch of a recorded demo: what is held through it, and for how long.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DemoStretchData
{
    /// <summary>The actions held through it.</summary>
    public List<string> Held { get; set; } = [];

    /// <summary>The actions pressed as it begins.</summary>
    public List<string>? Pressed { get; set; }

    /// <summary>How many updates it lasts.</summary>
    public int Updates { get; set; }
}
