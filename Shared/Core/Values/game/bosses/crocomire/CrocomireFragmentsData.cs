namespace Rebirth.Values;

/// <summary>The fragments of the bridge Crocomire breaks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireFragmentsData
{
    /// <summary>The height they fall from.</summary>
    public int Y { get; set; }

    /// <summary>The slowest of their falls.</summary>
    public Pixels SlowestFall { get; set; }

    /// <summary>Where each lies across.</summary>
    public List<int> Xs { get; set; } = [];
}
