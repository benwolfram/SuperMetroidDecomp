namespace Rebirth.Values;

/// <summary>A rock of the ceiling that crumbles as Kraid rises.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidRockData
{
    /// <summary>Where it lies across.</summary>
    public int X { get; set; }

    /// <summary>Its crumbling.</summary>
    public PatchSequenceData Crumble { get; set; } = new();

    /// <summary>The crumblings made with it; none when not given.</summary>
    public List<PatchSequenceData>? Also { get; set; }
}
