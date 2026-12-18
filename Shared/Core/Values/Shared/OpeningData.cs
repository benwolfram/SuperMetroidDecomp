namespace Rebirth.Values;

/// <summary>The opening a map shows through.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OpeningData
{
    /// <summary>How far across it lies from the frame's corner.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies from the frame's corner.</summary>
    public int Y { get; set; }

    /// <summary>Its width.</summary>
    public int Width { get; set; }

    /// <summary>Its height.</summary>
    public int Height { get; set; }
}
