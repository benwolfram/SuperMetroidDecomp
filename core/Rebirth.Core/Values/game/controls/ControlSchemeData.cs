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

    /// <summary>Its free aim, in which Samus aims at any angle while she stands still; none where left out, the cartridge's eight ways alone.</summary>
    public FreeAimData? FreeAim { get; set; }
}

/// <summary>
/// A control style's free aim: while every action of <see cref="Held"/> is held and Samus stands on the ground, out of
/// the morph ball, her aim is an angle of its own, in 256ths of a turn. Each of <see cref="Up"/>, <see cref="Down"/>,
/// <see cref="Left"/> and <see cref="Right"/> held, one or two together, turns the angle toward that way, by
/// <see cref="TurnPerUpdate"/> each update, and the angle stays where it is let go. Her shots leave along it, her arm
/// at the nearest of her poses, and she faces the side it points to; a sight line shows it where <see cref="Sight"/> asks.
/// </summary>
/// <example>
/// The left shoulder held plants her, and the D-pad turns her aim.
/// <code>
/// { "free_aim": { "held": ["plant"], "up": "plant_up", "down": "plant_down", "left": "plant_left", "right": "plant_right", "turn_per_update": 3 } }
/// </code>
/// </example>
[Rebirth.Json.JsonSerializable]
public sealed partial class FreeAimData
{
    /// <summary>The actions that must all be held for it to be in force.</summary>
    public List<string>? Held { get; set; }

    /// <summary>The action that turns her aim upward; <c>up</c> where left out.</summary>
    public string? Up { get; set; }

    /// <summary>The action that turns her aim downward; <c>down</c> where left out.</summary>
    public string? Down { get; set; }

    /// <summary>The action that turns her aim to the left; <c>left</c> where left out.</summary>
    public string? Left { get; set; }

    /// <summary>The action that turns her aim to the right; <c>right</c> where left out.</summary>
    public string? Right { get; set; }

    /// <summary>How far her aim turns each update, in 256ths of a turn, 1 through 64; 2 where left out.</summary>
    public int? TurnPerUpdate { get; set; }

    /// <summary>Whether a sight line shows where she aims; true where left out.</summary>
    public bool? Sight { get; set; }

    /// <summary>
    /// The sticks, <c>left</c> and <c>right</c>, whose push sets her aim at once to the angle it points along, the first
    /// of them pushed; none where left out.
    /// </summary>
    public List<string>? Sticks { get; set; }
}
