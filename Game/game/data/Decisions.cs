using Engine.World;

namespace Game.Data;

/// <summary>
/// The decisions of play that are this game's own (<see cref="Decision"/>), beside those of any player's
/// (<see cref="Engine.Actors.PlayerDecisions"/>). Each is answered no by the game itself, which is the cartridge's way;
/// Super Metroid Redux (#4291, #4806), a mod, answers yes to them all, each in the option it belongs to.
/// </summary>
[Engine.Mods.ModNames("Decisions")]
public static class Decisions
{
    /// <summary>A wall jump strikes with the screw attack or a charged spin from its first update (Redux's $90:A734).</summary>
    public static Decision WallJumpStrikesAtOnce { get; } = new("wall_jump_strikes_at_once");

    /// <summary>A bomb block breaks to her body whenever it is an attack of the speed booster, the shinespark or the screw attack, a wall jump's screw attack among them (Redux's $84:CE83). The cartridge's breaks only to her spin jump's screw attack, a shinespark or the speed booster's full count.</summary>
    public static Decision BodyAttackBreaksBombBlocks { get; } = new("body_attack_breaks_bomb_blocks");

    /// <summary>Her speed booster's glow, taking up the place her screw attack's left in the colourings they share, goes no further than its own last (Redux's $91:DA89). The cartridge's reads on past its four, so leaving a screw attack's spin in the air at full boost she may show for four updates colours that are none of its own.</summary>
    public static Decision SpeedGlowKeptToItsColours { get; } = new("speed_glow_kept_to_its_colours");

    /// <summary>A heavy spike of an area without power hurts, as the Wrecked Ship's do before Phantoon is beaten.</summary>
    public static Decision HeavySpikesHurtUnpowered { get; } = new("heavy_spikes_hurt_unpowered");

    /// <summary>The boost reached, its pace is its stage's, not the one the speed booster's echo picks by how many sounds it found waiting, as Redux's is.</summary>
    public static Decision BoostPacedByStage { get; } = new("boost_paced_by_stage");

    /// <summary>Her boost outlasts her momentum's end as a spin turns her (Redux's $91:F66F).</summary>
    public static Decision BoostOutlastsSpinTurn { get; } = new("boost_outlasts_spin_turn");

    /// <summary>The item cancel and down held together curl her into the ball out of standing, a run, a jump, a fall or a stop at a wall (Redux's quick morph).</summary>
    public static Decision QuickMorph { get; } = new("quick_morph");

    /// <summary>Crouched aiming up, the run and the jump held carry her off backward in a damage boost (Redux's pose 85).</summary>
    public static Decision Backflip { get; } = new("backflip");

    /// <summary>A damage boost lifts her as it begins and on its updates after, as Redux's backflip does ($A0:FF00).</summary>
    public static Decision DamageBoostLifts { get; } = new("damage_boost_lifts");

    /// <summary>A fresh press of jump in any fall, or in a jump aiming level, spins her on the path she was on (Redux's $91:FC99).</summary>
    public static Decision Respin { get; } = new("respin");

    /// <summary>A jump off the ground with the speed booster adds exactly half her dash, carried as any sum (Redux's $90:9927).</summary>
    public static Decision JumpAddsHalfDash { get; } = new("jump_adds_half_dash");

    /// <summary>A shinespark's windup launches it as Redux's does (poses C7 and C8): the way behind her pressed afresh turns her and launches her across that way; up with the jump, straight up; the angle-up action, diagonally the way she faces; and the way she faces, across, with the jump or without.</summary>
    public static Decision SparkLaunchedAsHeld { get; } = new("spark_launched_as_held");

    /// <summary>A horizontal shinespark lifted onto a slope the way it flies held turns into a run at full boost (Redux's $94:B1F0).</summary>
    public static Decision SparkRunsOnFromSlopes { get; } = new("spark_runs_on_from_slopes");

    /// <summary>A shinespark costs her no energy as it flies.</summary>
    public static Decision SparkCostsNothing { get; } = new("spark_costs_nothing");

    /// <summary>A shinespark's crash draws its echoes in from the first update they would circle on (Redux's $90:D396).</summary>
    public static Decision SparkCrashDrawsIn { get; } = new("spark_crash_draws_in");

    /// <summary>A spin wholly under a liquid that hinders her jumps again and hurts as out of any liquid (Redux's $90:A445).</summary>
    public static Decision SpinFreeInLiquid { get; } = new("spin_free_in_liquid");

    /// <summary>Let go of a grapple swing, she flies in a spin and goes on spinning (Redux's $9B:CB97).</summary>
    public static Decision GrappleLetsGoSpinning { get; } = new("grapple_lets_go_spinning");

    /// <summary>A bomb laid on the ground with down held goes off on the next update, and throws her not (Redux's $90:F750, $A0:F800).</summary>
    public static Decision InstantBomb { get; } = new("instant_bomb");

    /// <summary>A Super Missile fired straight down in the air sends her up (Redux's $90:FAA0).</summary>
    public static Decision SuperMissileRecoil { get; } = new("super_missile_recoil");

    /// <summary>Draygon lets her go in a damage boost away from the way she faces, in place of standing (Redux's $90:E2E9).</summary>
    public static Decision DraygonLetsGoInDamageBoost { get; } = new("draygon_lets_go_in_damage_boost");

    /// <summary>Her body attacking as the speed booster's boost, the shinespark or the screw attack passes through a frozen enemy (Redux's $A0:FFD0).</summary>
    public static Decision PassesFrozenEnemies { get; } = new("passes_frozen_enemies");

    /// <summary>Her reserves keep what is left once she is full: a refill, by itself or poured on the pause screen, takes from them only what she needed and ends on the update after the last it gave, the first to give her nothing. The cartridge's empties them of the rest as she becomes full ($82:DC31, $82:AF4F).</summary>
    public static Decision ReservesKeepTheRest { get; } = new("reserves_keep_the_rest");

    /// <summary>A refill from her reserves holds what is left of her safety from a hurt: every update of it, its last too, adds one to the count of it before the count is taken down, so she comes out of it as safe as she went in. The cartridge's lets the count run down beneath the refill ($82:DC31, $A0:9169).</summary>
    public static Decision RefillHoldsSafety { get; } = new("refill_holds_safety");

    /// <summary>The pouring of her reserves on the pause screen can be stopped: it stops as the selector leaves its line, not to go on by itself when the selector comes back, and at a press of confirm while it pours, the selector going back to the line above. The cartridge's goes on where it left off, and a press does nothing to it ($82:AF4F).</summary>
    public static Decision PouringCanStop { get; } = new("pouring_can_stop");

    /// <summary>Looking down the pause screen's suits for something she has can find the last of them, the Screw Attack. The cartridge's search gives up before it once it passes one she has not got ($82:B4C4).</summary>
    public static Decision SuitSearchReachesLast { get; } = new("suit_search_reaches_last");

    /// <summary>The X-ray scope shows in its cone, under the room's tiles, the backdrops that scroll with the room, the rock a room draws behind itself, in any room whose blocks it sees. The cartridge's shows none.</summary>
    public static Decision ScopeShowsRockBehind { get; } = new("scope_shows_rock_behind");

    /// <summary>The X-ray scope sees the blocks of a room its Firefleas darken as of any other, lifting their dark while it looks. The cartridge's sees none there ($91:D143). Such a room draws its rock behind itself, which the scope hides in a room it sees through unless it shows the rock behind too.</summary>
    public static Decision ScopeSeesThroughDarkenedRooms { get; } = new("scope_sees_through_darkened_rooms");

    /// <summary>An eye door's spit bursts as its eye is destroyed (Redux's $86:B704). The cartridge's flies on until it meets terrain, its burst written to another shot ($86:B6B9).</summary>
    public static Decision SpitBurstsWithItsEye { get; } = new("spit_bursts_with_its_eye");

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<Decision> All { get; } =
    [
        WallJumpStrikesAtOnce, BodyAttackBreaksBombBlocks, SpeedGlowKeptToItsColours, HeavySpikesHurtUnpowered, BoostPacedByStage,
        BoostOutlastsSpinTurn,
        QuickMorph,
        Backflip, DamageBoostLifts, Respin, JumpAddsHalfDash, SparkLaunchedAsHeld,
        SparkRunsOnFromSlopes, SparkCostsNothing, SparkCrashDrawsIn, SpinFreeInLiquid, GrappleLetsGoSpinning,
        InstantBomb, SuperMissileRecoil, DraygonLetsGoInDamageBoost, PassesFrozenEnemies, ReservesKeepTheRest,
        RefillHoldsSafety, PouringCanStop, SuitSearchReachesLast, ScopeShowsRockBehind, ScopeSeesThroughDarkenedRooms,
        SpitBurstsWithItsEye,
    ];
}
