namespace Rebirth.Values;

/// <summary>How the weapon readout's meter shows a thing in use that needs no count: lit from one side or from its middle, over so many updates.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReadoutMeterData
{
    /// <summary>The meter lights from its left edge to its right, as the grapple beam's line runs out.</summary>
    public const string Left = "left";

    /// <summary>The meter lights from its middle out to both edges, as the X-ray scope's cone opens.</summary>
    public const string Middle = "middle";

    /// <summary>Where the meter lights from: "left" or "middle".</summary>
    public string From { get; set; } = "";

    /// <summary>How many updates of use it takes to light the whole meter.</summary>
    public int Updates { get; set; }
}
