namespace Rebirth.Values;

/// <summary>A block of the room's tiles drawn over the water's drips.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DripBlockData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";
}
