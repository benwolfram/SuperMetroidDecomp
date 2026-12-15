namespace Rebirth.Values;

/// <summary>
/// A control style the Controls page offers (#4295), <c>controls/schemes/&lt;name&gt;.json</c>: the file's name is the
/// style's, the name its words and its item messages' <c>_controls_&lt;name&gt;</c> go by. The game's own are CLASSIC,
/// GBA and MODERN; a mod adds one with a file of its own, or changes one by giving only what it changes. The styles are
/// offered in order of their <see cref="Order"/>, then of their names, the first the default.
/// </summary>
/// <example>
/// The Modern style's missile button: held, it puts the missiles in her hand and holds the shot.
/// <code>
/// { "order": 2, "hands": { "missiles": { "held": ["missile"], "items": ["missiles"] } },
///   "rules": { "missile_shoots": { "order": 2, "held": ["missile"], "gives": ["attack"] } } }
/// </code>
/// </example>
[Rebirth.Json.JsonSerializable]
public sealed partial class ControlSchemeData
{
    /// <summary>Where it stands among the styles offered, low first; 0 where left out.</summary>
    public int? Order { get; set; }

    /// <summary>The name of the words that name it on the Controls page; <c>menu_control_style_&lt;name&gt;</c> where left out.</summary>
    public string? Words { get; set; }

    /// <summary>
    /// How the item chosen comes into her hand: <c>toggle</c>, the cartridge's, an item button no hand names toggling its
    /// item, or <c>armed</c>, the item chosen in her hand only while ARM is held. <c>toggle</c> where left out.
    /// </summary>
    public string? ItemChoice { get; set; }

    /// <summary>Its hands by their names, tried before the mods' in order of their <see cref="ItemHandData.Order"/>, then of their names; none if left out.</summary>
    public Dictionary<string, ItemHandData?>? Hands { get; set; }

    /// <summary>Its rules by their names, laid before the mods' in order of their <see cref="InputRuleData.Order"/>, then of their names; none if left out.</summary>
    public Dictionary<string, InputRuleData?>? Rules { get; set; }
}
