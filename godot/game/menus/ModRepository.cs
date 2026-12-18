using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Godot;

namespace Game.Menus;

/// <summary>
/// The mods a GitHub repository holds (#4860), read from it as the player browses. Every repository holds them as the
/// project's does, in a folder <c>Mods</c> at its top: its version manifest, <c>Mods/mods.json</c>
/// (<see cref="Rebirth.Values.ModRepositoryData"/>), names each mod and the versions of it there, each with the game
/// versions it is made for, a range written as NuGet writes one; a version's files are in
/// <c>Mods/&lt;id&gt;/&lt;version&gt;/</c>, laid out as a mod's are. A mod is offered at its newest version made for the
/// running game. Everything is read at the repository's newest commit.
/// </summary>
public static class ModRepository
{
    /// <summary>The folder at a repository's top that holds its mods.</summary>
    public const string Folder = "Mods";

    /// <summary>A repository's version manifest, in its <c>Mods</c> folder: every mod it holds, with each version of it.</summary>
    [Engine.Mods.ModFile(typeof(Rebirth.Values.ModRepositoryData))]
    public const string Manifest = "mods.json";

    /// <summary>The file of a version's folder that says what the version needs (<see cref="Rebirth.Values.ModNeedsData"/>).</summary>
    [Engine.Mods.ModFile(typeof(Rebirth.Values.ModNeedsData))]
    public const string NeedsFile = "needs.json";

    /// <summary>Where GitHub serves a repository's files as they were at a commit.</summary>
    private const string Files = "https://raw.githubusercontent.com";

    /// <summary>How a file Git LFS keeps elsewhere begins in the repository, in its place.</summary>
    private static readonly byte[] LfsPointer = "version https://git-lfs.github.com/spec/"u8.ToArray();

    /// <summary>
    /// The repository <paramref name="named"/>, named in any case, as GitHub writes its name, and the mods it offers to a
    /// game of version <paramref name="running"/>: each at its newest version made for it; one with none made for it at its
    /// newest version, marked as not for this game (<see cref="RepositoryMod.IsForGame"/>), which is shown but not installed.
    /// </summary>
    /// <exception cref="GitHubNotFoundException">The repository or its manifest is not there.</exception>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">Its manifest is wrong: a mod's id, name, version or range of game versions.</exception>
    public static async Task<(string Repository, IReadOnlyList<RepositoryMod> Mods)> List(string named, NuGetVersion? running, SceneTree frames, CancellationToken cancel = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(named);
        var found = new Rebirth.Values.GitHubRepositoryData();
        found.Deserialize(await Text($"{GitHub.Api}/repos/{named}", frames, cancel));
        string repository = found.FullName;
        var commit = new Rebirth.Values.GitHubCommitData();
        commit.Deserialize(await Text($"{GitHub.Api}/repos/{repository}/commits/HEAD", frames, cancel));
        var manifest = new Rebirth.Values.ModRepositoryData();
        string path = $"{Folder}/{Manifest}";
        try
        {
            manifest.Deserialize(await Text(FileOf(repository, commit.Sha, path), frames, cancel));
        }
        catch (Rebirth.Json.JsonReadException wrong)
        {
            throw new InvalidDataException($"{repository}'s {path} cannot be read: {wrong.Message}", wrong);
        }

        var offered = new List<RepositoryMod>();
        foreach ((string id, Rebirth.Values.RepositoryModData mod) in manifest.Mods)
        {
            (NuGetVersion Version, VersionRange Game)[] every = [.. mod.Versions.Select(version => Read(repository, id, version.Key, version.Value))];
            if (every.Length == 0)
                continue;
            (NuGetVersion Version, VersionRange Game)[] made = [.. every.Where(version => version.Game.Takes(running))];
            (NuGetVersion version, VersionRange game) = (made.Length > 0 ? made : every).MaxBy(each => each.Version);
            try
            {
                offered.Add(new RepositoryMod(commit.Commit.Tree.Sha, commit.Sha, Described(id, mod, version.Text, game.Text, repository)) { IsForGame = made.Length > 0 });
            }
            catch (InvalidDataException wrong)
            {
                throw new InvalidDataException($"{repository}'s {path} gives a wrong mod \"{id}\": {wrong.Message}", wrong);
            }
        }

        return (repository, offered);
    }

    /// <summary>
    /// The manifest of version <paramref name="version"/> of the mod <paramref name="id"/>, made for the game versions
    /// <paramref name="games"/>, as <paramref name="repository"/>'s version manifest describes it in <paramref name="mod"/>,
    /// checked: what is written as the installed mod's <c>mod.json</c>.
    /// </summary>
    /// <exception cref="InvalidDataException">It is not a mod's manifest: a wrong id, name, version or option.</exception>
    public static Rebirth.Values.ModManifestData Described(string id, Rebirth.Values.RepositoryModData mod, string version, string games, string repository)
    {
        ArgumentNullException.ThrowIfNull(mod);
        var described = new Rebirth.Values.ModManifestData
        {
            Id = id,
            Name = mod.Name,
            Version = version,
            Author = mod.Author,
            Description = mod.Description,
            GameVersions = games,
            Source = repository,
            Options = mod.Options,
            Tags = mod.Tags,
            Previews = mod.Previews,
        };
        return InstalledMods.ManifestOf(described.Serialize());
    }

    /// <summary>
    /// Downloads every file of <paramref name="mod"/>'s version's folder, at the commit it was found at, by its path there,
    /// for <see cref="Install"/>; nothing is changed by it. <paramref name="progress"/> is told how much of it is done, from
    /// none to all (#4926): the bytes of its files downloaded of all of them.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">It is not made for the running game, the version's folder is not there, GitHub gave it cut short, it holds a manifest of its own, a submodule or a file Git LFS keeps elsewhere.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled before it ended.</exception>
    public static async Task<IReadOnlyList<(string Path, byte[] Bytes)>> Download(RepositoryMod mod, SceneTree frames, IProgress<double> progress, CancellationToken cancel = default)
    {
        ArgumentNullException.ThrowIfNull(mod);
        ArgumentNullException.ThrowIfNull(progress);
        string repository = mod.Repository;
        if (!mod.IsForGame)
            throw new InvalidDataException($"{repository} offers \"{mod.Id}\" only for game versions {mod.Manifest.GameVersions}.");
        (string within, Rebirth.Values.GitHubTreeData folder) = await VersionFolder(mod, frames, cancel);
        if (folder.Tree.FirstOrDefault(entry => entry.Type == "commit") is { } submodule)
            throw new InvalidDataException($"{repository}'s {within}/{submodule.Path} is a submodule, which a mod cannot hold.");
        if (folder.Tree.Any(entry => entry.Path == InstalledMods.ManifestFile))
            throw new InvalidDataException($"{repository}'s {within} holds a {InstalledMods.ManifestFile}; a repository's mod is described by its {Folder}/{Manifest}.");
        Rebirth.Values.GitHubTreeEntryData[] blobs = [.. folder.Tree.Where(entry => entry.Type == "blob")];
        long total = blobs.Sum(file => file.Size ?? throw new InvalidDataException($"GitHub gave {repository}'s {within}/{file.Path} no size."));
        long downloaded = 0;
        progress.Report(0);
        var files = new List<(string Path, byte[] Bytes)>();
        foreach (Rebirth.Values.GitHubTreeEntryData file in blobs)
        {
            string path = $"{within}/{file.Path}";
            byte[] bytes = await GitHub.Get(FileOf(repository, mod.Commit, path), frames, length =>
            {
                downloaded += length;
                progress.Report(total == 0 ? 0 : Math.Min(1, (double)downloaded / total));
            }, cancel);
            RefusePointer(bytes, path);
            files.Add((file.Path, bytes));
        }

        return files;
    }

    /// <summary>
    /// Installs <paramref name="mod"/> into <paramref name="mods"/> from the <paramref name="files"/> of its version's folder
    /// (<see cref="Download"/>), with its manifest as the repository's gives it. Nothing is changed where it cannot be installed.
    /// </summary>
    /// <exception cref="InvalidDataException">A file lies outside the mod, or what it needs cannot be read.</exception>
    public static InstalledMod Install(InstalledMods mods, RepositoryMod mod, IReadOnlyList<(string Path, byte[] Bytes)> files)
    {
        ArgumentNullException.ThrowIfNull(mods);
        ArgumentNullException.ThrowIfNull(mod);
        return mods.Install(staging => Fill(staging, mod.Manifest, files));
    }

    /// <summary>
    /// Puts a version's <paramref name="files"/> in the folder <paramref name="staging"/> as the mod is installed, with its
    /// manifest: <paramref name="described"/>, as the repository's version manifest describes it, and what the version's own
    /// <see cref="NeedsFile"/> says it needs.
    /// </summary>
    /// <exception cref="InvalidDataException">A file lies outside the mod, or what it needs cannot be read.</exception>
    public static void Fill(string staging, Rebirth.Values.ModManifestData described, IEnumerable<(string Path, byte[] Bytes)> files)
    {
        ArgumentNullException.ThrowIfNull(described);
        ArgumentNullException.ThrowIfNull(files);
        var needs = new Rebirth.Values.ModNeedsData();
        foreach ((string path, byte[] bytes) in files)
        {
            if (path != NeedsFile)
            {
                File.WriteAllBytes(InstalledMods.PlaceIn(staging, path), bytes);
                continue;
            }

            try
            {
                needs.Deserialize(System.Text.Encoding.UTF8.GetString(bytes));
            }
            catch (Rebirth.Json.JsonReadException wrong)
            {
                throw new InvalidDataException($"The mod's {NeedsFile} cannot be read: {wrong.Message}", wrong);
            }
        }

        (described.Api, described.Requires, described.Conflicts) = (needs.Api, needs.Requires, needs.Conflicts);
        File.WriteAllText(InstalledMods.PlaceIn(staging, InstalledMods.ManifestFile), InstalledMods.ManifestOf(described.Serialize()).Serialize());
    }

    /// <summary>
    /// The preview pictures of <paramref name="mod"/>, in the order its manifest gives them, downloaded from its version's
    /// folder at the commit it was found at.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">A preview is not in the version's folder, is kept by Git LFS, or is no PNG.</exception>
    public static async Task<IReadOnlyList<Image>> Previews(RepositoryMod mod, SceneTree frames, CancellationToken cancel = default)
    {
        ArgumentNullException.ThrowIfNull(mod);
        IReadOnlyList<string> previews = mod.Manifest.Previews ?? [];
        if (previews.Count == 0)
            return [];
        (string within, Rebirth.Values.GitHubTreeData folder) = await VersionFolder(mod, frames, cancel);
        var pictures = new List<Image>();
        foreach (string preview in previews)
        {
            Rebirth.Values.GitHubTreeEntryData file = folder.Tree.FirstOrDefault(entry => entry.Path == preview && entry.Type == "blob")
                ?? throw new InvalidDataException($"{mod.Repository}'s {within} has no {preview}, which its {Folder}/{Manifest} names as a preview.");
            string path = $"{within}/{preview}";
            byte[] bytes = await GitHub.Get(FileOf(mod.Repository, mod.Commit, path), frames, cancel);
            RefusePointer(bytes, path);
            pictures.Add(PictureOf(bytes, preview));
        }

        return pictures;
    }

    /// <summary>The picture of the PNG <paramref name="png"/>, the mod's file <paramref name="path"/>.</summary>
    /// <exception cref="InvalidDataException">It is no PNG.</exception>
    public static Image PictureOf(byte[] png, string path)
    {
        var picture = new Image();
        Error read = picture.LoadPngFromBuffer(png);
        return read == Error.Ok ? picture : throw new InvalidDataException($"The mod's preview {path} cannot be read as a PNG: {read}.");
    }

    /// <summary>The folder of <paramref name="mod"/>'s version in its repository, by its path there, with everything beneath it.</summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">The folder is not there, or GitHub gave it cut short.</exception>
    private static async Task<(string Within, Rebirth.Values.GitHubTreeData Folder)> VersionFolder(RepositoryMod mod, SceneTree frames, CancellationToken cancel)
    {
        string repository = mod.Repository;
        string within = $"{Folder}/{mod.Id}/{mod.Manifest.Version}";
        string sha = mod.Tree;
        foreach (string step in within.Split('/'))
        {
            sha = (await Tree(repository, sha, whole: false, frames, cancel)).Tree.FirstOrDefault(entry => entry.Path == step && entry.Type == "tree")?.Sha
                ?? throw new InvalidDataException($"{repository} has no folder {within}, which its {Folder}/{Manifest} names.");
        }

        Rebirth.Values.GitHubTreeData folder = await Tree(repository, sha, whole: true, frames, cancel);
        if (folder.Truncated)
            throw new InvalidDataException($"GitHub gave {repository}'s {within} cut short.");
        return (within, folder);
    }

    /// <summary>
    /// The version of <paramref name="mod"/> the repository its manifest names offers to a game of version
    /// <paramref name="running"/>, where it is newer than the one installed; null where it is not.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">The repository offers no version of it for this game.</exception>
    /// <exception cref="FormatException">The version installed is not a version.</exception>
    /// <exception cref="InvalidOperationException">The mod names no repository.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled before it ended.</exception>
    public static async Task<RepositoryMod?> Newer(InstalledMod mod, NuGetVersion? running, SceneTree frames, CancellationToken cancel = default)
    {
        ArgumentNullException.ThrowIfNull(mod);
        string repository = mod.Manifest.Source ?? throw new InvalidOperationException($"The mod \"{mod.Id}\" names no repository to update from.");
        RepositoryMod newest = (await List(repository, running, frames, cancel)).Mods.FirstOrDefault(each => each.Id == mod.Id && each.IsForGame)
            ?? throw new InvalidDataException($"{repository} offers no version of \"{mod.Id}\" for this game.");
        return newest.IsNewerThan(mod) ? newest : null;
    }

    /// <summary>Refuses <paramref name="bytes"/>, downloaded as the file at <paramref name="path"/>, where they are the pointer Git LFS leaves in a file's place.</summary>
    /// <exception cref="InvalidDataException">They are.</exception>
    public static void RefusePointer(byte[] bytes, string path)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.AsSpan().StartsWith(LfsPointer))
            throw new InvalidDataException($"{path} is kept by Git LFS, which a mod's files cannot be.");
    }

    /// <summary>A version a repository's manifest gives of the mod <paramref name="id"/>, and the game versions it is made for.</summary>
    /// <exception cref="InvalidDataException">Either is not written as NuGet writes it.</exception>
    private static (NuGetVersion Version, VersionRange Game) Read(string repository, string id, string version, string range)
    {
        try
        {
            return (NuGetVersion.Parse(version), VersionRange.Parse(range));
        }
        catch (FormatException wrong)
        {
            throw new InvalidDataException($"{repository}'s {Folder}/{Manifest} gives \"{id}\" a wrong version: {wrong.Message}", wrong);
        }
    }

    /// <summary>The tree <paramref name="sha"/> of <paramref name="repository"/>; <paramref name="whole"/>, with everything beneath it.</summary>
    private static async Task<Rebirth.Values.GitHubTreeData> Tree(string repository, string sha, bool whole, SceneTree frames, CancellationToken cancel)
    {
        var tree = new Rebirth.Values.GitHubTreeData();
        tree.Deserialize(await Text($"{GitHub.Api}/repos/{repository}/git/trees/{sha}{(whole ? "?recursive=1" : "")}", frames, cancel));
        return tree;
    }

    /// <summary>Where the file <paramref name="path"/> of <paramref name="repository"/> is served as it was at <paramref name="commit"/>.</summary>
    private static string FileOf(string repository, string commit, string path) =>
        $"{Files}/{repository}/{commit}/{string.Join('/', path.Split('/').Select(Uri.EscapeDataString))}";

    private static async Task<string> Text(string url, SceneTree frames, CancellationToken cancel) => System.Text.Encoding.UTF8.GetString(await GitHub.Get(url, frames, cancel));
}

/// <summary>A mod a GitHub repository offers (<see cref="ModRepository"/>), at the version offered.</summary>
/// <param name="Tree">The git hash of the repository's files at the commit it was found at.</param>
/// <param name="Commit">That commit, whose files are downloaded.</param>
/// <param name="Manifest">Its manifest, as installing it writes it: its source the repository.</param>
public sealed record RepositoryMod(string Tree, string Commit, Rebirth.Values.ModManifestData Manifest)
{
    /// <summary>Its id.</summary>
    public string Id => Manifest.Id;

    /// <summary>Whether the version offered is made for the running game; one that is not is shown, and never installed.</summary>
    public bool IsForGame { get; init; } = true;

    /// <summary>The repository that offers it, as GitHub writes its name.</summary>
    public string Repository => Manifest.Source ?? throw new InvalidOperationException($"The repository's mod \"{Id}\" names no repository.");

    /// <summary>Whether this version is newer than <paramref name="installed"/>'s.</summary>
    /// <exception cref="FormatException">The version installed is not a version.</exception>
    public bool IsNewerThan(InstalledMod installed)
    {
        ArgumentNullException.ThrowIfNull(installed);
        return NuGetVersion.Parse(Manifest.Version).IsAfter(NuGetVersion.Parse(installed.Manifest.Version));
    }
}
