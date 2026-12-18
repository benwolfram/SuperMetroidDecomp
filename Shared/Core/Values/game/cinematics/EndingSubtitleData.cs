namespace Rebirth.Values;

/// <summary>The Japanese subtitle under Samus's last words, and the languages it shows in.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EndingSubtitleData
{
    /// <summary>Its words, each placed on the screen.</summary>
    public List<PlacedWordsData> Words { get; set; } = [];

    /// <summary>The languages it shows in.</summary>
    public List<string> Languages { get; set; } = [];
}
