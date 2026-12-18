namespace Rebirth.Values;

/// <summary>How the map's first reveal opens from the middle of the screen.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapEntryData
{
    /// <summary>How many updates the screen is black first.</summary>
    public int BlackUpdates { get; set; }

    /// <summary>The left edge it opens from.</summary>
    public int Left { get; set; }

    /// <summary>The right edge it opens from.</summary>
    public int Right { get; set; }

    /// <summary>The top edge it opens from.</summary>
    public int Top { get; set; }

    /// <summary>How far it opens each step.</summary>
    public int Speed { get; set; }
}
