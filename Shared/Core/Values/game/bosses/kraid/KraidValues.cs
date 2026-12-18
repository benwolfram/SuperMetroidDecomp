namespace Rebirth.Values;

/// <summary>What the data file of a kraid gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidValues : EnemyValues
{
    /// <summary>How many updates it waits under the floor.</summary>
    public int RiseWaitUpdates { get; set; } = 300;

    /// <summary>How many updates pass between its lunges.</summary>
    public int LungeDelayUpdates { get; set; } = 300;

    /// <summary>How many updates each step of its thinking lasts; chance says how many steps.</summary>
    public int ThinkingStepUpdates { get; set; } = 64;

    /// <summary>How many updates apart the rocks leave its wide-open mouth.</summary>
    public int SpitCadenceUpdates { get; set; } = 16;

    /// <summary>How many steps the room's backdrop takes to fade.</summary>
    public int BackdropFadeSteps { get; set; } = 12;

    /// <summary>How many things it drops when it has sunk.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>How many pixels from the view's left edge its fight keeps Samus while she faces right.</summary>
    public int SamusInViewFacingRight { get; set; } = 64;

    /// <summary>How many pixels from the view's left edge its fight keeps Samus while she faces left.</summary>
    public int SamusInViewFacingLeft { get; set; } = 80;

    /// <summary>The effect of a shot that does it no harm, by the data file of its timeline.</summary>
    public string DudEffect { get; set; } = "";

    /// <summary>The effect of a super missile or a power bomb that does it no harm.</summary>
    public string BigDudEffect { get; set; } = "";

    /// <summary>The effect of a shot in its mouth that does it no harm, by the data file of its timeline.</summary>
    public string MouthDudEffect { get; set; } = "";

    /// <summary>The sound of a shot that does it no harm, by name.</summary>
    public string DudSound { get; set; } = "";

    /// <summary>The sound of a rock flying, and of its rumbling as it sinks, by name.</summary>
    public string RockSound { get; set; } = "";
    /// <summary>The poses of his head's colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> HeadPoses { get; set; } = [];

    /// <summary>The poses of his arm's colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> ArmPoses { get; set; } = [];

    /// <summary>The poses of his foot's colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> FootPoses { get; set; } = [];

    /// <summary>The colours of his eyes.</summary>
    public KraidEyeColoursData EyeColours { get; set; } = new();

    /// <summary>His colours from each health down; at least one.</summary>
    public List<KraidShadeData> HealthShades { get; set; } = [];

    /// <summary>His colours as he is hit in the mouth.</summary>
    public KraidHurtColoursData MouthHitColours { get; set; } = new();

    /// <summary>His colours as he dies.</summary>
    public ColourChangeData DeathColours { get; set; } = [];

    /// <summary>What his death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>The fades of his backdrop.</summary>
    public KraidBackdropFadesData BackdropFades { get; set; } = new();

    /// <summary>His flash on being hurt.</summary>
    public KraidHurtFlashData HurtFlash { get; set; } = new();

    /// <summary>His spit.</summary>
    public KraidSpitData Spit { get; set; } = new();

    /// <summary>The spikes that show as he dies.</summary>
    public PatchSequenceData DeathSpikes { get; set; } = new();

    /// <summary>The rows of his body's edge; at least one.</summary>
    public List<KraidEdgeData> BodyEdge { get; set; } = [];

    /// <summary>The rocks of the ceiling that crumble as he rises.</summary>
    public List<KraidRockData> CeilingRocks { get; set; } = [];

    /// <summary>The crumblings of the floor as he sinks.</summary>
    public List<KraidSinkCrumbleData> SinkCrumbles { get; set; } = [];

    /// <summary>The walks he may take, by the place they start at.</summary>
    public List<KraidWalksData> Walks { get; set; } = [];
}
