using Engine.Content;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of the MODS page's rules: what a mod needs, when it is held at OFF, what game it is for, and how versions are said.</summary>
public sealed class ModRulesChecks
{
    private static readonly Dictionary<string, (string Version, bool On)> Installed = new()
    {
        ["lit-lab"] = ("1.0.0", true),
        ["fog"] = ("2.0.0", false),
        ["rain"] = ("3.1.0", true),
        ["odd"] = ("not a version", true),
    };

    private static (string Version, bool On)? Have(string id) => Installed.TryGetValue(id, out (string, bool) have) ? have : null;

    /// <summary>A mod needed is met only installed at a version the range takes and switched on; else it says which of those it is not.</summary>
    [Check]
    public void ANeedIsMetOnlyByAModInstalledAtAVersionItTakesAndOn()
    {
        IReadOnlyList<ModNeed> needs = ModRules.NeedsOf(new Dictionary<string, string>
        {
            ["lit-lab"] = "1.1.0", ["fog"] = "[2.0.0, 3.0.0)", ["rain"] = "3.0", ["gone"] = "1.0", ["odd"] = "1.0",
        }, Have);
        Expect.Equal("lit-lab OtherVersion 1.0.0, fog Off 2.0.0, rain Met 3.1.0, gone NotInstalled , odd OtherVersion not a version",
            string.Join(", ", needs.Select(need => $"{need.Id} {need.State} {need.Installed}")));
        Expect.Equal(0, ModRules.NeedsOf(null, Have).Count);
    }

    /// <summary>A mod that is off is held there while it cannot go on, and one not made for the game running always; one that is on and made for it stays as the player has it.</summary>
    [Check]
    public void AModIsHeldAtOffOnlyWhileOffAndItCannotGoOn()
    {
        Expect.True(ModRules.HeldOff(on: false, madeForGame: true, switchedOnWith: null), "off, with a need that cannot be met, is held");
        Expect.False(ModRules.HeldOff(on: true, madeForGame: true, switchedOnWith: null), "on is left as it is");
        Expect.False(ModRules.HeldOff(on: false, madeForGame: true, switchedOnWith: ["m"]), "off, able to go on, can be switched on");
        Expect.True(ModRules.HeldOff(on: true, madeForGame: false, switchedOnWith: ["m"]), "on, made for another game, is held");
        Expect.True(ModRules.HeldOff(on: false, madeForGame: false, switchedOnWith: ["m"]), "off, made for another game, is held");
    }

    /// <summary>
    /// Switching a mod on switches on with it each mod it needs that is off, and theirs, two that need each other together;
    /// not where any of them needs a mod not installed, at a version that does not serve, that cannot be on, whose code is
    /// for another version of what the game offers, or that cannot be beside one on or going on; and what keeps it off is
    /// the need that does, however deep, as the one it needs needs it.
    /// </summary>
    [Check]
    public void SwitchingAModOnSwitchesOnWhatItNeedsThatIsOff()
    {
        static Dictionary<string, string> Needs(params string[] ids) => ids.ToDictionary(id => id, _ => "1.0");
        var installed = new Dictionary<string, ModStanding>
        {
            ["a"] = new("1.0", false, true, Needs("b")),
            ["b"] = new("1.0", false, true, Needs("a")),
            ["c"] = new("1.0", false, true, Needs("d")),
            ["d"] = new("1.0", false, true, Needs("gone")),
            ["e"] = new("1.0", false, true, Needs("old")),
            ["old"] = new("0.5", true, true, null),
            ["f"] = new("1.0", false, true, Needs("other-game")),
            ["other-game"] = new("1.0", true, false, null),
            ["g"] = new("1.0", false, true, Needs("rain", "a")),
            ["rain"] = new("1.0", true, true, null),
            ["h"] = new("1.0", false, true, Needs("later-code")),
            ["later-code"] = new("1.0", false, true, null, CodeFits: false),
            ["i"] = new("1.0", false, true, Needs("apart")),
            ["apart"] = new("1.0", false, true, null, Conflicts: ["rain"]),
            ["j"] = new("1.0", false, true, Needs("shy")),
            ["shy"] = new("1.0", false, true, null),
            ["jealous"] = new("1.0", true, true, null, Conflicts: ["shy"]),
            ["unread"] = new("1.0", false, false, null),
        };
        string GoesOn(string id) => ModRules.SwitchingOn(id, installed) is { Mods: { } going } ? string.Join(" ", going)
            : ModRules.SwitchingOn(id, installed).Blocking is { } need ? $"held by {need.Id} {need.State} {need.Beside}".TrimEnd() : "held";
        Expect.Equal("a b", GoesOn("a"), "two that need each other go on together");
        Expect.Equal("b a", GoesOn("b"), "from either");
        Expect.Equal("held by gone NotInstalled", GoesOn("c"), "not where one it needs needs a mod not installed, which keeps it off");
        Expect.Equal("held by old OtherVersion", GoesOn("e"), "nor at a version that does not serve");
        Expect.Equal("held by other-game CannotBeOn", GoesOn("f"), "nor one that cannot be on");
        Expect.Equal("held by later-code CannotBeOn", GoesOn("h"), "nor one whose code is for another version of what the game offers");
        Expect.Equal("held by apart CannotBeBeside rain", GoesOn("i"), "nor one that cannot be beside one on");
        Expect.Equal("held by shy CannotBeBeside jealous", GoesOn("j"), "nor one that one on cannot be beside");
        Expect.Equal("g a b", GoesOn("g"), "one on already is met as it is");
        Expect.Equal("rain", GoesOn("rain"), "one that needs nothing goes on alone");
        Expect.Equal("held", GoesOn("unread"), "one that cannot be on itself is held with no need to blame");
    }

    /// <summary>A mod is for the running game where its range takes it in; a developer's build takes every one, and a range that is not one takes none.</summary>
    [Check]
    public void AModIsForTheGamesItsRangeTakes()
    {
        NuGetVersion running = NuGetVersion.Parse("2.1.0");
        Expect.True(InstalledMods.MadeFor("[2.1.0, 2.2.0]", running), "2.1.0 TO 2.2.0 takes 2.1.0");
        Expect.False(InstalledMods.MadeFor("[2.0.0, 2.0.9]", running), "2.0.0 TO 2.0.9 does not");
        Expect.True(InstalledMods.MadeFor("[2.0.0, 2.0.9]", null), "a developer's build takes every mod");
        Expect.True(InstalledMods.MadeFor("two", null), "a developer's build takes even a range that is not one");
        Expect.False(InstalledMods.MadeFor("two", running), "a range that is not one takes none");
    }

    /// <summary>Each kind of range is said in words, a version alone as itself.</summary>
    [Check]
    public void RangesAreSaidInWords()
    {
        static string Say(string words, (string, string)[] given) => given.Aggregate(words switch
        {
            "mods_versions_between" => "{low} to {high}",
            "mods_versions_from" => "{low} or later",
            "mods_versions_after" => "later than {low}",
            "mods_versions_to" => "{high} or earlier",
            "mods_versions_before" => "earlier than {high}",
            _ => throw new KeyNotFoundException(words),
        }, (said, fill) => said.Replace($"{{{fill.Item1}}}", fill.Item2, StringComparison.Ordinal));
        string In(string range) => ModRules.InWords(VersionRange.Parse(range), Say);
        Expect.Equal("1.1.0 OR LATER", In("1.1.0"));
        Expect.Equal("2.1.0 TO 2.2.0", In("[2.1.0, 2.2.0]"));
        Expect.Equal("1.5.0 OR LATER, EARLIER THAN 2.0.0", In("[1.5.0, 2.0.0)"));
        Expect.Equal("LATER THAN 1.0", In("(1.0, )"));
        Expect.Equal("2.0.0 OR EARLIER", In("(, 2.0.0]"));
        Expect.Equal("1.5.0", In("[1.5.0]"));
    }

    /// <summary>Work on mods that failed is told in a few words by its cause: nothing there, no connection, a download cut short, something the game cannot use.</summary>
    [Check]
    public void AFailureIsToldInAFewWordsByItsCause()
    {
        Expect.Equal("mods_not_found mods_failed_connection mods_failed_download mods_failed_wrong mods_failed_other", string.Join(" ",
            new Exception[] { new GitHubNotFoundException("x"), new GitHubUnreachableException("x"), new GitHubException("x"), new InvalidDataException("x"), new IOException("x") }
                .Select(ModRules.FailureWords)));
    }
}
