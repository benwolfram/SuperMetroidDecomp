using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>What touching a damaging spike costs Samus: the energy, the invulnerability and the knockback.</summary>
public static partial class SpikeHazardDefinitions
{
    /// <summary>The damaging solid spikes, by reaction; every other spike-block reaction is harmless.</summary>
    public static readonly IReadOnlyDictionary<SpikeReaction, SpikeBlockBehavior> DamagingSpikeBlocks = new Dictionary<SpikeReaction, SpikeBlockBehavior>
    {
        [SpikeReaction.HeavySpike] = SpikeBlockBehavior.Heavy,
        [SpikeReaction.LightSpike] = SpikeBlockBehavior.Light,
        [SpikeReaction.TurretSpike] = SpikeBlockBehavior.Light,
    };

    /// <summary>Energy a heavy solid spike takes.</summary>
    public const int HeavySpikeDamage = 60;

    /// <summary>Energy a light solid spike, or damaging spike air, takes.</summary>
    public const int LightSpikeDamage = 16;

    /// <summary>Frames of invulnerability after any damaging spike contact.</summary>
    public const int InvincibilityFrames = 60;

    /// <summary>Frames of knockback after any damaging spike contact.</summary>
    public const int KnockbackFrames = 10;

    /// <summary>The periodic damage the grapple beam adds as it latches onto a destroyed Draygon turret's spike: one energy.</summary>
    internal static EnergyAmount GrappledTurretSpikeDamage { get; } = EnergyAmount.FromEnergy(1);
}
