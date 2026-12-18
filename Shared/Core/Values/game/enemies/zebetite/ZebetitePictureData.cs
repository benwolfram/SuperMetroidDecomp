namespace Rebirth.Values;

/// <summary>The picture of a Zebetite at a health.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ZebetitePictureData
{
    /// <summary>The health it is shown from.</summary>
    public int Health { get; set; }

    /// <summary>The picture.</summary>
    public string Picture { get; set; } = "";
}
