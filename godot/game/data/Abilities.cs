namespace Game.Data;

/// <summary>
/// The names of what Samus's equipment lets her do, which the game's code asks for (<see cref="Engine.Actors.Inventory.Can"/>).
/// Which piece grants which is in <c>equipment.json</c>, and data that needs one names it.
/// </summary>
[Engine.Mods.ModNames("Abilities")]
public static class Abilities
{
    /// <summary>Heat does her no harm.</summary>
    public const string HeatProtection = "heat_protection";

    /// <summary>Lava does her no harm.</summary>
    public const string LavaProtection = "lava_protection";

    /// <summary>She moves in liquid and quicksand as out of it.</summary>
    public const string FreeInLiquid = "free_in_liquid";

    /// <summary>What hurts her hurts less, by the Varia suit's share.</summary>
    public const string VariaArmour = "varia_armour";

    /// <summary>What hurts her hurts less, by the Gravity suit's share, which goes before the Varia suit's.</summary>
    public const string GravityArmour = "gravity_armour";

    /// <summary>The baby Metroid and Mother Brain's beam drain her at half the rate.</summary>
    public const string DrainProtection = "drain_protection";

    /// <summary>She wears a suit over her power suit.</summary>
    public const string Suited = "suited";

    /// <summary>She is seen in the Varia suit's colours.</summary>
    public const string VariaLook = "varia_look";

    /// <summary>She is seen in the Gravity suit's colours, before the Varia suit's.</summary>
    public const string GravityLook = "gravity_look";

    /// <summary>She curls up into the ball.</summary>
    public const string Morph = "morph";

    /// <summary>She lays bombs in the ball.</summary>
    public const string LayBombs = "lay_bombs";

    /// <summary>She jumps in the ball.</summary>
    public const string JumpInBall = "jump_in_ball";

    /// <summary>Her spin jump strikes.</summary>
    public const string ScrewAttack = "screw_attack";

    /// <summary>Her jumps are higher.</summary>
    public const string HighJump = "high_jump";

    /// <summary>She jumps again in the air out of a spin.</summary>
    public const string SpaceJump = "space_jump";

    /// <summary>Her run builds up to the boost, and the boost to a shinespark.</summary>
    public const string SpeedBoost = "speed_boost";

    /// <summary>She grapples, with what grants it in her hand.</summary>
    public const string Grapple = "grapple";

    /// <summary>She sees through the room, with what grants it in her hand.</summary>
    public const string Xray = "xray";

    /// <summary>Her beam charges.</summary>
    public const string ChargeShots = "charge_shots";

    /// <summary>Her beam freezes.</summary>
    public const string IceShots = "ice_shots";

    /// <summary>Her beam goes through walls.</summary>
    public const string WaveShots = "wave_shots";

    /// <summary>Her beam is three.</summary>
    public const string SpazerShots = "spazer_shots";

    /// <summary>Her beam goes through what it kills.</summary>
    public const string PlasmaShots = "plasma_shots";

    /// <summary>Her beam is the hyper beam.</summary>
    public const string HyperShots = "hyper_shots";

    /// <summary>Her reserves fill her as her energy runs out.</summary>
    public const string AutoReserves = "auto_reserves";
}
