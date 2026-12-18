namespace Rebirth.Values;

/// <summary>
/// A need a drop table follows: while the player is short of some amounts, only some pickups are offered.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DropNeedData
{
    /// <summary>The need's name.</summary>
    public string Name { get; set; } = "";

    /// <summary>The amounts that together are what the player may be short of.</summary>
    public List<string> Amounts { get; set; } = [];

    /// <summary>The sum of the amounts below which the need begins.</summary>
    public int Below { get; set; }

    /// <summary>The sum of the amounts at which the need ends.</summary>
    public int Until { get; set; }

    /// <summary>The pickups offered while the need lasts, by their data files.</summary>
    public List<string> Only { get; set; } = [];
}
