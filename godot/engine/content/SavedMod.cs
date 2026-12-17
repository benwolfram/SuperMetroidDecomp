using Rebirth.Json;

namespace Engine.Content;

/// <summary>
/// A mod a game is played with, as its save keeps it and a recording of a session does (#4974): the parts of it that
/// change play. A saved game goes on with the mod as it is installed now, updated or edited. The parts that are only look or
/// sound are no part of it: they follow the MODS page, whatever game is played.
/// </summary>
[JsonSerializable]
[JsonTolerant]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A saved game holds it.")]
public sealed partial class SavedMod
{
    /// <summary>Its id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Its name, for telling the player which mod is missing.</summary>
    public string Name { get; set; } = "";

    /// <summary>Its version: the one a saved game was last played with, or a recording was made with.</summary>
    public string Version { get; set; } = "";

    /// <summary>The options of it that change play and are on.</summary>
    public List<string> Options { get; set; } = [];

    /// <summary>
    /// The options of it that change play and are off: one in neither list came with an update, and is as the mod's manifest
    /// has it. Missing where they were not kept, when every option not on is off.
    /// </summary>
    public List<string>? Off { get; set; }
}
