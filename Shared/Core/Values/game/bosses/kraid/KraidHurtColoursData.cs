namespace Rebirth.Values;

/// <summary>Kraid's colours as he is hit in the mouth.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidHurtColoursData
{
    /// <summary>The colours of his body.</summary>
    public ColourChangeData Body { get; set; } = new();

    /// <summary>The colours of his parts.</summary>
    public ColourChangeData Parts { get; set; } = new();
}
