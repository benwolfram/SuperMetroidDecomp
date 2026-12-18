namespace Rebirth.Values;

/// <summary>A band of Ridley's health, or aboard Ceres of the hits he has taken.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyBandData
{
    /// <summary>Aboard Ceres, the hits taken from which the band holds.</summary>
    public int? Hits { get; set; }

    /// <summary>In Norfair, the health below which the band holds; it holds unhurt when not given.</summary>
    public int? Below { get; set; }

    /// <summary>In Norfair, the divisor of his hovering.</summary>
    public int? HoverDivisor { get; set; }

    /// <summary>In Norfair, the divisor of his grabbing.</summary>
    public int? GrabDivisor { get; set; }

    /// <summary>His colours in the band.</summary>
    public ColourChangeData Colours { get; set; } = new();

    /// <summary>In Norfair, his four pogo launches.</summary>
    public List<RidleyPogoData>? Pogo { get; set; }
}
