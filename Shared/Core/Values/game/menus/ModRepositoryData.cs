namespace Rebirth.Values;

/// <summary>
/// A repository's list of its mods, <c>Mods/mods.json</c> (#4860): each mod it holds, by its id. A mod has no versions: its
/// files are in <c>Mods/&lt;id&gt;/Release/</c>, as they are now, and what else is kept in <c>Mods/&lt;id&gt;/</c>, beside
/// <c>Release</c>, is never downloaded. What a mod needs beside it is in that folder (<see cref="ModNeedsData"/>).
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class ModRepositoryData
{
    /// <summary>Each mod, by its id.</summary>
    public Dictionary<string, RepositoryModData> Mods { get; set; } = [];
}

/// <summary>A mod a repository holds: what it is and who made it.</summary>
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
    /// Its revision: a count raised by one whenever a file of its <c>Release</c> folder changes, which tells the game that
    /// it is an update of the one installed. The project's own are raised by its workflow (<c>.github/workflows/mod-revisions.yml</c>).
    /// None for a repository that does not count its mods' changes, whose mods are never offered as updates.
    /// </summary>
    public int? Revision { get; set; }

    /// <summary>Its options (<see cref="ModManifestData.Options"/>); none for a mod that has none.</summary>
    public List<ModOptionData>? Options { get; set; }

    /// <summary>Its tags (<see cref="ModManifestData.Tags"/>); none for a mod that gives none.</summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Its preview pictures (<see cref="ModManifestData.Previews"/>), each by its path in its <c>Release</c> folder; none for
    /// a mod that gives none.
    /// </summary>
    public List<string>? Previews { get; set; }
}

/// <summary>
/// What a repository's mod needs to be played with, <c>needs.json</c> in its <c>Release</c> folder (#4974): what its manifest
/// says of it once it is installed. None for a mod that needs nothing.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ModNeedsData
{
    /// <summary>The version of what the game offers mods' code that its code is written for (<see cref="ModManifestData.Api"/>).</summary>
    public int? Api { get; set; }

    /// <summary>The mods it needs switched on beside it (<see cref="ModManifestData.Requires"/>).</summary>
    public List<string>? Requires { get; set; }

    /// <summary>The mods it cannot be beside (<see cref="ModManifestData.Conflicts"/>).</summary>
    public List<string>? Conflicts { get; set; }
}
