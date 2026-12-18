namespace Rebirth.Values;

/// <summary>What the data file of a ki hunter gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KiHunterValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How near across Samus must be, in pixels, for it to swoop.</summary>
    public int SwoopDistance { get; set; } = 96;

    /// <summary>How far below it Samus must be, in pixels, for it to swoop.</summary>
    public int SwoopLeastDepth { get; set; } = 32;

    /// <summary>How far it travels across each update on patrol, in pixels.</summary>
    public int PatrolSpeed { get; set; } = 1;

    /// <summary>How far above where it is placed its patrol bobs, in pixels.</summary>
    public int PatrolRise { get; set; } = 16;

    /// <summary>How tall its patrol's bobbing is, in pixels.</summary>
    public int PatrolDepth { get; set; } = 32;

    /// <summary>How much faster its swoop turns each update, in 256ths of an angle step.</summary>
    public int SwoopQuickening { get; set; } = 32;

    /// <summary>The most angle steps its swoop turns in an update.</summary>
    public int SwoopFastestTurn { get; set; } = 2;

    /// <summary>How many angle steps into its swoop it strikes.</summary>
    public int StrikeAfterSteps { get; set; } = 16;

    /// <summary>The downward speed it gains each update without wings, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.875;

    /// <summary>How far it travels across each update of a hop, in pixels.</summary>
    public int HopAcrossSpeed { get; set; } = 2;

    /// <summary>
    /// The upward speed its lowest hop starts with, in pixels; by chance one may start a pixel slower.
    /// </summary>
    public int HopUpSpeed { get; set; } = 8;

    /// <summary>How many updates it waits after landing before choosing what to do.</summary>
    public int LandingWait { get; set; } = 12;

    /// <summary>How many updates it waits after spitting before choosing what to do.</summary>
    public int SpitWait { get; set; } = 24;

    /// <summary>How near across Samus must be, in pixels, for it to spit rather than hop.</summary>
    public int SpitRange { get; set; } = 96;

    /// <summary>How far in front of its middle its acid leaves from, in pixels.</summary>
    public int SpitReach { get; set; } = 22;

    /// <summary>How far above its middle its acid leaves from, in pixels.</summary>
    public int SpitHeight { get; set; } = 16;

    /// <summary>The sound of each spit, by name: heard though the room has no place for the acid.</summary>
    public string SpitSound { get; set; } = "";

    /// <summary>The radius of the arcs its loose wings flutter down in, in pixels.</summary>
    public int WingArcRadius { get; set; } = 48;

    /// <summary>
    /// How far down the first arc of its loose wings is aimed, in pixels, which sets how fast they start.
    /// </summary>
    public int WingArcClimb { get; set; } = 32;

    /// <summary>How far along the curve its loose wings slow each update, in 256ths of a mark.</summary>
    public int WingArcStep { get; set; } = 384;

    /// <summary>Half the width of its loose wings, in pixels, for meeting the ground.</summary>
    public int WingHalfWidth { get; set; } = 10;

    /// <summary>Half the height of its loose wings, in pixels, for meeting the ground.</summary>
    public int WingHalfHeight { get; set; } = 10;

    /// <summary>The data file of the speed curve its loose wings turn by.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
}
