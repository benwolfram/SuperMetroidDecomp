namespace Rebirth.Values;

/// <summary>The haze over the title's floors.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleHazeData
{
    /// <summary>The data file of its look.</summary>
    public string Look { get; set; } = "";

    /// <summary>The floors it lies over.</summary>
    public List<HazeFloorData> Floors { get; set; } = [];
}
