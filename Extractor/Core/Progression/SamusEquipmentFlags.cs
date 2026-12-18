namespace SuperMetroid.Core.Progression;

/// <summary>
/// Samus's independent items, one flag each. The values are arbitrary and nothing reads them: the saved equipment
/// encoding belongs to the extractor's equipment codec, and the item value an animation cue carries to
/// the Samus animation's cue-value decoding. The order a save lists the items is written out beside their keys
/// (<see cref="SamusEquipmentFlagsKeys.ListedOrder"/>), so the members' declaration order carries nothing (#2567).
/// </summary>
[Flags]
public enum SamusEquipmentFlags
{
    /// <summary>No suit, mobility, explosive, or exploration items are enabled.</summary>
    None = 0,

    /// <summary>Enables the Varia Suit's heat protection and first-tier damage reduction.</summary>
    VariaSuit = 1 << 0,

    /// <summary>Allows Samus to jump while in morph-ball form.</summary>
    SpringBall = 1 << 1,

    /// <summary>Allows Samus to enter morph-ball form.</summary>
    MorphBall = 1 << 2,

    /// <summary>Turns spin-jump contact into the Screw Attack's damaging collision.</summary>
    ScrewAttack = 1 << 3,

    /// <summary>Enables Gravity Suit movement protection and the game's strongest damage reduction.</summary>
    GravitySuit = 1 << 4,

    /// <summary>Applies the Hi-Jump Boots' increased jump acceleration.</summary>
    HiJumpBoots = 1 << 5,

    /// <summary>Allows repeated aerial jumps while Samus remains in a spin-jump state.</summary>
    SpaceJump = 1 << 6,

    /// <summary>Allows morph-ball bomb placement.</summary>
    Bombs = 1 << 7,

    /// <summary>Enables speed-boost charge accumulation while running.</summary>
    SpeedBooster = 1 << 8,

    /// <summary>Makes the Grapple Beam selectable in the HUD.</summary>
    GrappleBeam = 1 << 9,

    /// <summary>Makes the X-ray Scope selectable in the HUD.</summary>
    XrayScope = 1 << 10,
}
