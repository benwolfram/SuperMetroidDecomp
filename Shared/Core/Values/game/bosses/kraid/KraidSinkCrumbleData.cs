namespace Rebirth.Values;

/// <summary>A crumbling of the floor as Kraid sinks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidSinkCrumbleData
{
    /// <summary>The height it is made at.</summary>
    public int Y { get; set; }

    /// <summary>Where it lies across.</summary>
    public int X { get; set; }

    /// <summary>The crumbling.</summary>
    public PatchSequenceData Crumble { get; set; } = new();
}
