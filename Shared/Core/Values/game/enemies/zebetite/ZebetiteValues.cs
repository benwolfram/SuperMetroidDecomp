namespace Rebirth.Values;

/// <summary>What the data file of a zebetite gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ZebetiteValues : EnemyValues
{
    /// <summary>How far above and below the middle the stubs of a pair sit, in pixels.</summary>
    public int PairOffset { get; set; } = 40;

    /// <summary>The effect of one falling, by the data file of its timeline.</summary>
    public string FallEffect { get; set; } = "";

    /// <summary>The sound of a shot striking it, by name.</summary>
    public string ShotSound { get; set; } = "";
    /// <summary>Its barriers.</summary>
    public List<ZebetiteBarrierData> Barriers { get; set; } = [];

    /// <summary>Its pictures at each health; at least one.</summary>
    public List<ZebetitePictureData> HealthPictures { get; set; } = [];

    /// <summary>The pictures of a pair at each health; at least one.</summary>
    public List<ZebetitePictureData> PairHealthPictures { get; set; } = [];
}
