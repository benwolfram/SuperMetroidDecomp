namespace Engine.Tests;

/// <summary>
/// The share of the checks this process runs when the test runner is one of several run side by side
/// (<c>--shard=index/count</c>): a check is run whole by one process, and a check that splits its cases
/// (<see cref="CheckAttribute.SplitsCases"/>) by all of them, each taking the cases <see cref="Takes"/> gives it.
/// </summary>
public static class CheckShard
{
    /// <summary>This process's share, counted from nought.</summary>
    public static int Index { get; private set; }

    /// <summary>How many processes share the checks.</summary>
    public static int Count { get; private set; } = 1;

    /// <summary>Whether the check being run has asked for its share of cases.</summary>
    public static bool WasAsked { get; private set; }

    /// <summary>Takes this process's share as <paramref name="index"/> of <paramref name="count"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The share is not one of the count.</exception>
    public static void Set(int index, int count)
    {
        if (count < 1 || index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index), $"No share {index} of {count}.");
        (Index, Count) = (index, count);
    }

    /// <summary>Forgets whether a share was asked for, as a check begins.</summary>
    public static void BeginCheck() => WasAsked = false;

    /// <summary>
    /// Whether this process plays the whole of a run of cases that must be played together in order, named
    /// <paramref name="run"/>: one process does, chosen by the name, so that such runs are spread among them.
    /// </summary>
    public static bool TakesWhole(string run)
    {
        ArgumentNullException.ThrowIfNull(run);
        WasAsked = true;
        int hash = 0;
        foreach (char letter in run)
            hash = unchecked(hash * 31 + letter);
        return (hash & int.MaxValue) % Count == Index;
    }

    /// <summary>Whether this process plays the case numbered <paramref name="caseIndex"/>, counted from nought.</summary>
    public static bool Takes(int caseIndex)
    {
        WasAsked = true;
        return caseIndex % Count == Index;
    }
}
