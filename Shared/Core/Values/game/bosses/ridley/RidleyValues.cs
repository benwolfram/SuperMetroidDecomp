namespace Rebirth.Values;

/// <summary>What the data file of a ridley gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyValues : EnemyValues
{
    /// <summary>
    /// How many hits drive it off; where play is not held to the cartridge's, <see cref="OwnPlayHitsTimes"/> as many kill it.
    /// </summary>
    public int HitsToDriveOff { get; set; } = 100;

    /// <summary>
    /// How many times the hits given here it takes where play is not held to the cartridge's: those that kill it, and those
    /// its bands' looks come at.
    /// </summary>
    public int OwnPlayHitsTimes { get; set; } = 1;

    /// <summary>Below this energy of Samus's it stops fighting and goes.</summary>
    public int SamusLowEnergy { get; set; } = 30;

    /// <summary>How many updates its opening roar holds it on the ground.</summary>
    public int RoarHoldUpdates { get; set; } = 253;

    /// <summary>How many updates each hit makes it flash.</summary>
    public int HitFlashUpdates { get; set; } = 13;

    /// <summary>The capsule's cry, by name.</summary>
    public string BabyCrySound { get; set; } = "";

    /// <summary>How many updates pass, once Samus is in the room, before its eyes show.</summary>
    public int RevealDelay { get; set; } = 171;

    /// <summary>How many steps its eyes, and then its body, take to come out of the dark.</summary>
    public int FadeSteps { get; set; } = 16;

    /// <summary>How many updates each step of its eyes' showing lasts.</summary>
    public int EyeFadeStepUpdates { get; set; } = 1;

    /// <summary>How many updates its eyes glow alone before the rest of it begins to show.</summary>
    public int EyeHoldUpdates { get; set; } = 48;

    /// <summary>How many updates each step of its body's showing lasts.</summary>
    public int BodyFadeStepUpdates { get; set; } = 2;

    /// <summary>
    /// The angle the first of its tail tip's pictures begins at, in 256ths of a turn from straight down toward the
    /// right.
    /// </summary>
    public int TailTipArcStart { get; set; } = -8;

    /// <summary>How many updates pass between its body showing and its roar.</summary>
    public int BeforeRoarUpdates { get; set; } = 5;

    /// <summary>The harm its tail's tip does.</summary>
    public int TailDamage { get; set; } = 120;

    /// <summary>Its roar, by name.</summary>
    public string RoarSound { get; set; } = "";

    /// <summary>How many updates the room takes to come out of the dark as it roars.</summary>
    public int ArenaRevealUpdates { get; set; } = 46;

    /// <summary>How many updates each step of the room's coming out of the dark shows.</summary>
    public int ArenaRevealStepUpdates { get; set; } = 3;

    /// <summary>Below this health it no longer waits for Samus to be low in the room to bounce.</summary>
    public int WoundedHealth { get; set; } = 14400;

    /// <summary>How many lunges it makes with its health gone before it dies without taking hold of her.</summary>
    public int DeathLunges { get; set; } = 10;

    /// <summary>The effect of dust where its tail strikes the floor, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of one of the blasts of its death.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>What a piece of it goes off as when it has lasted its time, by the data file of its timeline.</summary>
    public string PieceEndEffect { get; set; } = "";

    /// <summary>The sound of its tail striking the floor, by name.</summary>
    public string BounceSound { get; set; } = "";

    /// <summary>The sound of one of the blasts of its death.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>How many things it drops when it is gone.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>How far left of the view's corner the window in which it meets Samus begins, in pixels.</summary>
    public int TouchMarginAcross { get; set; } = 32;

    /// <summary>How far above the view's corner that window begins, in pixels.</summary>
    public int TouchMarginDown { get; set; } = 32;

    /// <summary>How wide that window is, in pixels.</summary>
    public int TouchWindowWidth { get; set; } = 320;

    /// <summary>How tall that window is, in pixels.</summary>
    public int TouchWindowHeight { get; set; } = 288;
    /// <summary>His wing pictures.</summary>
    public List<string> WingPictures { get; set; } = [];

    /// <summary>A picture for each link of his tail but the tip.</summary>
    public List<string> TailPictures { get; set; } = [];

    /// <summary>The pictures of his tail's tip.</summary>
    public List<string> TailTipPictures { get; set; } = [];

    /// <summary>The boxes of each of his poses, by the pose's picture.</summary>
    public Dictionary<string, List<Box>> PoseBoxes { get; set; } = [];

    /// <summary>The bounds of his flight, by their edges.</summary>
    public EdgesData FlightBounds { get; set; } = new();

    /// <summary>His colours as he shows himself.</summary>
    public RidleyColoursData Colours { get; set; } = new();

    /// <summary>The bands of his health, or aboard Ceres of the hits he has taken.</summary>
    public List<RidleyBandData> HealthBands { get; set; } = [];

    /// <summary>In Norfair, the colours of his arena.</summary>
    public RidleyArenaData? ArenaColours { get; set; }

    /// <summary>In Norfair, the motions of his arena's liquid.</summary>
    public LiquidMotionsData? Liquid { get; set; }

    /// <summary>Where his death's explosions are shown, from his place.</summary>
    public List<Point>? DeathExplosions { get; set; }

    /// <summary>The pieces of his breakup.</summary>
    public List<RidleyPieceData>? Breakup { get; set; }

    /// <summary>In Norfair, what his death scatters.</summary>
    public DropTableData? ScatteredDrops { get; set; }

    /// <summary>In Norfair, what the pieces of his breakup leave; nothing when not given.</summary>
    public DropTableData? PieceDrops { get; set; }

    /// <summary>In Norfair, where what his death leaves is scattered.</summary>
    public ScatterData? DropScatter { get; set; }
}
