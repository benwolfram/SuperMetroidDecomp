using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>
/// The mods left out while they lack what they need, and the mods a game was begun with kept with it (#4974), each in the
/// game itself, its title in control.
/// </summary>
public sealed class GameModsChecks
{
    private const string Physics = "{\"quick_morph\": true}";

    /// <summary>A mod that needs another, or cannot be beside one, or whose code is for another version of what the game offers, is told of and left out until that is put right.</summary>
    [Check]
    public void AModIsLeftOutWhileWhatItNeedsIsNotOn()
    {
        using var play = new ModPlay();
        play.Install("needs", "1", static _ => { }, "\"requires\": { \"base\": \"[2.0, 3.0)\" }");
        play.Install("base", "1.5", static _ => { });
        play.Start();
        Expect.Equal("needs mod_needs", Told(play));
        play.Install("base", "2.1", static _ => { });
        play.Session.LayMods();
        Expect.Equal("", Told(play));
        play.Install("apart", "1", static _ => { }, "\"conflicts\": [\"base\"]");
        play.Session.LayMods();
        Expect.Equal("apart mod_conflicts", Told(play));
        play.Session.Mods.Uninstall("apart");
        play.Install("later", "1", static _ => { }, "\"api\": 1000");
        play.Session.LayMods();
        Expect.Equal("later mod_other_api", Told(play));

        static string Told(ModPlay play) => string.Join(" ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.Words?.Name}"));
    }

    /// <summary>
    /// A game has the mods that change play it was begun with, whatever the player has since switched off or taken away, and
    /// each at the version installed now, updated or edited; and one saved before they were kept has those it is first loaded with; the
    /// mods of look and sound alone are the player's.
    /// </summary>
    [Check]
    public void AGameIsPlayedWithTheModsItWasBegunWith()
    {
        using var play = new ModPlay();
        play.Install("physics", "1", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), Physics));
        play.Start();
        GameSession session = play.Session;
        session.TakeUpGameMods();
        Expect.Equal("physics 1", Playing(session));
        NewGameData begins = GameLoad.NewGame(session.Content);
        session.Saves.Write(1, SaveData.Capture(session, begins.Room, begins.EntryPoint));
        session.LeaveGameMods();

        // Updated: the title has the new version, and so has the game.
        play.Install("physics", "2", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        session.LayMods();
        Expect.Equal("physics 2", Playing(session));
        Expect.False(session.Content.FileOf("decisions.json").Contains($"{Path.DirectorySeparatorChar}1-", StringComparison.Ordinal), "the title has the new version's file");
        session.TakeUpGameMods();
        Expect.Equal("physics 2", Playing(session));
        Expect.True(session.Content.FileOf("decisions.json").Contains($"{Path.DirectorySeparatorChar}2-", StringComparison.Ordinal), session.Content.FileOf("decisions.json"));
        Expect.Equal("physics 2", string.Join(" ", SaveData.Capture(session, begins.Room, begins.EntryPoint).Mods!.Select(mod => $"{mod.Id} {mod.Version}")), "it is saved with the version it is played with");
        Expect.Equal(1, Directory.GetDirectories(Path.Combine(play.Folder, InstalledMods.Folder, "physics")).Length, "the old version's files are gone");

        // Its files are the player's to change: the game, started again, is played with them as they are now, and what a
        // saved game once held of them is passed over.
        File.WriteAllText(session.Content.FileOf("decisions.json"), "{\"quick_morph\": false}");
        var saved = new SavedMod();
        saved.Deserialize("{ \"Id\": \"physics\", \"Name\": \"physics\", \"Version\": \"1\", \"Hash\": \"00\", \"Options\": [] }");
        var again = new InstalledMods(Path.Combine(play.Folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound, () => play.Saves.ModsNeeded);
        Expect.Equal(Path.GetDirectoryName(session.Content.FileOf("decisions.json")), string.Join(" ", again.LayersFor([saved])));

        // Asked on every update of play, the mods are worked out once: nothing is looked for on the disk again.
        string kept = Path.GetDirectoryName(session.Content.FileOf("decisions.json"))!, away = kept + ".away";
        Directory.Move(kept, away);
        Expect.False(session.LayMods(), "nothing has changed");
        Directory.Move(away, kept);

        // Taken away: the game has it still; a game begun now has none.
        session.LeaveGameMods();
        session.Mods.Uninstall("physics");
        session.LayMods();
        Expect.False(session.Content.Has("decisions.json"), "the title has none");
        session.TakeUpGameMods();
        Expect.Equal("physics 2", Playing(session));
        Expect.True(session.Content.Has("decisions.json"), "the game has it");
        session.Slot = 2;
        session.LeaveGameMods();
        session.TakeUpGameMods();
        Expect.Equal("", Playing(session));

        // Saved before mods were kept: it has those it is first loaded with, from then on.
        SaveData old = session.Saves.Read(1);
        old.Mods = null;
        session.Saves.Write(3, old);
        session.Slot = 3;
        session.LeaveGameMods();
        session.TakeUpGameMods();
        Expect.Equal(0, session.Saves.Read(3).Mods?.Count ?? -1, "it is saved with them at once");

        // Needed by no game, its files go as it is taken away; and a game that needs it then is not played until it is installed, at any version.
        SaveData needing = session.Saves.Read(1);
        session.Saves.Clear(1);
        session.LeaveGameMods();
        play.Install("physics", "2", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        session.Mods.Uninstall("physics");
        session.LayMods();
        session.Saves.Write(1, needing);
        session.Slot = 1;
        Expect.Throws<ModException>(session.TakeUpGameMods);
        Expect.Equal("", Playing(session));
        play.Install("physics", "3", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        session.TakeUpGameMods();
        Expect.Equal("physics 3", Playing(session));

        static string Playing(GameSession session) => string.Join(" ", session.GameMods.Select(mod => $"{mod.Id} {mod.Version}"));
    }

    /// <summary>
    /// A game has its mods' options as they were as it was begun, whatever the player has switched since; one that came with
    /// an update is as the mod's manifest has it, and is kept so from then on.
    /// </summary>
    [Check]
    public void AnOptionAnUpdateBringsIsInAGameAsTheModHasIt()
    {
        using var play = new ModPlay();
        void Install(string version, params (string Id, bool On)[] options) => play.Install("mod", version, folder =>
        {
            foreach ((string id, _) in options)
                File.WriteAllText(InstalledMods.PlaceIn(folder, $"options/{id}/decisions.json"), "{}");
        }, $"\"options\": [{string.Join(", ", options.Select(option => $"{{ \"id\": \"{option.Id}\", \"name\": \"{option.Id}\", \"on\": {(option.On ? "true" : "false")} }}"))}]");

        Install("1", ("kept", true), ("left", true));
        play.Mods.SwitchOption("mod", "left", on: false);
        play.Start();
        GameSession session = play.Session;
        session.TakeUpGameMods();
        NewGameData begins = GameLoad.NewGame(session.Content);
        void Save() => session.Saves.Write(1, SaveData.Capture(session, begins.Room, begins.EntryPoint));
        Save();
        session.LeaveGameMods();

        Install("2", ("kept", true), ("left", true), ("wanted", true), ("offered", false));
        session.Mods.SwitchOption("mod", "kept", on: false);
        session.TakeUpGameMods();
        Expect.Equal("kept wanted / left offered", Options());
        string Laid() => string.Join(" ", session.Mods.LayersFor(session.GameMods).Select(folder => Path.GetFileName(folder)).Where(name => name is "kept" or "left" or "wanted" or "offered"));
        Expect.Equal("kept wanted", Laid());
        Save();
        session.LeaveGameMods();

        // Another default since changes nothing of an option the game has.
        Install("3", ("kept", false), ("left", true), ("wanted", false), ("offered", true));
        session.TakeUpGameMods();
        Expect.Equal("kept wanted / left offered", Options());

        string Options()
        {
            SavedMod mod = session.GameMods.Single();
            return $"{string.Join(" ", mod.Options)} / {string.Join(" ", mod.Off ?? [])}";
        }
    }

    /// <summary>READ AGAIN takes a mod's files as they are in its folder now, its data and its code, with no restart; code made wrong fails as it is read, and is told of by its file.</summary>
    [Check]
    public void AModsFilesAreReadAgainWithNoRestart()
    {
        using var play = new ModPlay();
        play.Install("mine", "1", folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{ \"quick_morph\": { \"code\": \"code/mine.luau\" } }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/mine.luau"), "return { quick_morph = function() return true end }");
        });
        play.Start();
        GameSession session = play.Session;
        string file = session.Content.FileOf("code/mine.luau");
        File.WriteAllText(file, "return { quick_morph = 1 }");
        session.ReadModsAgain();
        ModFailure wrong = FailureOfDecisions(session);
        Expect.Equal("code/mine.luau quick_morph", $"{wrong.File} {(wrong.Problem?.Contains("quick_morph", StringComparison.Ordinal) == true ? "quick_morph" : wrong.Problem)}");
        File.WriteAllText(file, "return { quick_morph = function() return false end }");
        session.ReadModsAgain();
        Expect.True(session.Decisions is not null, "the code is read as it is now");
    }

    /// <summary>The failure of a mod that reading the decisions the mods of <paramref name="session"/> answer comes to.</summary>
    private static ModFailure FailureOfDecisions(GameSession session)
    {
        try
        {
            _ = session.Decisions;
        }
        catch (Exception exception) when (ModFailure.Of(exception, session.Mods, session.Content) is { } failure)
        {
            return failure;
        }

        throw new CheckFailedException("the decisions are read with nothing wrong");
    }

    /// <summary>
    /// A mod the command line names is played with where it lies, in place of an installed one of its id (#5073): none of it
    /// is listed or taken away; a failure names it; and a recording made with it holds it.
    /// </summary>
    [Check]
    public void AModIsPlayedWithWhereItLiesAndNothingOfItIsKept()
    {
        using var play = new ModPlay();
        play.Install("mine", "1", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{ \"backflip\": true }"));
        string list = Path.Combine(play.Folder, InstalledMods.Folder, "installed.json"), listed = File.ReadAllText(list);
        string lies = Path.Combine(play.Folder, "made", "mine");
        File.WriteAllText(InstalledMods.PlaceIn(lies, "mod.json"), "{ \"id\": \"mine\", \"name\": \"Mine\", \"version\": \"2\", \"game_versions\": \"0\", \"api\": 1 }");
        File.WriteAllText(InstalledMods.PlaceIn(lies, "decisions.json"), "{ \"quick_morph\": { \"code\": \"code/mine.luau\" } }");
        string code = InstalledMods.PlaceIn(lies, "code/mine.luau");
        File.WriteAllText(code, "return { quick_morph = function() return true end }");
        Expect.Equal(lies, InstalledMods.AskedFolder(["--record", $"--mod={lies}"]));
        Expect.Equal(null, InstalledMods.AskedFolder([$"--assets={lies}"]));

        play.Mods.PlayWith(lies);
        play.Start();
        GameSession session = play.Session;
        Expect.Equal($"mine 2 {code}", $"{string.Join(" ", session.GameMods.Select(mod => $"{mod.Id} {mod.Version}"))} {Path.GetFullPath(session.Content.FileOf("code/mine.luau"))}");
        Expect.Equal(listed, File.ReadAllText(list));

        File.WriteAllText(code, "return { quick_morph = 1 }");
        session.ReadModsAgain();
        ModFailure wrong = FailureOfDecisions(session);
        Expect.Equal("mine code/mine.luau", $"{wrong.Mod} {wrong.File}");
        File.WriteAllText(code, "return { quick_morph = function() return true end }");
        session.ReadModsAgain();

        play.Mods.CopyTo(Path.Combine(play.Folder, "copied"), play.Mods.InPlay(playHeld: false), []);
        var copied = new InstalledMods(Path.Combine(play.Folder, "copied"), ProjectDefinition.Loaded.IsLookOrSound, static () => []);
        Expect.Equal("mine 2", string.Join(" ", copied.InPlay(playHeld: false).Select(mod => $"{mod.Id} {mod.Version}")));

        play.Mods.Uninstall("mine");
        Expect.True(File.Exists(code), "its folder is left as it is");
        Expect.Equal("1 False", $"{play.Mods.Find("mine").Manifest.Version} {play.Mods.Find("mine").IsTemporary}");
        var next = new InstalledMods(Path.Combine(play.Folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound, static () => []);
        Expect.Equal("1", string.Join(" ", next.All.Select(mod => mod.Manifest.Version)));
    }

    /// <summary>A part of a mod that holds code changes play wherever the code lies, so TAS SYNC sets it aside.</summary>
    [Check]
    public void CodeChangesPlayWhereverItLies()
    {
        Expect.True(ProjectDefinition.Loaded.IsLookOrSound("languages/english.json"));
        Expect.False(ProjectDefinition.Loaded.IsLookOrSound("languages/code.luau"));
        Expect.False(ProjectDefinition.Loaded.IsLookOrSound("code/boss.luau"));
    }

    /// <summary>A recording holds the mods its session was played with, and is played with them out of the player's, and with nothing else.</summary>
    [Check]
    public void ARecordingIsPlayedWithTheModsItWasMadeWith()
    {
        using var play = new ModPlay();
        play.Install("physics", "1", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), Physics));
        play.Install("other", "1", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "rules.json"), "{}"));
        InstalledMods mods = play.Mods;
        mods.Switch("other", on: false);
        play.Install("controls", "1", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "controls/mine.luau"), "return {}"));
        Expect.Equal("physics", string.Join(" ", mods.InPlay(playHeld: false).Select(mod => mod.Id)), "a saved game does not keep a mod of controls alone");
        string file = Path.Combine(play.Folder, "made.jsonl");
        using (InputRecording recording = InputRecording.Begin(file, play.Folder, Path.Combine(play.Folder, "options.json"), Path.Combine(play.Folder, "saves"), "2.1.0", mods.ForRecording()))
            recording.Played(1, InputSample.None);
        string unpacked = InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "playback"), mods, slots: 3);
        var with = new InstalledMods(Path.Combine(unpacked, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound, static () => []);
        Expect.Equal("physics 1", string.Join(" ", with.InPlay(playHeld: false).Select(mod => $"{mod.Id} {mod.Version}")));
        Expect.Equal("controls physics", string.Join(" ", with.All.Select(mod => mod.Id).Order(StringComparer.Ordinal)), "a recording has it beside the ones that change play");
        play.Install("physics", "2", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), Physics));
        Expect.Throws<ModException>(() => InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "again"), mods, slots: 3));
    }

    /// <summary>The game started from its title with the mods a check makes, in a folder of its own.</summary>
    internal sealed class ModPlay : IDisposable
    {
        private GameLoop? _loop;

        /// <summary>The folder the play keeps its files in.</summary>
        public string Folder { get; } = Path.Combine(Path.GetTempPath(), "game-mods-" + Guid.NewGuid().ToString("N"));

        /// <summary>A play with the project's own mods <paramref name="mods"/> installed, and none where none is given.</summary>
        public ModPlay(params Glitches.ProjectMod[] mods)
        {
            Saves = new SaveFile(Path.Combine(Folder, "saves"), ProjectDefinition.Loaded.SaveSlots);
            string folder = Path.Combine(Folder, InstalledMods.Folder);
            Mods = mods.Length > 0 ? Glitches.ProjectMods.InstallInto(folder, mods) : new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound, () => Saves.ModsNeeded);
        }

        /// <summary>The saved games.</summary>
        public SaveFile Saves { get; }

        /// <summary>The mods.</summary>
        public InstalledMods Mods { get; }

        /// <summary>The session, once started.</summary>
        public GameSession Session => (_loop ?? throw new InvalidOperationException("The play has not been started.")).Session;

        /// <summary>Installs a mod whose files <paramref name="fill"/> puts in the folder it is given, its manifest saying <paramref name="says"/> besides.</summary>
        public void Install(string id, string version, Action<string> fill, string says = "\"tags\": []") => Mods.Install(folder =>
        {
            fill(folder);
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), $"{{ \"id\": \"{id}\", \"name\": \"{id}\", \"version\": \"{version}\", \"game_versions\": \"0\", {says} }}");
        });

        /// <summary>Starts the game at its title.</summary>
        public void Start()
        {
            GameDefinition definition = ProjectDefinition.Loaded;
            Options options = Options.Load(Path.Combine(Folder, "options.json"), definition.StandardBindings);
            options.AddMissingControls(definition.StandardControls);
            _loop = new GameLoop { Name = "ModLoop" };
            _loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), Mods, Saves, options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
        }

        /// <summary>Plays one update with <paramref name="action"/> pressed, and one with nothing held.</summary>
        public void Press(GameAction action)
        {
            Session.Step(new GameInput([action], [action]));
            Session.Step(new GameInput([], []));
        }

        public void Dispose()
        {
            if (_loop is not null)
            {
                TestRunner.Stage.RemoveChild(_loop);
                _loop.Free();
            }

            Directory.Delete(Folder, recursive: true);
        }
    }
}
