namespace Rebirth.Values;

/// <summary>A special setting's toggle, as it shows on and off.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionToggleData
{
    /// <summary>Its words with it on, the choice set lit.</summary>
    public List<PlacedWordsData> On { get; set; } = [];

    /// <summary>Its words with it off, the choice set lit.</summary>
    public List<PlacedWordsData> Off { get; set; } = [];
}
