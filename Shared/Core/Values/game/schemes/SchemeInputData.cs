using Rebirth.Shared;

namespace Rebirth.Values;

/// <summary>One input of a control scheme.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SchemeInputData
{
    /// <summary>What the player knows it by: the name of some of the game's words, or the words themselves.</summary>
    public string Name { get; set; } = "";

    /// <summary>What kind of input it is; a button where not given.</summary>
    public SchemeInputKind? Kind { get; set; }

    /// <summary>
    /// The buttons it has until the player chooses others: a key, <c>key:X</c>; a controller's face button by where it lies,
    /// <c>face:0</c> at the bottom, 1 to the right, 2 to the left and 3 at the top; any other of its buttons by number,
    /// <c>pad:9</c>; an axis pushed one way, <c>axis:5+</c>. Not for a touch screen.
    /// </summary>
    public List<string>? Buttons { get; set; }
}
