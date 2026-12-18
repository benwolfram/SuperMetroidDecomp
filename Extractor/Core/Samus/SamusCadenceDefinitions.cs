namespace SuperMetroid.Core.Samus;

/// <summary>
/// The counter cadences and phases of Samus's movement, abilities, sounds and drawing (#1606): her block scans' order,
/// Crystal Flash's drain, her liquid damage sounds and bubbles, her reserve refill sound, and her flickers and echoes.
/// </summary>
internal static partial class SamusCadenceDefinitions
{
    /// <summary>
    /// The updates on which Crystal Flash takes its ammunition and gives its energy, counted on the frame counter at the
    /// period's first place. Crystal Flash keeps no cadence of its own.
    /// </summary>
    internal static readonly UpdateCadence CrystalFlashDrain = new(8, 0);

    /// <summary>
    /// The updates on which Samus taking lava or acid damage queues the energy sound, counted on the frame counter at the
    /// period's first place, while her energy is above the low-energy warning's.
    /// </summary>
    internal static readonly UpdateCadence LiquidDamageSound = new(8, 0);

    /// <summary>
    /// The updates on which Samus under water may breathe out a bubble, counted on the frame counter at the period's first
    /// place, when her mouth is under the surface and a bubble can form.
    /// </summary>
    internal static readonly UpdateCadence BreathBubble = new(128, 0);
}
