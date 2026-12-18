namespace Rebirth.Values;

/// <summary>What the data file of a barrier gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BarrierValues : RoomObjectValues
{
    /// <summary>How much damage opens it.</summary>
    [Rebirth.Json.JsonName("health")]
    public int MaxHealth { get; set; } = 1;

    /// <summary>The amount a hit of any kind not listed takes off; zero when only listed kinds damage it.</summary>
    public int AnyHit { get; set; }

    /// <summary>
    /// Whether, resting shut, it opens for good as the middle of the player comes to lie inside its solid part, as when
    /// it shut on them: a gate never keeps the player in its column ("opens_around_player").
    /// </summary>
    public bool OpensAroundPlayer { get; set; }

    /// <summary>
    /// Whether, shut as its room is set up, it shows itself and stands in the way only from its first turn: until then
    /// it is unseen and passable, and nothing lands on it ("shown_on_first_turn"). Entered while the room's objects are
    /// held still, as in indirect G-Mode, it stays so until they are let go, as players see a gate not appear and walk
    /// through it then: the cartridge's gate draws its column on its own first update (#4193).
    /// </summary>
    public bool ShownOnFirstTurn { get; set; }

    /// <summary>The sound of it opening, by name; empty for none.</summary>
    public string OpenSound { get; set; } = "";

    /// <summary>The sound of it closing, by name; empty for none.</summary>
    public string CloseSound { get; set; } = "";

    /// <summary>The sound of a hit wearing it down, by name; empty for none.</summary>
    public string HurtSound { get; set; } = "";

    /// <summary>
    /// The sound of a hit that does nothing to it, being of no kind that wears it down, by name; empty for none.
    /// </summary>
    public string RefusedSound { get; set; } = "";

    /// <summary>The sound asked for when it is hit while it is held shut, by name; empty for none.</summary>
    public string SealedSound { get; set; } = "";
    /// <summary>The kinds of hit that open it while it is plain; any hit does when none are given.</summary>
    public List<string>? PlainOpenedBy { get; set; }

    /// <summary>How it answers hits of each kind.</summary>
    public Dictionary<string, ReactionData>? Reactions { get; set; }

    /// <summary>The amount each accepted hit kind takes off, by the kind's name; none when not given.</summary>
    public Dictionary<string, int>? DamagedBy { get; set; }
}
