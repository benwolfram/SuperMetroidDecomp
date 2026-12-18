namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>
/// The counter cadences and phases of Kraid's fight (#1606, #1619): his rising rocks, his spit rocks, his lints' charge
/// flash and the sway and ceiling rocks his height paces as he rises.
/// </summary>
internal static partial class KraidCadenceDefinitions
{
    /// <summary>
    /// The updates on which Kraid's fully open mouth spits a rock, counted on the updates left of his head's hold on the
    /// open mouth at the period's first place, including the update the open mouth shows and starts it.
    /// </summary>
    internal static readonly UpdateCadence MouthSpitRock = new(16, 0);
}
