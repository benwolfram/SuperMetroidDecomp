namespace Rebirth.Values;

/// <summary>What the data file of a covern gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CovernValues : EnemyValues
{
    /// <summary>How many updates it stays away between appearances.</summary>
    public int ReappearanceDelay { get; set; } = 120;

    /// <summary>How many more updates it stays away before its first appearance.</summary>
    public int FirstExtraDelay { get; set; } = 160;

    /// <summary>How many updates it bobs in view.</summary>
    public int VisibleUpdates { get; set; } = 120;

    /// <summary>How many updates Samus must stay within a pixel of one spot for it to appear on her.</summary>
    public int StillUpdates { get; set; } = 64;

    /// <summary>How many updates Samus must keep one course for it to appear ahead of her.</summary>
    public int SteadyCourseUpdates { get; set; } = 16;

    /// <summary>How far ahead of Samus it appears along each way she is moving, in pixels.</summary>
    public int LeadDistance { get; set; } = 64;

    /// <summary>The speed its bobbing starts with, as a number of pixels an update.</summary>
    public double BobStartSpeed { get; set; } = 1;

    /// <summary>The speed its bobbing gains each update, back toward where it appeared.</summary>
    public double BobQuickening { get; set; } = 0.09375;
    /// <summary>The steps of its flicker, in order.</summary>
    public List<CovernFlickerData> Flicker { get; set; } = [];

    /// <summary>Its colours while dark.</summary>
    public ColourChangeData Dark { get; set; } = [];

    /// <summary>The steps of its colours brightening.</summary>
    public List<ColourChangeData> Brightening { get; set; } = [];

    /// <summary>The steps of its colours materialising.</summary>
    public List<ColourChangeData> Materialising { get; set; } = [];

    /// <summary>The steps of its colours vanishing.</summary>
    public List<ColourChangeData> Vanishing { get; set; } = [];
}
