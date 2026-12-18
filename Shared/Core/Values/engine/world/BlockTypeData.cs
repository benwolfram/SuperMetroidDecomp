namespace Rebirth.Values;

/// <summary>A kind of block: what it is, what breaks it, and what touching it does.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BlockTypeData
{
    /// <summary>Whether it is solid.</summary>
    public bool Solid { get; set; }

    /// <summary>The kinds of hit that break it.</summary>
    public List<string>? BrokenBy { get; set; }

    /// <summary>Whether it breaks when stood on.</summary>
    public bool? BreaksWhenStoodOn { get; set; }

    /// <summary>Whether a room object holds it.</summary>
    public bool? HeldByRoomObject { get; set; }

    /// <summary>Whether it acts through a room object.</summary>
    public bool? ActsByRoomObject { get; set; }

    /// <summary>How many updates it is stood on before it breaks.</summary>
    public int? StoodOnUpdates { get; set; }

    /// <summary>How many updates it holds latched.</summary>
    public int? LatchedUpdates { get; set; }

    /// <summary>How many updates pass before it regrows; it does not when not given.</summary>
    public int? RegrowsAfter { get; set; }

    /// <summary>Whether it blocks while it crumbles.</summary>
    public bool? BlocksWhileCrumbling { get; set; }

    /// <summary>What its breaking records.</summary>
    public string? Records { get; set; }

    /// <summary>The kinds of hit that reveal it.</summary>
    public List<string>? HiddenUntil { get; set; }

    /// <summary>Whether sight reveals it.</summary>
    public bool? RevealedBySight { get; set; }

    /// <summary>What touching it does; nothing when not given.</summary>
    public BlockContact? Contact { get; set; }

    /// <summary>The damage touching it does, in hundredths.</summary>
    public int? ContactDamageHundredths { get; set; }

    /// <summary>The hit touching it gives.</summary>
    public int? ContactHit { get; set; }

    /// <summary>Whether its contact spares the powers of the body.</summary>
    public bool? SparesBodyPowers { get; set; }

    /// <summary>What its hurt is felt only under.</summary>
    public string? HurtsOnlyUnder { get; set; }

    /// <summary>The speed its contact gives.</summary>
    public Pixels? ContactSpeed { get; set; }

    /// <summary>Whether it carries only what is level on it.</summary>
    public bool? CarriesOnlyLevel { get; set; }

    /// <summary>The speed its contact gives one moving; its contact speed when not given.</summary>
    public Pixels? MovingContactSpeed { get; set; }

    /// <summary>The limit of the rise it allows.</summary>
    public Pixels? RiseLimit { get; set; }

    /// <summary>The limit of its hold on one standing.</summary>
    public Pixels? StandingLimit { get; set; }

    /// <summary>Whether it holds up.</summary>
    public bool? HoldsUp { get; set; }

    /// <summary>Whether it stops speed up and down.</summary>
    public bool? StopsVerticalSpeed { get; set; }

    /// <summary>The powers of the body it stops.</summary>
    public List<string>? StopsBodyPowers { get; set; }

    /// <summary>Whether it pulls by the feet only.</summary>
    public bool? FeetOnly { get; set; }

    /// <summary>Whether it stops momentum.</summary>
    public bool? StopsMomentum { get; set; }

    /// <summary>What eases its contact, and how.</summary>
    public BlockEasingData? Eased { get; set; }

    /// <summary>Its pictures.</summary>
    public BlockPicturesData? Pictures { get; set; }

    /// <summary>Whether it hides again as it comes back.</summary>
    public bool? HidesAgain { get; set; }

    /// <summary>Whether it stays solid as it breaks.</summary>
    public bool? StaysSolid { get; set; }

    /// <summary>Its breaking.</summary>
    public TimelineData? Breaking { get; set; }

    /// <summary>Its regrowing.</summary>
    public TimelineData? Regrowing { get; set; }

    /// <summary>The sound of its breaking.</summary>
    public string? BreakSound { get; set; }

    /// <summary>The sound of its breaking by each kind of hit, in place of its plain one.</summary>
    public Dictionary<string, string>? BreakSoundByKind { get; set; }
}
