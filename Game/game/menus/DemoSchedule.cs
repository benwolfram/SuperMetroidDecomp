using Engine.Core;

namespace Game.Menus;

/// <summary>
/// Which of the title screen's demos is shown next. The demos come in sets: left alone, the title shows the demos
/// of one set one after another and comes back, and the next time it is left alone it shows the next set.
/// </summary>
/// <remarks>
/// One made to go straight through (<see cref="StraightThrough"/>), for a recording of them all (#4071), shows every
/// set the title has, those of a completed game among them, one after another with no return to the title between
/// them, and has shown them all (<see cref="HasShownAll"/>) once the last demo of the last set has played out, or once
/// so many demos as it was given have.
/// </remarks>
public sealed class DemoSchedule : ISessionService
{
    /// <summary>The data file of what the title shows, as the game has it, its sets of demos among it (TitleData).</summary>
    public const string TitleDataFile = "menus/title.json";

    private IReadOnlyList<IReadOnlyList<string>> _sets = [];
    private int _set;
    private int _begun;

    /// <summary>Whether it goes straight through every set; and, for one that does, how many demos it shows at most.</summary>
    private bool _straightThrough;
    private int _most = int.MaxValue;
    private int _shown;

    /// <summary>
    /// A schedule that goes straight through every set the title has, those of a completed game among them, one after
    /// another with no return to the title between them, and has shown them all after the last demo of the last set,
    /// or after the first <paramref name="most"/> demos where that is fewer.
    /// </summary>
    public static DemoSchedule StraightThrough(int most = int.MaxValue) =>
        most > 0 ? new() { _straightThrough = true, _most = most } : throw new ArgumentOutOfRangeException(nameof(most), "It must show a demo at least.");

    /// <summary>For one that goes straight through: whether the last demo it shows has played out.</summary>
    public bool HasShownAll { get; private set; }

    /// <summary>The first demo of the set that is due, as the title is left alone. The sets are given afresh each time.</summary>
    /// <exception cref="ArgumentException">There are no sets, or the set that is due has no demos.</exception>
    public string FromTitle(IReadOnlyList<IReadOnlyList<string>> sets)
    {
        ArgumentNullException.ThrowIfNull(sets);
        if (sets.Count == 0)
            throw new ArgumentException("The title has no sets of demos to show.", nameof(sets));
        _sets = sets;
        _set %= sets.Count;
        if (sets[_set].Count == 0)
            throw new ArgumentException("A set of the title's demos has no demos in it.", nameof(sets));
        _begun = 1;
        return sets[_set][0];
    }

    /// <summary>
    /// The demo that follows one that played out, or null when that was the last of its set: the title comes back,
    /// and the next set is the one due.
    /// </summary>
    public string? AfterDemo()
    {
        if (_sets.Count == 0)
            throw new InvalidOperationException("No demo has been shown for another to follow.");
        if (_straightThrough)
            return NextStraightThrough();
        if (_begun < _sets[_set].Count)
            return _sets[_set][_begun++];
        _set = (_set + 1) % _sets.Count;
        _begun = 0;
        return null;
    }

    /// <summary>
    /// Going straight through: the next demo of its set, or the first of the next set; after the last of the last set,
    /// or once as many as it shows have played out, none, and it has shown them all.
    /// </summary>
    private string? NextStraightThrough()
    {
        if (++_shown >= _most)
        {
            HasShownAll = true;
            return null;
        }

        if (_begun < _sets[_set].Count)
            return _sets[_set][_begun++];
        if (_set + 1 >= _sets.Count)
        {
            HasShownAll = true;
            return null;
        }

        _set++;
        if (_sets[_set].Count == 0)
            throw new InvalidOperationException("A set of the title's demos has no demos in it.");
        _begun = 1;
        return _sets[_set][0];
    }

    /// <summary>
    /// Whether the sets shown only once the game has been completed are among those the title shows, settled as the
    /// game last started and not again until it next does.
    /// </summary>
    public bool ShowsCompletionSets { get; private set; }

    /// <summary>
    /// As the game starts or starts again, the first demo of the first set is the one due, and whether the sets of
    /// a completed game are shown is settled: with no slot holding a saved game the record of a completion is
    /// dropped and they are not; otherwise they are when the game has been completed. Completing it does not show
    /// them before the game next starts.
    /// </summary>
    public void StartOver(SaveFile saves)
    {
        ArgumentNullException.ThrowIfNull(saves);
        _set = 0;
        _begun = 0;
        if (!saves.HoldsAny)
            saves.ForgetCompletion();
        // Going straight through, it shows them all, those of a completed game too.
        ShowsCompletionSets = _straightThrough || saves.GameCompleted;
    }

    /// <summary>A demo starts the session's game afresh; which demo is due is not forgotten for that.</summary>
    public void BeginAgain()
    {
    }

    /// <inheritdoc/>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
