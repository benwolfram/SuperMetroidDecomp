namespace Rebirth.Values;

/// <summary>A picture that fades in where it lies.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleFadingData : PlaceData
{
    /// <summary>The picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>The steps of colours it comes up by.</summary>
    public ColourStepsData Fade { get; set; } = new();
}
