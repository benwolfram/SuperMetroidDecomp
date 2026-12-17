using Rebirth.Json;

namespace Engine.Content;

/// <summary>
/// A mod a recording of a session was made with (#4974), which it plays as it was made only with. A saved game holds nothing
/// of mods: it is played with them as the MODS page has them.
/// </summary>
[JsonSerializable]
[JsonTolerant]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A recording holds it.")]
public sealed partial class RecordedMod
{
    /// <summary>Its id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Its name, for telling which mod is missing.</summary>
    public string Name { get; set; } = "";

    /// <summary>Its version.</summary>
    public string Version { get; set; } = "";

    /// <summary>The options of it that change play, or give control schemes, and are switched on, in its manifest's order.</summary>
    public List<string> Options { get; set; } = [];
}
