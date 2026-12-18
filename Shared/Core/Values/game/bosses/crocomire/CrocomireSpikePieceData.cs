namespace Rebirth.Values;

/// <summary>One piece of the spike wall Crocomire breaks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireSpikePieceData
{
    /// <summary>Its depth.</summary>
    public int Depth { get; set; }

    /// <summary>Its growth.</summary>
    public Pixels Growth { get; set; }

    /// <summary>The most it grows.</summary>
    public Pixels Most { get; set; }

    /// <summary>Its fastest.</summary>
    public int Fastest { get; set; }

    /// <summary>Its sound.</summary>
    public string Sound { get; set; } = "";
}
