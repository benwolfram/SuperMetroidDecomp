namespace Rebirth.Values;

/// <summary>What the data file of a magdollite gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MagdolliteValues : EnemyValues
{
    /// <summary>How far below the surface its pillar and hand wait, in pixels.</summary>
    public int HiddenDepth { get; set; } = 32;

    /// <summary>How far below the surface its head sinks, in pixels.</summary>
    public int SunkDepth { get; set; } = 24;

    /// <summary>How far below the surface its head first shows again, in pixels.</summary>
    public int SurfacedDepth { get; set; } = 4;

    /// <summary>The most its pillar rises, in pixels.</summary>
    public int MaximumRise { get; set; } = 108;

    /// <summary>
    /// How tall one length of the pillar is, in pixels: it grows a length for every two of these it rises.
    /// </summary>
    public int PillarLength { get; set; } = 8;

    /// <summary>The most lengths its pillar grows to.</summary>
    public int MostLengths { get; set; } = 8;

    /// <summary>How many updates pass after a throw before it can attack again.</summary>
    public int AttackCooldown { get; set; } = 257;

    /// <summary>The least its hurtbox reaches above and below its head, in pixels.</summary>
    public int SmallestReach { get; set; } = 8;

    /// <summary>How far past its hand its hurtbox reaches, in pixels.</summary>
    public int ReachPastHand { get; set; } = 2;

    /// <summary>How far below its hand the lava it throws starts, in pixels.</summary>
    public int LavaDrop { get; set; } = 2;

    /// <summary>How many updates pass between its looks for Samus while it waits.</summary>
    public int AttackPollUpdates { get; set; } = 1;

    /// <summary>How many updates each step of its glow lasts.</summary>
    public int GlowUpdates { get; set; } = 8;

    /// <summary>The sound of it throwing, by name, heard only while its hand is in view.</summary>
    public string ThrowSound { get; set; } = "";
    /// <summary>For each pillar, by where it is listed, whether it grows at its full height.</summary>
    public List<bool> GrowsAtFullHeight { get; set; } = [];

    /// <summary>The steps of its glow, in order.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];

    /// <summary>The steps of its lava's glow, in order: as many as its own.</summary>
    public List<ColourChangeData> LavaGlow { get; set; } = [];
}
