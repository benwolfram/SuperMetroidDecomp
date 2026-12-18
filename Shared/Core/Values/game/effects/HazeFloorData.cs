namespace Rebirth.Values;

/// <summary>A floor a haze lies over.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HazeFloorData
{
    /// <summary>Its left end.</summary>
    public int Left { get; set; }

    /// <summary>Its right end.</summary>
    public int Right { get; set; }

    /// <summary>Its height.</summary>
    public int Y { get; set; }
}
