using Engine.Content;
using Game.Menus;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The project's own mods, its repository's <c>Mods</c> folder (#4860), and the example mod kept with the checks'
/// fixtures, offered to no player (#5199), installed for a check: each at its newest version, its files and its manifest
/// as the game installs it from the repository, so that what the check plays is what the players install, with the
/// options the check names switched on and the rest off (#4859).
/// </summary>
public static class ProjectMods
{
    /// <summary>The folders, from the repository's top, that hold mods and their version manifest: the project's, and the example mod's.</summary>
    private static readonly string[] Repositories = [ModRepository.Folder, Path.Combine("csharp", "test-fixtures", "example-mod")];

    /// <summary>Installs the project's mods <paramref name="wanted"/> into <paramref name="folder"/>, the first laid over the rest.</summary>
    /// <exception cref="InvalidDataException">Not one of the version manifests holds a mod of one of the ids, or more than one does.</exception>
    /// <exception cref="KeyNotFoundException">A mod has no option named.</exception>
    public static InstalledMods InstallInto(string folder, IReadOnlyList<ProjectMod> wanted)
    {
        ArgumentNullException.ThrowIfNull(wanted);
        var mods = new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
        (string Top, Rebirth.Values.ModRepositoryData Manifest)[] repositories = [.. Repositories.Select(repository =>
        {
            string top = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", repository));
            var manifest = new Rebirth.Values.ModRepositoryData();
            manifest.Deserialize(File.ReadAllText(Path.Combine(top, ModRepository.Manifest)));
            return (top, manifest);
        })];
        foreach ((string id, IReadOnlyList<string> on) in wanted)
        {
            (string top, Rebirth.Values.ModRepositoryData manifest)[] holding = [.. repositories.Where(repository => repository.Manifest.Mods.ContainsKey(id))];
            if (holding.Length != 1)
                throw new InvalidDataException($"{holding.Length} of the checks' mod repositories hold a mod \"{id}\", not one.");
            (string top, Rebirth.Values.ModRepositoryData manifest) = holding[0];
            Rebirth.Values.RepositoryModData mod = manifest.Mods[id];
            (string version, string range) = mod.Versions.MaxBy(each => NuGetVersion.Parse(each.Key));
            Rebirth.Values.ModManifestData described = ModRepository.Described(id, mod, version, range, GitHub.Project);
            string files = Path.Combine(top, id, version);
            mods.Install(staging => ModRepository.Fill(staging, described, Directory.EnumerateFiles(files, "*", SearchOption.AllDirectories)
                .Select(file => (Path.GetRelativePath(files, file).Replace('\\', '/'), File.ReadAllBytes(file)))));
            if (on.FirstOrDefault(option => (described.Options ?? []).All(each => each.Id != option)) is { } unknown)
                throw new KeyNotFoundException($"The project's mod \"{id}\" has no option \"{unknown}\".");
            foreach (Rebirth.Values.ModOptionData option in described.Options ?? [])
                mods.SwitchOption(id, option.Id, on.Contains(option.Id));
        }

        return mods;
    }
}

/// <summary>A mod of the project's own a check plays with, and the options of it switched on, the rest switched off.</summary>
/// <param name="Id">The mod's id.</param>
/// <param name="On">The options switched on.</param>
public sealed record ProjectMod(string Id, params IReadOnlyList<string> On);
