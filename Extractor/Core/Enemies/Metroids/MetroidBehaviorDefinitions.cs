namespace SuperMetroid.Core.Enemies.Metroids;

/// <summary>The fixed behavior definitions of ordinary Metroids.</summary>
internal static partial class MetroidBehaviorDefinitions
{
    /// <summary>
    /// The cry a chasing Metroid plays, chosen from eight rolls of its random number (#2510): the drain sound, the rising
    /// squeal and the Metroid's shot sound, the three again, then the squeal and the shot sound, so the drain is played for
    /// two rolls and the other two for three each.
    /// </summary>
    internal static readonly WeightedRandomChoice<SoundEffectId> Cry = new(RandomSampleField.OneOf(8),
        new(1, EnemySound.MetroidDrain), new(1, EnemySound.RisingSqueal), new(1, EnemySound.ShotMetroid),
        new(1, EnemySound.MetroidDrain), new(1, EnemySound.RisingSqueal), new(1, EnemySound.ShotMetroid),
        new(1, EnemySound.RisingSqueal), new(1, EnemySound.ShotMetroid));

    /// <summary>How close on each axis, in pixels and exclusive, a closing Metroid comes to its aim before it latches on.</summary>
    internal const int LatchDistance = 8;

    /// <summary>How far above Samus's centre a Metroid aims, in pixels.</summary>
    internal const int AimAboveSamus = 8;

    /// <summary>How long a frozen Metroid flashes each update it strains against the ice, in updates.</summary>
    internal const int EscapeFlashDuration = 2;

    /// <summary>How long a Metroid struck by an ice beam flashes, in updates.</summary>
    internal const int IceFlashDuration = 4;

    /// <summary>
    /// The least energy Samus must have for a draining Metroid or Mochtroid to sound the drain: the sound stops below
    /// it.
    /// </summary>
    internal const int DrainSoundLeastHealth = 30;

    /// <summary>Suitless Samus's drain fraction: twelve sixteenths.</summary>
    internal static readonly EnergyAmount PowerSuitDrainFraction = EnergyAmount.FromEnergyFraction(3, 4);

    /// <summary>How long a Metroid whose ice threshold is exhausted stays frozen, in updates.</summary>
    internal const int FrozenDuration = 400;

    /// <summary>The fastest a chasing Metroid moves on each axis, in whole pixels an update.</summary>
    internal const int FastestChase = 3;

    /// <summary>How many drops a frozen Metroid leaves when it dies, each chosen at random.</summary>
    internal const int FrozenDeathDropCount = 5;
}
