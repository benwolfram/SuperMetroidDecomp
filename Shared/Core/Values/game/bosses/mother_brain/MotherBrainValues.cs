namespace Rebirth.Values;

/// <summary>What the data file of a mother brain gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainValues : EnemyValues
{
    /// <summary>Her health in the tank.</summary>
    public int FirstPhaseHealth { get; set; } = 3000;

    /// <summary>Her health once she has her body.</summary>
    public int SecondPhaseHealth { get; set; } = 18000;

    /// <summary>Her health once she has come back to life.</summary>
    public int ThirdPhaseHealth { get; set; } = 36000;

    /// <summary>At or above this health, with her body, she mostly walks and only now and then attacks.</summary>
    public int FullStrengthHealth { get; set; } = 4500;

    /// <summary>The sound of one of her blasts, by name.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>
    /// The effects she leaves, by the data files of their timelines: small dust, a small blast, smoke, a big blast.
    /// </summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of a small blast.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The effect of smoke.</summary>
    public string SmokeEffect { get; set; } = "";

    /// <summary>The effect of a big blast.</summary>
    public string BigExplosionEffect { get; set; } = "";

    /// <summary>The effect of the bigger dust her rising throws up as often as not.</summary>
    public string BigDustEffect { get; set; } = "";

    /// <summary>How many updates each step of a change of her colours takes when she seems to die.</summary>
    public int FakeDeathGreyStepUpdates { get; set; } = 9;

    /// <summary>How many updates each step of her colours coming back takes.</summary>
    public int FromGreyStepUpdates { get; set; } = 5;

    /// <summary>The sound of the dust of her rising, by name.</summary>
    public string AscentDustSound { get; set; } = "";

    /// <summary>The sound of her great beam while it fires, by name.</summary>
    public string RainbowBeamSound { get; set; } = "";

    /// <summary>The sound that takes the place of her great beam's when it stops.</summary>
    public string RainbowBeamStopSound { get; set; } = "";

    /// <summary>The sound that takes the place of her gathering her beam when she has gathered it.</summary>
    public string ChargeStopSound { get; set; } = "";

    /// <summary>Her cry as she attacks the giant Metroid.</summary>
    public string AttackCrySound { get; set; } = "";

    /// <summary>With at least this much energy Samus can get up after the beam.</summary>
    public int SamusStandsEnergy { get; set; } = 700;

    /// <summary>
    /// With less than this much energy after the beam, she is finished off rather than fired on again.
    /// </summary>
    public int FinishOffEnergy { get; set; } = 400;

    /// <summary>How many updates each step of her colours takes as she is drained grey and as she comes back.</summary>
    public int DrainedGreyStepUpdates { get; set; } = 17;

    /// <summary>The sound of her footfall, by name.</summary>
    public string FootstepSound { get; set; } = "";

    /// <summary>The sound of the beam from her hand.</summary>
    public string HandBeamSound { get; set; } = "";

    /// <summary>The sound of the laser from her eye.</summary>
    public string LaserSound { get; set; } = "";

    /// <summary>The sound of her gathering her great beam.</summary>
    public string ChargeSound { get; set; } = "";

    /// <summary>The effect of the little breath at her mouth, by the data file of its timeline.</summary>
    public string SmallBreathEffect { get; set; } = "";

    /// <summary>The effect of the big breath at her mouth.</summary>
    public string BigBreathEffect { get; set; } = "";

    /// <summary>The effect of the dust her corpse crumbles into.</summary>
    public string CorpseDustEffect { get; set; } = "";

    /// <summary>The sound of her corpse crumbling.</summary>
    public string CorpseDustSound { get; set; } = "";

    /// <summary>The effect that shows a piece thrown from the way out.</summary>
    public string DoorFragmentEffect { get; set; } = "";
    /// <summary>The boxes each part of her touches with, by the part, each by its edges.</summary>
    public Dictionary<string, List<EdgesData>> Contacts { get; set; } = [];

    /// <summary>The shapes of her colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> Shapes { get; set; } = [];

    /// <summary>Her colours as her fight changes them.</summary>
    public MotherBrainColoursData Colours { get; set; } = new();

    /// <summary>The lights of her room.</summary>
    public MotherBrainLightsData RoomLights { get; set; } = new();

    /// <summary>The rise and drain of her room's liquid.</summary>
    public LiquidMotionsData Liquid { get; set; } = new();

    /// <summary>The drops of her room's tubes as she seems to die.</summary>
    public List<TubeDropData> TubeDrops { get; set; } = [];

    /// <summary>Where the explosions of her seeming death are shown.</summary>
    public List<Point> FakeDeathExplosions { get; set; } = [];

    /// <summary>Where the dust of her ascent is shown.</summary>
    public List<Point> AscentDust { get; set; } = [];

    /// <summary>Where the dust of the sealed wall is shown.</summary>
    public List<Point> SealedWallDust { get; set; } = [];

    /// <summary>The patches of the sealed wall.</summary>
    public List<string> SealedWallPatches { get; set; } = [];

    /// <summary>The patches of the mural.</summary>
    public List<string> MuralPatches { get; set; } = [];

    /// <summary>The patch of the ceiling.</summary>
    public string CeilingPatch { get; set; } = "";

    /// <summary>The flash of her room as she seems to die.</summary>
    public MotherBrainFlashData RoomFlash { get; set; } = new();

    /// <summary>Where the explosions of her rainbow beam are shown, from her place.</summary>
    public List<Point> RainbowExplosions { get; set; } = [];

    /// <summary>The groups of four places the explosions of her death are shown at, from her place.</summary>
    public List<List<Point>> DeathExplosions { get; set; } = [];

    /// <summary>Where the dust of the escape door is shown.</summary>
    public List<Point> EscapeDoorDust { get; set; } = [];

    /// <summary>The fragments of the escape door.</summary>
    public List<DoorFragmentData> EscapeDoorFragments { get; set; } = [];

    /// <summary>The change of the escape door.</summary>
    public PatchSequenceData EscapeDoorChange { get; set; } = new();
}
