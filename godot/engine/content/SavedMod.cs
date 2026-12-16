using Rebirth.Json;

namespace Engine.Content;

/// <summary>
/// A mod a game is played with, as its save keeps it and a recording of a session does (#4974): the parts of it that
/// change play, exactly. Those that are only look or sound are no part of it: they follow the MODS page, whatever game is
/// played.
/// </summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A saved game holds it.")]
public sealed partial class SavedMod
{
    /// <summary>Its id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Its name, for telling the player which mod is missing.</summary>
    public string Name { get; set; } = "";

    /// <summary>Its version.</summary>
    public string Version { get; set; } = "";

    /// <summary>What its files that change play hold (<see cref="InstalledMod.PlayHash"/>): a version made again with other files is another mod.</summary>
    public string Hash { get; set; } = "";

    /// <summary>The options of it that change play and are switched on, in its manifest's order.</summary>
    public List<string> Options { get; set; } = [];
}
