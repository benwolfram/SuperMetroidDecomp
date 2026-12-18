namespace Rebirth.Values;

/// <summary>A place or an offset in whole pixels: across, rightward, and down.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class Point
{
    /// <summary>How far across, rightward.</summary>
    public int X { get; set; }

    /// <summary>How far down.</summary>
    public int Y { get; set; }
}
