namespace Rebirth.Values;

/// <summary>The base of the statues.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class StatueBaseData
{
    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>Where it lies from the statue.</summary>
    public Point Offset { get; set; } = new();
}
