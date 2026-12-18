using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// The fields of the room's random numbers Torizo's AI and spawns read. A decision that needs several single-bit fields
/// is a <c>RandomClearBitsChance</c>, taken when every one of them reads zero, so the number of fields sets its odds.
/// </summary>
internal static partial class TorizoRandomDefinitions
{
    /// <summary>
    /// The drool a low-health drool starts, chosen from eight rolls of its draw (#2510): the drools released at once, formed
    /// for two updates and formed for four in turn, so the first two kinds are each drawn three times in eight and the last
    /// twice.
    /// </summary>
    internal static readonly WeightedRandomChoice<Animation<TorizoProjectileSegment>> LowHealthDroolForm =
        WeightedRandomChoice<Animation<TorizoProjectileSegment>>.InTurn(TorizoRandomRolls.LowHealthDroolForm,
            TorizoProjectileAnimations.StartingAt[TorizoProjectileSegment.DroolNoDelay], TorizoProjectileAnimations.DroolFormingShort,
            TorizoProjectileAnimations.DroolFormingLong);
}
