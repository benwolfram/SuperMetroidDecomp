namespace Rebirth.Values;

/// <summary>
/// The mods installed in the game's data (#4860), in the player's order, the first laid over the rest, and the places
/// the player added to find mods in.
/// </summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
[Rebirth.Shared.NotForMods("The list of the mods installed, which the game keeps.")]
public sealed partial class InstalledModsData
{
    /// <summary>Each mod installed, first first.</summary>
    public List<InstalledModData> Mods { get; set; } = [];

    /// <summary>The places the player added to find mods in, beside the game's own, in the order they were added.</summary>
    public List<string> Sources { get; set; } = [];

    /// <summary>
    /// Whether its mods are played whatever game versions they are made for: so in the copy a recording is played with,
    /// which plays as it was made; none otherwise.
    /// </summary>
    public bool? AnyGame { get; set; }
}

/// <summary>A mod installed: which, whether it is switched on, and which of its options the player switched.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
[Rebirth.Shared.NotForMods("The list of the mods installed, which the game keeps.")]
public sealed partial class InstalledModData
{
    /// <summary>Its id, which names its folder.</summary>
    public string Id { get; set; } = "";

    /// <summary>Whether it is switched on: laid over the assets.</summary>
    public bool On { get; set; }

    /// <summary>Each option the player switched, by its id, on or off; an option not here is as its mod's manifest has it.</summary>
    public Dictionary<string, bool>? Options { get; set; }
}
