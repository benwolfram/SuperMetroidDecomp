using Engine.Content;

namespace Game.Compatibility;

/// <summary>
/// What each of the cartridge's sound libraries lets be heard over what it is playing. A sound that takes its library's
/// priority holds the library: for as many updates after it starts as its data gives, or for one that goes on and on,
/// until another is heard over it. While a library is held, a sound asked of it is not heard, unless it is one heard
/// over holds. A sound may put its library in low-health mode (the warning of low energy), and while it is in that mode
/// no sound of the library is heard but those heard through it, until one clears the mode. A sound heard in a library
/// takes it over: the library holds for that sound's hold or not at all, and its mode is what that sound leaves it.
/// What is turned away is not heard and changes nothing. It is read from the game's data (<see cref="DataFile"/>).
/// </summary>
internal sealed class HeardLibraries
{
    /// <summary>The data file of what each library lets be heard over what it plays.</summary>
    internal const string DataFile = "audio/sound_hearing.json";

    /// <summary>The update a hold that lasts while its sound sounds holds through.</summary>
    private const long WhileSounding = long.MaxValue;

    private readonly Dictionary<string, int> _holdsFor = new(StringComparer.Ordinal);
    private readonly HashSet<string> _holdsWhileSounding;
    private readonly HashSet<string> _heardOverHolds;
    private readonly HashSet<string> _enteringLowHealth;
    private readonly HashSet<string> _clearingLowHealth;
    private readonly HashSet<string> _heardThroughLowHealth;
    private readonly Dictionary<string, Library> _libraries;
    private long _update;

    /// <summary>The libraries named, each holding nothing and in no mode, by the rules <paramref name="data"/> gives.</summary>
    internal HeardLibraries(SoundHearingData data, IEnumerable<string> libraries)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(libraries);
        foreach ((string sound, int updates) in data.Holding)
            _holdsFor[sound] = updates;
        _holdsWhileSounding = Names(data.HoldingWhileSounding);
        _heardOverHolds = Names(data.HeardOverHolds);
        _enteringLowHealth = Names(data.EnteringLowHealth);
        _clearingLowHealth = Names(data.ClearingLowHealth);
        _heardThroughLowHealth = Names(data.HeardThroughLowHealth);
        _libraries = libraries.ToDictionary(library => library, _ => new Library(), StringComparer.Ordinal);
    }

    /// <summary>
    /// Whether <paramref name="sound"/>, asked of <paramref name="library"/> now, is heard; one that is takes the
    /// library over.
    /// </summary>
    internal bool Hears(string sound, string library)
    {
        Library heard = _libraries[library];
        if (heard.LowHealth && !_heardThroughLowHealth.Contains(sound))
            return false;
        if (_update <= heard.HeldThrough && !_heardOverHolds.Contains(sound))
            return false;
        heard.HeldThrough = _holdsFor.TryGetValue(sound, out int updates) ? _update + updates
            : _holdsWhileSounding.Contains(sound) ? WhileSounding
            : -1;
        if (_enteringLowHealth.Contains(sound))
            heard.LowHealth = true;
        else if (_clearingLowHealth.Contains(sound))
            heard.LowHealth = false;
        return true;
    }

    /// <summary>Ends an update: the holds count it.</summary>
    internal void Step() => _update++;

    /// <summary>Every library holds nothing and is in no mode, as at power-on.</summary>
    internal void Reset()
    {
        foreach (Library library in _libraries.Values)
            (library.HeldThrough, library.LowHealth) = (-1, false);
    }

    private static HashSet<string> Names(List<string> names) => new(names, StringComparer.Ordinal);

    /// <summary>One library: the last update its hold turns sounds away on, before any for none, and whether it is in low-health mode.</summary>
    private sealed class Library
    {
        public long HeldThrough = -1;
        public bool LowHealth;
    }
}
