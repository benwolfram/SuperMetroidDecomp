namespace Rebirth.Values;

/// <summary>A pair of places across, left and right.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SidesData
{
    /// <summary>The left.</summary>
    public int Left { get; set; }

    /// <summary>The right.</summary>
    public int Right { get; set; }
}
