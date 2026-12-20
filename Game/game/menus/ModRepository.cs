using System.Threading.Tasks;
using Engine.Content;
using Godot;

namespace Game.Menus;

/// <summary>
/// The mods a GitHub repository holds (#4860), read from it as the player browses. Every repository holds them as the
/// project's does, in a folder <c>Mods</c> at its top: its list of them, <c>Mods/mods.json</c>
/// (<see cref="Rebirth.Values.ModRepositoryData"/>), names each mod there; a mod's files are in <c>Mods/&lt;id&gt;/Release/</c>,
/// laid out as a mod's are, beside whatever else of the mod is kept above <c>Release</c>, its tools and checks, which is
/// never downloaded. A mod has no versions: it is offered as its files are. Everything is read at the repository's newest
/// commit, of the project's own repository on the branch the running game was released from (<see cref="ProjectBranch"/>),
/// so that what main holds for later games never reaches a released one.
/// </summary>
public static class ModRepository
{
    /// <summary>The folder at a repository's top that holds its mods.</summary>
    public const string Folder = "Mods";

    /// <summary>The folder within a mod's of a repository that holds its files: all of it that is downloaded.</summary>
    public const string Released = "Release";

    /// <summary>A repository's list of its mods, in its <c>Mods</c> folder: every mod it holds.</summary>
    [Engine.Mods.ModFile(typeof(Rebirth.Values.ModRepositoryData))]
    public const string Manifest = "mods.json";

    /// <summary>The file of a mod's <c>Release</c> folder that says what the mod needs (<see cref="Rebirth.Values.ModNeedsData"/>).</summary>
    [Engine.Mods.ModFile(typeof(Rebirth.Values.ModNeedsData))]
    public const string NeedsFile = "needs.json";

    /// <summary>Where GitHub serves a repository's files as they were at a commit.</summary>
    private const string Files = "https://raw.githubusercontent.com";

    /// <summary>How a file Git LFS keeps elsewhere begins in the repository, in its place.</summary>
    private static readonly byte[] LfsPointer = "version https://git-lfs.github.com/spec/"u8.ToArray();

    /// <summary>
    /// The repository <paramref name="named"/>, named in any case, as GitHub writes its name, and the mods it offers to a
    /// game of version <paramref name="running"/>, which says which branch of the project's own repository is read.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer: the repository or its list of mods is not there.</exception>
    /// <exception cref="InvalidDataException">Its list is wrong, a mod's id or name, or a mod it names has no <c>Release</c> folder.</exception>
    public static async Task<(string Repository, IReadOnlyList<RepositoryMod> Mods)> List(string named, NuGetVersion? running, SceneTree frames)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(named);
        var found = new Rebirth.Values.GitHubRepositoryData();
        found.Deserialize(await Text($"{GitHub.Api}/repos/{named}", frames));
        string repository = found.FullName;
        var commit = new Rebirth.Values.GitHubCommitData();
        string read = string.Equals(repository, GitHub.Project, StringComparison.OrdinalIgnoreCase) ? ProjectBranch(running) : "HEAD";
        commit.Deserialize(await Text($"{GitHub.Api}/repos/{repository}/commits/{Uri.EscapeDataString(read)}", frames));
        var manifest = new Rebirth.Values.ModRepositoryData();
        string path = $"{Folder}/{Manifest}";
        try
        {
            manifest.Deserialize(await Text(FileOf(repository, commit.Sha, path), frames));
        }
        catch (Rebirth.Json.JsonReadException wrong)
        {
            throw new InvalidDataException($"{repository}'s {path} cannot be read: {wrong.Message}", wrong);
        }

        IReadOnlyDictionary<string, string> files = await ReleaseFolders(repository, commit.Commit.Tree.Sha, frames);
        var offered = new List<RepositoryMod>();
        foreach ((string id, Rebirth.Values.RepositoryModData mod) in manifest.Mods)
        {
            if (!files.TryGetValue(id, out string? hash))
                throw new InvalidDataException($"{repository} has no folder {Folder}/{id}/{Released}, which its {path} names.");
            try
            {
                offered.Add(new RepositoryMod(commit.Sha, Described(id, mod, hash, repository)));
            }
            catch (InvalidDataException wrong)
            {
                throw new InvalidDataException($"{repository}'s {path} gives a wrong mod \"{id}\": {wrong.Message}", wrong);
            }
        }

        return (repository, offered);
    }

    /// <summary>
    /// The manifest of the mod <paramref name="id"/>, whose files have the git hash <paramref name="files"/> (none for files
    /// not read from GitHub), as
    /// <paramref name="repository"/>'s list of mods describes it in <paramref name="mod"/>, checked: what is written as the
    /// installed mod's <c>mod.json</c>.
    /// </summary>
    /// <exception cref="InvalidDataException">It is not a mod's manifest: a wrong id, name or option.</exception>
    public static Rebirth.Values.ModManifestData Described(string id, Rebirth.Values.RepositoryModData mod, string? files, string repository)
    {
        ArgumentNullException.ThrowIfNull(mod);
        var described = new Rebirth.Values.ModManifestData
        {
            Id = id,
            Name = mod.Name,
            Author = mod.Author,
            Description = mod.Description,
            Source = repository,
            Files = files,
            Options = mod.Options,
            Tags = mod.Tags,
            Previews = mod.Previews,
        };
        return InstalledMods.Checked(described);
    }

    /// <summary>
    /// Installs <paramref name="mod"/> into <paramref name="mods"/>: every file of its <c>Release</c> folder, downloaded at the
    /// commit it was found at, with its manifest as the repository's gives it. Nothing is changed where it cannot be installed. <paramref name="progress"/> is told how much of it is
    /// done, from none to all (#4926): the bytes of its files downloaded of all of them, all once they are written.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">GitHub gave its folder cut short, or it holds a manifest of its own, a submodule or a file Git LFS keeps elsewhere.</exception>
    public static async Task<InstalledMod> Install(InstalledMods mods, RepositoryMod mod, SceneTree frames, IProgress<double> progress)
    {
        ArgumentNullException.ThrowIfNull(mods);
        ArgumentNullException.ThrowIfNull(mod);
        ArgumentNullException.ThrowIfNull(progress);
        string repository = mod.Repository;
        (string within, Rebirth.Values.GitHubTreeData folder) = await ReleaseFolder(mod, frames);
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
            });
            RefusePointer(bytes, path);
            files.Add((file.Path, bytes));
        }

        InstalledMod installed = await Task.Run(() => mods.Install(staging => Fill(staging, mod.Manifest, files)));
        progress.Report(1);
        return installed;
    }

    /// <summary>
    /// Puts a mod's <paramref name="files"/> in the folder <paramref name="staging"/> as the mod is installed, with its
    /// manifest: <paramref name="described"/>, as the repository's list of mods describes it, and what its own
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
        File.WriteAllText(InstalledMods.PlaceIn(staging, InstalledMods.ManifestFile), InstalledMods.Checked(described).Serialize());
    }

    /// <summary>
    /// The preview pictures of <paramref name="mod"/>, in the order its manifest gives them, downloaded from its
    /// <c>Release</c> folder at the commit it was found at.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">A preview is not in its folder, is kept by Git LFS, or is no PNG.</exception>
    public static async Task<IReadOnlyList<Image>> Previews(RepositoryMod mod, SceneTree frames)
    {
        ArgumentNullException.ThrowIfNull(mod);
        IReadOnlyList<string> previews = mod.Manifest.Previews ?? [];
        if (previews.Count == 0)
            return [];
        (string within, Rebirth.Values.GitHubTreeData folder) = await ReleaseFolder(mod, frames);
        var pictures = new List<Image>();
        foreach (string preview in previews)
        {
            Rebirth.Values.GitHubTreeEntryData file = folder.Tree.FirstOrDefault(entry => entry.Path == preview && entry.Type == "blob")
                ?? throw new InvalidDataException($"{mod.Repository}'s {within} has no {preview}, which its {Folder}/{Manifest} names as a preview.");
            string path = $"{within}/{preview}";
            byte[] bytes = await GitHub.Get(FileOf(mod.Repository, mod.Commit, path), frames);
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

    /// <summary>The <c>Release</c> folder of <paramref name="mod"/> in its repository, by its path there, with everything beneath it.</summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">GitHub gave the folder cut short.</exception>
    private static async Task<(string Within, Rebirth.Values.GitHubTreeData Folder)> ReleaseFolder(RepositoryMod mod, SceneTree frames)
    {
        string within = $"{Folder}/{mod.Id}/{Released}";
        Rebirth.Values.GitHubTreeData folder = await Tree(mod.Repository, mod.Files, whole: true, frames);
        if (folder.Truncated)
            throw new InvalidDataException($"GitHub gave {mod.Repository}'s {within} cut short.");
        return (within, folder);
    }

    /// <summary>
    /// The git hash of each mod's <c>Release</c> folder in <paramref name="repository"/>, whose files at the commit read are
    /// the tree <paramref name="tree"/>, by the mod's id: the folder's hash is another whenever a file of it is.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">The repository has no folder <c>Mods</c>, or GitHub gave it cut short.</exception>
    private static async Task<IReadOnlyDictionary<string, string>> ReleaseFolders(string repository, string tree, SceneTree frames)
    {
        string mods = (await Tree(repository, tree, whole: false, frames)).Tree.FirstOrDefault(entry => entry.Path == Folder && entry.Type == "tree")?.Sha
            ?? throw new InvalidDataException($"{repository} has no folder {Folder}.");
        Rebirth.Values.GitHubTreeData within = await Tree(repository, mods, whole: true, frames);
        if (within.Truncated)
            throw new InvalidDataException($"GitHub gave {repository}'s {Folder} cut short.");
        return within.Tree.Where(entry => entry.Type == "tree" && entry.Path.EndsWith("/" + Released, StringComparison.Ordinal) && entry.Path.Count(c => c == '/') == 1)
            .ToDictionary(entry => entry.Path[..entry.Path.IndexOf('/')], entry => entry.Sha, StringComparer.Ordinal);
    }

    /// <summary>
    /// Updates <paramref name="mod"/> from the repository its manifest names, read as a game of version
    /// <paramref name="running"/> reads it: installs it as the repository has it where its files there are not those
    /// installed, and gives null where they are. <paramref name="progress"/> is told how much of the install is done
    /// (<see cref="Install"/>).
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">The repository offers it no more, or it cannot be installed.</exception>
    /// <exception cref="InvalidOperationException">The mod names no repository.</exception>
    public static async Task<InstalledMod?> Update(InstalledMods mods, InstalledMod mod, NuGetVersion? running, SceneTree frames, IProgress<double> progress)
    {
        ArgumentNullException.ThrowIfNull(mod);
        string repository = mod.Manifest.Source ?? throw new InvalidOperationException($"The mod \"{mod.Id}\" names no repository to update from.");
        RepositoryMod offered = (await List(repository, running, frames)).Mods.FirstOrDefault(each => each.Id == mod.Id)
            ?? throw new InvalidDataException($"{repository} offers no mod \"{mod.Id}\".");
        return offered.Updates(mod) ? await Install(mods, offered, frames, progress) : null;
    }

    /// <summary>Refuses <paramref name="bytes"/>, downloaded as the file at <paramref name="path"/>, where they are the pointer Git LFS leaves in a file's place.</summary>
    /// <exception cref="InvalidDataException">They are.</exception>
    public static void RefusePointer(byte[] bytes, string path)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.AsSpan().StartsWith(LfsPointer))
            throw new InvalidDataException($"{path} is kept by Git LFS, which a mod's files cannot be.");
    }

    /// <summary>
    /// The branch of the project's own repository a game of version <paramref name="running"/> reads its mods from: the one
    /// its release was made on. A release is tagged on its release branch, <c>release/vX.Y.0</c> for every X.Y.Z; a
    /// pre-release, and a developer's build with no version, on main.
    /// </summary>
    public static string ProjectBranch(NuGetVersion? running) =>
        running is null || running.IsPreRelease ? "main" : $"release/v{running.Major}.{running.Minor}.0";

    /// <summary>The tree <paramref name="sha"/> of <paramref name="repository"/>; <paramref name="whole"/>, with everything beneath it.</summary>
    private static async Task<Rebirth.Values.GitHubTreeData> Tree(string repository, string sha, bool whole, SceneTree frames)
    {
        var tree = new Rebirth.Values.GitHubTreeData();
        tree.Deserialize(await Text($"{GitHub.Api}/repos/{repository}/git/trees/{sha}{(whole ? "?recursive=1" : "")}", frames));
        return tree;
    }

    /// <summary>Where the file <paramref name="path"/> of <paramref name="repository"/> is served as it was at <paramref name="commit"/>.</summary>
    private static string FileOf(string repository, string commit, string path) =>
        $"{Files}/{repository}/{commit}/{string.Join('/', path.Split('/').Select(Uri.EscapeDataString))}";

    private static async Task<string> Text(string url, SceneTree frames) => System.Text.Encoding.UTF8.GetString(await GitHub.Get(url, frames));
}

/// <summary>A mod a GitHub repository offers (<see cref="ModRepository"/>), as its files are there.</summary>
/// <param name="Commit">The commit it was found at, whose files are downloaded.</param>
/// <param name="Manifest">Its manifest, as installing it writes it: its source the repository, and the git hash of its files.</param>
public sealed record RepositoryMod(string Commit, Rebirth.Values.ModManifestData Manifest)
{
    /// <summary>Its id.</summary>
    public string Id => Manifest.Id;

    /// <summary>The repository that offers it, as GitHub writes its name.</summary>
    public string Repository => Manifest.Source ?? throw new InvalidOperationException($"The repository's mod \"{Id}\" names no repository.");

    /// <summary>The git hash of its files in the repository, its <c>Release</c> folder there.</summary>
    public string Files => Manifest.Files ?? throw new InvalidOperationException($"The repository's mod \"{Id}\" gives no hash of its files.");

    /// <summary>Whether it is an update of <paramref name="installed"/>, the mod of its id: whether its files are not those installed.</summary>
    public bool Updates(InstalledMod installed)
    {
        ArgumentNullException.ThrowIfNull(installed);
        return installed.Manifest.Files != Files;
    }
}
