using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Godot;

namespace Engine.Tests.Core;

/// <summary>Checks of the folder of the player's own that the saves, the mods and the options are kept in, on Android (#5091).</summary>
public sealed class ChosenFolderChecks
{
    /// <summary>A folder picked takes the saves, the mods and the options the game has, and the choice is kept for the next start; the game's own folder keeps the rest.</summary>
    [Check]
    public void APickedFolderTakesTheSavesTheModsAndTheOptions()
    {
        using var device = new Device();
        device.Write("game/assets.source", "rom").Write("game/options.json", OptionsOf("3")).Write("game/saves/slot1.json", "mine").Write("game/mods/installed.json", "mods").Write("game/mods/a/1/mod.json", "a");
        Expect.False(device.Choice.IsAnswered);
        Expect.Equal(FolderHolds.Nothing, ChosenFolder.Holds(device.Picked, device.Choice.Game));
        device.Choice.MoveInto(device.Picked, device.Choice.Game, withTheirs: false);

        Expect.Equal("mine", device.Read("picked/saves/slot1.json"));
        Expect.Equal("a", device.Read("picked/mods/a/1/mod.json"));
        Expect.False(ChosenFolder.HoldsAny(device.Choice.Game), "they are moved, not copied");
        Expect.Equal(OptionsOf("3"), device.Read("picked/options.json"));
        Expect.Equal("rom", device.Read("game/assets.source"));
        Expect.Equal(device.Picked, new ChosenFolder(device.Choice.Game).Folder);
    }

    /// <summary>A game installed again goes on with what is in the folder it is pointed at, which is left as it is.</summary>
    [Check]
    public void AGameInstalledAgainGoesOnWithWhatTheFolderHolds()
    {
        using var device = new Device();
        device.Write("picked/saves/slot2.json", "theirs").Write("picked/mods/installed.json", "mods").Write("picked/options.json", OptionsOf("3"));
        Expect.Equal(FolderHolds.Ours, ChosenFolder.Holds(device.Picked, device.Choice.Game));
        device.Choice.MoveInto(device.Picked, device.Choice.Game, withTheirs: true);
        Expect.Equal("theirs", device.Read("picked/saves/slot2.json"));
        Expect.Equal("3", Options.Load(Path.Combine(device.Picked, "options.json"), Options.StandardBindings).Settings["Volume"]);
        Expect.Equal(device.Picked, device.Choice.Folder);
        Expect.Equal(3, Directory.GetFileSystemEntries(device.Picked).Length);
    }

    /// <summary>Options in the folder alone are the game's too, and where both have some, the ones not gone on with are kept under another name.</summary>
    [Check]
    public void TheOptionsNotGoneOnWithAreKeptUnderAnotherName()
    {
        foreach (bool withTheirs in (bool[])[true, false])
        {
            using var device = new Device();
            device.Write("game/options.json", OptionsOf("3")).Write("picked/options.json", OptionsOf("7"));
            Expect.Equal(FolderHolds.Ours, ChosenFolder.Holds(device.Picked, device.Choice.Game));
            Expect.True(ChosenFolder.HoldsAny(device.Choice.Game));
            device.Choice.MoveInto(device.Picked, device.Choice.Game, withTheirs);
            Expect.Equal(OptionsOf(withTheirs ? "7" : "3"), device.Read("picked/options.json"));
            Expect.Equal(OptionsOf(withTheirs ? "3" : "7"), device.Read("picked/options.json.replaced"));
            Expect.False(ChosenFolder.HoldsAny(device.Choice.Game));
        }
    }

    /// <summary>A folder with another program's options in it is not taken, and they are left as they are.</summary>
    [Check]
    public void AFolderWithAnothersOptionsIsNotTaken()
    {
        using var device = new Device();
        device.Write("picked/options.json", "{\"theme\": \"dark\"}").Write("game/options.json", OptionsOf("3"));
        Expect.Equal(FolderHolds.Others, ChosenFolder.Holds(device.Picked, device.Choice.Game));
        Expect.Equal("{\"theme\": \"dark\"}", device.Read("picked/options.json"));
    }

    /// <summary>Where both have saves, the ones not gone on with are kept in the folder under another name, whichever they are, and again when there are some so already.</summary>
    [Check]
    public void TheSavesNotGoneOnWithAreKeptUnderAnotherName()
    {
        foreach (bool withTheirs in (bool[])[true, false])
        {
            using var device = new Device();
            device.Write("game/saves/slot1.json", "mine").Write("picked/saves/slot1.json", "theirs").Write("picked/saves.replaced/slot1.json", "older").Write("picked/mods/installed.json", "their mods");
            device.Choice.MoveInto(device.Picked, device.Choice.Game, withTheirs);
            Expect.Equal(withTheirs ? "theirs" : "mine", device.Read("picked/saves/slot1.json"));
            Expect.Equal(withTheirs ? "mine" : "theirs", device.Read("picked/saves.replaced-2/slot1.json"));
            Expect.Equal("older", device.Read("picked/saves.replaced/slot1.json"));
            Expect.Equal("their mods", device.Read(withTheirs ? "picked/mods/installed.json" : "picked/mods.replaced/installed.json"));
            Expect.False(ChosenFolder.HoldsAny(device.Choice.Game));
        }
    }

    /// <summary>A folder with another program's saves in it is not taken, nor the saves' folder itself, nor one in what is to be moved; nothing there is touched.</summary>
    [Check]
    public void AFolderWithAnothersFilesIsNotTaken()
    {
        using var device = new Device();
        device.Write("picked/saves/another.srm", "another's").Write("game/saves/slot1.json", "mine").Write("game/mods/installed.json", "mods").Write("game/mods/a/1/mod.json", "a");
        foreach (string folder in (string[])[device.Picked, Path.Combine(device.Choice.Game, "saves"), Path.Combine(device.Choice.Game, "mods", "a")])
        {
            Expect.Equal(FolderHolds.Others, ChosenFolder.Holds(folder, device.Choice.Game));
            Expect.Throws<InvalidOperationException>(() => device.Choice.MoveInto(folder, device.Choice.Game, withTheirs: false));
        }

        Expect.Equal("another's", device.Read("picked/saves/another.srm"));
        Expect.Equal("mine", device.Read("game/saves/slot1.json"));
        Expect.False(device.Choice.IsAnswered);
    }

    /// <summary>Going on without a folder is an answer too, asked no more until the player asks to be, and kept as it was where they then leave it.</summary>
    [Check]
    public void GoingOnWithoutIsAskedNoMoreUntilThePlayerAsks()
    {
        using var device = new Device();
        device.Choice.GoWithout();
        Expect.True(device.Choice.IsAnswered && !device.Choice.IsAskedAgain && device.Choice.Folder is null);
        device.Choice.MoveInto(device.Picked, device.Choice.Game, withTheirs: false);
        device.Choice.AskAgain();
        Expect.True(device.Choice.IsAskedAgain);
        device.Choice.KeepAsItIs();
        Expect.True(!device.Choice.IsAskedAgain && device.Choice.Folder == device.Picked);
    }

    /// <summary>A folder the system's chooser names by an address is found by its path, on the device's storage and on a card, and one of another place is not.</summary>
    [Check]
    public void AnAddressOfTheDevicesStorageIsAPath()
    {
        const string tree = "content://com.android.externalstorage.documents/tree/", primary = "/storage/emulated/0";
        Expect.Equal("/storage/emulated/0/Documents/My Saves", SharedStorage.PathOf(tree + "primary%3ADocuments%2FMy%20Saves", primary));
        Expect.Equal("/storage/emulated/0", SharedStorage.PathOf(tree + "primary%3A", primary));
        Expect.Equal("/storage/1A2B-3C4D/Rebirth", SharedStorage.PathOf(tree + "1A2B-3C4D%3ARebirth", primary));
        Expect.True(SharedStorage.PathOf("content://com.example.cloud/tree/7", primary) is null);
    }

    /// <summary>What the screen says stands above its choices in every language, on the standard screen.</summary>
    [Check]
    public void TheScreensWordsFitInEveryLanguage()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var screen = new Control { Size = GameSession.StandardScreen };
        Label words = ChosenFolderScreen.LabelOfWords();
        screen.AddChild(words);
        TestRunner.Stage.AddChild(screen);
        try
        {
            var over = new List<string>();
            foreach (string language in content.DataNamesIn("languages"))
            {
                GameText text = GameText.Read(content, $"languages/{language}.json");
                foreach (string name in (string[])[ChosenFolderScreen.AskWords, ChosenFolderScreen.AgainWords, ChosenFolderScreen.LostWords, ChosenFolderScreen.RefusedWords,
                    ChosenFolderScreen.ElsewhereWords, ChosenFolderScreen.NotAllowedWords, ChosenFolderScreen.FailedWords, ChosenFolderScreen.BothWords, ChosenFolderScreen.MovingWords])
                {
                    words.Text = text.Get(name).Replace("{folder}", "Documents/Super Metroid Rebirth", StringComparison.Ordinal).Replace("{error}", "Documents/Super Metroid Rebirth", StringComparison.Ordinal);
                    float tall = words.GetMinimumSize().Y, room = screen.Size.Y * (words.AnchorBottom - words.AnchorTop);
                    if (tall > room)
                        over.Add($"{language}'s {name}: {tall} of {room}");
                }
            }

            Expect.Equal("", string.Join("; ", over));
        }
        finally
        {
            screen.GetParent().RemoveChild(screen);
            screen.Free();
        }
    }

    /// <summary>The text of a file of options as the game writes it, with the setting Volume at <paramref name="volume"/>.</summary>
    private static string OptionsOf(string volume)
    {
        string file = Path.Combine(Path.GetTempPath(), "engine-checks", "options-" + Guid.NewGuid().ToString("N") + ".json");
        Options options = Options.Load(file, Options.StandardBindings);
        options.Settings["Volume"] = volume;
        options.Save();
        string text = File.ReadAllText(file);
        File.Delete(file);
        return text;
    }

    /// <summary>A device's storage, with the game's own folder and one the player picks, in a throwaway folder.</summary>
    private sealed class Device : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "engine-checks", "device-" + Guid.NewGuid().ToString("N"));

        public Device()
        {
            Directory.CreateDirectory(Path.Combine(_root, "game"));
            Directory.CreateDirectory(Picked);
            Choice = new ChosenFolder(Path.Combine(_root, "game"));
        }

        public ChosenFolder Choice { get; }

        public string Picked => Path.Combine(_root, "picked");

        public Device Write(string path, string text)
        {
            string file = Path.Combine(_root, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text);
            return this;
        }

        public string Read(string path) => File.ReadAllText(Path.Combine(_root, path));

        public void Dispose() => Directory.Delete(_root, recursive: true);
    }
}
