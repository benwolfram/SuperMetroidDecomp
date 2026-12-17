using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace Engine.Content;

/// <summary>
/// The mods installed in the game's own data (#4860): each a folder of files laid out as the assets tree is, with its
/// manifest (<c>mod.json</c>) at its top, unpacked from an archive or downloaded, and the list of them, in the player's
/// order with each switched on or off, in <c>installed.json</c> beside them, with the places the player added to find
/// mods in. They are installed, switched, ordered and taken
/// away only through the game, and nothing else writes where they lie, so the assets made again with an update leave
/// them as they are. The versions of a mod are kept side by side (#4974), each in a folder of the mod's own: the one
/// installed, and those a saved game was begun with and needs. The switched-on mods are laid over the assets (<see cref="ContentLibrary.LayOver"/>), the first over
/// the rest.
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

    /// <summary>The mods the saved games were begun with.</summary>
    private readonly Func<IEnumerable<SavedMod>> _neededBySaves;

    private readonly List<InstalledMod> _mods = [];
    private readonly List<string> _sources = [];
    private readonly List<string> _checked = [];

    /// <summary>The versions kept for saved games that were looked for so far, by what each saved game keeps of it.</summary>
    private readonly Dictionary<(string Id, string Version, string Hash), InstalledMod> _found = [];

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
        _neededBySaves = static () => [];
    }

    /// <summary>Whether mods can be installed here: not in <see cref="None"/>.</summary>
    public bool Installs => _folder.Length > 0;

    /// <summary>
    /// The mods installed in <paramref name="folder"/>, made if it is not there, each judged as changing play or not by
    /// <paramref name="isLookOrSound"/>, the versions <paramref name="neededBySaves"/> gives kept beside those installed.
    /// </summary>
    /// <exception cref="ContentException">The list or a mod's manifest cannot be read, or a mod listed has no folder.</exception>
    public InstalledMods(string folder, Func<string, bool> isLookOrSound, Func<IEnumerable<SavedMod>> neededBySaves)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentNullException.ThrowIfNull(isLookOrSound);
        ArgumentNullException.ThrowIfNull(neededBySaves);
        _folder = Path.GetFullPath(folder);
        (_isLookOrSound, _neededBySaves) = (isLookOrSound, neededBySaves);
        Directory.CreateDirectory(_folder);
        string list = Path.Combine(_folder, ListFile);
        if (!File.Exists(list))
            return;
        var installed = new Rebirth.Values.InstalledModsData();
        Read(list, installed.Deserialize);
        foreach (Rebirth.Values.InstalledModData mod in installed.Mods)
            _mods.Add(Load(mod.Id, mod.Folder ?? KeptByVersion(mod.Id), mod.On, mod.Options ?? []));
        _sources.AddRange(installed.Sources);
        _checked.AddRange(installed.Checked ?? []);
        if (installed.Mods.Any(mod => mod.Folder is null))
            Save();
    }

    /// <summary>
    /// Puts the files of the mod <paramref name="id"/>, which lie in the mod's own folder as they did before versions were
    /// kept side by side, in a folder of their version's, and says which.
    /// </summary>
    private string KeptByVersion(string id)
    {
        string files = Path.Combine(_folder, id);
        if (!Directory.Exists(files))
            throw new ContentException(Path.Combine(_folder, ListFile), $"lists the mod \"{id}\", which has no folder.");
        string moving = Path.Combine(_folder, Staging), version = VersionFolder(files);
        if (Directory.Exists(moving))
            Directory.Delete(moving, recursive: true);
        Directory.Move(files, moving);
        Directory.CreateDirectory(files);
        Directory.Move(moving, Path.Combine(files, version));
        return version;
    }

    /// <summary>
    /// Plays with the mod in <paramref name="folder"/> for as long as the program runs, read where it lies: as one installed
    /// is, switched on, in the place of an installed one of its id, or else last. Nothing of it is copied or kept in the
    /// list, and its folder is never changed.
    /// </summary>
    /// <exception cref="ContentException">Its manifest is missing or wrong, or its options' folders are not its options'.</exception>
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

    /// <summary>Each mod installed, in the player's order: the first is laid over the rest.</summary>
    public IReadOnlyList<InstalledMod> All => _mods;

    /// <summary>
    /// The folders to lay over the assets, first first: of each mod switched on, in order, its options switched on, then
    /// its own files, but for the parts that change play while <paramref name="playHeld"/>, as play is held to the game's
    /// own.
    /// </summary>
    public IReadOnlyList<string> Layers(bool playHeld) =>
        [.. _mods.Where(mod => mod.On && !_setAside.ContainsKey(mod.Id))
            .SelectMany(mod => mod.Parts(option => option.On && !(playHeld && option.ChangesPlay), own: !(playHeld && mod.OwnFilesChangePlay)))];

    /// <summary>
    /// The folders to lay over the assets for a game begun with the mods <paramref name="play"/> (#4974), first first: exactly
    /// the parts of them that change play, in their order, and the player's own mods of look and sound as the player has
    /// them now. Where a mod of both is the player's too, each stands where the player's does, so that a game begun with
    /// the mods as they now are is laid just as they are.
    /// </summary>
    /// <exception cref="ModException">A mod of them is not here, at that version with those files.</exception>
    public IReadOnlyList<string> LayersFor(IReadOnlyList<SavedMod> play)
    {
        ArgumentNullException.ThrowIfNull(play);
        var layers = new List<string>();
        var left = new Queue<(SavedMod Saved, InstalledMod Version)>(play.Select(saved => (saved, VersionOf(saved))));
        HashSet<string> places = [.. play.Select(saved => saved.Id)];
        foreach (InstalledMod mod in _mods)
        {
            bool shown = mod.On && !_setAside.ContainsKey(mod.Id);
            (SavedMod Saved, InstalledMod Version)? here = places.Contains(mod.Id) ? left.Dequeue() : null;
            if (here is { } same && same.Version.Folder == mod.Folder)
            {
                layers.AddRange(mod.Parts(option => option.ChangesPlay ? same.Saved.Options.Contains(option.Id) : shown && option.On, own: mod.OwnFilesChangePlay || shown));
                continue;
            }

            if (here is { } other)
                layers.AddRange(PlayOf(other.Saved, other.Version));
            if (shown)
                layers.AddRange(mod.Parts(option => option.On && !option.ChangesPlay, own: !mod.OwnFilesChangePlay));
        }

        layers.AddRange(left.SelectMany(mod => PlayOf(mod.Saved, mod.Version)));
        return layers;

        static IEnumerable<string> PlayOf(SavedMod saved, InstalledMod version) =>
            version.Parts(option => option.ChangesPlay && saved.Options.Contains(option.Id), own: version.OwnFilesChangePlay);
    }

    /// <summary>The mods a game begun now is played with, first first: the parts that change play of those switched on; none while <paramref name="playHeld"/>.</summary>
    public IReadOnlyList<SavedMod> InPlay(bool playHeld) => playHeld ? [] :
    [
        .. from mod in _mods
           where mod.On && !_setAside.ContainsKey(mod.Id)
           let options = mod.Options.Where(option => option.On && option.ChangesPlay).Select(option => option.Id).ToList()
           where mod.OwnFilesChangePlay || options.Count > 0
           select new SavedMod { Id = mod.Id, Name = mod.Manifest.Name, Version = mod.Manifest.Version, Hash = mod.PlayHash, Options = options },
    ];

    /// <summary>
    /// The mods a recording made now is played again with, first first: those a game begun now is played with, and those that
    /// give control schemes, which a saved game does not keep and a recording, being of the schemes' inputs, needs (#5088).
    /// </summary>
    public IReadOnlyList<SavedMod> ForRecording() =>
    [
        .. from mod in _mods
           where mod.On && !_setAside.ContainsKey(mod.Id)
           let options = mod.Options.Where(option => option.On && (option.ChangesPlay || GivesControls(option.Folder))).Select(option => option.Id).ToList()
           where mod.OwnFilesChangePlay || GivesControls(mod.Folder) || options.Count > 0
           select new SavedMod { Id = mod.Id, Name = mod.Manifest.Name, Version = mod.Manifest.Version, Hash = mod.PlayHash, Options = options },
    ];

    private static bool GivesControls(string folder) => Directory.Exists(Path.Combine(folder, Input.ControlScheme.Folder));

    /// <summary>The version of a mod <paramref name="saved"/> is, installed or kept.</summary>
    /// <exception cref="ModException">It is not here.</exception>
    private InstalledMod VersionOf(SavedMod saved)
    {
        bool IsIt(InstalledMod mod) => mod.Manifest.Version == saved.Version && mod.PlayHash == saved.Hash;
        if (_mods.FirstOrDefault(mod => mod.Id == saved.Id) is { } installed && IsIt(installed))
            return installed;
        (string, string, string) asked = (saved.Id, saved.Version, saved.Hash);
        if (_found.TryGetValue(asked, out InstalledMod? found))
            return found;
        string versions = Path.Combine(_folder, saved.Id);
        foreach (string version in Directory.Exists(versions) ? Directory.GetDirectories(versions).Order(StringComparer.Ordinal) : Enumerable.Empty<string>())
        {
            InstalledMod kept = Load(saved.Id, Path.GetFileName(version), on: true, new Dictionary<string, bool>());
            if (IsIt(kept))
                return _found[asked] = kept;
        }

        throw new ModException(new ModFailure(saved.Id, saved.Name, saved.Version, null, 0, null, ("mod_missing", [("name", saved.Name), ("version", saved.Version)])));
    }

    /// <summary>Takes the mods' files as they are in their folders now, whatever was known of them: for one whose maker changes them there as the game runs.</summary>
    /// <exception cref="ContentException">A mod's manifest cannot be read any more.</exception>
    internal void ReadAgain()
    {
        for (int at = 0; at < _mods.Count; at++)
            _mods[at] = LoadFrom(_mods[at].Folder, _mods[at].Id, _mods[at].On, _mods[at].Options.ToDictionary(option => option.Id, option => option.On)) with { IsTemporary = _mods[at].IsTemporary, InPlaceOf = _mods[at].InPlaceOf };
        _checked.Clear();
        Changed();
    }

    /// <summary>Whether the folder at <paramref name="folder"/> is one mods are installed in, by the list it holds.</summary>
    public static bool IsMods(string folder) => File.Exists(Path.Combine(folder, ListFile));

    /// <summary>Whether the mod <paramref name="id"/> is installed.</summary>
    public bool Has(string id) => _mods.Any(mod => mod.Id == id);

    /// <summary>The mod the folder laid at <paramref name="folder"/> is of, and the path within it of the folder, its own or an option's; null where it is none of these mods'.</summary>
    internal (InstalledMod Mod, string Within)? HolderOf(string folder)
    {
        if (!Installs)
            return null;
        if (_mods.FirstOrDefault(mod => mod.IsTemporary && (folder == mod.Folder || folder.StartsWith(mod.Folder + Path.DirectorySeparatorChar, StringComparison.Ordinal))) is { } temporary)
            return (temporary, folder == temporary.Folder ? "" : Path.GetRelativePath(temporary.Folder, folder).Replace(Path.DirectorySeparatorChar, '/') + "/");
        string[] names = Path.GetRelativePath(_folder, folder).Split(Path.DirectorySeparatorChar);
        if (names.Length < 2 || names[0] == "..")
            return null;
        InstalledMod mod = _mods.FirstOrDefault(mod => mod.Folder == Path.Combine(_folder, names[0], names[1]))
            ?? Load(names[0], names[1], on: true, new Dictionary<string, bool>());
        return (mod, string.Concat(names[2..].Select(name => name + "/")));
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
    /// What keeps a mod switched on from being played with whatever its files hold: that its code is written for another
    /// version than <paramref name="api"/> of what the game offers code, or that a mod it needs is not on, or that one it
    /// cannot be beside is. Null where nothing does.
    /// </summary>
    internal ModFailure? Unfit(int api)
    {
        InstalledMod[] on = [.. _mods.Where(mod => mod.On && !_setAside.ContainsKey(mod.Id))];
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

    /// <summary>Whether the files of the folders <paramref name="layers"/>, laid in that order, were read through by the running game's version and found right.</summary>
    internal bool AreChecked(IReadOnlyList<string> layers) => _checked.Contains(SetOf(layers));

    /// <summary>The files of the folders <paramref name="layers"/>, laid in that order, are right.</summary>
    internal void NoteChecked(IReadOnlyList<string> layers)
    {
        // The files of one played with where it lies may be others by the next start, with nothing to tell.
        if (layers.Any(layer => HolderOf(layer)?.Mod.IsTemporary == true))
            return;
        _checked.Add(SetOf(layers));
        Save();
    }

    private string SetOf(IReadOnlyList<string> layers) =>
        $"{NuGetVersion.Running()}|{string.Join('|', layers.Select(layer => Path.GetRelativePath(_folder, layer).Replace(Path.DirectorySeparatorChar, '/')))}";

    /// <summary>
    /// Another folder of mods, at <paramref name="folder"/>, with <paramref name="play"/> installed there and switched on,
    /// and nothing else, and the versions <paramref name="kept"/> names beside them, all copied from here: what a recording
    /// is played with.
    /// </summary>
    /// <exception cref="ModException">A mod of them is not here.</exception>
    public void CopyTo(string folder, IReadOnlyList<SavedMod> play, IEnumerable<SavedMod> kept)
    {
        ArgumentNullException.ThrowIfNull(play);
        ArgumentNullException.ThrowIfNull(kept);
        string to = Path.GetFullPath(folder);
        Directory.CreateDirectory(to);
        foreach (SavedMod saved in play.Concat(kept))
        {
            InstalledMod version = VersionOf(saved);
            foreach (string file in Directory.EnumerateFiles(version.Folder, "*", SearchOption.AllDirectories))
            {
                string copy = Path.Combine(to, saved.Id, KeptAs(version), Path.GetRelativePath(version.Folder, file));
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                File.Copy(file, copy, overwrite: true);
            }
        }

        var list = new Rebirth.Values.InstalledModsData
        {
            Mods = [.. play.Select(saved => (Saved: saved, Version: VersionOf(saved))).Select(mod => new Rebirth.Values.InstalledModData
            {
                Id = mod.Saved.Id,
                Folder = KeptAs(mod.Version),
                On = true,
                Options = mod.Version.Options.ToDictionary(option => option.Id, option => mod.Saved.Options.Contains(option.Id)),
            })],
        };
        File.WriteAllText(Path.Combine(to, ListFile), list.Serialize());
    }

    /// <summary>
    /// Installs the mod <paramref name="fill"/> puts in the empty folder it is given, its manifest at the top: a mod's files
    /// downloaded, an archive unpacked, a sprite set made from a sheet. A mod of an id already installed takes its place,
    /// its place in the order, its being switched on or off and how its options that it still has are switched kept; a new
    /// one goes last, switched on, its options as its manifest has them. Nothing is changed where the mod cannot be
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
    /// Takes the mod <paramref name="id"/> away, its files with it, but for a version a saved game was begun with. One played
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
        FilesChanged(id);
    }

    /// <summary>
    /// The files of the mod <paramref name="id"/> are others now, or gone: the list is written, every set of mods is to be
    /// read through again, and the versions of it neither installed nor needed by a saved game are taken away.
    /// </summary>
    private void FilesChanged(string id)
    {
        _checked.Clear();
        Changed();
        string? installed = _mods.FirstOrDefault(mod => mod.Id == id)?.Folder;
        HashSet<string> needed = [.. _neededBySaves().Where(saved => saved.Id == id).Select(saved => $"{saved.Version}|{saved.Hash}")];
        string versions = Path.Combine(_folder, id);
        foreach (string version in Directory.GetDirectories(versions))
        {
            if (version == installed)
                continue;
            InstalledMod kept = Load(id, Path.GetFileName(version), on: true, new Dictionary<string, bool>());
            if (!needed.Contains($"{kept.Manifest.Version}|{kept.PlayHash}"))
                Directory.Delete(version, recursive: true);
        }

        if (!Directory.EnumerateFileSystemEntries(versions).Any())
            Directory.Delete(versions);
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

    /// <summary>Moves the mod <paramref name="id"/> <paramref name="by"/> places down the order, no further than its ends.</summary>
    public void Move(string id, int by)
    {
        InstalledMod mod = Find(id);
        int from = _mods.IndexOf(mod);
        int to = Math.Clamp(from + by, 0, _mods.Count - 1);
        _mods.RemoveAt(from);
        _mods.Insert(to, mod);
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
        CheckFiles(staging, manifest);
        string version = VersionFolder(staging), folder = Path.Combine(_folder, manifest.Id, version);
        int at = _mods.FindIndex(mod => mod.Id == manifest.Id);
        bool on = at < 0 || _mods[at].On;
        Dictionary<string, bool> choices = at < 0 ? [] : _mods[at].Options.ToDictionary(option => option.Id, option => option.On);
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(Path.Combine(_folder, manifest.Id));
        Directory.Move(staging, folder);
        InstalledMod placed = Load(manifest.Id, version, on, choices);
        if (at < 0)
            _mods.Add(placed);
        else
            _mods[at] = placed;
        FilesChanged(manifest.Id);
        return placed;
    }

    /// <summary>
    /// What the folder of the version of a mod whose files lie in <paramref name="folder"/> is named: the version, with
    /// whatever a folder's name may not hold made '-', and the first figures of what its files hold, so that a version
    /// made again with other files has a folder of its own.
    /// </summary>
    private static string VersionFolder(string folder)
    {
        string version = ReadManifest(Path.Combine(folder, ManifestFile)).Version;
        return $"{new string([.. version.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '+' ? c : '-')])}-{InstalledMod.HashOf(folder, static _ => true)[..8]}";
    }

    /// <summary>The mod in its folder, as the list has it, its options switched as <paramref name="choices"/> says where it says.</summary>
    /// <exception cref="ContentException">It has no folder, its manifest cannot be read, or its options' folders are not its options'.</exception>
    private InstalledMod Load(string id, string version, bool on, IReadOnlyDictionary<string, bool> choices)
    {
        string folder = Path.Combine(_folder, id, version);
        return Directory.Exists(folder) ? LoadFrom(folder, id, on, choices)
            : throw new ContentException(Path.Combine(_folder, ListFile), $"lists the mod \"{id}\", which has no folder {version}.");
    }

    /// <summary>What the folder of <paramref name="mod"/> is named where it is kept by its version: as it is, or as it would be installed.</summary>
    private static string KeptAs(InstalledMod mod) => mod.IsTemporary ? VersionFolder(mod.Folder) : Path.GetFileName(mod.Folder);

    /// <summary>The mod <paramref name="id"/> whose files lie in <paramref name="folder"/>, its options switched as <paramref name="choices"/> says where it says.</summary>
    /// <exception cref="ContentException">Its manifest cannot be read, or its options' folders are not its options'.</exception>
    private InstalledMod LoadFrom(string folder, string id, bool on, IReadOnlyDictionary<string, bool> choices)
    {
        Rebirth.Values.ModManifestData manifest;
        try
        {
            manifest = ReadManifest(Path.Combine(folder, ManifestFile));
        }
        catch (InvalidDataException wrong)
        {
            throw new ContentException(Path.Combine(folder, ManifestFile), wrong.Message, wrong);
        }

        if (manifest.Id != id)
            throw new ContentException(Path.Combine(folder, ManifestFile), $"names the mod \"{manifest.Id}\", in the folder of \"{id}\".");
        try
        {
            CheckFiles(folder, manifest);
        }
        catch (InvalidDataException wrong)
        {
            throw new ContentException(folder, wrong.Message, wrong);
        }

        bool ownFilesChangePlay = ChangesPlay(folder, path => path != ManifestFile && !path.StartsWith(OptionsFolder + "/", StringComparison.Ordinal));
        InstalledOption[] options = [.. (manifest.Options ?? []).Select(option =>
        {
            string within = Path.Combine(folder, OptionsFolder, option.Id);
            return new InstalledOption(option.Id, option.Name, option.Description, choices.TryGetValue(option.Id, out bool chosen) ? chosen : option.On,
                within, ChangesPlay(within, static _ => true));
        })];
        return new InstalledMod(id, manifest, on, folder, ownFilesChangePlay, options)
        {
            Played = new(() => InstalledMod.HashOf(folder, path => path != ManifestFile && !_isLookOrSound(OfItsPart(path)))),
        };
    }

    /// <summary>The path a mod's file at <paramref name="path"/> is laid at: its own, or the one within its option's folder.</summary>
    private static string OfItsPart(string path) =>
        path.StartsWith(OptionsFolder + "/", StringComparison.Ordinal) ? path[(path.IndexOf('/', OptionsFolder.Length + 1) + 1)..] : path;

    /// <summary>Whether a file in <paramref name="folder"/> whose path there <paramref name="counts"/> is not only look or sound.</summary>
    private bool ChangesPlay(string folder, Func<string, bool> counts) => Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
        .Select(file => Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'))
        .Any(path => counts(path) && !_isLookOrSound(path));

    /// <summary>
    /// Checks that the mod in <paramref name="folder"/>, which <paramref name="manifest"/> describes, has a folder of files
    /// for each of its options and none for an option it does not have, and each of its previews, a picture no larger than
    /// the standard screen (<see cref="PreviewSizeOf"/>).
    /// </summary>
    /// <exception cref="InvalidDataException">An option has no folder, a folder is no option's, or a preview is missing or wrong.</exception>
    private static void CheckFiles(string folder, Rebirth.Values.ModManifestData manifest)
    {
        foreach (string preview in manifest.Previews ?? [])
        {
            string file = Path.Combine(folder, preview);
            if (!File.Exists(file))
                throw new InvalidDataException($"The mod's preview {preview} is not in it.");
            PreviewSizeOf(File.ReadAllBytes(file), preview);
        }

        string[] ids = [.. (manifest.Options ?? []).Select(option => option.Id)];
        string options = Path.Combine(folder, OptionsFolder);
        string[] present = Directory.Exists(options) ? [.. Directory.EnumerateDirectories(options).Select(Path.GetFileName).OfType<string>()] : [];
        if (ids.FirstOrDefault(id => !present.Contains(id, StringComparer.Ordinal)) is { } missing)
            throw new InvalidDataException($"The mod's option \"{missing}\" has no folder {OptionsFolder}/{missing}.");
        if (present.FirstOrDefault(name => !ids.Contains(name, StringComparer.Ordinal)) is { } stray)
            throw new InvalidDataException($"The mod's folder {OptionsFolder}/{stray} is none of its options'.");
        if (Directory.Exists(options) && Directory.EnumerateFiles(options).FirstOrDefault() is { } loose)
            throw new InvalidDataException($"The mod's {OptionsFolder}/{Path.GetFileName(loose)} lies in no option's folder.");
    }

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

    /// <summary>
    /// The size of the preview picture <paramref name="png"/>, the mod's file <paramref name="path"/>: a PNG, shown as it
    /// is or enlarged a whole number of times, and so no larger than the standard screen
    /// (<see cref="Core.GameSession.StandardScreen"/>).
    /// </summary>
    /// <exception cref="InvalidDataException">It is not a PNG, or it is larger than the standard screen.</exception>
    public static Godot.Vector2I PreviewSizeOf(byte[] png, string path)
    {
        ArgumentNullException.ThrowIfNull(png);
        ReadOnlySpan<byte> signature = [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A];
        if (png.Length < 24 || !png.AsSpan(0, 8).SequenceEqual(signature) || !png.AsSpan(12, 4).SequenceEqual("IHDR"u8))
            throw new InvalidDataException($"The mod's preview {path} is not a PNG.");
        var size = new Godot.Vector2I(System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4)),
            System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4)));
        Godot.Vector2I most = Core.GameSession.StandardScreen;
        if (size.X <= 0 || size.Y <= 0 || size.X > most.X || size.Y > most.Y)
            throw new InvalidDataException($"The mod's preview {path} is {size.X} by {size.Y}; a preview is at most the screen, {most.X} by {most.Y}.");
        return size;
    }

    /// <summary>The player has the mods otherwise now: the list is written, and those set aside are tried again as they are next laid.</summary>
    private void Changed()
    {
        _setAside.Clear();
        _found.Clear();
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
                Folder = Path.GetFileName(mod.Folder),
                On = mod.On,
                Options = mod.Options.Count == 0 ? null : mod.Options.ToDictionary(option => option.Id, option => option.On),
            })],
            Sources = [.. _sources],
            Checked = _checked.Count == 0 ? null : _checked,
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

    /// <summary>For one played with so, the mod installed under its id, which it stands in the place of; null where none is.</summary>
    internal InstalledMod? InPlaceOf { get; init; }

    /// <summary>What <see cref="PlayHash"/> gives, worked out as it is first asked for.</summary>
    public required Lazy<string> Played { get; init; }

    /// <summary>What its files that change play hold, its options' among them, as one number: the same for the same files, and for no others.</summary>
    public string PlayHash => Played.Value;

    /// <summary>The folders of it to lay, first first: those of its options <paramref name="option"/> takes, and its own where <paramref name="own"/>.</summary>
    internal IEnumerable<string> Parts(Func<InstalledOption, bool> option, bool own) => Options.Where(option).Select(each => each.Folder).Concat(own ? [Folder] : []);

    /// <summary>One number for what the files of the folder at <paramref name="folder"/> that <paramref name="counts"/> takes, by their paths in it, hold.</summary>
    internal static string HashOf(string folder, Func<string, bool> counts)
    {
        // Godot's SHA-256, not .NET's: on Android .NET's crypto loads OpenSSL, which the phone lacks, and aborts the game (#5090).
        using var all = new Godot.HashingContext();
        all.Start(Godot.HashingContext.HashType.Sha256);
        byte[] part = new byte[1 << 20];
        foreach ((string path, string file) in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Select(file => (Path: Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'), file)).Where(file => counts(file.Path)).OrderBy(file => file.Path, StringComparer.Ordinal))
        {
            all.Update(Encoding.UTF8.GetBytes(path + "\n"));
            using var one = new Godot.HashingContext();
            one.Start(Godot.HashingContext.HashType.Sha256);
            using FileStream held = File.OpenRead(file);
            while (held.Read(part) is > 0 and int length)
                one.Update(part.AsSpan(0, length));
            all.Update(one.Finish());
        }

        return Convert.ToHexStringLower(all.Finish());
    }
}

/// <summary>An option of a mod installed (<see cref="InstalledMods"/>), a part of it the player switches on its own.</summary>
/// <param name="Id">Its id, which names its folder.</param>
/// <param name="Name">Its name, as the mod's page shows it.</param>
/// <param name="Description">What it does; none where the mod does not say.</param>
/// <param name="On">Whether it is switched on.</param>
/// <param name="Folder">Its folder of files, an absolute path.</param>
/// <param name="ChangesPlay">Whether it holds a file that is not only look or sound, and so is not laid while play is held to the game's own.</param>
public sealed record InstalledOption(string Id, string Name, string? Description, bool On, string Folder, bool ChangesPlay);
