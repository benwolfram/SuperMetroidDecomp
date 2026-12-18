namespace Rebirth.Values;

/// <summary>Kraid's colours from a health down.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidShadeData
{
    /// <summary>The health they are shown from.</summary>
    public int Health { get; set; }

    /// <summary>The colours of his body.</summary>
    public ColourChangeData Body { get; set; } = new();

    /// <summary>The colours of his parts.</summary>
    public ColourChangeData Parts { get; set; } = new();

    /// <summary>The colours of his eyes.</summary>
    public List<string> Eyes { get; set; } = [];
}
