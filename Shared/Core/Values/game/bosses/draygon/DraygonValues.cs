namespace Rebirth.Values;

/// <summary>What the data file of a draygon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DraygonValues : EnemyValues
{
    /// <summary>How far down the room the line it swims along is, in pixels.</summary>
    public int SwimLineY { get; set; } = 384;

    /// <summary>
    /// How far across the room it turns back on the right, in pixels; a goop pass leaves the room there.
    /// </summary>
    public int RightSideDistance { get; set; } = 672;

    /// <summary>How many updates pass before its brood begins to dance.</summary>
    public int IntroUpdates { get; set; } = 256;

    /// <summary>How many updates its brood dances for before it first comes at Samus.</summary>
    public int IntroDanceUpdates { get; set; } = 1232;

    /// <summary>The speed its swoop gains each update to start with, as a number of pixels.</summary>
    public double SwoopQuickening { get; set; } = 0.09375;

    /// <summary>How much more its swoop gains each update for every hit it takes.</summary>
    public double SwoopQuickeningPerHit { get; set; } = 0.03125;

    /// <summary>What its swoop's gain each update must stay under.</summary>
    public double SwoopQuickeningLimit { get; set; } = 0.625;

    /// <summary>How near across Samus must be, in pixels, for it to start spitting goop.</summary>
    public int GoopRange { get; set; } = 208;

    /// <summary>How many goops it spits in one pass at most.</summary>
    public int GoopsPerPass { get; set; } = 16;

    /// <summary>How fast it chases a slowed Samus, and carries her, in pixels an update.</summary>
    public int ChaseSpeed { get; set; } = 2;

    /// <summary>How many times Samus must press a new way on the pad to struggle free.</summary>
    public int EscapePresses { get; set; } = 60;

    /// <summary>The harm the current does it each time it runs through, while Samus holds a broken cannon.</summary>
    public int GrappleShockDamage { get; set; } = 256;

    /// <summary>How hard the room shakes when its tail lands.</summary>
    public int WhipShakeStrength { get; set; } = 3;

    /// <summary>How many things it drops when it has sunk away.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>The effect that shows one of its brood dancing, by the data file of its timeline.</summary>
    public string DancerEffect { get; set; } = "";

    /// <summary>The effect of the foam at its mouth.</summary>
    public string FoamEffect { get; set; } = "";

    /// <summary>The effect of its breath bubbling up.</summary>
    public string BubbleEffect { get; set; } = "";

    /// <summary>The effect of the bubbles that rise from by its eye.</summary>
    public string EyeBubbleEffect { get; set; } = "";

    /// <summary>The effect of dust where its tail strikes.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the smoke over where it lies.</summary>
    public string SmokeEffect { get; set; } = "";
    /// <summary>The steps of the dance of its coming.</summary>
    public List<Point> IntroDance { get; set; } = [];

    /// <summary>The delays of the dancers of its coming.</summary>
    public List<int> IntroDancerDelays { get; set; } = [];

    /// <summary>The brood that buries it.</summary>
    public List<DraygonBurierData> BurialBrood { get; set; } = [];

    /// <summary>The sizes of its colliders facing each way.</summary>
    public DraygonFacingCollidersData FacingColliders { get; set; } = new();

    /// <summary>The bands of its health; at least one.</summary>
    public List<int> HealthBands { get; set; } = [];

    /// <summary>The digits of the draw that choose a cannon.</summary>
    public DigitFieldData CannonChoice { get; set; } = new();

    /// <summary>The cannon's turn for every number its choice of cannon can draw.</summary>
    public List<DraygonCannonTurnData> CannonTurns { get; set; } = [];

    /// <summary>What its death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>Where what its death leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>Where its dying is scattered.</summary>
    public ScatterData DyingScatter { get; set; } = new();
}
