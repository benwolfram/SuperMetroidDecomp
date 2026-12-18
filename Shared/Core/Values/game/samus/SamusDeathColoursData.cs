namespace Rebirth.Values;

/// <summary>The colourings Samus shows as she dies.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusDeathColoursData
{
    /// <summary>The colourings of each suit, in turn, by the suit.</summary>
    public Dictionary<string, List<string>> Suits { get; set; } = [];

    /// <summary>The colourings of her without her suit, in turn.</summary>
    public List<string> Suitless { get; set; } = [];

    /// <summary>The colourings of the whiteout, in turn.</summary>
    public List<string> Whiteout { get; set; } = [];
}
