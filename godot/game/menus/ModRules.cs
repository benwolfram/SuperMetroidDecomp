using Engine.Content;

namespace Game.Menus;

/// <summary>How a mod the MODS page shows stands with what it needs (<see cref="ModsMode"/>).</summary>
public enum NeedState
{
    /// <summary>The mod needed is installed at a version it takes, and switched on.</summary>
    Met,

    /// <summary>No mod of its id is installed.</summary>
    NotInstalled,

    /// <summary>One is installed, at a version it does not take.</summary>
    OtherVersion,

    /// <summary>One is installed at a version it takes, but switched off.</summary>
    Off,

    /// <summary>One is installed at a version it takes, off, and cannot be switched on: it is made for another game, cannot be read, or its code is for another version of what the game offers.</summary>
    CannotBeOn,

    /// <summary>One is installed at a version it takes, off, and cannot be beside a mod that is on or would go on with it (<see cref="ModNeed.Beside"/>).</summary>
    CannotBeBeside,
}

/// <summary>A mod another needs: its id, the versions of it that serve, and how it stands; the version installed, where one is; and the mod it cannot be beside, where that is how it stands.</summary>
public readonly record struct ModNeed(string Id, VersionRange Versions, NeedState State, string? Installed, string? Beside = null);

/// <summary>
/// A mod installed, as switching another on asks of it: its version, whether it is switched on, whether it can be on at
/// all (it is made for the game running and its manifest is read), the mods it needs, as its manifest names them, whether
/// its code is for the version of what the game offers code, and the mods it cannot be beside.
/// </summary>
public readonly record struct ModStanding(string Version, bool On, bool CanBeOn, IReadOnlyDictionary<string, string>? Requires, bool CodeFits = true, IReadOnlyList<string>? Conflicts = null);

/// <summary>
/// The rules of the MODS page that have cases, apart from how it is drawn (<see cref="ModsMode"/>): whether what a mod needs
/// is there, whether it may be switched on, and how a range of versions is said.
/// </summary>
public static class ModRules
{
    /// <summary>
    /// Each mod <paramref name="requires"/> names (a mod's <see cref="Rebirth.Values.ModManifestData.Requires"/>), with how it
    /// stands by <paramref name="installed"/>, which gives the version and whether it is on of the mod installed under an
    /// id, or none. A version installed that is not a version is taken as one the range does not take.
    /// </summary>
    /// <exception cref="FormatException">A range is not a range.</exception>
    public static IReadOnlyList<ModNeed> NeedsOf(IReadOnlyDictionary<string, string>? requires, Func<string, (string Version, bool On)?> installed)
    {
        ArgumentNullException.ThrowIfNull(installed);
        var needs = new List<ModNeed>();
        foreach ((string id, string versions) in requires ?? new Dictionary<string, string>())
        {
            VersionRange range = VersionRange.Parse(versions);
            NeedState state = installed(id) is not { } have ? NeedState.NotInstalled
                : !Takes(range, have.Version) ? NeedState.OtherVersion
                : have.On ? NeedState.Met : NeedState.Off;
            needs.Add(new ModNeed(id, range, state, installed(id)?.Version));
        }

        return needs;
    }

    /// <summary>
    /// What switching the mod installed as <paramref name="id"/> on does, by <paramref name="installed"/>, how each mod
    /// installed stands by its id: the mods it switches on, it and each mod it needs that is off, and each of theirs, so
    /// that two that need each other go on together. None where something one of them needs cannot be met so, which is
    /// then given: it is not installed, is installed at a version that does not serve, cannot be on, or cannot be beside
    /// a mod that is on or would go on with it; the first found, from the mod asking down, as the one it needs needs it.
    /// None, and nothing given, where the mod asking cannot be on itself.
    /// </summary>
    /// <exception cref="FormatException">A range is not a range.</exception>
    public static (IReadOnlyList<string>? Mods, ModNeed? Blocking) SwitchingOn(string id, IReadOnlyDictionary<string, ModStanding> installed)
    {
        ArgumentNullException.ThrowIfNull(installed);
        if (!installed.TryGetValue(id, out ModStanding asking) || !asking.CanBeOn)
            return (null, null);
        var going = new List<string>();
        var needed = new List<(string Id, VersionRange Versions)>();
        ModNeed? blocking = null;
        bool Goes(string each, ModStanding mod)
        {
            going.Add(each);
            foreach ((string need, string versions) in mod.Requires ?? new Dictionary<string, string>())
            {
                VersionRange range = VersionRange.Parse(versions);
                if (!installed.TryGetValue(need, out ModStanding have))
                    blocking = new ModNeed(need, range, NeedState.NotInstalled, null);
                else if (!Takes(range, have.Version))
                    blocking = new ModNeed(need, range, NeedState.OtherVersion, have.Version);
                else if (have is { On: true, CanBeOn: true } || going.Contains(need))
                    continue;
                else if (!have.CanBeOn || !have.CodeFits)
                    blocking = new ModNeed(need, range, NeedState.CannotBeOn, have.Version);
                else
                {
                    needed.Add((need, range));
                    if (Goes(need, have))
                        continue;
                }

                return false;
            }

            return true;
        }

        if (!Goes(id, asking))
            return (null, blocking);

        // A mod it switches on that cannot be beside a mod on, or one going on with it, nor one that cannot be beside it.
        string[] on = [.. installed.Where(each => each.Value is { On: true, CanBeOn: true }).Select(each => each.Key).Union(going)];
        foreach ((string need, VersionRange versions) in needed)
        {
            ModStanding have = installed[need];
            if (on.FirstOrDefault(other => other != need && ((have.Conflicts ?? []).Contains(other) || (installed[other].Conflicts ?? []).Contains(need))) is { } beside)
                return (null, new ModNeed(need, versions, NeedState.CannotBeBeside, have.Version, beside));
        }

        return (going, null);
    }

    /// <summary>
    /// Whether a mod switched <paramref name="on"/> or off, <paramref name="madeForGame"/> or not, that switching on would
    /// switch on the mods <paramref name="switchedOnWith"/> (<see cref="SwitchingOn"/>), is held at OFF: it is not made
    /// for the game running, whatever its switch; or it is off and something it needs could not be met by switching on,
    /// so switching it on would only set it aside. One that is on and made for the game stays as the player has it.
    /// </summary>
    public static bool HeldOff(bool on, bool madeForGame, IReadOnlyList<string>? switchedOnWith) => !madeForGame || (!on && switchedOnWith is null);

    /// <summary>
    /// The name, among the game's words, of what the player is told of work on mods that failed with <paramref name="why"/>:
    /// a few words, by its cause, short enough for the corner of the page; the whole of it is for the log.
    /// </summary>
    public static string FailureWords(Exception why) => why switch
    {
        GitHubNotFoundException => "mods_not_found",
        GitHubUnreachableException => "mods_failed_connection",
        GitHubException => "mods_failed_download",
        InvalidDataException => "mods_failed_wrong",
        _ => "mods_failed_other",
    };

    /// <summary>
    /// How <paramref name="range"/> is said, in capitals, each of its words by <paramref name="say"/> (a name of words and
    /// what they are given): one version alone, itself; both ends taken in, A TO B; one end, A OR LATER, LATER THAN A,
    /// B OR EARLIER or EARLIER THAN B; two ends not both taken in, the two one-sided words, a comma between.
    /// </summary>
    public static string InWords(VersionRange range, Func<string, (string, string)[], string> say)
    {
        ArgumentNullException.ThrowIfNull(range);
        ArgumentNullException.ThrowIfNull(say);
        if (range.Low is { } low && range.High is { } high && range.LowIn && range.HighIn)
            return (low.CompareTo(high) == 0 ? low.Text : say("mods_versions_between", [("low", low.Text), ("high", high.Text)])).ToUpperInvariant();
        var said = new List<string>();
        if (range.Low is { } from)
            said.Add(say(range.LowIn ? "mods_versions_from" : "mods_versions_after", [("low", from.Text)]));
        if (range.High is { } to)
            said.Add(say(range.HighIn ? "mods_versions_to" : "mods_versions_before", [("high", to.Text)]));
        return string.Join(", ", said).ToUpperInvariant();
    }

    /// <summary>Whether <paramref name="range"/> takes <paramref name="version"/>; not where it is not a version.</summary>
    private static bool Takes(VersionRange range, string version)
    {
        try
        {
            return range.Takes(NuGetVersion.Parse(version));
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
