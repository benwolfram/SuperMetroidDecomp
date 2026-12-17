using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>
/// The mods read through before they are played with, the mods a game was begun with kept with it, and the screen play
/// stops on at a failure of one (#4974), each in the game itself, its title in control.
/// </summary>
public sealed class GameModsChecks
{
    private const string Physics = "{\"quick_morph\": true}";

    /// <summary>
    /// Every data file of the game, held by a mod, is read and found right: so each is read as its form, and none of
    /// them is of a form the list of forms leaves out (<see cref="Data.DataForms"/>).
    /// </summary>
    [Check]
    public void EveryDataFileOfTheGameIsReadThroughAsItsForm()
    {
        using var play = new ModPlay();
        play.Install("everything", "1", folder =>
        {
            foreach ((string path, string text) in OwnFiles.All)
                File.WriteAllText(InstalledMods.PlaceIn(folder, path), text);
            foreach (string file in Directory.EnumerateFiles(ContentLibrary.ProjectFolder, "*.json", SearchOption.AllDirectories))
            {
                string path = Path.GetRelativePath(ContentLibrary.ProjectFolder, file).Replace('\\', '/');

                // The project's own values beneath the assets' are laid already, and the pictures' names are no data file.
                if (!OwnFiles.All.ContainsKey(path) && path != PictureNames.File)
                    File.Copy(file, InstalledMods.PlaceIn(folder, path));
            }
        });
        play.Start();
        Expect.Equal("", string.Join("\n", play.Session.Mods.AllSetAside));
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
    }

    /// <summary>A mod with a wrong value is told of by its file and line as the game starts, and left out; its page is a press away.</summary>
    [Check]
    public void AModThatIsWrongIsToldOfAndLeftOut()
    {
        foreach ((string path, string text, int line, string says) in new[]
        {
            ("enemies/waver.json", "{\n  \"max_health\": \"many\"\n}", 2, "max_health"),
            ("enemies/mine.json", "{\n  \"made_from\": \"enemies/waver.json\",\n  \"max_helth\": 4\n}", 3, "max_helth"),
            ("enemies/mine.json", "{ \"made_from\": \"enemies/wavers.json\" }", 1, "enemies/wavers.json"),
            ("objects/mine.json", "{\n\"scene\": \"res://game/objects/none.tscn\" }", 2, "none.tscn"),
            ("enemies/nothing.json", "{ \"value\": 1 }", 0, "no data file"),
            ("decisions.json", "{\n\n  \"fly\": true }", 3, "decision"),
            ("rules.json", "{ \"rule\": { \"on\": \"enemy_flew\" } }", 0, "enemy_flew"),
            ("rooms/crateria/mine.room", "{ \"area\": \"crateria\", \"map_cell\": [1, 1], \"rules\": { \"rule\": { \"on\": \"enemy_flew\" } }, \"things\": {} }", 0, "enemy_flew"),
            ("menus/new_game.json", "{ \"room\": \"rooms/crateria/none.room\" }", 1, "none.room"),
            ("rooms/crateria/mine.room", "{ \"area\": \"crateria\", \"map_cell\": [1, 1],\n \"things\": { \"Waver\": { \"definition\": \"enemies/waver.json\",\n \"att\": [1, 2] } } }", 3, "att"),
        })
        {
            using var play = new ModPlay();
            play.Install("wrong", "1", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, path), text));
            play.Start();
            ModFailure told = play.Session.Mods.AllSetAside.Single();
            Expect.Equal($"wrong {path} {line}", $"{told.Mod} {told.File} {told.Line}", $"{path}: {told.Problem}");
            Expect.True(told.Problem?.Contains(says, StringComparison.Ordinal) == true, $"{path}: {told.Problem}");
            Expect.True(play.Session.Mode is ModFailureMode, $"{path}: {play.Session.Mode.GetType().Name} is in control");
            play.Press(GameAction.MenuDown);
            play.Press(GameAction.Confirm);
            Expect.True(play.Session.Mode is ModsMode, $"{path}: {play.Session.Mode.GetType().Name} follows");
        }
    }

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
    /// A game has the mods that change play it was begun with, at the versions they were, whatever the player has since
    /// updated, switched off or taken away, and one saved before they were kept has those it is first loaded with; the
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

        // Updated: the title has the new version, the game the old.
        play.Install("physics", "2", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        session.LayMods();
        Expect.Equal("physics 2", Playing(session));
        Expect.False(session.Content.FileOf("decisions.json").Contains($"{Path.DirectorySeparatorChar}1-", StringComparison.Ordinal), "the title has the new version's file");
        session.TakeUpGameMods();
        Expect.Equal("physics 1", Playing(session));
        Expect.True(session.Content.FileOf("decisions.json").Contains($"{Path.DirectorySeparatorChar}1-", StringComparison.Ordinal), session.Content.FileOf("decisions.json"));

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
        Expect.Equal("physics 1", Playing(session));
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

        // No longer needed by a game, the version goes with the next change of the mod's; and a game that needs it then is not played.
        SaveData needing = session.Saves.Read(1);
        session.Saves.Clear(1);
        session.LeaveGameMods();
        play.Install("physics", "2", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        session.Saves.Write(1, needing);
        session.Slot = 1;
        Expect.Throws<ModException>(session.TakeUpGameMods);
        Expect.Equal("physics 2", Playing(session));

        static string Playing(GameSession session) => string.Join(" ", session.GameMods.Select(mod => $"{mod.Id} {mod.Version}"));
    }

    /// <summary>Every option of the project's Redux is read through and right, each with no other on and all of them together: what one of them gives is of the form the game reads.</summary>
    [Check]
    public void EveryOptionOfReduxIsRightAloneAndWithTheRest()
    {
        var manifest = new Rebirth.Values.ModRepositoryData();
        manifest.Deserialize(File.ReadAllText(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://"), "..", ModRepository.Folder, ModRepository.Manifest)));
        string[] options = [.. (manifest.Mods["redux"].Options ?? []).Select(option => option.Id)];
        var wrong = new List<string>();
        foreach (string[] on in options.Select(option => new[] { option }).Append(options))
        {
            using var play = new ModPlay(new Glitches.ProjectMod("redux", on));
            play.Start();
            wrong.AddRange(play.Mods.AllSetAside.Select(each => $"{string.Join("+", on)}: {each.File}:{each.Line} {each.Problem}"));
        }

        Expect.Equal("", string.Join("\n", wrong));
    }

    /// <summary>READ AGAIN takes a mod's files as they are in its folder now, its data and its code, and tells of one that has been made wrong, with no restart.</summary>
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
        ModFailure wrong = session.Mods.AllSetAside.Single();
        Expect.Equal("code/mine.luau quick_morph", $"{wrong.File} {(wrong.Problem?.Contains("quick_morph", StringComparison.Ordinal) == true ? "quick_morph" : wrong.Problem)}");
        File.WriteAllText(file, "return { quick_morph = function() return false end }");
        session.ReadModsAgain();
        Expect.Equal("", string.Join(" ", session.Mods.AllSetAside.Select(each => each.Problem)));
        Expect.True(session.Content.Has("code/mine.luau"), "it is laid again");
    }

    /// <summary>
    /// A mod the command line names is played with where it lies, in place of an installed one of its id (#5073): none of it
    /// is listed, remembered as read through or taken away; a failure names it; and a recording made with it holds it.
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
        Expect.Equal("mine code/mine.luau", string.Join(" ", session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.File}")));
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
        mods.Uninstall("physics");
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
