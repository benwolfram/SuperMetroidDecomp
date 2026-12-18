namespace Rebirth.Values;

/// <summary>What the data file of a botwoon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BotwoonValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How many updates pass before it first moves.</summary>
    public int OpeningDelay { get; set; } = 256;

    /// <summary>How far down the room its floor is, in pixels: where its pieces land.</summary>
    public int FloorY { get; set; } = 200;

    /// <summary>How many updates pass between its death and its head falling.</summary>
    public int PreFallWait { get; set; } = 16;

    /// <summary>How many updates the wall takes to come down.</summary>
    public int WallUpdates { get; set; } = 192;

    /// <summary>How many things it drops as the wall comes down.</summary>
    public int WallDrops { get; set; } = 16;

    /// <summary>How far across the room the wall is, in pixels: where its explosions are.</summary>
    public int WallX { get; set; } = 232;

    /// <summary>The effect of an explosion, by the data file of its timeline.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The effect of an explosion on its wall as it falls.</summary>
    public string WallExplosionEffect { get; set; } = "";

    /// <summary>The effect of a puff of smoke.</summary>
    public string SmokeEffect { get; set; } = "";

    /// <summary>The sound of an explosion, by name.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>The data file of the speed curve its falls follow.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
    /// <summary>Its four holes: left, bottom, top, right.</summary>
    public List<Point> Holes { get; set; } = [];

    /// <summary>The paths it takes.</summary>
    public List<BotwoonPathData> Paths { get; set; } = [];

    /// <summary>The shades it is shown in below each health.</summary>
    public List<HealthShadeData> HealthShades { get; set; } = [];

    /// <summary>The crumbling of the wall it breaks out of.</summary>
    public PatchSequenceData WallCrumble { get; set; } = new();
}
