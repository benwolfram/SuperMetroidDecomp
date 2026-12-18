namespace Rebirth.Values;

/// <summary>
/// An option of a mod (#4859): a part of it the player switches on and off on its own, on the mod's page of the MODS page.
/// Its files lie in the mod's folder <c>options/&lt;id&gt;/</c>, laid out as the mod's own are, and are laid over the
/// game only while the mod and the option are both on.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ModOptionData
{
    /// <summary>What the option is known by, which names its folder: lower-case letters, figures, '-' and '_'.</summary>
    public string Id { get; set; } = "";

    /// <summary>Its name, as the mod's page shows it.</summary>
    public string Name { get; set; } = "";

    /// <summary>What it does, as the mod's page shows it with the cursor on it; none for an option that does not say.</summary>
    public string? Description { get; set; }

    /// <summary>Whether it is on when the mod is installed, until the player switches it.</summary>
    public bool On { get; set; }
}
