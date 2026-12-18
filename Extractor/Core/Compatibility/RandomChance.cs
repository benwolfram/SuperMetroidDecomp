namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// A chance a random choice takes (#1619): of the values one field of a random sample can read, a run at the bottom or at
/// the top of the field's range takes the chance and every other value passes it by. The game took these chances by
/// comparing its random number, or a field of it, with a threshold; a catalog names the chance, the field it reads and how
/// many of the field's values take it instead of the threshold, and this type is the one place that compares a sample with
/// one.
/// </summary>
/// <remarks>
/// Taken at every such choice, on the sample the choice reads, through the named chance its family's catalog gives for what
/// the choice decides. A choice among more than two outcomes is a <see cref="WeightedRandomChoice{TOutcome}"/>. Evidence:
/// each choice's original comparison of its random word or field with a threshold, which a chance reproduces for every one
/// of the 65536 samples; the SMV replays compare the random value and every outcome it drives on every update.
/// </remarks>
public readonly partial record struct RandomChance
{
    /// <summary>Retains a chance taken by <paramref name="takingValues"/> values of the field, the lowest from <paramref name="first"/>.</summary>
    private RandomChance(RandomSampleField field, int first, int takingValues)
    {
        Field = field;
        First = first;
        TakingValues = takingValues;
    }

    /// <summary>The field of the sample the chance reads.</summary>
    internal RandomSampleField Field { get; }

    /// <summary>How many of the values <see cref="Field"/> can read take the chance, 1 through all but one of them.</summary>
    internal int TakingValues { get; }

    /// <summary>The lowest field value that takes the chance.</summary>
    private int First { get; }

    /// <summary>A chance taken by the <paramref name="values"/> lowest values <paramref name="field"/> reads.</summary>
    /// <param name="values">How many of the field's values take the chance, 1 through all but one of them.</param>
    /// <param name="field">The field of the sample the chance reads.</param>
    /// <exception cref="ArgumentOutOfRangeException">The chance would be taken by no value or by every value.</exception>
    public static RandomChance Lowest(int values, RandomSampleField field) =>
        new(field, 0, Ensure.BetweenInclusive(1, field.Outcomes - 1, values));
}
