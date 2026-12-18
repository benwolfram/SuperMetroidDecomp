namespace Rebirth.Values;

/// <summary>What the data file of a spore spawn gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SporeSpawnValues : EnemyValues
{
    /// <summary>How far above where it hangs for the fight it waits to begin, in pixels.</summary>
    public int StartRise { get; set; } = 128;

    /// <summary>How far it lowers itself each update, in pixels.</summary>
    public int DescentSpeed { get; set; } = 1;

    /// <summary>How far above where it hangs the ceiling end of its stalk is, in pixels.</summary>
    public int CeilingAbove { get; set; } = 64;

    /// <summary>How far above where it hangs its stalk's bend starts from, in pixels.</summary>
    public int StalkAnchorAbove { get; set; } = 72;

    /// <summary>How far above its middle its stalk joins it, in pixels.</summary>
    public int StalkBodyGap { get; set; } = 40;

    /// <summary>How much narrower its swing is up and down than across, in pixels.</summary>
    public int VerticalSwayNarrowing { get; set; } = 16;

    /// <summary>The widest its swing grows to, in pixels.</summary>
    public int WidenedSwayLimit { get; set; } = 40;

    /// <summary>How much wider each closing makes its swing, in pixels.</summary>
    public int SwayWidening { get; set; } = 8;

    /// <summary>The health below which it swings fast.</summary>
    public int FastSwingBelow { get; set; } = 400;

    /// <summary>How many angle steps a fast swing turns each update.</summary>
    public int FastSwayStep { get; set; } = 2;

    /// <summary>How many things it drops when it dies, scattered below it.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>The effect of the dust that bursts about it as it hardens, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the dust that falls from the ceiling while it drifts back to the middle.</summary>
    public string CeilingDustEffect { get; set; } = "";

    /// <summary>The effect of the explosions on it as it dies.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The sound of dust falling as it hardens, by name.</summary>
    public string HardeningSound { get; set; } = "";

    /// <summary>The sound of an explosion on it as it dies, by name.</summary>
    public string ExplosionSound { get; set; } = "";
    /// <summary>The places its spores are emitted from.</summary>
    public List<SporeEmitterData> Emitters { get; set; } = [];

    /// <summary>The poses of its colliders, each by its name.</summary>
    public Dictionary<string, SporeSpawnPoseData> Poses { get; set; } = [];

    /// <summary>The crumbling of the ceiling it comes down from.</summary>
    public PatchSequenceData CeilingCrumble { get; set; } = new();

    /// <summary>Its colours from each health down.</summary>
    public List<SporeSpawnShadeData> HealthShades { get; set; } = [];

    /// <summary>The steps of its hardening; at least one.</summary>
    public List<SporeSpawnHardeningData> HardeningColours { get; set; } = [];
}
