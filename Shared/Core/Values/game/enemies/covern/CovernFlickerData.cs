namespace Rebirth.Values;

/// <summary>One step of a Covern's flicker.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CovernFlickerData
{
    /// <summary>How many updates it lasts.</summary>
    public int Updates { get; set; }

    /// <summary>Whether the Covern shows during it.</summary>
    public bool Shows { get; set; }
}
