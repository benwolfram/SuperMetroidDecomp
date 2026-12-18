using System.Collections.Immutable;

namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// A choice a random sample makes among weighted outcomes (#1619): the values one field of the sample can read, split in
/// order from the lowest into runs, each run choosing its outcome. The game made these choices by comparing its random
/// number, or a field of it, with ascending thresholds; a catalog names the choice, the field it reads and each outcome's
/// share of the field's values instead of the thresholds, and this type is the one place that maps a sample to one.
/// </summary>
/// <remarks>
/// Made at every such choice, on the sample the choice reads, through the named choice its family's catalog gives. A choice
/// between taking one outcome or not is a <see cref="RandomChance"/>. Evidence: each choice's original chain of threshold
/// comparisons, which a weighted choice reproduces for every one of the 65536 samples; the SMV replays compare the random
/// value and every outcome it drives on every update.
/// </remarks>
/// <typeparam name="TOutcome">What the choice chooses.</typeparam>
public sealed partial class WeightedRandomChoice<TOutcome>
{
    /// <summary>The outcomes in order from the field's lowest values, each with its share.</summary>
    private readonly ImmutableArray<WeightedRandomOutcome<TOutcome>> _outcomes;

    /// <summary>A choice that reads <paramref name="field"/> and gives its values, from the lowest, to <paramref name="outcomes"/> in order.</summary>
    /// <param name="field">The field of the sample the choice reads.</param>
    /// <param name="outcomes">Each outcome with how many of the field's values choose it, in order from the lowest values.</param>
    /// <exception cref="ArgumentException">An outcome has no values, or the shares do not add up to every value the field can read.</exception>
    public WeightedRandomChoice(RandomSampleField field, params ReadOnlySpan<WeightedRandomOutcome<TOutcome>> outcomes)
    {
        int covered = 0;
        foreach (WeightedRandomOutcome<TOutcome> outcome in outcomes)
            covered += Ensure.BetweenInclusive(1, field.Outcomes, outcome.Values);
        if (outcomes.Length < 2 || covered != field.Outcomes)
        {
            throw new ArgumentException(
                $"A weighted random choice gives all {field.Outcomes} values of its field to two or more outcomes; these give {covered} to {outcomes.Length}.",
                nameof(outcomes));
        }

        Field = field;
        _outcomes = [.. outcomes];
    }

    /// <summary>
    /// A choice whose field's values, from the lowest, take <paramref name="outcomes"/> in turn, the first again after the
    /// last (#2421): each value chooses one outcome, so when the outcomes do not divide the values the earlier ones take
    /// one value more. Lava's bubbling sounds are chosen so.
    /// </summary>
    /// <param name="field">The field of the sample the choice reads.</param>
    /// <param name="outcomes">The outcomes in the order the field's values take them, two or more.</param>
    /// <exception cref="ArgumentException">There are fewer than two outcomes, or more than the field has values.</exception>
    public static WeightedRandomChoice<TOutcome> InTurn(RandomSampleField field, params ReadOnlySpan<TOutcome> outcomes)
    {
        if (outcomes.Length < 2 || outcomes.Length > field.Outcomes)
        {
            throw new ArgumentException(
                $"A choice taken in turn gives the {field.Outcomes} values of its field to two through that many outcomes, not {outcomes.Length}.",
                nameof(outcomes));
        }
        var shares = new WeightedRandomOutcome<TOutcome>[field.Outcomes];
        CyclingSequence<TOutcome> next = CyclingSequence<TOutcome>.StartOf([.. outcomes]);
        for (int value = 0; value < shares.Length; value++, next = next.Next)
            shares[value] = new(1, next.Current);
        return new(field, shares);
    }

    /// <summary>The field of the sample the choice reads.</summary>
    internal RandomSampleField Field { get; }

    /// <summary>The outcome <paramref name="sample"/> chooses.</summary>
    /// <param name="sample">A random sample, 0 through 65535.</param>
    public TOutcome Choose(int sample) => ChooseAt(Field.Of(sample));

    /// <summary>
    /// The outcome the field's value <paramref name="fieldValue"/> chooses: the shares, which the constructor requires to
    /// cover every value the field reads, run from the lowest values, so a value past every earlier run lies in the last
    /// one's (#2553).
    /// </summary>
    /// <param name="fieldValue">A value of <see cref="Field"/>, 0 through its outcomes less one.</param>
    private TOutcome ChooseAt(int fieldValue)
    {
        int value = fieldValue;
        foreach (WeightedRandomOutcome<TOutcome> outcome in _outcomes.AsSpan()[..^1])
        {
            if (value < outcome.Values)
                return outcome.Outcome;
            value -= outcome.Values;
        }
        return _outcomes[^1].Outcome;
    }
}
