namespace Rebirth.Values;

/// <summary>The words of a station's bar, by name.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudStationWordsData
{
    /// <summary>While it works.</summary>
    public string Working { get; set; } = "";

    /// <summary>Once it is done.</summary>
    public string Finished { get; set; } = "";
}
