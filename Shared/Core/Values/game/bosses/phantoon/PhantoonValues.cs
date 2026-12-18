namespace Rebirth.Values;

/// <summary>What the data file of a phantoon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PhantoonValues : EnemyValues
{
    /// <summary>How many steps a fade in or out takes; it takes one every other update.</summary>
    public int FadeSteps { get; set; } = 12;

    /// <summary>The harm, in one opening of its eye, that makes it shut and go.</summary>
    public int RoundDamage { get; set; } = 300;

    /// <summary>How many things it drops when it dies.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>The effect of a big explosion, by the data file of its timeline.</summary>
    public string BigExplosionEffect { get; set; } = "";

    /// <summary>The effect of a small explosion.</summary>
    public string SmallExplosionEffect { get; set; } = "";

    /// <summary>The sound of a flame, by name.</summary>
    public string FlameSound { get; set; } = "";

    /// <summary>The sound of the spiral of eight flames it throws out as its eye opens, by name.</summary>
    public string SpiralSound { get; set; } = "";

    /// <summary>Its cry when shot, by name.</summary>
    public string ShotCry { get; set; } = "";

    /// <summary>Its cry as it dies.</summary>
    public string DyingCry { get; set; } = "";

    /// <summary>The sound of a wave of its rage.</summary>
    public string RageSound { get; set; } = "";

    /// <summary>The sound of a big explosion on it as it dies.</summary>
    public string BigExplosionSound { get; set; } = "";

    /// <summary>The sound of a small explosion on it as it dies.</summary>
    public string SmallExplosionSound { get; set; } = "";
    /// <summary>Its path, each step a way on a number pad.</summary>
    public string Path { get; set; } = "";

    /// <summary>The place it clears.</summary>
    public Point ClearedPlace { get; set; } = new();

    /// <summary>The door of its fight.</summary>
    public PhantoonDoorData FightDoor { get; set; } = new();

    /// <summary>Its eight rain patterns.</summary>
    public List<PhantoonRainData> RainPatterns { get; set; } = [];

    /// <summary>The sounds of its appearing; at least one.</summary>
    public List<string> AppearSounds { get; set; } = [];

    /// <summary>The bands of its health; at least one.</summary>
    public List<int> HealthBands { get; set; } = [];

    /// <summary>What its death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>Where what its death leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>The steps of the ship's power coming back; at least one.</summary>
    public List<ColourChangeData> PowerOn { get; set; } = [];
}
