namespace Rebirth.Values;

/// <summary>Where something of an eye door lies from it, facing each way.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EyeDoorSidesData
{
    /// <summary>Where it lies facing left.</summary>
    public Point Left { get; set; } = new();

    /// <summary>Where it lies facing right.</summary>
    public Point Right { get; set; } = new();
}
