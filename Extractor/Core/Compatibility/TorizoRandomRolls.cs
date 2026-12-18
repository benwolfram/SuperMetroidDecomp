namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// The parts of the shared random number the Torizos' choices read where the game read neither the number's ordinary
/// roll, its second roll nor its range (#2563): Bomb Torizo's drool, Golden Torizo's eggs and medium-range attack, a
/// turning drool's angle, the eye beam's spread and the form a drool takes. A decision of several places is a
/// RandomClearBitsChance, taken when every one of them reads zero, so the number of places sets its odds.
/// </summary>
/// <remarks>
/// Read at each choice's draw, through the definition or behaviour that names the choice. Evidence: each choice's
/// original masking and shifting of the shared random word, which a field reproduces bit for bit; the SMV replays
/// compare the random value and every outcome it drives on every update.
/// </remarks>
internal static partial class TorizoRandomRolls
{
    /// <summary>
    /// The roll of eight a low-health drool's form is chosen by: the number's third through fifth places.
    /// </summary>
    internal static RandomSampleField LowHealthDroolForm { get; } = new(2, 3);
}
