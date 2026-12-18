namespace Rebirth.Values;

/// <summary>Kraid's spit.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidSpitData
{
    /// <summary>How far across it leaves him.</summary>
    public int X { get; set; }

    /// <summary>How far down it leaves him.</summary>
    public int Y { get; set; }

    /// <summary>Its speed up.</summary>
    public Pixels Rise { get; set; }

    /// <summary>The eight speeds across its roll of eight picks from.</summary>
    public List<Pixels> Speeds { get; set; } = [];
}
