namespace Rebirth.Values;

/// <summary>A timed sequence of pictures and cues, as a data file writes it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TimelineData
{
    /// <summary>The steps, in order.</summary>
    public List<TimelineStepData> Steps { get; set; } = [];

    /// <summary>The step played after the last one; none when the timeline ends there.</summary>
    public int? LoopsTo { get; set; }

    /// <summary>
    /// Where the top-left corner of each picture lies from the place of the thing shown; none for where the thing puts
    /// them.
    /// </summary>
    public Point? Offset { get; set; }
}
