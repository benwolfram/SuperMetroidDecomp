namespace SuperMetroid.Core;

/// <summary>
/// One entry of an authored list an owner walks in the order the list shows (#2315), a boss's or a growing shutter's: the entry, the entry after it, and the
/// entries after and before it when the walk cycles, the first following the last.
/// </summary>
/// <typeparam name="T">The list's entries.</typeparam>
public readonly partial record struct ListStep<T>
{
    /// <summary>The list walked.</summary>
    private readonly IReadOnlyList<T> _list;

    /// <summary>The entry at <paramref name="place"/> of <paramref name="list"/>.</summary>
    private ListStep(IReadOnlyList<T> list, int place)
    {
        _list = list;
        Place = place;
    }

    /// <summary>The entry's place in its list, counting from zero.</summary>
    internal int Place { get; }

    /// <summary>The entry.</summary>
    public T Entry => _list[Place];

    /// <summary>The entry after this one in a cycling walk: the list's first follows its last.</summary>
    public ListStep<T> NextInCycle => new(_list, (Place + 1) % _list.Count);

    /// <summary>The entry at <paramref name="place"/> of <paramref name="list"/>, counting from zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The list has no such place.</exception>
    public static ListStep<T> At(IReadOnlyList<T> list, int place) =>
        new(Ensure.NotNull(list), Ensure.BetweenInclusive(0, list.Count - 1, place));

    /// <inheritdoc/>
    public override string ToString() => $"{Entry} (place {Place} of {_list.Count})";
}
