namespace Rebirth.Values;

/// <summary>The bands of a banded backdrop, from the top down.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BackdropBandsData
{
    /// <summary>Its bands, from the top down.</summary>
    public List<BackdropBandData> Bands { get; set; } = [];

    /// <summary>The row its last band ends at.</summary>
    public int To { get; set; }
}
