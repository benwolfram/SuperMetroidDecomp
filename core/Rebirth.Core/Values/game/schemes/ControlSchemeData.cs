using Rebirth.Shared;

namespace Rebirth.Values;

/// <summary>
/// A way to play with the controls that is a mod's code (#5088): which inputs it has, and the file of code that turns what
/// they are doing into what the player wants. It is offered beside the game's own CLASSIC and MODERN by its file's name.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ControlSchemeData
{
    /// <summary>What the player chooses it by: the name of some of the game's words, or the words themselves.</summary>
    public string Name { get; set; } = "";

    /// <summary>What it is worked by.</summary>
    public SchemeFor For { get; set; }

    /// <summary>The file of code that plays it, by its path in the mod: one in <c>controls/</c>, beside this.</summary>
    public string Code { get; set; } = "";

    /// <summary>
    /// Its inputs, each by its name, in the order the Mapping page lists them. One named as one of the game's own starts on the
    /// buttons the player has for that. A scheme that moves about the menus too has all of <c>menu_up</c>, <c>menu_down</c>,
    /// <c>menu_left</c>, <c>menu_right</c>, <c>confirm</c> and <c>cancel</c>.
    /// </summary>
    public Dictionary<string, SchemeInputData> Inputs { get; set; } = [];

    /// <summary>For a touch screen, where each of its inputs is laid over play, by the input's name.</summary>
    public Dictionary<string, ScreenControlData>? Screen { get; set; }
}
