namespace Rebirth.Values;

/// <summary>What the data file of a kzan gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KzanValues : EnemyValues
{
    /// <summary>How many updates it rests at the bottom.</summary>
    public int RiseWait { get; set; } = 64;

    /// <summary>How far it climbs each update, as a number of pixels.</summary>
    public double RiseSpeed { get; set; } = 0.5;

    /// <summary>The speed its drop gains each update.</summary>
    public double FallQuickening { get; set; } = 0.0625;

    /// <summary>The fastest it drops.</summary>
    public double FastestFall { get; set; } = 4;

    /// <summary>The sound of it reaching the bottom, by name.</summary>
    public string LandingSound { get; set; } = "";
}
