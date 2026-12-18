namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// An amount of Samus's energy that periodic damage counts (#2555): whole energy and a fraction of one energy, never
/// negative. Liquids, spikes, heat, the grapple's spikes and the room objects that chew her each add such an amount to an
/// update's damage, her suit divides it, and the fraction comes off the fraction of an energy she holds before the whole
/// energy comes off her health (<c>PeriodicDamageEnergyFraction</c>).
/// </summary>
/// <remarks>
/// Added to on every update a periodic damage source touches Samus, divided by her suit and applied once an update.
/// Evidence: the original keeps an update's periodic damage as a whole word and a fraction word that its sources add to
/// with a carry from the fraction into the whole; the periodic damage and suit damage checks compare every amount with
/// that arithmetic.
/// </remarks>
public readonly partial record struct EnergyAmount
{
    /// <summary>Keeps the amount at the precision periodic damage counts it, whole energy above its fraction.</summary>
    private EnergyAmount(UnsignedSixteenSixteen amount) => _amount = amount;

    /// <summary>The amount, whole energy above a sixteen-bit fraction of one energy.</summary>
    private readonly UnsignedSixteenSixteen _amount;

    /// <summary>An amount of <paramref name="energy"/> whole energy, 0 through 65535, with no fraction.</summary>
    public static EnergyAmount FromEnergy(int energy) => new(UnsignedSixteenSixteen.FromWholePixels(energy));

    /// <summary>
    /// An amount of <paramref name="numerator"/> <paramref name="denominator"/>ths of an energy, the denominator a power of
    /// two from 1 through 65536 so the fraction is kept exactly: a quarter of an energy, or one and a half.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The numerator is negative, or the denominator is no power of two from 1 through 65536.
    /// </exception>
    public static EnergyAmount FromEnergyFraction(int numerator, int denominator) =>
        new(UnsignedSixteenSixteen.FromPixelFraction(numerator, denominator));

    /// <summary>The amount's whole energy, its fraction of an energy dropped.</summary>
    public int WholeEnergy => _amount.Whole;

    /// <summary>The amount's fraction of an energy, in the parts <c>PeriodicDamageEnergyFraction</c> counts.</summary>
    internal int FractionParts => _amount.Fraction;
}
