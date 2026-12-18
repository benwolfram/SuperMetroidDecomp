namespace Rebirth.Values;

/// <summary>A box in whole pixels: its top-left corner from a thing's place, and its size.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class Box
{
    /// <summary>How far its left edge lies across from the thing's place.</summary>
    public int Left { get; set; }

    /// <summary>How far its top edge lies down from the thing's place.</summary>
    public int Top { get; set; }

    /// <summary>How wide it is.</summary>
    public int Width { get; set; }

    /// <summary>How tall it is.</summary>
    public int Height { get; set; }
}
