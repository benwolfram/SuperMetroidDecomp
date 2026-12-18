namespace Rebirth.Values;

/// <summary>The colours of Kraid's eyes.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidEyeColoursData
{
    /// <summary>The colours of his eyes as pictured, each six hexadecimal digits.</summary>
    public List<string> Pictured { get; set; } = [];

    /// <summary>The colours of his eyes hurt.</summary>
    public List<string> Hurt { get; set; } = [];

    /// <summary>The steps of a channel of colour, from the darkest to the brightest.</summary>
    public List<int> Steps { get; set; } = [];
}
