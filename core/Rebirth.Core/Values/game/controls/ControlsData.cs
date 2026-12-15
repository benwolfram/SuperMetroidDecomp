namespace Rebirth.Values;

/// <summary>
/// A mod's <c>controls/controls.json</c>: rules it lays over the input of play, after the control style's own. The game's
/// assets have no such file, so with no mod giving one the input is the style's alone. A mod gives each rule by a name of
/// its own, so mods laid over each other add their rules, and one can change or switch off (<c>null</c>) another's.
/// </summary>
/// <example>
/// GBA-style aim: down held with the angle-up button aims diagonally down in place of crouching.
/// <code>
/// { "rules": { "gba_aim_down": { "held": ["angle_up", "down"], "gives": ["angle_down"], "drops": ["angle_up", "down"] } } }
/// </code>
/// </example>
[Rebirth.Json.JsonSerializable]
public sealed partial class ControlsData
{
    /// <summary>The rules by their names, laid in order of their <see cref="InputRuleData.Order"/>, then of their names.</summary>
    public Dictionary<string, InputRuleData?> Rules { get; set; } = [];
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
