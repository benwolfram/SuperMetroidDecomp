namespace Rebirth.Values;

/// <summary>
/// A mod's manifest, <c>mod.json</c> at the top of its archive or folder (#4860): what the mod is, who made it, where it is
/// updated from, the options the player switches in it (#4859), and the tags and preview pictures it is shown with. A mod
/// has no version. A name it does not know is passed over, as the manifests of mods installed by games before 2.1.0 give
/// their version and the game versions they were made for.
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class ModManifestData
{
    /// <summary>
    /// What the mod is known by: lower-case letters, figures, '-' and '_'. A mod installed under an id already installed
    /// takes that one's place.
    /// </summary>
    public string Id { get; set; } = "";

    /// <summary>Its name, as the MODS page shows it.</summary>
    public string Name { get; set; } = "";

    /// <summary>Who made it; none for a mod that does not say.</summary>
    public string? Author { get; set; }

    /// <summary>What it does, as the MODS page shows it among its details; none for a mod that does not say.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// The version of what the game offers mods' code that the mod's code is written for (#4974); null for a mod with no code.
    /// </summary>
    public int? Api { get; set; }

    /// <summary>The mods, by their ids, it needs switched on beside it; none for a mod that needs none.</summary>
    public List<string>? Requires { get; set; }

    /// <summary>The mods, by their ids, it cannot be switched on beside; none for a mod that has none.</summary>
    public List<string>? Conflicts { get; set; }

    /// <summary>
    /// The GitHub repository whose <c>Mods</c> folder holds it, <c>owner/repository</c>, which it is updated from; none for
    /// a mod with no source to update from. The game writes it for a mod it installs from a repository.
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// The git hash of its files in <see cref="Source"/>, its <c>Release</c> folder there, as they were when it was installed:
    /// the repository holds an update of it where the hash there is another. None for a mod not installed from a repository.
    /// The game writes it with <see cref="Source"/>.
    /// </summary>
    public string? Files { get; set; }

    /// <summary>
    /// The parts of it the player switches on and off on their own (<see cref="ModOptionData"/>), in the order the mod's
    /// page lists them: an option higher in the list is laid over those below it. None for a mod that has none.
    /// </summary>
    public List<ModOptionData>? Options { get; set; }

    /// <summary>The words it is found by, as the MODS page shows them and as its search and its TAG go by; none for a mod that gives none.</summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Its preview pictures, in the order the MODS page shows them, each by its path in the mod: a PNG. One larger
    /// than the game's standard screen is shown by its middle. None for a mod that gives none.
    /// </summary>
    public List<string>? Previews { get; set; }
}
