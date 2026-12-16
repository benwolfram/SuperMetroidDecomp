using Engine.Content;
using Game.Menus;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The project's own mods, its repository's <c>Mods</c> folder (#4860), installed for a check: each at its newest
/// version, its files and its manifest as the game installs it from the repository, so that what the check plays is what
/// the players install, with the options the check names switched on and the rest off (#4859).
/// </summary>
public static class ProjectMods
{
    /// <summary>Installs the project's mods <paramref name="wanted"/> into <paramref name="folder"/>, the first laid over the rest.</summary>
    /// <exception cref="InvalidDataException">The project's version manifest holds no mod of one of the ids.</exception>
    /// <exception cref="KeyNotFoundException">A mod has no option named.</exception>
    public static InstalledMods InstallInto(string folder, IReadOnlyList<ProjectMod> wanted)
    {
        ArgumentNullException.ThrowIfNull(wanted);
        var mods = new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound, static () => []);
        string top = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", ModRepository.Folder));
        var manifest = new Rebirth.Values.ModRepositoryData();
        manifest.Deserialize(File.ReadAllText(Path.Combine(top, ModRepository.Manifest)));
        foreach ((string id, IReadOnlyList<string> on) in wanted)
        {
            Rebirth.Values.RepositoryModData mod = manifest.Mods.TryGetValue(id, out Rebirth.Values.RepositoryModData? found) ? found
                : throw new InvalidDataException($"The project's {ModRepository.Manifest} holds no mod \"{id}\".");
            (string version, string range) = mod.Versions.MaxBy(each => NuGetVersion.Parse(each.Key));
            Rebirth.Values.ModManifestData described = ModRepository.Described(id, mod, version, range, GitHub.Project);
            string files = Path.Combine(top, id, version);
            mods.Install(staging =>
            {
                foreach (string file in Directory.EnumerateFiles(files, "*", SearchOption.AllDirectories))
                    File.Copy(file, InstalledMods.PlaceIn(staging, Path.GetRelativePath(files, file).Replace('\\', '/')));
                File.WriteAllText(InstalledMods.PlaceIn(staging, InstalledMods.ManifestFile), described.Serialize());
            });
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
