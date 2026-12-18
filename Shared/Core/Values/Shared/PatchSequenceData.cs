namespace Rebirth.Values;

/// <summary>A change to a room's terrain made in steps.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PatchSequenceData
{
    /// <summary>Its steps, in order; at least one.</summary>
    public List<PatchStepData> Steps { get; set; } = [];

    /// <summary>How many updates pass before its first step; none when not given.</summary>
    public int? Delay { get; set; }
}
