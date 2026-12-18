namespace Rebirth.Values;

/// <summary>A box by its four edges.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EdgesData
{
    /// <summary>Its left edge.</summary>
    public int Left { get; set; }

    /// <summary>Its top edge.</summary>
    public int Top { get; set; }

    /// <summary>Its right edge.</summary>
    public int Right { get; set; }

    /// <summary>Its bottom edge.</summary>
    public int Bottom { get; set; }
}
