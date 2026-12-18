namespace Rebirth.Values;

/// <summary>A warning's second wording: words, shown only in the languages that have one.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SecondWordingData
{
    /// <summary>The languages it is shown in.</summary>
    public List<string> Languages { get; set; } = [];

    /// <summary>Its words, each placed on the screen.</summary>
    public List<PlacedWordsData> Words { get; set; } = [];

    /// <summary>How many updates of the typing pass before it shows.</summary>
    public int? ShownAfter { get; set; }
}
