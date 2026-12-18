namespace Rebirth.Values;

/// <summary>One step of a timeline: the picture shown, for how long, and the cues it gives.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TimelineStepData
{
    /// <summary>The picture shown, by its path; none when the thing shows nothing for the step.</summary>
    public string? Picture { get; set; }

    /// <summary>How many updates the step lasts.</summary>
    public int Updates { get; set; }

    /// <summary>The cues the step gives as it begins; none when it gives none.</summary>
    public List<string>? Cues { get; set; }

    /// <summary>
    /// Where the picture lies from the timeline's own offset, for a picture that moves about as the timeline plays.
    /// </summary>
    public Point? Offset { get; set; }
    /// <summary>The pictures of the parts of a thing drawn in parts, in place of one picture.</summary>
    public List<string>? Pictures { get; set; }
}
