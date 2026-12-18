namespace Rebirth.Values;

/// <summary>Samus's last words: the share of items found, her sign-off, the figures and the subtitle.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class LastWordsData
{
    /// <summary>The share of items found.</summary>
    public LastWordsLineData EndingItemPercentage { get; set; } = new();

    /// <summary>Her sign-off.</summary>
    public LastWordsLineData EndingFinalMessage { get; set; } = new();

    /// <summary>The figures of the share.</summary>
    public PlacedFontData Percentage { get; set; } = new();

    /// <summary>The Japanese subtitle.</summary>
    public EndingSubtitleData JapaneseSubtitle { get; set; } = new();
}
