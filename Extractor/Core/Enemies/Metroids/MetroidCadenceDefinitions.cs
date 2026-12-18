namespace SuperMetroid.Core.Enemies.Metroids;

/// <summary>The counter cadences and phases of the Metroids' and Mochtroids' drains and hurt flash (#1606).</summary>
internal static partial class MetroidCadenceDefinitions
{
    /// <summary>
    /// The enemy passes on which a Metroid or Mochtroid draining Samus queues the energy-drain sound: the last place of
    /// each period of the enemy-pass counter, while Samus has at least the drain sound's least health. Every draining actor queues its
    /// own request.
    /// </summary>
    internal static readonly UpdateCadence DrainSound = new(8, 7);
}
