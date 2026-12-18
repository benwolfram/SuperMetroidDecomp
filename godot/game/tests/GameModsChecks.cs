using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;
using Godot;

namespace Game.Tests;

/// <summary>
/// The mods left out while they lack what they need, and what a saved game and a recording have to do with mods (#4974), each in the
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

    /// <summary>A mod set aside and told of stays set aside, and is not told of again, as another is switched: the player stays where they are.</summary>
    [Check]
    public void AModSetAsideIsNotToldOfAgainAsAnotherIsSwitched()
    {
        using var play = new ModPlay();
        play.Install("needy", "1", static _ => { }, "\"requires\": { \"gone\": \"[1.0, )\" }");
        play.Install("other", "1", static _ => { });
        play.Start();
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Session.Mods.Switch("other", on: false);
        play.Session.LayMods();
        play.Session.Step(new GameInput([], []));
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control, where the switch left the title");
        Expect.Equal("needy mod_needs", string.Join(" ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.Words?.Name}")));
    }

    /// <summary>The game started with a mod whose manifest is gone says so before its title, and goes on without the mod, which can be uninstalled (#5113).</summary>
    [Check]
    public void TheGameStartsWithoutAModThatCannotBeRead()
    {
        using var play = new ModPlay();
        play.Install("needs", "1", static _ => { }, "\"requires\": { \"bare\": \"[1.0, 2.0)\" }");
        play.Install("bare", "1", static _ => { });
        File.Delete(Path.Combine(play.Mods.Find("bare").Folder, InstalledMods.ManifestFile));
        play.Mods.ReadAgain();
        play.Start();
        Expect.Equal("bare mod_no_manifest, needs mod_needs", string.Join(", ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.Words?.Name}").Order()));
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Session.Mods.Uninstall("needs");
        play.Session.Mods.Uninstall("bare");
        play.Session.LayMods();
        Expect.Equal(0, play.Session.Mods.AllSetAside.Count);
    }

    /// <summary>
    /// A saved game holds nothing of mods, and is played with them as they are now: updated, switched, its options switched
    /// and taken away; and what a save of an earlier build holds of them is passed over.
    /// </summary>
    [Check]
    public void ASavedGameHoldsNothingOfModsAndIsPlayedWithThemAsTheyAre()
    {
        using var play = new ModPlay();
        void Install(string version) => play.Install("mod", version, folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "made.json"), $"{{\"version\":{version}}}");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "options/part/rules.json"), "{}");
        }, "\"options\": [{ \"id\": \"part\", \"name\": \"Part\", \"on\": false }]");
        Install("1");
        play.Start();
        GameSession session = play.Session;
        NewGameData begins = GameLoad.NewGame(session.Content);
        SaveData save = SaveData.Capture(session, begins.Room, begins.EntryPoint);
        string text = save.Serialize();
        Expect.False(text.Contains("mod", StringComparison.OrdinalIgnoreCase), text);
        var earlier = new SaveData();
        earlier.Deserialize(text.Insert(1, "\"Mods\": [ { \"Id\": \"gone\", \"Version\": \"1\" } ],"));
        session.Saves.Write(1, earlier);

        Expect.Equal("1 False", Played());
        Install("2");
        session.LayModsAgain();
        Expect.Equal("2 False", Played());
        session.Mods.SwitchOption("mod", "part", on: true);
        Expect.Equal("2 True", Played());
        session.Mods.Switch("mod", on: false);
        Expect.Equal("none", Played());
        session.Mods.Switch("mod", on: true);
        Expect.Equal("2 True", Played());
        session.Mods.Uninstall("mod");
        Expect.Equal("none", Played());

        string Played()
        {
            session.LayMods();
            Expect.True(session.LoadSlot() is not null, "the game is loaded");
            if (!session.Content.Has("made.json"))
                return "none";
            string made = "";
            session.Content.ReadData("made.json", text => made = text);
            return $"{made.Single(char.IsAsciiDigit)} {session.Content.Has("rules.json")}";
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
        Expect.Equal($"mine 2 {code}", $"{string.Join(" ", session.Mods.ForRecording().Select(mod => $"{mod.Id} {mod.Version}"))} {Path.GetFullPath(session.Content.FileOf("code/mine.luau"))}");
        Expect.Equal(listed, File.ReadAllText(list));

        File.WriteAllText(code, "return { quick_morph = 1 }");
        session.ReadModsAgain();
        ModFailure wrong = FailureOfDecisions(session);
        Expect.Equal("mine code/mine.luau", $"{wrong.Mod} {wrong.File}");
        File.WriteAllText(code, "return { quick_morph = function() return true end }");
        session.ReadModsAgain();

        play.Mods.CopyTo(Path.Combine(play.Folder, "copied"), play.Mods.ForRecording());
        var copied = new InstalledMods(Path.Combine(play.Folder, "copied"), ProjectDefinition.Loaded.IsLookOrSound);
        Expect.Equal("mine 2", string.Join(" ", copied.ForRecording().Select(mod => $"{mod.Id} {mod.Version}")));

        play.Mods.Uninstall("mine");
        Expect.True(File.Exists(code), "its folder is left as it is");
        Expect.Equal("1 False", $"{play.Mods.Find("mine").Manifest.Version} {play.Mods.Find("mine").IsTemporary}");
        var next = new InstalledMods(Path.Combine(play.Folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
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
        string file = Path.Combine(play.Folder, "made.jsonl");
        using (InputRecording recording = InputRecording.Begin(file, play.Folder, Path.Combine(play.Folder, "options.json"), Path.Combine(play.Folder, "saves"), "2.1.0", mods.ForRecording()))
            recording.Played(1, InputSample.None);
        string unpacked = InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "playback"), mods);
        var with = new InstalledMods(Path.Combine(unpacked, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
        Expect.Equal("physics 1 controls 1", string.Join(" ", with.All.Select(mod => $"{mod.Id} {mod.Manifest.Version}")));
        play.Install("physics", "2", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), Physics));
        Expect.Throws<InvalidDataException>(() => InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "again"), mods));
    }

    /// <summary>
    /// A recording made with a mod is played with it on a game of a version the mod is not made for, as it was made, where
    /// the player's own game holds that mod off.
    /// </summary>
    [Check]
    public void ARecordingIsPlayedWithItsModsWhateverGameTheyAreMadeFor()
    {
        string was = ProjectSettings.GetSetting(NuGetVersion.VersionSetting, "").AsString();
        using var play = new ModPlay();
        try
        {
            ProjectSettings.SetSetting(NuGetVersion.VersionSetting, "2.0.0");
            play.Mods.Install(folder =>
            {
                File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), Physics);
                File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), "{ \"id\": \"physics\", \"name\": \"physics\", \"version\": \"1\", \"game_versions\": \"[2.0.0]\" }");
            });
            string file = Path.Combine(play.Folder, "made.jsonl");
            using (InputRecording recording = InputRecording.Begin(file, play.Folder, Path.Combine(play.Folder, "options.json"), Path.Combine(play.Folder, "saves"), "2.0.0", play.Mods.ForRecording()))
                recording.Played(1, InputSample.None);

            ProjectSettings.SetSetting(NuGetVersion.VersionSetting, "2.1.0");
            var mine = new InstalledMods(Path.Combine(play.Folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
            Expect.Equal(0, mine.Layers(playHeld: false).Count, "the player's own game holds it off");
            string unpacked = InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "playback"), mine);
            var played = new InstalledMods(Path.Combine(unpacked, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
            Expect.Equal(played.Find("physics").Folder, string.Join("|", played.Layers(playHeld: false)), "the recording is played with it");
            played.Switch("physics", on: true);
            Expect.Equal(1, new InstalledMods(Path.Combine(unpacked, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound).Layers(playHeld: false).Count,
                "and still once its list is written again");
        }
        finally
        {
            ProjectSettings.SetSetting(NuGetVersion.VersionSetting, was);
        }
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
            Mods = mods.Length > 0 ? Glitches.ProjectMods.InstallInto(folder, mods) : new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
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
