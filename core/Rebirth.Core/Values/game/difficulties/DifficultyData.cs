namespace Rebirth.Values;

/// <summary>
/// A difficulty a new game may begin on (#3038), <c>difficulties/&lt;name&gt;.json</c>: the file's name is the
/// difficulty's. The game's own is NORMAL alone, the cartridge's game; a mod adds one with a file of its own, as the
/// VARIA Hard Mode mod adds HARD. A new game opens on the page of difficulties only where more than one is offered,
/// in order of their <see cref="Order"/>, then of their names, the first the default. What it changes holds while the
/// game has recorded its <see cref="Fact"/>, the mod that gives it is on, and play is not held to the cartridge's.
/// </summary>
/// <example>
/// VARIA's hard mode, in part: her damage doubled, no energy dropped.
/// <code>
/// { "order": 1, "fact": "hard mode", "damage_to_samus_times": 2, "drops_withheld": ["energy"] }
/// </code>
/// </example>
[Rebirth.Json.JsonSerializable]
public sealed partial class DifficultyData
{
    /// <summary>Where it stands among the difficulties offered, low first; 0 where left out.</summary>
    public int? Order { get; set; }

    /// <summary>
    /// The name of the words that name it on the page of difficulties; <c>difficulty_&lt;name&gt;</c> where left out. Its
    /// description is the words of that name with <c>_description</c>.
    /// </summary>
    public string? Words { get; set; }

    /// <summary>The fact a new game begun on it records, kept with its save; none where left out, as for the cartridge's game.</summary>
    public string? Fact { get; set; }

    /// <summary>The words the file select marks a game saved on it with, below its time; no mark where left out.</summary>
    public string? Mark { get; set; }

    /// <summary>A setting a save made before v2.0.0 kept as on for a game on it, read as its fact as such a save is loaded.</summary>
    public string? OldSetting { get; set; }

    /// <summary>How many times over the damage of a hit she takes, before her suit lessens it; 1 where left out.</summary>
    public int? DamageToSamusTimes { get; set; }

    /// <summary>
    /// How many times over the part of a point of the update's ongoing damage is taken once a liquid's damage is added to
    /// it, what is carried out of the part a point added; 1 where left out. VARIA's hard mode doubles it ($90:81FE).
    /// </summary>
    public int? LiquidPartTimes { get; set; }

    /// <summary>The hit kinds of her shots whose damage to an enemy is halved, rounded up (<c>beam</c>, <c>missile</c>); none where left out.</summary>
    public List<string>? HalvedShots { get; set; }

    /// <summary>The amounts a drop that adds to them is not left for (<c>energy</c>); none where left out.</summary>
    public List<string>? DropsWithheld { get; set; }

    /// <summary>The amounts a drop that adds to them gives half of, rounded down (<c>missiles</c>); none where left out.</summary>
    public List<string>? DropsHalved { get; set; }

    /// <summary>
    /// What a save station fills of her amounts on each update before it asks to save, each by its name
    /// (<c>energy</c>, <c>reserve_energy</c>, <c>missiles</c>), holding her until every one is full; where left out it
    /// asks at once, as the cartridge's does.
    /// </summary>
    public Dictionary<string, int>? SaveRefill { get; set; }
}
