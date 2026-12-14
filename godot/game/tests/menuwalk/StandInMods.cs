using System.Threading.Tasks;
using Engine.Content;
using Engine.Tests.Content;
using Game.Menus;
using Godot;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the page of mods is walked over in place of what a player has: mods installed in a folder of the check's own,
/// mods a repository offers, given at once and asking no network, and the title it is left for, drawn from blank
/// pictures. With these the real page runs with no ROM and no GitHub.
/// </summary>
public static class StandInMods
{
    /// <summary>A mod installed that the project's repository offers a newer version of, with two options and a preview.</summary>
    public const string Optioned = "alpha";

    /// <summary>Its name, its options' names, what its first option does, and its version, installed and offered.</summary>
    public const string OptionedName = "ALPHA PACK", FirstOption = "BRIGHT SUITS", SecondOption = "QUIET DOORS",
        FirstOptionDoes = "SUITS SHINE", Installed = "1.0.0", Newer = "1.1.0";

    /// <summary>A mod the project's repository offers that is not installed, and its tag.</summary>
    public const string OfferedOnly = "zeta";

    /// <summary>Its name, its version, and its tag, the one tag any mod offered has.</summary>
    public const string OfferedOnlyName = "ZETA SHOTS", OfferedOnlyVersion = "2.0.0", Tag = "beams";

    /// <summary>A repository the player added, which offers nothing.</summary>
    public const string Added = "someone/mods";

    /// <summary>A repository GitHub has, as GitHub writes its name, which offers nothing and is not added.</summary>
    public const string Findable = "Someone/Shaders";

    /// <summary>
    /// What <see cref="Optioned"/> does, long enough that its details take more than a page: twelve lines of the
    /// details' thirty characters.
    /// </summary>
    public static readonly string Long = string.Join(" ", Enumerable.Range(1, 12).Select(line => $"LINE {line:00} OF WHAT IT DOES HERE."));

    /// <summary>The mods installed but <see cref="Optioned"/>: each its own files alone, in order after it.</summary>
    public static readonly string[] Plain = ["bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel"];

    /// <summary>The name a plain mod is listed by: its id in capitals.</summary>
    public static string NameOf(string id) => id.ToUpperInvariant();

    /// <summary>
    /// Installs in <paramref name="folder"/> <see cref="Optioned"/> then the <see cref="Plain"/> mods, all switched on, and
    /// adds the repository <see cref="Added"/>.
    /// </summary>
    public static InstalledMods Installing(string folder)
    {
        var mods = new InstalledMods(folder, _ => true);
        mods.Install(into =>
        {
            Write(into, InstalledMods.ManifestFile, Manifest(Optioned, OptionedName, Installed, GitHub.Project, tags: null, previews: ["previews/shot.png"], Long,
                [new ModOptionData { Id = "bright", Name = FirstOption, Description = FirstOptionDoes, On = true }, new ModOptionData { Id = "quiet", Name = SecondOption, On = false }]).Serialize());
            Write(into, $"{InstalledMods.OptionsFolder}/bright/menus/unused.txt", "bright");
            Write(into, $"{InstalledMods.OptionsFolder}/quiet/menus/unused.txt", "quiet");
            WriteBytes(into, "previews/shot.png", Picture(64, 56, Colors.White));
        });
        foreach (string id in Plain)
            mods.Install(into => Write(into, InstalledMods.ManifestFile, Manifest(id, NameOf(id), "1.0", source: null, tags: null, previews: null, description: null, options: null).Serialize()));
        mods.AddSource(Added);
        return mods;
    }

    /// <summary>What the project's repository offers: a newer <see cref="Optioned"/>, and <see cref="OfferedOnly"/>.</summary>
    public static IReadOnlyList<RepositoryMod> Offered =>
    [
        new("tree", "commit", Manifest(Optioned, OptionedName, Newer, GitHub.Project, tags: null, previews: null, description: null, options: null)),
        new("tree", "commit", Manifest(OfferedOnly, OfferedOnlyName, OfferedOnlyVersion, GitHub.Project, tags: [Tag], previews: null, description: null, options: null)),
    ];

    private static ModManifestData Manifest(string id, string name, string version, string? source, List<string>? tags, List<string>? previews, string? description, List<ModOptionData>? options) => new()
    {
        Id = id, Name = name, Version = version, Author = "SOMEONE", Description = description ?? $"{name} DOES SOMETHING.", GameVersions = "", Source = source,
        Tags = tags, Previews = previews, Options = options,
    };

    private static void Write(string folder, string path, string text) => File.WriteAllText(InstalledMods.PlaceIn(folder, path), text);

    private static void WriteBytes(string folder, string path, byte[] bytes) => File.WriteAllBytes(InstalledMods.PlaceIn(folder, path), bytes);

    internal static byte[] Picture(int width, int height, Color colour)
    {
        Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(colour);
        return image.SavePngToBuffer();
    }
}

/// <summary>
/// Offers the mods given, at once, from the repositories GitHub would have: the project's, those of the mods given,
/// <see cref="StandInMods.Added"/> and <see cref="StandInMods.Findable"/>, each named as GitHub writes it, and any other
/// failing as GitHub's answer of none would. It installs a mod as its manifest alone, with previews of one stand-in
/// picture each: no network is asked. Its file chooser is answered as the check has it (<see cref="Answer"/>).
/// </summary>
public sealed class StandInModOffers(IReadOnlyList<RepositoryMod> offered) : ModOffers
{
    /// <summary>What the file chooser answers with when it is next shown; null while no answer is given, the chooser then failing to be shown.</summary>
    private string[]? _answer;

    /// <summary>Whether the player chose the file the chooser next answers with, or closed it with that file marked.</summary>
    private bool _chose;

    /// <summary>
    /// Has the file chooser, when it is next shown, answer with <paramref name="file"/>, an absolute path, chosen, or
    /// marked but the chooser closed where <paramref name="chose"/> is false, as the player closing it would; and then fail
    /// to be shown again until another answer is given.
    /// </summary>
    public void Answer(string file, bool chose = true) => (_answer, _chose) = ([file], chose);

    /// <inheritdoc/>
    public override Task<(string Repository, IReadOnlyList<RepositoryMod> Mods)> List(string named, NuGetVersion? running, SceneTree frames)
    {
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(named);
            string found = Repositories.FirstOrDefault(each => string.Equals(each, named, StringComparison.OrdinalIgnoreCase))
                ?? throw new IOException($"{GitHub.Api}/repos/{named} answered 404.");
            return Task.FromResult<(string, IReadOnlyList<RepositoryMod>)>((found, [.. Of(found)]));
        }
        catch (Exception failed)
        {
            return Task.FromException<(string, IReadOnlyList<RepositoryMod>)>(failed);
        }
    }

    /// <inheritdoc/>
    public override Task<InstalledMod> Install(InstalledMods mods, RepositoryMod mod, SceneTree frames, IProgress<double> progress) =>
        Task.FromResult(mods.Install(staging => File.WriteAllText(InstalledMods.PlaceIn(staging, InstalledMods.ManifestFile), mod.Manifest.Serialize())));

    /// <inheritdoc/>
    public override async Task<InstalledMod?> Update(InstalledMods mods, InstalledMod mod, NuGetVersion? running, SceneTree frames, IProgress<double> progress) =>
        Of(mod.Manifest.Source ?? "").FirstOrDefault(each => each.Id == mod.Id) is { } newest && newest.IsNewerThan(mod)
            ? await Install(mods, newest, frames, progress)
            : null;

    /// <inheritdoc/>
    public override Task<IReadOnlyList<byte[]>> Previews(RepositoryMod mod, SceneTree frames) =>
        Task.FromResult<IReadOnlyList<byte[]>>([.. (mod.Manifest.Previews ?? []).Select(_ => StandInMods.Picture(64, 56, Colors.White))]);

    /// <summary>The answer the chooser shown gives on the next update, as the system's gives it once it is closed: none while none is shown.</summary>
    private Action? _answering;

    /// <summary>Shows the chooser, which answers as the check has it on the next update, not while it is being shown.</summary>
    public override Error ChooseFile(string title, string[] filters, Callable chosen)
    {
        if (_answer is not { } files)
            return Error.Unavailable;
        bool chose = _chose;
        _answer = null;
        _answering = () => chosen.Call(chose, files, 0);
        return Error.Ok;
    }

    /// <summary>
    /// Gives the answer of the chooser shown on an update before, as the system's comes between updates once the player
    /// closes it: the walk gives it ahead of each update it plays.
    /// </summary>
    public void AnswerShown()
    {
        if (_answering is { } answer)
        {
            _answering = null;
            answer();
        }
    }

    /// <summary>The repositories GitHub has, as it writes their names.</summary>
    private IEnumerable<string> Repositories => [GitHub.Project, .. offered.Select(mod => mod.Repository), StandInMods.Added, StandInMods.Findable];

    private IEnumerable<RepositoryMod> Of(string repository) =>
        offered.Where(mod => string.Equals(mod.Repository, repository, StringComparison.OrdinalIgnoreCase));
}
