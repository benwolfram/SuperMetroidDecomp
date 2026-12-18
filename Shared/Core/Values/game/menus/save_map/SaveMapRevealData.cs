namespace Rebirth.Values;

/// <summary>How the window onto an area's map opens from its label, its edges in 65536ths of a pixel.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapRevealData
{
    /// <summary>How many updates it opens for.</summary>
    public int Updates { get; set; }

    /// <summary>How far its left edge moves.</summary>
    public int Left { get; set; }

    /// <summary>How far its right edge moves.</summary>
    public int Right { get; set; }

    /// <summary>How far its top edge moves.</summary>
    public int Top { get; set; }

    /// <summary>How far its bottom edge moves.</summary>
    public int Bottom { get; set; }
}
