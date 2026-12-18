namespace Rebirth.Values;

/// <summary>What the data file of a yard gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class YardValues : EnemyValues
{
    /// <summary>How far it crawls each update once it has been kicked, until it has touched Samus.</summary>
    public double AggressiveCrawlSpeed { get; set; } = 2.25;

    /// <summary>How far above it Samus may be, in pixels, and still make it hide by looking at it.</summary>
    public int HidingReachAbove { get; set; } = 96;

    /// <summary>
    /// How far beyond a crawling step it feels for what it clings to while it hides, in pixels; finding nothing, it
    /// falls.
    /// </summary>
    public int HidingProbeReach { get; set; } = 7;

    /// <summary>How far ahead of itself it feels for a corner, in pixels.</summary>
    public int TurnLookahead { get; set; } = 7;

    /// <summary>
    /// How many updates of plain crawling follow a turn before it feels ahead along a floor or ceiling again; until
    /// then it goes round a corner there without stopping.
    /// </summary>
    public int TurnRestUpdates { get; set; } = 16;

    /// <summary>
    /// The fastest it can be falling, in whole pixels an update, and still come to rest rather than bounce.
    /// </summary>
    public int LandingSpeedLimit { get; set; } = 3;

    /// <summary>The downward speed it gains each update in the air, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.125;

    /// <summary>The whole pixels an update its fall never reaches.</summary>
    public int FallSpeedLimit { get; set; } = 4;

    /// <summary>The speed across it loses each update in the air.</summary>
    public double AirDrag { get; set; } = 0.0625;

    /// <summary>The speed, across and upward, a shot knocks it into the air with, in whole pixels an update.</summary>
    public int ShotLaunchSpeed { get; set; } = 1;

    /// <summary>The sound of it being kicked or bouncing, by name.</summary>
    public string BounceSound { get; set; } = "";
    /// <summary>The shake of the room it falls with.</summary>
    public RoomShakeData FallsWithShake { get; set; } = new();

    /// <summary>
    /// The speed down a kick gives it, which is upward and so below nought, by the whole pixels of the camera's last
    /// measure of Samus's movement across; at least one.
    /// </summary>
    public List<Pixels> KickSpeeds { get; set; } = [];
}
