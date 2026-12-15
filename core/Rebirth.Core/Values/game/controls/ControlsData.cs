namespace Rebirth.Values;

/// <summary>
/// A mod's <c>controls/controls.json</c>: actions of its own the player binds buttons to, and rules it lays over the input
/// of play, after the control style's own. The game's assets have no such file, so with no mod giving one the actions are
/// the game's and the input is the style's alone. A mod gives each action and each rule by a name of its own, so mods laid
/// over each other add theirs, and one can change or switch off (<c>null</c>) another's.
/// </summary>
/// <example>
/// GBA-style aim: down held with the angle-up button aims diagonally down in place of crouching.
/// <code>
/// { "rules": { "gba_aim_down": { "held": ["angle_up", "down"], "gives": ["angle_down"], "drops": ["angle_up", "down"] } } }
/// </code>
/// An action of a mod's own, on the Mapping page and bound to Q until the player binds it otherwise, aiming diagonally up
/// while held:
/// <code>
/// { "actions": { "aim_up_diagonal": { "words": "mapping_aim_up_diagonal", "buttons": ["key:Q"] } },
///   "rules": { "aim_up_diagonal": { "held": ["aim_up_diagonal"], "gives": ["angle_up"] } } }
/// </code>
/// </example>
[Rebirth.Json.JsonSerializable]
public sealed partial class ControlsData
{
    /// <summary>The actions of the mods' own by their names, each a name no action of the game has; none if left out.</summary>
    public Dictionary<string, ModActionData?>? Actions { get; set; }

    /// <summary>The rules by their names, laid in order of their <see cref="InputRuleData.Order"/>, then of their names; none if left out.</summary>
    public Dictionary<string, InputRuleData?>? Rules { get; set; }
}

/// <summary>
/// An action a mod adds: a row of its own on the Mapping page, and buttons of its own, which the player binds as they bind
/// an item button's. Play reads it only as the mods' rules name it.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ModActionData
{
    /// <summary>The name of the words its row on the Mapping page shows, in the game's languages, which the mod may add to; none shows the action's name.</summary>
    public string? Words { get; set; }

    /// <summary>The buttons it is on until the player binds it otherwise, each as the options write a binding (<c>key:Q</c>, <c>pad:4</c>, <c>face:2</c>); none if left out.</summary>
    public List<string>? Buttons { get; set; }
}

/// <summary>
/// One rule over the input of play: while every action of <see cref="Held"/> is held and none of <see cref="NotHeld"/>,
/// the actions of <see cref="Gives"/> are held too, and pressed on an update one of <see cref="Held"/> was; then, also only
/// then, the actions of <see cref="Drops"/> are neither held nor pressed. A rule with nothing in <see cref="Held"/> is in
/// force always. Each value may be left out, as none. Each action is named as the game's controls name it (<c>attack</c>, <c>angle_up</c>, <c>down</c>).
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class InputRuleData
{
    /// <summary>Where it is laid among the rules: the lower first, and the input it reads is the one the rules before it left; none is 0.</summary>
    public int? Order { get; set; }

    /// <summary>The actions that must all be held for it to be in force.</summary>
    public List<string>? Held { get; set; }

    /// <summary>The actions none of which may be held for it to be in force.</summary>
    public List<string>? NotHeld { get; set; }

    /// <summary>The actions it holds, and presses on an update one of <see cref="Held"/> was pressed.</summary>
    public List<string>? Gives { get; set; }

    /// <summary>The actions it takes away, once it has read them.</summary>
    public List<string>? Drops { get; set; }
}
