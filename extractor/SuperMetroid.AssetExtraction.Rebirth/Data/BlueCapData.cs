namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>A blue door's cap in a layout: the block that answers a shot, and the side the cap faces.</summary>
internal sealed class BlueCapData
{
    /// <summary>The block's column.</summary>
    public int X { get; set; }

    /// <summary>The block's row.</summary>
    public int Y { get; set; }

    /// <summary>The side the cap faces.</summary>
    public string Way { get; set; } = "";
}
