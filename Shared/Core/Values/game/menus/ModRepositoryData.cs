namespace Rebirth.Values;

/// <summary>
/// A repository's version manifest, <c>Mods/mods.json</c> (#4860): each mod it holds, by its id, with the versions of it
/// the repository holds and the game versions each is made for. A version's files are in
/// <c>Mods/&lt;id&gt;/Release/&lt;version&gt;/</c>; what else is kept in <c>Mods/&lt;id&gt;/</c>, beside <c>Release</c>, is never
/// downloaded. Games released before version 2.1.0 read it too, and refuse a name they do not know: none is ever added
/// here. What a version needs beside it is in its own folder (<see cref="ModNeedsData"/>).
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class ModRepositoryData
{
    /// <summary>Each mod, by its id.</summary>
    public Dictionary<string, RepositoryModData> Mods { get; set; } = [];
}

/// <summary>A mod a repository holds: what it is, who made it, and its versions there.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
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

    /// <summary>Its tags (<see cref="ModManifestData.Tags"/>); none for a mod that gives none.</summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Its preview pictures (<see cref="ModManifestData.Previews"/>), each by its path in the folder of each version of it;
    /// none for a mod that gives none.
    /// </summary>
    public List<string>? Previews { get; set; }
}

/// <summary>
/// What a version of a repository's mod needs to be played with, <c>needs.json</c> in the version's folder (#4974): what its
/// manifest says of it once it is installed. None for a version that needs nothing.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ModNeedsData
{
    /// <summary>The version of what the game offers mods' code that its code is written for (<see cref="ModManifestData.Api"/>).</summary>
    public int? Api { get; set; }

    /// <summary>The mods it needs switched on beside it (<see cref="ModManifestData.Requires"/>).</summary>
    public Dictionary<string, string>? Requires { get; set; }

    /// <summary>The mods it cannot be beside (<see cref="ModManifestData.Conflicts"/>).</summary>
    public List<string>? Conflicts { get; set; }
}
