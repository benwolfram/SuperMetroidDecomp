namespace Rebirth.Values;

/// <summary>What the data file of a draygon goop gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonGoopValues
{
    /// <summary>How near Samus it must come across, in pixels, to stick.</summary>
    public int ReachAcross { get; set; } = 16;

    /// <summary>How near Samus it must come up or down, in pixels, to stick.</summary>
    public int ReachDown { get; set; } = 20;

    /// <summary>The most that can be stuck to her at once; one more does not stick.</summary>
    public int MostStuck { get; set; } = 5;

    /// <summary>How many updates one stays stuck.</summary>
    public int StuckUpdates { get; set; } = 256;

    /// <summary>How far below her middle the first stuck one sits, in pixels; it may be above.</summary>
    public int StackTop { get; set; } = -12;

    /// <summary>How far below the one before each stuck one sits, in pixels.</summary>
    public int StackSpacing { get; set; } = 4;

    /// <summary>The size of the chamber, in pixels each way; one that flies out of it is gone.</summary>
    public int ChamberSize { get; set; } = 512;

    /// <summary>The timeline of one stuck to her.</summary>
    public string StuckTimeline { get; set; } = "";
}
