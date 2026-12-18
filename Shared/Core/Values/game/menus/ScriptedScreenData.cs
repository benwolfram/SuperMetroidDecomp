namespace Rebirth.Values;

/// <summary>
/// A screen of the menus that is a mod's code (#4979): a way to play, offered as a new game begins, in <c>modes/</c>, or a
/// page of the mod's own, opened from its page among the mods, in <c>pages/</c>.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ScriptedScreenData
{
    /// <summary>What the player chooses it by, and its heading.</summary>
    public string Name { get; set; } = "";

    /// <summary>What it is, said beneath the choices while the cursor is on it; none for one that does not say.</summary>
    public string? Description { get; set; }

    /// <summary>The file of code that plays it, by its path in the mod.</summary>
    public string Code { get; set; } = "";
}
