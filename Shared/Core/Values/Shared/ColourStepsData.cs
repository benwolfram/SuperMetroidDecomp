namespace Rebirth.Values;

/// <summary>A run of colours shown one step after another.</summary>
[Rebirth.Json.JsonSerializable]
public partial class ColourStepsData
{
    /// <summary>The steps, in order; at least one.</summary>
    public List<ColourStepData> Steps { get; set; } = [];

    /// <summary>The step gone back to after the last; it stays on its last when not given.</summary>
    public int? LoopsTo { get; set; }
}
