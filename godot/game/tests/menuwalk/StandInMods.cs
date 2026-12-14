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

    /// <summary>Its name, and its tag, the one tag any mod offered has.</summary>
    public const string OfferedOnlyName = "ZETA SHOTS", Tag = "beams";

    /// <summary>A repository the player added, which offers nothing.</summary>
    public const string Added = "someone/mods";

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
        new("tree", "commit", Manifest(OfferedOnly, OfferedOnlyName, "2.0.0", GitHub.Project, tags: [Tag], previews: null, description: null, options: null)),
    ];

    /// <summary>The look of the title's haze, which 3D effects show over its floor.</summary>
    private const string Haze = "menus/haze.json";

    /// <summary>Writes into <paramref name="assets"/> the title's data, of blank pictures, its demos never due.</summary>
    public static TempAssets WriteTitle(TempAssets assets)
    {
        TitleFadingData Blank() => new() { Picture = StandInMenuAssets.Blank, Fade = new ColourStepsData { Steps = [new ColourStepData { Updates = 1 }] } };
        assets.With(TitleMode.StandardDataFile, new TitleData
        {
            Backdrop = "#000000",
            Floor = StandInMenuAssets.Blank,
            FloorPerPixel = Rebirth.Shared.Pixels.FromWhole(1),
            Opening = new TitleOpeningData { Logo = Blank(), Copyright = Blank(), SkipFadeUpdates = 1 },
            Baby = new TitleBabyData { Timeline = new TimelineData { Steps = [new TimelineStepData { Picture = StandInMenuAssets.Blank, Updates = 1 }], LoopsTo = 0 } },
            Haze = new TitleHazeData { Look = Haze, Floors = [new HazeFloorData { Left = 0, Right = 255, Y = 200 }] },
            DemoAfterUpdates = int.MaxValue,
        }.Serialize());
        assets.With(Haze, new OverlayLookData().Serialize());
        return assets;
    }

    private static ModManifestData Manifest(string id, string name, string version, string? source, List<string>? tags, List<string>? previews, string? description, List<ModOptionData>? options) => new()
    {
        Id = id, Name = name, Version = version, Author = "SOMEONE", Description = description ?? $"{name} DOES SOMETHING.", GameVersions = "", Source = source,
        Tags = tags, Previews = previews, Options = options,
    };

    private static void Write(string folder, string path, string text) => File.WriteAllText(InstalledMods.PlaceIn(folder, path), text);

    private static void WriteBytes(string folder, string path, byte[] bytes) => File.WriteAllBytes(InstalledMods.PlaceIn(folder, path), bytes);

    private static byte[] Picture(int width, int height, Color colour)
    {
        Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(colour);
        return image.SavePngToBuffer();
    }
}

/// <summary>Reads the mods a repository offers from those given, at once: no network is asked.</summary>
public sealed class StandInModOffers(IReadOnlyList<RepositoryMod> offered) : ModOffers
{
    /// <inheritdoc/>
    public override Task<(string Repository, IReadOnlyList<RepositoryMod> Mods)> List(string named, NuGetVersion? running, SceneTree frames) =>
        Task.FromResult<(string, IReadOnlyList<RepositoryMod>)>((named, [.. offered.Where(mod => string.Equals(mod.Repository, named, StringComparison.OrdinalIgnoreCase))]));
}
