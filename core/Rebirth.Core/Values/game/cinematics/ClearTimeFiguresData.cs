namespace Rebirth.Values;

/// <summary>
/// The figures of the ending's clear time: their lettering, where the first of them lies, what they say and how they are put
/// up.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ClearTimeFiguresData : PlaceData
{
    /// <summary>Their lettering, a cell a figure.</summary>
    public string Font { get; set; } = "";

    /// <summary>The words they say, by name, which write [the figures](names.md#figures) of the time the game was cleared in.</summary>
    public string Words { get; set; } = "";

    /// <summary>The words they say in their place where the player has the time shown to the second (ACCURATE TIME).</summary>
    public string AccurateWords { get; set; } = "";

    /// <summary>
    /// How many are put up together at each step, in order, each number one or more; past these, and where there are none,
    /// one is put up after another, as the cartridge's are.
    /// </summary>
    public List<int> PutUp { get; set; } = [];
}
