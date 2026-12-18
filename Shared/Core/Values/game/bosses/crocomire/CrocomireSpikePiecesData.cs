namespace Rebirth.Values;

/// <summary>The pieces of the spike wall Crocomire breaks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireSpikePiecesData
{
    /// <summary>Where the wall's top lies across.</summary>
    public int X { get; set; }

    /// <summary>Where the wall's top lies down.</summary>
    public int Y { get; set; }

    /// <summary>The speed the pieces are launched at.</summary>
    public Pixels LaunchSpeed { get; set; }

    /// <summary>The speed they gain falling, each update.</summary>
    public Pixels Gravity { get; set; }

    /// <summary>The height they land at.</summary>
    public int LandingY { get; set; }

    /// <summary>The pieces.</summary>
    public List<CrocomireSpikePieceData> Pieces { get; set; } = [];
}
