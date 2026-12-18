using System.IO.Compression;
using Engine.Content;
using Godot;
using Rebirth.Json;

namespace Engine.Tests.Content;

/// <summary>
/// Checks of mods (#4860): data laid key by key (<see cref="JsonLayers"/>), the folders of the mods switched on laid over
/// a library (<see cref="ContentLibrary.LayOver"/>), and the mods installed, switched, kept in the order installed and taken away
/// (<see cref="InstalledMods"/>).
/// </summary>
public sealed class ModChecks
{
    [Check]
    public void AKeyALayerLeavesOutIsTheNextLayersAndOneItGivesIsItsOwn()
    {
        string merged = JsonLayers.Merge(["{\"a\": 1}", "{\"a\": 0, \"b\": 2}"]);
        Expect.Equal("{\"a\":1,\"b\":2}", merged);
    }

    [Check]
    public void AnObjectIsLaidKeyByKeySoThatALayerChangesOnlyWhatItNames()
    {
        string merged = JsonLayers.Merge(["{\"mediums\": {\"air\": {\"gravity\": 5}}}", "{\"mediums\": {\"air\": {\"gravity\": 1, \"limit\": 9}, \"water\": {\"gravity\": 2}}}"]);
        Expect.Equal("{\"mediums\":{\"air\":{\"gravity\":5,\"limit\":9},\"water\":{\"gravity\":2}}}", merged);
    }

    /// <summary>The owner's ruling: "a missing key cascades. An explicit null is returned as null."</summary>
    [Check]
    public void AKeyALayerGivesAsNullIsNullThoughALaterLayerGivesIt()
    {
        string merged = JsonLayers.Merge(["{\"a\": null}", "{\"a\": 5}", "{\"a\": 0, \"b\": 1}"]);
        Expect.Equal("{\"a\":null,\"b\":1}", merged);
    }

    [Check]
    public void TheFirstLayerToGiveAKeyGivesIt()
    {
        Expect.Equal("{\"a\":1}", JsonLayers.Merge(["{\"a\": 1}", "{\"a\": 2}", "{\"a\": 3}"]));
        Expect.Equal("{\"a\":2}", JsonLayers.Merge(["{}", "{\"a\": 2}", "{\"a\": 3}"]));
    }

    [Check]
    public void AnArrayOrAValueIsTakenWholeAndANumberKeepsItsText()
    {
        string merged = JsonLayers.Merge(["{\"list\": [1], \"speed\": 1.50}", "{\"list\": [1, 2], \"speed\": 3, \"name\": \"a \\\"b\\\"\"}"]);
        Expect.Equal("{\"list\":[1],\"speed\":1.50,\"name\":\"a \\\"b\\\"\"}", merged);
    }

    /// <summary>What the reader of one file allows, the laying of several allows (#4974).</summary>
    [Check]
    public void CommentsAndACommaAfterTheLastValueAreAllowedInALayer()
    {
        string merged = JsonLayers.Merge(["// first\n{\"a\": 1 /* one */, // more\n}", "{\"a\": 0, /* } */ \"b\": 2,}"]);
        Expect.Equal("{\"a\":1,\"b\":2}", merged);
    }

    [Check]
    public void ALayerThatIsNotJsonIsAnError() =>
        Expect.Throws<JsonReadException>(() => JsonLayers.Merge(["{\"a\": ", "{}"]));

    /// <summary>A file is read from the first mod laid over the library that holds it, and from the assets where none does.</summary>
    [Check]
    public void AFileIsReadFromTheFirstModThatHoldsIt()
    {
        using var assets = new TempAssets().With("data/thing.txt", "assets").With("data/other.txt", "assets");
        using var first = new ModFolder().With("data/thing.txt", "first");
        using var second = new ModFolder().With("data/thing.txt", "second").With("data/other.txt", "second");
        Expect.True(assets.Library.LayOver([first.Folder, second.Folder]));
        Expect.Equal("first", File.ReadAllText(assets.Library.FileOf("data/thing.txt")));
        Expect.Equal("second", File.ReadAllText(assets.Library.FileOf("data/other.txt")));
        Expect.False(assets.Library.LayOver([first.Folder, second.Folder]), "the same folders laid again change nothing");
        Expect.True(assets.Library.LayOver([]));
        Expect.Equal("assets", File.ReadAllText(assets.Library.FileOf("data/thing.txt")));
    }

    /// <summary>
    /// A mod's list of the pictures' names is laid over the tree's as any data file is: a name it gives an id shows the
    /// mod's stored file of that id, turned as it says, at the size the tree gives where it gives none; a name it adds is
    /// a picture, sharing its file with the names that show it; and with the mod taken away the tree's are read again.
    /// </summary>
    [Check]
    public void AModsPictureNamesAndStoredPicturesAreLaidOverTheTrees()
    {
        static byte[] Png(Color left, Color right)
        {
            Image image = Image.CreateEmpty(2, 1, false, Image.Format.Rgba8);
            image.SetPixel(0, 0, left);
            image.SetPixel(1, 0, right);
            return image.SavePngToBuffer();
        }

        using var assets = new TempAssets().WithBytes("samus/a.png", Png(Colors.Black, Colors.White));
        const string Id = "00112233aabbccdd";
        string stored = $"pictures/{Id[..2]}/{Id}.png";
        using var mod = new ModFolder().With(PictureNames.File,
            $"{{\"pictures\": {{\"samus/a.png\": {{\"id\": \"{Id}\", \"turn\": 1}}, \"samus/b.png\": {{\"id\": \"{Id}\", \"turn\": 1, \"size\": [2, 1]}}}}}}");
        Directory.CreateDirectory(Path.Combine(mod.Folder, "pictures", Id[..2]));
        File.WriteAllBytes(Path.Combine(mod.Folder, stored), Png(Colors.Red, Colors.Blue));
        ContentLibrary library = assets.Library;
        Expect.False(library.Has("samus/b.png"), "the tree names no b");

        library.LayOver([mod.Folder]);
        Expect.True(library.Has("samus/b.png"), "the mod's name is a picture");
        Expect.Equal(Path.GetFullPath(Path.Combine(mod.Folder, stored)), library.FileOf("samus/a.png"));
        Image laid = library.ReadPicture("samus/a.png");
        Expect.Equal($"{new Vector2I(2, 1)} {Colors.Blue.ToHtml()} {Colors.Red.ToHtml()}", $"{laid.GetSize()} {laid.GetPixel(0, 0).ToHtml()} {laid.GetPixel(1, 0).ToHtml()}",
            "a shows the mod's file flipped, at the tree's size");
        Expect.Equal("samus/a.png samus/b.png", string.Join(" ", library.TwinsOf("samus/b.png")));

        library.LayOver([]);
        Expect.False(library.Has("samus/b.png"), "the mod taken away, its name is gone");
        Image own = library.ReadPicture("samus/a.png");
        Expect.Equal($"{Colors.Black.ToHtml()} {Colors.White.ToHtml()}", $"{own.GetPixel(0, 0).ToHtml()} {own.GetPixel(1, 0).ToHtml()}", "a shows the tree's file again");
    }

    /// <summary>A data file is read key by key from the mods that give it, in their order, and the assets.</summary>
    [Check]
    public void ADataFileIsReadKeyByKeyFromTheModsAndTheAssets()
    {
        using var assets = new TempAssets().With("data/values.json", "{\"a\": 0, \"b\": 0, \"c\": 0}");
        using var first = new ModFolder().With("data/values.json", "{\"a\": 1}");
        using var second = new ModFolder().With("data/values.json", "{\"a\": 2, \"b\": null}");
        assets.Library.LayOver([first.Folder, second.Folder]);
        string read = "";
        assets.Library.ReadData("data/values.json", json => read = json);
        Expect.Equal("{\"a\":1,\"b\":null,\"c\":0}", read);
    }

    /// <summary>A language a mod gives is listed with the assets' own.</summary>
    [Check]
    public void TheDataNamesInAFolderAreTheModsAndTheAssets()
    {
        using var assets = new TempAssets().With("languages/english.json", "{}");
        using var mod = new ModFolder().With("languages/klingon.json", "{}").With("languages/english.json", "{}");
        assets.Library.LayOver([mod.Folder]);
        Expect.Equal("english klingon", string.Join(" ", assets.Library.DataNamesIn("languages")));
    }

    /// <summary>A music pack zipped as a mod, installed and laid, plays its track in place of the game's (#4860's acceptance).</summary>
    [Check]
    public void AMusicPackInstalledPlaysItsTrackInPlaceOfTheGames()
    {
        using var assets = new TempAssets().WithBytes("music/hum.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        using var store = new ModStore();
        var track = new byte[8 + 300 * 4];
        "MSU1"u8.CopyTo(track);
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("pack"), ("music/hum.pcm", track)), folder));
        assets.Library.LayOver(store.Mods.Layers(playHeld: false));
        Expect.True(assets.Library.LoadMusic("music/hum.ogg", loops: true) is AudioStreamWav, "the pack's MSU-1 track plays");
        store.Mods.Uninstall("pack");
        assets.Library.LayOver(store.Mods.Layers(playHeld: false));
        Expect.True(assets.Library.LoadMusic("music/hum.ogg", loops: true) is AudioStreamOggVorbis, "uninstalled, the game's own plays again");
    }

    /// <summary>
    /// A mod updated in place, its folder where it was, is read again as it is laid again: its data is the new version's, not
    /// what was read of the old one when it was first laid.
    /// </summary>
    [Check]
    public void AModUpdatedInItsFolderIsReadAgain()
    {
        using var assets = new TempAssets().With("data/thing.json", "{\"value\": 0}");
        using var store = new ModStore();
        InstalledMod first = store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("pack"), ("data/thing.json", "{\"value\": 1}"u8.ToArray())), folder));
        Expect.Equal(Path.Combine(store.Folder, "pack"), first.Folder);
        assets.Library.LayOver(store.Mods.Layers(playHeld: false));
        InstalledMod second = store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("pack", "2"), ("data/thing.json", "{\"value\": 2}"u8.ToArray())), folder));
        Expect.Equal(first.Folder, second.Folder);
        assets.Library.LayOverChanged(store.Mods.Layers(playHeld: false));
        string read = "";
        assets.Library.ReadData("data/thing.json", text => read = text);
        Expect.True(read.Contains('2', StringComparison.Ordinal), $"the new version's data is read, not {read}");
    }

    /// <summary>
    /// A mod made for another version of the game is held off, though switched on: none of it is laid, nothing that needs it
    /// finds it on, and it is not set aside as wrong (#5180); a developer's build, of no version, plays with it.
    /// </summary>
    [Check]
    public void AModMadeForAnotherGameIsHeldOff()
    {
        static (string, byte[]) Made(string id, string games, string requires = "") => (InstalledMods.ManifestFile, System.Text.Encoding.UTF8.GetBytes(
            $"{{\"id\": \"{id}\", \"name\": \"{id}\", \"version\": \"1.0.0\", \"game_versions\": \"{games}\"{requires}}}"));
        string was = ProjectSettings.GetSetting(NuGetVersion.VersionSetting, "").AsString();
        using var store = new ModStore();
        try
        {
            ProjectSettings.SetSetting(NuGetVersion.VersionSetting, "2.1.0");
            store.Mods.Install(folder => InstalledMods.Unpack(Archive(Made("old", "[2.0.0, 2.0.9]"), ("data/a.txt", "1"u8.ToArray())), folder));
            store.Mods.Install(folder => InstalledMods.Unpack(Archive(Made("fits", "2.1.0"), ("data/b.txt", "2"u8.ToArray())), folder));
            var again = new InstalledMods(store.Folder, _ => true);
            Expect.True(again.Find("old").On, "its switch is kept as it was");
            Expect.False(again.IsMadeForGame(again.Find("old")), "2.0.0 TO 2.0.9 is not made for 2.1.0");
            Expect.True(again.IsMadeForGame(again.Find("fits")), "2.1.0 OR LATER is");
            Expect.Equal(again.Find("fits").Folder, string.Join("|", again.Layers(playHeld: false)));
            Expect.Equal<ModFailure?>(null, again.Unfit(Engine.Mods.ModThings.Api));

            store.Mods.Install(folder => InstalledMods.Unpack(Archive(Made("needs", "2.1.0", ", \"requires\": {\"old\": \"1.0.0\"}")), folder));
            var needing = new InstalledMods(store.Folder, _ => true);
            Expect.Equal("needs", needing.Unfit(Engine.Mods.ModThings.Api)?.Mod, "a mod that needs it finds it off");

            ProjectSettings.SetSetting(NuGetVersion.VersionSetting, "");
            var developers = new InstalledMods(store.Folder, _ => true);
            Expect.True(developers.Layers(playHeld: false).Contains(developers.Find("old").Folder), "a developer's build lays it");
            Expect.Equal<ModFailure?>(null, developers.Unfit(Engine.Mods.ModThings.Api));
        }
        finally
        {
            ProjectSettings.SetSetting(NuGetVersion.VersionSetting, was);
        }
    }

    [Check]
    public void AModIsInstalledSwitchedKeptInTheOrderInstalledAndTakenAway()
    {
        using var store = new ModStore();
        InstalledMod first = store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("first"), ("data/a.txt", "1"u8.ToArray())), folder));
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("second"), ("data/a.txt", "2"u8.ToArray())), folder));
        store.Mods.AddSource("someone/mods");
        Expect.Equal("first second", Ids(store.Mods));
        Expect.True(File.Exists(Path.Combine(first.Folder, "data", "a.txt")));
        Expect.Equal(2, store.Mods.Layers(playHeld: false).Count);

        // A new mod goes last, whatever its name: the order is not the list's A to Z.
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("another"), ("data/a.txt", "3"u8.ToArray())), folder));
        Expect.Equal("first second another", Ids(store.Mods));
        store.Mods.Uninstall("another");
        store.Mods.Switch("second", on: false);
        Expect.Equal(1, store.Mods.Layers(playHeld: false).Count);

        // The list is kept: another store over the same folder finds them as they were left.
        var again = new InstalledMods(store.Folder, _ => true);
        Expect.Equal("first second", Ids(again));
        Expect.False(again.Find("second").On);
        Expect.Equal("someone/mods", again.Sources.Single());

        store.Mods.Uninstall("first");
        Expect.Equal("second", Ids(store.Mods));
        Expect.False(Directory.Exists(first.Folder));
    }

    /// <summary>A name in the list of the mods installed that the game does not know is passed over, its own and a mod's (#5096).</summary>
    [Check]
    public void WhatTheListOfModsSaysThatIsNotKnownIsPassedOver()
    {
        using var store = new ModStore();
        Directory.CreateDirectory(Path.Combine(store.Folder, "old"));
        (string name, byte[] manifest) = Manifest("old", "1");
        File.WriteAllBytes(Path.Combine(store.Folder, "old", name), manifest);
        File.WriteAllText(Path.Combine(store.Folder, "installed.json"),
            "{ \"mods\": [ { \"id\": \"old\", \"on\": true, \"later\": 1 } ], \"sources\": [ \"a/b\" ], \"checked\": [ \"2.1.0|old/1\" ] }");
        Expect.True(store.Mods.Find("old").On);
        Expect.Equal("a/b", string.Join(" ", store.Mods.Sources));
    }

    /// <summary>
    /// A mod listed whose folder or manifest is gone or wrong keeps no other from being read (#5113): it stays in its place,
    /// is not laid, says what is wrong, and is as it was once installed again, or goes as it is uninstalled.
    /// </summary>
    [Check]
    public void AModThatCannotBeReadStaysInTheListAndIsNotLaid()
    {
        using var store = new ModStore();
        foreach (string id in (string[])["gone", "bare", "wrong", "other"])
            store.Mods.Install(folder => InstalledMods.Unpack(Archive(OptionsManifest(id, ("part", false)), ("options/part/x.txt", [1])), folder));
        InstalledMod fine = store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("fine")), folder));
        store.Mods.SwitchOption("bare", "part", on: true);
        string ManifestIn(string id) => Path.Combine(store.Mods.Find(id).Folder, InstalledMods.ManifestFile);
        Directory.Delete(store.Mods.Find("gone").Folder, recursive: true);
        File.Delete(ManifestIn("bare"));
        File.WriteAllText(ManifestIn("wrong"), "{");
        File.WriteAllBytes(ManifestIn("other"), Manifest("fine").Bytes);

        var again = new InstalledMods(store.Folder, static _ => true);
        Expect.Equal("gone bare wrong other fine", Ids(again));
        Expect.Equal("mod_no_folder mod_no_manifest mod.json mod.json ", string.Join(" ", again.All.Select(mod => mod.Unread?.Words?.Name ?? mod.Unread?.File)));
        Expect.Equal(fine.Folder, again.Layers(playHeld: false).Single());

        again.Uninstall("gone");
        InstalledMod mended = again.Install(folder => InstalledMods.Unpack(Archive(OptionsManifest("bare", ("part", false)), ("options/part/x.txt", [1])), folder));
        Expect.Equal("bare wrong other fine", Ids(again));
        Expect.True(mended.Unread is null && mended.Options.Single().On, "it is read again, its option as the player had it");
    }

    /// <summary>A mod installed again takes the place of the one of its id: its place in the order and its switch are kept.</summary>
    [Check]
    public void AModInstalledAgainKeepsItsPlaceAndItsSwitch()
    {
        using var store = new ModStore();
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("a"), ("x.txt", "old"u8.ToArray())), folder));
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("b")), folder));
        store.Mods.Switch("a", on: false);
        InstalledMod updated = store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("a", "2"), ("y.txt", "new"u8.ToArray())), folder));
        Expect.Equal("a b", Ids(store.Mods));
        Expect.False(updated.On);
        Expect.Equal("2", updated.Manifest.Version);
        Expect.False(File.Exists(Path.Combine(updated.Folder, "x.txt")), "the old version's files are gone");
        Expect.True(File.Exists(Path.Combine(updated.Folder, "y.txt")));
    }

    [Check]
    public void AnArchiveWithItsModInOneFolderIsInstalled()
    {
        using var store = new ModStore();
        InstalledMod mod = store.Mods.Install(folder => InstalledMods.Unpack(Archive(("pack-1.0/" + InstalledMods.ManifestFile, Manifest("pack").Bytes), ("pack-1.0/music/a.pcm", [1])), folder));
        Expect.True(File.Exists(Path.Combine(mod.Folder, "music", "a.pcm")));
    }

    /// <summary>
    /// A zip is a mod's archive where it holds a manifest at its top or at the top of its one folder, and something the game
    /// makes a mod of where it holds none there (#4884); the manifest of a mod the game makes is named for what it was made
    /// of, its id made of the name.
    /// </summary>
    [Check]
    public void AnArchiveHoldsAManifestAtItsTopOrAtTheTopOfItsOneFolder()
    {
        Expect.True(InstalledMods.HoldsManifest(Archive(Manifest("a"))));
        Expect.True(InstalledMods.HoldsManifest(Archive(("pack/" + InstalledMods.ManifestFile, Manifest("a").Bytes))));
        Expect.False(InstalledMods.HoldsManifest(Archive(("pack/deeper/" + InstalledMods.ManifestFile, Manifest("a").Bytes), ("crt/a.slangp", []))));
        Expect.False(InstalledMods.HoldsManifest(Archive(("crt/a.slangp", []))));
        Rebirth.Values.ModManifestData made = InstalledMods.MadeManifest("sprite", "Zero Suit 2");
        Expect.Equal("sprite-zero-suit-2 Zero Suit 2 1 0", $"{made.Id} {made.Name} {made.Version} {made.GameVersions}");
    }

    /// <summary>An archive that cannot be installed changes nothing: the mod installed under its id stays as it was.</summary>
    [Check]
    public void AnArchiveThatCannotBeInstalledChangesNothing()
    {
        using var store = new ModStore();
        InstalledMod kept = store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("a"), ("x.txt", "kept"u8.ToArray())), folder));
        Expect.Throws<InvalidDataException>(() => store.Mods.Install(folder => InstalledMods.Unpack(Archive(("x.txt", "no manifest"u8.ToArray())), folder)));
        Expect.Throws<InvalidDataException>(() => store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("a"), ("../escaped.txt", [1])), folder)));
        Expect.Throws<InvalidDataException>(() => store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("Not An Id")), folder)));
        Expect.Throws<InvalidDataException>(() => store.Mods.Install(folder => InstalledMods.Unpack(new ZipArchive(new MemoryStream("not a zip"u8.ToArray())), folder)));
        Expect.Throws<InvalidDataException>(() => store.Mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "../out.txt"), "")));
        Expect.Throws<InvalidDataException>(() => store.Mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "x.txt"), "")));
        Expect.Equal("a", Ids(store.Mods));
        Expect.Equal("kept", File.ReadAllText(Path.Combine(kept.Folder, "x.txt")));
        Expect.False(File.Exists(Path.Combine(store.Folder, "escaped.txt")));
    }

    /// <summary>While play is held to the game's own, the mods that change play are not laid; those of look or sound alone are.</summary>
    [Check]
    public void AModThatChangesPlayIsNotLaidWhilePlayIsHeld()
    {
        using var store = new ModStore(path => path.EndsWith(".png", StringComparison.Ordinal));
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("look"), ("samus/a.png", [1])), folder));
        store.Mods.Install(folder => InstalledMods.Unpack(Archive(Manifest("physics"), ("samus/samus.json", "{}"u8.ToArray()), ("samus/b.png", [1])), folder));
        Expect.False(store.Mods.Find("look").ChangesPlay);
        Expect.True(store.Mods.Find("physics").ChangesPlay);
        Expect.Equal(2, store.Mods.Layers(playHeld: false).Count);
        Expect.Equal(store.Mods.Find("look").Folder, store.Mods.Layers(playHeld: true).Single());
    }

    /// <summary>
    /// A mod's options (#4859) are laid over its own files while the mod and the option are both on, the first option over
    /// the rest, each as its manifest has it until the player switches it; the player's choices are kept in the list, and
    /// through the mod installed again; and while play is held, an option that changes play is not laid.
    /// </summary>
    [Check]
    public void AModsOptionsAreLaidOverItsOwnFilesWhileTheyAreOn()
    {
        using var store = new ModStore(path => path.EndsWith(".png", StringComparison.Ordinal));
        ZipArchive Mod() => Archive(OptionsManifest("m", ("a", true), ("b", false)), ("look.png", [1]), ("options/a/samus/samus.json", "{}"u8.ToArray()),
            ("options/b/look.png", [2]));
        store.Mods.Install(folder => InstalledMods.Unpack(Mod(), folder));
        InstalledMod mod = store.Mods.Find("m");
        string own = mod.Folder, a = Path.Combine(own, InstalledMods.OptionsFolder, "a"), b = Path.Combine(own, InstalledMods.OptionsFolder, "b");
        Expect.Equal(string.Join("|", a, own), string.Join("|", store.Mods.Layers(playHeld: false)), "the option on by its manifest, over the mod's own files");
        Expect.Equal(own, string.Join("|", store.Mods.Layers(playHeld: true)), "the option that changes play set aside");

        store.Mods.SwitchOption("m", "b", on: true);
        store.Mods.SwitchOption("m", "a", on: false);
        Expect.Equal(string.Join("|", b, own), string.Join("|", store.Mods.Layers(playHeld: false)), "the options as switched");
        Expect.True(store.Mods.Find("m").ChangesPlay, "a mod with an option that changes play changes play");
        Expect.Equal(string.Join("|", b, own), string.Join("|", new InstalledMods(store.Folder, _ => true).Layers(playHeld: false)), "the choices kept in the list");
        store.Mods.Install(folder => InstalledMods.Unpack(Mod(), folder));
        Expect.Equal(string.Join("|", b, own), string.Join("|", store.Mods.Layers(playHeld: false)), "the choices kept through the mod installed again");
        store.Mods.Switch("m", on: false);
        Expect.Equal(0, store.Mods.Layers(playHeld: false).Count, "no option of a mod switched off");
        Expect.Throws<KeyNotFoundException>(() => store.Mods.SwitchOption("m", "c", on: true));
    }

    /// <summary>A mod's files are the player's to change: with an option's folder gone, one added that is no option's, and a preview gone, it is found as it is, without that option.</summary>
    [Check]
    public void AModWhosePlayerChangedItsFilesIsFoundAsItIs()
    {
        using var store = new ModStore();
        InstalledMod mod = store.Mods.Install(folder => InstalledMods.Unpack(Archive(
            (InstalledMods.ManifestFile, "{\"id\": \"m\", \"name\": \"m\", \"version\": \"1\", \"game_versions\": \"\", \"previews\": [\"a.png\"], \"options\": [{\"id\": \"a\", \"name\": \"a\", \"on\": true}, {\"id\": \"b\", \"name\": \"b\", \"on\": true}]}"u8.ToArray()),
            ("a.png", [1]), ("options/a/x.txt", [1]), ("options/b/x.txt", [2])), folder));
        Directory.Delete(Path.Combine(mod.Folder, InstalledMods.OptionsFolder, "a"), recursive: true);
        Directory.CreateDirectory(Path.Combine(mod.Folder, InstalledMods.OptionsFolder, "mine"));
        File.Delete(Path.Combine(mod.Folder, "a.png"));
        var again = new InstalledMods(store.Folder, static _ => true);
        Expect.Equal("b", string.Join(" ", again.Find("m").Options.Select(option => option.Id)));
        Expect.Equal(string.Join("|", Path.Combine(mod.Folder, InstalledMods.OptionsFolder, "b"), mod.Folder), string.Join("|", again.Layers(playHeld: false)));
    }

    /// <summary>
    /// A mod's tags are words given once each, and its previews paths in it to PNGs; a mod whose manifest gives them
    /// otherwise is not installed.
    /// </summary>
    [Check]
    public void AModsTagsAndPreviewsAreReadFromItsManifest()
    {
        using var store = new ModStore();
        static (string, byte[]) About(string tags, string previews) => (InstalledMods.ManifestFile, System.Text.Encoding.UTF8.GetBytes(
            $"{{\"id\": \"m\", \"name\": \"m\", \"version\": \"1\", \"author\": \"\", \"game_versions\": \"\", \"tags\": [{tags}], \"previews\": [{previews}]}}"));

        store.Mods.Install(folder => InstalledMods.Unpack(Archive(About("\"physics\", \"look\"", "\"previews/a.png\"")), folder));
        Expect.Equal("physics look", string.Join(" ", store.Mods.Find("m").Manifest.Tags ?? []));
        Expect.Equal("previews/a.png", string.Join(" ", store.Mods.Find("m").Manifest.Previews ?? []));

        foreach ((string tags, string previews, string what) in new[]
        {
            ("\"look\", \"Look\"", "", "a tag given twice"),
            ("\" look\"", "", "a tag beginning with a space"),
            ("", "\"../a.png\"", "a preview outside the mod"),
            ("", "\"a.jpg\"", "a preview not a .png"),
        })
        {
            using var refused = new ModStore();
            Expect.Throws<InvalidDataException>(() => refused.Mods.Install(folder => InstalledMods.Unpack(Archive(About(tags, previews)), folder)), what);
            Expect.Equal(0, refused.Mods.All.Count, what);
        }
    }

    [Check]
    public void NoModsAreKeptWhereNoneCanBeInstalled()
    {
        Expect.Equal(0, InstalledMods.None.All.Count);
        Expect.Equal(0, InstalledMods.None.Layers(playHeld: false).Count);
        Expect.Throws<InvalidOperationException>(() => InstalledMods.None.Install(folder => InstalledMods.Unpack(Archive(Manifest("a")), folder)));
    }

    private static string Ids(InstalledMods mods) => string.Join(" ", mods.All.Select(mod => mod.Id));

    /// <summary>A manifest at the archive's top, of the mod <paramref name="id"/>, naming no maker, as a mod need not.</summary>
    private static (string Name, byte[] Bytes) Manifest(string id, string version = "1") =>
        (InstalledMods.ManifestFile, System.Text.Encoding.UTF8.GetBytes($"{{\"id\": \"{id}\", \"name\": \"{id}\", \"version\": \"{version}\", \"game_versions\": \"\"}}"));

    /// <summary>A manifest at the archive's top, of the mod <paramref name="id"/> with <paramref name="options"/>, each on or off as it is installed.</summary>
    private static (string Name, byte[] Bytes) OptionsManifest(string id, params (string Id, bool On)[] options) =>
        (InstalledMods.ManifestFile, System.Text.Encoding.UTF8.GetBytes(
            $"{{\"id\": \"{id}\", \"name\": \"{id}\", \"version\": \"1\", \"author\": \"\", \"game_versions\": \"\", \"options\": [{string.Join(", ", options.Select(option =>
                $"{{\"id\": \"{option.Id}\", \"name\": \"{option.Id}\", \"on\": {(option.On ? "true" : "false")}}}"))}]}}"));

    /// <summary>A zip of <paramref name="files"/>, each by its name in it, open to be read.</summary>
    private static ZipArchive Archive(params (string Name, byte[] Bytes)[] files)
    {
        var bytes = new MemoryStream();
        using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach ((string name, byte[] content) in files)
            {
                using Stream entry = zip.CreateEntry(name).Open();
                entry.Write(content);
            }
        }

        return new ZipArchive(bytes, ZipArchiveMode.Read);
    }

    /// <summary>A throwaway folder of a mod's files, as laid over a library.</summary>
    private sealed class ModFolder : IDisposable
    {
        public string Folder { get; } = Path.Combine(Path.GetTempPath(), "engine-checks", "mod-" + Guid.NewGuid().ToString("N"));

        public ModFolder() => Directory.CreateDirectory(Folder);

        public ModFolder With(string path, string text)
        {
            string file = Path.Combine(Folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file) ?? Folder);
            File.WriteAllText(file, text);
            return this;
        }

        public void Dispose() => Directory.Delete(Folder, recursive: true);
    }

    /// <summary>A throwaway folder the mods are installed in, every file of a mod look or sound unless <paramref name="isLookOrSound"/> says otherwise.</summary>
    private sealed class ModStore(Func<string, bool>? isLookOrSound = null) : IDisposable
    {
        public string Folder { get; } = Path.Combine(Path.GetTempPath(), "engine-checks", "mods-" + Guid.NewGuid().ToString("N"));

        private InstalledMods? _mods;

        public InstalledMods Mods => _mods ??= new InstalledMods(Folder, isLookOrSound ?? (_ => true));

        public void Dispose()
        {
            if (Directory.Exists(Folder))
                Directory.Delete(Folder, recursive: true);
        }
    }
}
