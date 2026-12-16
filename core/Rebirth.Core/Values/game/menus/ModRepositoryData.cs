namespace Rebirth.Values;

/// <summary>
/// A repository's version manifest, <c>Mods/mods.json</c> (#4860): each mod it holds, by its id, with the versions of it
/// the repository holds and the game versions each is made for. A version's files are in <c>Mods/&lt;id&gt;/&lt;version&gt;/</c>.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ModRepositoryData
{
    /// <summary>Each mod, by its id.</summary>
    public Dictionary<string, RepositoryModData> Mods { get; set; } = [];
}

/// <summary>A mod a repository holds: what it is, who made it, and its versions there.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RepositoryModData
{
    /// <summary>Its name, as the MODS page shows it.</summary>
    public string Name { get; set; } = "";

    /// <summary>Who made it; none for a mod that does not say.</summary>
    public string? Author { get; set; }

    /// <summary>What it does, as the page shows it among its details; none for a mod that does not say.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// Each version the repository holds, to the game versions it is made for, a range written as NuGet writes one
    /// (<see cref="ModManifestData.GameVersions"/>).
    /// </summary>
    public Dictionary<string, string> Versions { get; set; } = [];

    /// <summary>Its options (<see cref="ModManifestData.Options"/>), which every version of it has; none for a mod that has none.</summary>
    public List<ModOptionData>? Options { get; set; }

    /// <summary>The version of what the game offers mods' code each version of it is written for (<see cref="ModManifestData.Api"/>), by the version; none for a mod with no code.</summary>
    public Dictionary<string, int>? Api { get; set; }

    /// <summary>The mods it needs beside it (<see cref="ModManifestData.Requires"/>); none for a mod that needs none.</summary>
    public Dictionary<string, string>? Requires { get; set; }

    /// <summary>The mods it cannot be beside (<see cref="ModManifestData.Conflicts"/>); none for a mod that has none.</summary>
    public List<string>? Conflicts { get; set; }

    /// <summary>Its tags (<see cref="ModManifestData.Tags"/>); none for a mod that gives none.</summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Its preview pictures (<see cref="ModManifestData.Previews"/>), each by its path in the folder of each version of it;
    /// none for a mod that gives none.
    /// </summary>
    public List<string>? Previews { get; set; }
}
