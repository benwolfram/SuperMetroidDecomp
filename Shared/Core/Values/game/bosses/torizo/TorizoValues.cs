namespace Rebirth.Values;

/// <summary>What the data file of a torizo gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoValues : EnemyValues
{
    /// <summary>The timeline it starts on.</summary>
    public string StartTimeline { get; set; } = "";

    /// <summary>The timeline of its waking.</summary>
    public string AwakeningTimeline { get; set; } = "";

    /// <summary>The look its body starts with.</summary>
    public string StartLook { get; set; } = "";

    /// <summary>The colouring it starts with, by name.</summary>
    public string StartColouring { get; set; } = "";

    /// <summary>Below this health it drools, and Bomb Torizo's gut blows up.</summary>
    public int GutHealth { get; set; } = 350;

    /// <summary>Below this health Bomb Torizo's face blows up.</summary>
    public int FaceHealth { get; set; } = 100;

    /// <summary>With fewer missiles than this, Samus always gets its first attack.</summary>
    public int FirstAttackMissiles { get; set; } = 5;

    /// <summary>How many updates it walks on with Samus behind it before it turns.</summary>
    public int TurnDelay { get; set; } = 72;

    /// <summary>How many orbs it spews at a time.</summary>
    public int OrbsPerBurst { get; set; } = 3;

    /// <summary>The speed across of an orb as it is spewed, before chance has its say, as a number of pixels.</summary>
    public double OrbSpeedAcross { get; set; } = 1.5625;

    /// <summary>The upward speed of an orb as it is spewed, before chance has its say.</summary>
    public double OrbSpeedUp { get; set; } = 1.625;

    /// <summary>How near in front Samus must be for it to jump back, in pixels.</summary>
    public int CloseInFront { get; set; } = 32;

    /// <summary>How near behind Samus must be for Bomb Torizo to swipe, in pixels.</summary>
    public int CloseBehind { get; set; } = 56;

    /// <summary>At this health or less the golden one may let out its eggs.</summary>
    public int EggsHealth { get; set; } = 1928;

    /// <summary>Above this health the golden one staggers when stunned.</summary>
    public int StaggerHealth { get; set; } = 10800;

    /// <summary>
    /// How long Samus must have been in the space jump's spin, in updates, for the golden one to leap at her whatever
    /// she does.
    /// </summary>
    public int SpaceJumpUpdates { get; set; } = 360;

    /// <summary>How many steps the golden one takes before it jumps back wherever Samus is.</summary>
    public int RepeatedJumpSteps { get; set; } = 8;

    /// <summary>How hard the room shakes when it lands.</summary>
    public int LandingShakeStrength { get; set; } = 2;

    /// <summary>How many things it drops when it is gone.</summary>
    public int DeathDrops { get; set; } = 16;
    /// <summary>Its colourings, each by its name.</summary>
    public Dictionary<string, ColourChangeData> Colourings { get; set; } = [];

    /// <summary>Its colours from each health down; none when not given.</summary>
    public List<TorizoHealthColouringData>? HealthColourings { get; set; }

    /// <summary>The colours of its belly glowing, each by its name.</summary>
    public Dictionary<string, ColourChangeData> GlowingBellies { get; set; } = [];

    /// <summary>The steps of its belly's glow.</summary>
    public ColourStepsData BellyGlow { get; set; } = new();

    /// <summary>What its death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>Where what its death leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>The box of its body in its fight; none when not given.</summary>
    public Box? FightBody { get; set; }
}
