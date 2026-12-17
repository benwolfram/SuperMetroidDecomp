namespace Rebirth.Values;

/// <summary>Where a lettering's capitals stand in their cells, as an H's ink does: how far down they begin, and how tall they are.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CapitalsData
{
    /// <summary>How far down a cell its capitals begin.</summary>
    public int Top { get; set; }

    /// <summary>How tall its capitals are.</summary>
    public int Height { get; set; }
}
