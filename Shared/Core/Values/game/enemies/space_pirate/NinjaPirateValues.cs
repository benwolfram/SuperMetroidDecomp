namespace Rebirth.Values;

/// <summary>What the data file of a ninja pirate gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class NinjaPirateValues : SpacePirateValues
{
    /// <summary>How many updates it cannot be hit after it has turned a shot away.</summary>
    public int ReflectUnhittableUpdates { get; set; } = 10;

    /// <summary>The sound of a shot it turns away.</summary>
    public string ReflectSound { get; set; } = "";

    /// <summary>How near across Samus must come, in pixels, to rouse it.</summary>
    public int ActivationDistance { get; set; } = 128;

    /// <summary>How near a shot must come, in pixels across and down, to make it flinch.</summary>
    public int FlinchDistance { get; set; } = 32;

    /// <summary>How near the middle between its posts Samus must be, in pixels, for it to somersault or dive.</summary>
    public int MidpointDistance { get; set; } = 32;

    /// <summary>How near Samus must be, in pixels across and down, for it to kick.</summary>
    public int KickDistance { get; set; } = 40;

    /// <summary>The speed across its somersault gains, then loses, each update, as a number of pixels.</summary>
    public double SpinSpeedChange { get; set; } = 0.125;

    /// <summary>How far its somersault climbs, then falls, each update, in pixels.</summary>
    public int SpinClimbStep { get; set; } = 2;

    /// <summary>The speed its leap into a dive starts with, and the dive itself, in pixels an update.</summary>
    public int DiveStartSpeed { get; set; } = 6;

    /// <summary>The speed its leap, and its dive, lose each update, as a number of pixels.</summary>
    public double DiveSpeedChange { get; set; } = 0.25;

    /// <summary>How far across its dive carries it each update, in pixels.</summary>
    public int DiveStep { get; set; } = 5;

    /// <summary>How far it runs each update on its way back to a post, in pixels.</summary>
    public int ReturnStep { get; set; } = 2;

    /// <summary>How many updates pass between its chances to throw its claws.</summary>
    public int ClawAttackEvery { get; set; } = 64;

    /// <summary>The effect of the dust it kicks up landing, by the data file of its timeline.</summary>
    public string LandingDustEffect { get; set; } = "";

    /// <summary>How far to either side of it the dust rises, in pixels.</summary>
    public int LandingDustSpread { get; set; } = 8;

    /// <summary>How far below its middle the dust rises from, in pixels.</summary>
    public int LandingDustDrop { get; set; } = 28;

    /// <summary>
    /// How many more drops it scatters about itself as it is destroyed, beside its own; the gold one scatters them.
    /// </summary>
    public int ScatteredDrops { get; set; }
    /// <summary>Its colours shown gold.</summary>
    public ColourChangeData GoldColours { get; set; } = [];
}
