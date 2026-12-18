using System.IO.Compression;
using System.Text.RegularExpressions;

namespace Engine.Content;

/// <summary>
/// The mods installed in the game's own data (#4860): each a folder of files laid out as the assets tree is, with its
/// manifest (<c>mod.json</c>) at its top, unpacked from an archive or downloaded, and the list of them, each switched on
/// or off, in <c>installed.json</c> beside them, with the places the player added to find mods in. They are installed,
/// switched and taken away only through the game, and nothing else writes where they lie, so the assets made again with
/// an update leave them as they are. The mods are kept in the order they were first installed, which the game lists A to
/// Z but keeps as it is, so a recording plays with its own; the switched-on mods are laid over the assets
/// (<see cref="ContentLibrary.LayOver"/>) in it, the first over the rest.
/// </summary>
/// <remarks>
/// A mod may have options (#4859), parts the player switches on and off on their own, which its manifest lists: each
/// option's files lie in the mod's folder <c>options/&lt;id&gt;/</c>, and are laid over the mod's own files, the first
/// option over the rest, while the mod and the option are both on. A part, the mod's own files or an option's, changes
/// play unless every file it holds is one the game names as only look or sound
/// (<see cref="Core.GameDefinition.IsLookOrSound"/>): while play is held to the game's own, those parts are not laid.
/// </remarks>
public sealed partial class InstalledMods
{
    /// <summary>A mod's manifest, at the top of its folder and of its archive: what the mod is, and what it is made for.</summary>
    [Mods.ModFile(typeof(ModManifestData))]
    public const string ManifestFile = "mod.json";

    /// <summary>The folder of the game's own folder the mods are installed in.</summary>
    public const string Folder = "mods";

    /// <summary>The folder in a mod that holds its options' files, each option's in a folder named by its id.</summary>
    public const string OptionsFolder = "options";

    /// <summary>
    /// No mods, and none can be installed: what a session plays with that is no player's game, a recording's or a
    /// check's, so that it reads the game's own assets alone.
    /// </summary>
    public static InstalledMods None { get; } = new();

    /// <summary>
    /// The argument that has the running program play with the mod in the folder after it, where it lies, installing nothing
    /// (<see cref="PlayWith"/>, #5073).
    /// </summary>
    public const string FolderArgument = "--mod=";

    /// <summary>The folder of the mod <paramref name="arguments"/> ask to be played with, after <see cref="FolderArgument"/>, as an absolute path; null when none asks.</summary>
    /// <exception cref="ArgumentException">The argument names no folder.</exception>
    /// <exception cref="DirectoryNotFoundException">There is no folder where it names.</exception>
    public static string? AskedFolder(IEnumerable<string> arguments) => ContentLibrary.AskedFolder(arguments, FolderArgument);

    /// <summary>The list of the mods installed, beside their folders.</summary>
    private const string ListFile = "installed.json";

    /// <summary>The folder a mod is unpacked into before it takes its place, beside their folders.</summary>
    private const string Staging = ".installing";

    /// <summary>The folder they are installed in, an absolute path.</summary>
    private readonly string _folder;

    /// <summary>Whether a file, by its path in a mod, is only look or sound.</summary>
    private readonly Func<string, bool> _isLookOrSound;

    /// <summary>
    /// The version of the game the mods are played in, which a mod not made for is held off; null for a developer's build,
    /// and for the mods a recording is played with, which take every mod.
    /// </summary>
    private readonly NuGetVersion? _running;

    /// <summary>Whether these are the mods a recording is played with, whatever game they are made for (<see cref="CopyTo"/>).</summary>
    private readonly bool _anyGame;

    private readonly List<InstalledMod> _mods = [];
    private readonly List<string> _sources = [];

    /// <summary>
    /// How many times anything of the mods has changed, so that what is made of them is made again only where it is another:
    /// what is laid is asked for on every update of play (<see cref="Core.GameSession.LayMods"/>).
    /// </summary>
    internal int Changes { get; private set; }

    /// <summary>The mods switched on that cannot be played with as they are, each by its id with what is wrong (<see cref="SetAside"/>).</summary>
    private readonly Dictionary<string, ModFailure> _setAside = new(StringComparer.Ordinal);

    /// <summary>No mods, kept nowhere (<see cref="None"/>).</summary>
    private InstalledMods()
    {
        _folder = "";
        _isLookOrSound = static _ => false;
    }

    /// <summary>Whether mods can be installed here: not in <see cref="None"/>.</summary>
    public bool Installs => _folder.Length > 0;

    /// <summary>
    /// The mods installed in <paramref name="folder"/>, made if it is not there, each judged as changing play or not by
    /// <paramref name="isLookOrSound"/>. One whose manifest cannot be read is among them, unread (<see cref="InstalledMod.Unread"/>).
    /// </summary>
    /// <exception cref="ContentException">The list cannot be read.</exception>
    public InstalledMods(string folder, Func<string, bool> isLookOrSound)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentNullException.ThrowIfNull(isLookOrSound);
        _folder = Path.GetFullPath(folder);
        _isLookOrSound = isLookOrSound;
        Directory.CreateDirectory(_folder);
        string list = Path.Combine(_folder, ListFile);
        var installed = new Rebirth.Values.InstalledModsData();
        if (File.Exists(list))
            Read(list, installed.Deserialize);
        _anyGame = installed.AnyGame == true;
        _running = _anyGame ? null : NuGetVersion.Running();
        foreach (Rebirth.Values.InstalledModData mod in installed.Mods)
            _mods.Add(LoadFrom(Path.Combine(_folder, mod.Id), mod.Id, mod.On, mod.Options ?? []));
        _sources.AddRange(installed.Sources);
    }

    /// <summary>
    /// Plays with the mod in <paramref name="folder"/> for as long as the program runs, read where it lies: as one installed
    /// is, switched on, in the place of an installed one of its id, or else last. Nothing of it is copied or kept in the list, and its folder is never changed.
    /// </summary>
    /// <exception cref="ContentException">Its manifest is missing or wrong.</exception>
    public void PlayWith(string folder)
    {
        string files = Path.GetFullPath(folder);
        Rebirth.Values.ModManifestData manifest;
        try
        {
            manifest = ReadManifest(Path.Combine(files, ManifestFile));
        }
        catch (InvalidDataException wrong)
        {
            throw new ContentException(Path.Combine(files, ManifestFile), wrong.Message, wrong);
        }

        int at = _mods.FindIndex(mod => mod.Id == manifest.Id);
        InstalledMod played = LoadFrom(files, manifest.Id, on: true, new Dictionary<string, bool>()) with { IsTemporary = true, InPlaceOf = at < 0 ? null : _mods[at] };
        if (at < 0)
            _mods.Add(played);
        else
            _mods[at] = played;
        Changes++;
    }

    /// <summary>Each mod installed, in the order they were first installed: the first is laid over the rest.</summary>
    public IReadOnlyList<InstalledMod> All => _mods;

    /// <summary>
    /// The folders to lay over the assets, first first: of each mod switched on, in order, its options switched on, then
    /// its own files, but for the parts that change play while <paramref name="playHeld"/>, as play is held to the game's
    /// own.
    /// </summary>
    public IReadOnlyList<string> Layers(bool playHeld) =>
        [.. _mods.Where(IsPlayedWith)
            .SelectMany(mod => mod.Parts(option => option.On && !(playHeld && option.ChangesPlay), own: !(playHeld && mod.OwnFilesChangePlay)))];

    /// <summary>Whether <paramref name="mod"/> is switched on, made for the game running, and nothing found wrong with it keeps it out.</summary>
    private bool IsPlayedWith(InstalledMod mod) => mod.On && mod.Unread is null && IsMadeForGame(mod) && !_setAside.ContainsKey(mod.Id);

    /// <summary>
    /// Whether <paramref name="mod"/> is made for the game running: its game versions take the version the game was built
    /// as. One that is not is held off, whatever its switch, and laid only once a version made for the game takes its place.
    /// One whose manifest cannot be read is judged by that instead.
    /// </summary>
    public bool IsMadeForGame(InstalledMod mod)
    {
        ArgumentNullException.ThrowIfNull(mod);
        return mod.Unread is not null || MadeFor(mod.Manifest.GameVersions, _running);
    }

    /// <summary>
    /// Whether a mod made for the game versions <paramref name="gameVersions"/> is made for a game of version
    /// <paramref name="running"/>: a developer's build, with none, takes every mod; a range that is not a range takes none.
    /// </summary>
    public static bool MadeFor(string gameVersions, NuGetVersion? running)
    {
        if (running is null)
            return true;
        try
        {
            return VersionRange.Parse(gameVersions).Takes(running);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>
    /// The mods a recording made now is played again with, first first: the parts that change play of those switched on, and
    /// those that give control schemes, as a recording is of the schemes' inputs (#5088).
    /// </summary>
    public IReadOnlyList<RecordedMod> ForRecording() =>
    [
        .. from mod in _mods
           where IsPlayedWith(mod)
           let options = mod.Options.Where(option => option.On && (option.ChangesPlay || GivesControls(option.Folder))).Select(option => option.Id).ToList()
           where mod.OwnFilesChangePlay || GivesControls(mod.Folder) || options.Count > 0
           select new RecordedMod { Id = mod.Id, Name = mod.Manifest.Name, Version = mod.Manifest.Version, Options = options },
    ];

    private static bool GivesControls(string folder) => Directory.Exists(Path.Combine(folder, Input.ControlScheme.Folder));

    /// <summary>Takes the mods' files as they are in their folders now, whatever was known of them: for one whose maker changes them there as the game runs.</summary>
    internal void ReadAgain()
    {
        for (int at = 0; at < _mods.Count; at++)
            _mods[at] = LoadFrom(_mods[at].Folder, _mods[at].Id, _mods[at].On, _mods[at].Options.ToDictionary(option => option.Id, option => option.On)) with { IsTemporary = _mods[at].IsTemporary, InPlaceOf = _mods[at].InPlaceOf };
        Changed();
    }

    /// <summary>Whether the folder at <paramref name="folder"/> is one mods are installed in, by the list it holds.</summary>
    public static bool IsMods(string folder) => File.Exists(Path.Combine(folder, ListFile));

    /// <summary>Whether the mod <paramref name="id"/> is installed.</summary>
    public bool Has(string id) => _mods.Any(mod => mod.Id == id);

    /// <summary>The mod the folder laid at <paramref name="folder"/> is of, and the path within it of the folder, its own or an option's; null where it is none of these mods'.</summary>
    internal (InstalledMod Mod, string Within)? HolderOf(string folder)
    {
        if (_mods.FirstOrDefault(mod => folder == mod.Folder || folder.StartsWith(mod.Folder + Path.DirectorySeparatorChar, StringComparison.Ordinal)) is not { } holder)
            return null;
        return (holder, folder == holder.Folder ? "" : Path.GetRelativePath(holder.Folder, folder).Replace(Path.DirectorySeparatorChar, '/') + "/");
    }

    /// <summary>
    /// Leaves the mod <paramref name="failure"/> is of out of what is laid, though it is switched on, until the mods change:
    /// nothing is played with a mod that is wrong, and the player is told of it.
    /// </summary>
    internal void SetAside(ModFailure failure)
    {
        _setAside[failure.Mod] = failure;
        Changes++;
    }

    /// <summary>What is wrong with the mods set aside.</summary>
    public IReadOnlyCollection<ModFailure> AllSetAside => _setAside.Values;

    /// <summary>
    /// What keeps a mod switched on from being played with whatever its other files hold: that its manifest cannot be read,
    /// that its code is written for another version than <paramref name="api"/> of what the game offers code, or that a mod
    /// it needs is not on, or that one it cannot be beside is. Null where nothing does.
    /// </summary>
    internal ModFailure? Unfit(int api)
    {
        InstalledMod[] on = [.. _mods.Where(mod => mod.On && IsMadeForGame(mod) && !_setAside.ContainsKey(mod.Id))];
        if (on.FirstOrDefault(mod => mod.Unread is not null) is { } unread)
            return unread.Unread;
        foreach (InstalledMod mod in on)
        {
            ModFailure Wrong(string words, params (string, string)[] given) => new(mod.Id, mod.Manifest.Name, mod.Manifest.Version, null, 0, null, (words, given));
            if (mod.Manifest.Api is { } written && written != api)
                return Wrong("mod_other_api", ("api", $"{written}"), ("offered", $"{api}"));
            foreach ((string id, string versions) in mod.Manifest.Requires ?? [])
            {
                if (on.FirstOrDefault(each => each.Id == id) is not { } needed || !VersionRange.Parse(versions).Takes(NuGetVersion.Parse(needed.Manifest.Version)))
                    return Wrong("mod_needs", ("mod", Has(id) ? Find(id).Manifest.Name : id), ("versions", versions));
            }

            if ((mod.Manifest.Conflicts ?? []).FirstOrDefault(id => on.Any(each => each.Id == id)) is { } beside)
                return Wrong("mod_conflicts", ("mod", Find(beside).Manifest.Name));
        }

        return null;
    }

    /// <summary>
    /// Another folder of mods, at <paramref name="folder"/>, with <paramref name="play"/> installed there and switched on,
    /// and nothing else, copied from here: what a recording is played with, which plays as it was made only with the
    /// versions it was made with, whatever game they are made for.
    /// </summary>
    /// <exception cref="InvalidDataException">A mod of them is not installed at its version.</exception>
    public void CopyTo(string folder, IReadOnlyList<RecordedMod> play)
    {
        ArgumentNullException.ThrowIfNull(play);
        (RecordedMod Recorded, InstalledMod Here)[] mods = [.. play.Select(recorded => (recorded,
            _mods.FirstOrDefault(mod => mod.Id == recorded.Id && mod.Manifest.Version == recorded.Version)
                ?? throw new InvalidDataException($"The recording was made with the mod {recorded.Name} {recorded.Version}, which is not installed at that version.")))];
        string to = Path.GetFullPath(folder);
        Directory.CreateDirectory(to);
        foreach ((_, InstalledMod here) in mods)
        {
            foreach (string file in Directory.EnumerateFiles(here.Folder, "*", SearchOption.AllDirectories))
            {
                string copy = Path.Combine(to, here.Id, Path.GetRelativePath(here.Folder, file));
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                File.Copy(file, copy, overwrite: true);
            }
        }

        var list = new Rebirth.Values.InstalledModsData
        {
            Mods = [.. mods.Select(mod => new Rebirth.Values.InstalledModData
            {
                Id = mod.Here.Id,
                On = true,
                Options = mod.Here.Options.ToDictionary(option => option.Id, option => mod.Recorded.Options.Contains(option.Id)),
            })],
            AnyGame = true,
        };
        File.WriteAllText(Path.Combine(to, ListFile), list.Serialize());
    }

    /// <summary>
    /// Installs the mod <paramref name="fill"/> puts in the empty folder it is given, its manifest at the top: a mod's files
    /// downloaded, an archive unpacked, a sprite set made from a sheet. A mod of an id already installed takes its place,
    /// its being switched on or off and how its options that it still has are switched kept; a new one goes
    /// last, switched on, its options as its manifest has them. Nothing is changed where the mod cannot be
    /// installed.
    /// </summary>
    /// <param name="fill">Puts the mod's files in the folder, each at <see cref="PlaceIn"/>, or unpacks it there (<see cref="Unpack"/>).</param>
    /// <returns>The mod installed.</returns>
    /// <exception cref="InvalidDataException">A file of it lies outside it, or its manifest is missing or wrong.</exception>
    public InstalledMod Install(Action<string> fill)
    {
        ArgumentNullException.ThrowIfNull(fill);
        string staging = Fresh(Staging);
        try
        {
            fill(staging);
            return Place(staging);
        }
        finally
        {
            if (Directory.Exists(staging))
                Directory.Delete(staging, recursive: true);
        }
    }

    /// <summary>
    /// Where the file <paramref name="path"/>, a path in a mod with '/' between its folders, lies in the mod's folder
    /// <paramref name="folder"/>, its folders made.
    /// </summary>
    /// <exception cref="InvalidDataException">The path leads outside the mod.</exception>
    public static string PlaceIn(string folder, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string top = Path.GetFullPath(folder);
        string file = Path.GetFullPath(Path.Combine(top, path));
        if (Path.IsPathRooted(path) || !file.StartsWith(top + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException($"The mod's {path} names a place outside the mod.");
        Directory.CreateDirectory(Path.GetDirectoryName(file) ?? top);
        return file;
    }

    /// <summary>The places the player added to find mods in, in the order they were added.</summary>
    public IReadOnlyList<string> Sources => _sources;

    /// <summary>Adds <paramref name="source"/> to the places mods are found in, last; one already there stays where it is.</summary>
    public void AddSource(string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        if (_sources.Contains(source, StringComparer.OrdinalIgnoreCase))
            return;
        _sources.Add(source);
        Save();
    }

    /// <summary>Takes <paramref name="source"/> away from the places mods are found in; the mods installed from it stay.</summary>
    /// <exception cref="KeyNotFoundException">It is not one of them.</exception>
    public void RemoveSource(string source)
    {
        if (_sources.RemoveAll(each => string.Equals(each, source, StringComparison.OrdinalIgnoreCase)) == 0)
            throw new KeyNotFoundException($"\"{source}\" is not a place mods are found in.");
        Save();
    }

    /// <summary>
    /// Takes the mod <paramref name="id"/> away, its files with it where it still has any. One played
    /// with where it lies (<see cref="PlayWith"/>) is only played with no more, and what was installed in its place is there again.
    /// </summary>
    public void Uninstall(string id)
    {
        InstalledMod mod = Find(id);
        if (mod.IsTemporary)
        {
            int at = _mods.IndexOf(mod);
            if (mod.InPlaceOf is { } installed)
                _mods[at] = installed;
            else
                _mods.RemoveAt(at);
            Changed();
            return;
        }

        _mods.Remove(mod);
        Changed();
        if (Directory.Exists(mod.Folder))
            Directory.Delete(mod.Folder, recursive: true);
    }

    /// <summary>Switches the mod <paramref name="id"/> on or off.</summary>
    public void Switch(string id, bool on)
    {
        int at = _mods.IndexOf(Find(id));
        _mods[at] = _mods[at] with { On = on };
        Changed();
    }

    /// <summary>Switches the option <paramref name="option"/> of the mod <paramref name="id"/> on or off.</summary>
    /// <exception cref="KeyNotFoundException">The mod is not installed, or has no such option.</exception>
    public void SwitchOption(string id, string option, bool on)
    {
        int at = _mods.IndexOf(Find(id));
        InstalledMod mod = _mods[at];
        if (mod.Options.All(each => each.Id != option))
            throw new KeyNotFoundException($"The mod \"{id}\" has no option \"{option}\".");
        _mods[at] = mod with { Options = [.. mod.Options.Select(each => each.Id == option ? each with { On = on } : each)] };
        Changed();
    }

    /// <summary>The mod installed as <paramref name="id"/>.</summary>
    /// <exception cref="KeyNotFoundException">None is.</exception>
    public InstalledMod Find(string id) =>
        _mods.FirstOrDefault(mod => mod.Id == id) ?? throw new KeyNotFoundException($"No mod \"{id}\" is installed.");

    /// <summary>
    /// Unpacks the mod in <paramref name="archive"/>, a zip whose manifest lies at its top or at the top of its one folder,
    /// into <paramref name="folder"/>, its manifest's folder its top.
    /// </summary>
    /// <exception cref="InvalidDataException">The archive has no manifest, or names a file outside itself.</exception>
    public static void Unpack(ZipArchive archive, string folder)
    {
        ArgumentNullException.ThrowIfNull(archive);
        string[] manifests = ManifestsIn(archive);
        if (manifests.Length != 1)
            throw new InvalidDataException(manifests.Length == 0
                ? $"The archive has no {ManifestFile} at its top or at the top of its one folder."
                : $"The archive has {manifests.Length} manifests: {string.Join(", ", manifests)}.");
        string top = manifests[0][..^ManifestFile.Length];
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string name = entry.FullName.Replace('\\', '/');
            if (name.EndsWith('/'))
                continue;
            if (!name.StartsWith(top, StringComparison.Ordinal))
                throw new InvalidDataException($"The archive's {name} lies outside the folder of its manifest.");
            entry.ExtractToFile(PlaceIn(folder, name[top.Length..]));
        }
    }

    /// <summary>
    /// Whether the zip <paramref name="archive"/> holds a manifest at its top or at the top of its one folder: whether it
    /// is a mod's archive, which <see cref="Unpack"/> unpacks, and not something the game makes a mod of (#4884).
    /// </summary>
    public static bool HoldsManifest(ZipArchive archive)
    {
        ArgumentNullException.ThrowIfNull(archive);
        return ManifestsIn(archive).Length > 0;
    }

    /// <summary>The manifests in <paramref name="zip"/> at its top or at the top of one of its folders, by their paths in it.</summary>
    private static string[] ManifestsIn(ZipArchive zip) => [.. zip.Entries.Select(entry => entry.FullName.Replace('\\', '/'))
        .Where(name => name == ManifestFile || (name.EndsWith("/" + ManifestFile, StringComparison.Ordinal) && name.Count(c => c == '/') == 1))];

    /// <summary>
    /// The manifest of a mod the game makes of something the player imported, a sprite sheet, a shader pack or a music pack: named
    /// <paramref name="name"/>, its id <paramref name="kind"/>, '-', and the name in lower case with whatever an id cannot
    /// hold made '-', at version 1, made for every game version.
    /// </summary>
    public static Rebirth.Values.ModManifestData MadeManifest(string kind, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentNullException.ThrowIfNull(name);
        string id = new([.. name.ToLowerInvariant().Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '-')]);
        return new Rebirth.Values.ModManifestData { Id = $"{kind}-{id}", Name = name, Version = "1", GameVersions = "0" };
    }

    /// <summary>
    /// Puts the mod unpacked in <paramref name="staging"/> in its place, in place of one installed under its id, and
    /// lists it.
    /// </summary>
    /// <exception cref="InvalidDataException">Its manifest is wrong.</exception>
    private InstalledMod Place(string staging)
    {
        Rebirth.Values.ModManifestData manifest = ReadManifest(Path.Combine(staging, ManifestFile));
        string folder = Path.Combine(_folder, manifest.Id);
        int at = _mods.FindIndex(mod => mod.Id == manifest.Id);
        bool on = at < 0 || _mods[at].On;
        Dictionary<string, bool> choices = at < 0 ? [] : _mods[at].Options.ToDictionary(option => option.Id, option => option.On);
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        Directory.Move(staging, folder);
        InstalledMod placed = LoadFrom(folder, manifest.Id, on, choices);
        if (at < 0)
            _mods.Add(placed);
        else
            _mods[at] = placed;
        Changed();
        return placed;
    }

    /// <summary>
    /// The mod <paramref name="id"/> whose files lie in <paramref name="folder"/>, its options switched as <paramref name="choices"/>
    /// says where it says; unread where the folder or the manifest is not there, or the manifest is wrong or another mod's (#5113).
    /// </summary>
    private InstalledMod LoadFrom(string folder, string id, bool on, IReadOnlyDictionary<string, bool> choices)
    {
        if (!Directory.Exists(folder))
            return Unread(new ModFailure(id, id, "", null, 0, null, ("mod_no_folder", [("folder", id)])));
        string file = Path.Combine(folder, ManifestFile);
        if (!File.Exists(file))
            return Unread(new ModFailure(id, id, "", null, 0, null, ("mod_no_manifest", [("folder", id)])));
        Rebirth.Values.ModManifestData manifest;
        try
        {
            manifest = ManifestOf(File.ReadAllText(file));
        }
        catch (InvalidDataException wrong)
        {
            return Unread(new ModFailure(id, id, "", ManifestFile, 0, wrong.Message));
        }

        if (manifest.Id != id)
            return Unread(new ModFailure(id, id, "", ManifestFile, 0, $"It is for the mod \"{manifest.Id}\", but is in the folder of \"{id}\"."));
        bool ownFilesChangePlay = ChangesPlay(folder, path => path != ManifestFile && !path.StartsWith(OptionsFolder + "/", StringComparison.Ordinal));

        // An option whose folder is not there has no files to lay, and is not offered.
        InstalledOption[] options = [.. (manifest.Options ?? []).Where(option => Directory.Exists(Path.Combine(folder, OptionsFolder, option.Id))).Select(option =>
        {
            string within = Path.Combine(folder, OptionsFolder, option.Id);
            return new InstalledOption(option.Id, option.Name, option.Description, choices.TryGetValue(option.Id, out bool chosen) ? chosen : option.On,
                within, ChangesPlay(within, static _ => true));
        })];
        return new InstalledMod(id, manifest, on, folder, ownFilesChangePlay, options);

        // The choices the player made of its options stay in the list, for when it is installed again.
        InstalledMod Unread(ModFailure why) => new(id, new Rebirth.Values.ModManifestData { Id = id, Name = id, Version = "", GameVersions = "" }, on, folder, OwnFilesChangePlay: false,
            [.. choices.Select(choice => new InstalledOption(choice.Key, choice.Key, null, choice.Value, Path.Combine(folder, OptionsFolder, choice.Key), ChangesPlay: false))])
        {
            Unread = why,
        };
    }

    /// <summary>Whether a file in <paramref name="folder"/> whose path there <paramref name="counts"/> is not only look or sound.</summary>
    private bool ChangesPlay(string folder, Func<string, bool> counts) => Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
        .Select(file => Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'))
        .Any(path => counts(path) && !_isLookOrSound(path));

    /// <summary>The manifest at <paramref name="file"/>, checked.</summary>
    /// <exception cref="InvalidDataException">It is missing, not a manifest, or gives a wrong id, or no name or version.</exception>
    private static Rebirth.Values.ModManifestData ReadManifest(string file) =>
        File.Exists(file) ? ManifestOf(File.ReadAllText(file)) : throw new InvalidDataException($"The mod has no {ManifestFile}.");

    /// <summary>The manifest <paramref name="text"/> gives, checked.</summary>
    /// <exception cref="InvalidDataException">It is not a manifest, or gives a wrong id or source, or no name or version.</exception>
    public static Rebirth.Values.ModManifestData ManifestOf(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var manifest = new Rebirth.Values.ModManifestData();
        try
        {
            manifest.Deserialize(text);
        }
        catch (Rebirth.Json.JsonReadException wrong)
        {
            throw new InvalidDataException($"Its {ManifestFile} cannot be read: {wrong.Message}", wrong);
        }

        if (!ModId().IsMatch(manifest.Id))
            throw new InvalidDataException($"Its id \"{manifest.Id}\" is not lower-case letters, figures, '-' and '_', beginning with a letter or figure.");
        if (manifest.Name.Length == 0 || manifest.Version.Length == 0)
            throw new InvalidDataException($"Its {ManifestFile} gives no name or no version.");
        if (manifest.Source is { } source && !Source().IsMatch(source))
            throw new InvalidDataException($"Its source \"{source}\" is not a GitHub repository, owner/repository.");
        var optionIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (Rebirth.Values.ModOptionData option in manifest.Options ?? [])
        {
            if (!ModId().IsMatch(option.Id))
                throw new InvalidDataException($"Its option's id \"{option.Id}\" is not lower-case letters, figures, '-' and '_', beginning with a letter or figure.");
            if (!optionIds.Add(option.Id))
                throw new InvalidDataException($"It gives the option \"{option.Id}\" twice.");
            if (option.Name.Length == 0)
                throw new InvalidDataException($"Its option \"{option.Id}\" has no name.");
        }

        foreach ((string id, string versions) in manifest.Requires ?? [])
        {
            try
            {
                VersionRange.Parse(versions);
            }
            catch (FormatException wrong)
            {
                throw new InvalidDataException($"The versions of \"{id}\" it needs are not a range of versions: {wrong.Message}", wrong);
            }
        }

        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string tag in manifest.Tags ?? [])
        {
            if (tag.Trim().Length == 0 || tag.Trim() != tag)
                throw new InvalidDataException($"Its tag \"{tag}\" is empty, or begins or ends with a space.");
            if (!tags.Add(tag))
                throw new InvalidDataException($"It gives the tag \"{tag}\" twice.");
        }

        foreach (string preview in manifest.Previews ?? [])
        {
            if (!PreviewPath().IsMatch(preview) || preview.Split('/').Any(part => part is "" or "." or ".."))
                throw new InvalidDataException($"Its preview \"{preview}\" is not a path in the mod to a .png, its folders parted by '/'.");
        }

        return manifest;
    }

    /// <summary>The player has the mods otherwise now: the list is written, and those set aside are tried again as they are next laid.</summary>
    private void Changed()
    {
        _setAside.Clear();
        Changes++;
        Save();
    }

    /// <summary>Writes the list of the mods installed, in order: one played with where it lies is none of them, and what is installed in its place is.</summary>
    private void Save()
    {
        var installed = new Rebirth.Values.InstalledModsData
        {
            Mods = [.. _mods.Select(mod => mod.IsTemporary ? mod.InPlaceOf : mod).OfType<InstalledMod>().Select(mod => new Rebirth.Values.InstalledModData
            {
                Id = mod.Id,
                On = mod.On,
                Options = mod.Options.Count == 0 ? null : mod.Options.ToDictionary(option => option.Id, option => option.On),
            })],
            Sources = [.. _sources],
            AnyGame = _anyGame ? true : null,
        };
        File.WriteAllText(Path.Combine(_folder, ListFile), installed.Serialize());
    }

    /// <summary>An empty folder named <paramref name="name"/> beside the mods, what was there before taken away.</summary>
    private string Fresh(string name)
    {
        if (!Installs)
            throw new InvalidOperationException("No mods are kept where none can be installed.");
        string folder = Path.Combine(_folder, name);
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        return folder;
    }

    /// <summary>Reads the data file at <paramref name="file"/> through <paramref name="deserialize"/>, naming it in a failure.</summary>
    private static void Read(string file, Action<string> deserialize)
    {
        try
        {
            deserialize(File.ReadAllText(file));
        }
        catch (Rebirth.Json.JsonReadException wrong)
        {
            throw new ContentException(file, wrong.Message, wrong);
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9_-]*$")]
    private static partial Regex ModId();

    [GeneratedRegex(@"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")]
    private static partial Regex Source();

    [GeneratedRegex(@"^[A-Za-z0-9_./-]+\.png$")]
    private static partial Regex PreviewPath();
}

/// <summary>A mod installed (<see cref="InstalledMods"/>).</summary>
/// <param name="Id">Its id, which names its folder.</param>
/// <param name="Manifest">Its manifest.</param>
/// <param name="On">Whether it is switched on.</param>
/// <param name="Folder">Its folder, an absolute path.</param>
/// <param name="OwnFilesChangePlay">
/// Whether its own files, outside its options', hold one that is not only look or sound, and so are not laid while play
/// is held to the game's own.
/// </param>
/// <param name="Options">Its options, in its manifest's order, the first laid over the rest.</param>
public sealed record InstalledMod(string Id, Rebirth.Values.ModManifestData Manifest, bool On, string Folder, bool OwnFilesChangePlay, IReadOnlyList<InstalledOption> Options)
{
    /// <summary>Whether a part of it, its own files or an option's, changes play, which TAS SYNC sets aside.</summary>
    public bool ChangesPlay => OwnFilesChangePlay || Options.Any(option => option.ChangesPlay);

    /// <summary>Whether it is played with where it lies for as long as the program runs, and is not installed (<see cref="InstalledMods.PlayWith"/>).</summary>
    public bool IsTemporary { get; init; }

    /// <summary>
    /// Why its manifest could not be read; null where it was. One unread is never played with: its manifest is only its id, and
    /// its options are only the player's choices of them.
    /// </summary>
    public ModFailure? Unread { get; init; }

    /// <summary>For one played with so, the mod installed under its id, which it stands in the place of; null where none is.</summary>
    internal InstalledMod? InPlaceOf { get; init; }

    /// <summary>The folders of it to lay, first first: those of its options <paramref name="option"/> takes, and its own where <paramref name="own"/>.</summary>
    internal IEnumerable<string> Parts(Func<InstalledOption, bool> option, bool own) => Options.Where(option).Select(each => each.Folder).Concat(own ? [Folder] : []);
}

/// <summary>An option of a mod installed (<see cref="InstalledMods"/>), a part of it the player switches on its own.</summary>
/// <param name="Id">Its id, which names its folder.</param>
/// <param name="Name">Its name, as the mod's page shows it.</param>
/// <param name="Description">What it does; none where the mod does not say.</param>
/// <param name="On">Whether it is switched on.</param>
/// <param name="Folder">Its folder of files, an absolute path.</param>
/// <param name="ChangesPlay">Whether it holds a file that is not only look or sound, and so is not laid while play is held to the game's own.</param>
public sealed record InstalledOption(string Id, string Name, string? Description, bool On, string Folder, bool ChangesPlay);
