namespace Rebirth.Values;

/// <summary>The fades of Kraid's backdrop.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidBackdropFadesData
{
    /// <summary>Its fade as he grows.</summary>
    public List<ColourChangeData> Growing { get; set; } = [];

    /// <summary>Its fade as he dies.</summary>
    public List<ColourChangeData> Dying { get; set; } = [];

    /// <summary>Its fade as he dies before he has grown.</summary>
    public List<ColourChangeData> DyingBeforeGrown { get; set; } = [];

    /// <summary>Its fade once he has sunk.</summary>
    public List<ColourChangeData> Sunk { get; set; } = [];
}
