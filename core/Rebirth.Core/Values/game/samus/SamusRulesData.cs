namespace Rebirth.Values;

/// <summary>
/// The rules of how Samus moves that the cartridge does not have and a physics profile may switch on (#4859), each built
/// once in the game and named here. The game's own data has every one off; a profile, a mod's <c>samus/samus.json</c>,
/// switches on those it gives as true. Super Metroid Redux's physics (#4291) switch on all those the game's data names;
/// the rest, which it leaves out (<c>bool?</c>), other mods switch on: VARIA Tweaks, Auto Run and Charge Saw.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusRulesData
{
    /// <summary>She holds still while she settles from a landing out of a spin, a wall jump, a jump aiming level with her arm out or steering ahead, or a fall aiming level (Redux's $90:FA00).</summary>
    public bool LandingHoldsStill { get; set; }

    /// <summary>A fall off a floor keeps the speed down she had (Redux's $91:EFFA).</summary>
    public bool FallKeepsSpeedOffFloor { get; set; }

    /// <summary>The spring ball rolling on the ground counts as running toward her dash and her boost, its roll's pictures held by her speed (Redux's $90:854D, $90:9774, $90:F6A0).</summary>
    public bool SpringBallRollsAsRun { get; set; }

    /// <summary>The spring ball falls as it moves in its own jump (Redux's $91:BA11).</summary>
    public bool SpringBallFallsAsJump { get; set; }

    /// <summary>A jump's first pose listens to nothing while she gathers for it (Redux's poses 4B and 4C).</summary>
    public bool JumpGathersUnheard { get; set; }

    /// <summary>A wall jump is steered as any jump is, with no push of its own away from the wall (Redux's $90:9005).</summary>
    public bool WallJumpSteered { get; set; }

    /// <summary>A wall jump strikes with the screw attack or a charged spin from its first update (Redux's $90:A734).</summary>
    public bool WallJumpStrikesAtOnce { get; set; }

    /// <summary>The safety a hurt left her outlasts her body's attacks on what she touches (Redux's $A0:9A90, $A0:A096).</summary>
    public bool SafetyOutlastsAttack { get; set; }

    /// <summary>Quicksand's surface and fast sandfalls pull her less (Redux's $84:B48B-$84:B4B6).</summary>
    public bool LightSand { get; set; }

    /// <summary>A heavy spike of an area without power hurts, as the Wrecked Ship's do before Phantoon is beaten.</summary>
    public bool HeavySpikesHurtUnpowered { get; set; }

    /// <summary>
    /// The boost reached, its pace is its stage's, not the one the speed booster's echo picks by how many sounds it
    /// found waiting, as Redux's is.
    /// </summary>
    public bool BoostPacedByStage { get; set; }

    /// <summary>Her boost outlasts her momentum's end as a spin turns her (Redux's $91:F66F).</summary>
    public bool BoostOutlastsSpinTurn { get; set; }

    /// <summary>The item cancel and down held together curl her into the ball out of standing, a run, a jump, a fall or a stop at a wall (Redux's quick morph).</summary>
    public bool QuickMorph { get; set; }

    /// <summary>Crouched aiming up, the run and the jump held carry her off backward in a damage boost (Redux's pose 85).</summary>
    public bool Backflip { get; set; }

    /// <summary>A damage boost lifts her as it begins and on its updates after, as Redux's backflip does ($A0:FF00).</summary>
    public bool DamageBoostLifts { get; set; }

    /// <summary>A fresh press of jump in any fall, or in a jump aiming level, spins her on the path she was on (Redux's $91:FC99).</summary>
    public bool Respin { get; set; }

    /// <summary>A jump off the ground with the speed booster adds exactly half her dash, carried as any sum (Redux's $90:9927).</summary>
    public bool JumpAddsHalfDash { get; set; }

    /// <summary>
    /// A shinespark's windup launches it as Redux's does (poses C7 and C8): the way behind her pressed afresh turns her and
    /// launches her across that way; up with the jump, straight up; the angle-up action, diagonally the way she faces; and
    /// the way she faces, across, with the jump or without.
    /// </summary>
    public bool SparkLaunchedAsHeld { get; set; }

    /// <summary>A horizontal shinespark lifted onto a slope the way it flies held turns into a run at full boost (Redux's $94:B1F0).</summary>
    public bool SparkRunsOnFromSlopes { get; set; }

    /// <summary>A shinespark costs her no energy as it flies.</summary>
    public bool SparkCostsNothing { get; set; }

    /// <summary>A shinespark's crash draws its echoes in from the first update they would circle on (Redux's $90:D396).</summary>
    public bool SparkCrashDrawsIn { get; set; }

    /// <summary>A spin wholly under a liquid that hinders her jumps again and hurts as out of any liquid (Redux's $90:A445).</summary>
    public bool SpinFreeInLiquid { get; set; }

    /// <summary>Let go of a grapple swing, she flies in a spin and goes on spinning (Redux's $9B:CB97).</summary>
    public bool GrappleLetsGoSpinning { get; set; }

    /// <summary>A bomb laid on the ground with down held goes off on the next update, and throws her not (Redux's $90:F750, $A0:F800).</summary>
    public bool InstantBomb { get; set; }

    /// <summary>A Super Missile fired straight down in the air sends her up (Redux's $90:FAA0).</summary>
    public bool SuperMissileRecoil { get; set; }

    /// <summary>Draygon lets her go in a damage boost away from the way she faces, in place of standing (Redux's $90:E2E9).</summary>
    public bool DraygonLetsGoInDamageBoost { get; set; }

    /// <summary>Her body attacking as the speed booster's boost, the shinespark or the screw attack passes through a frozen enemy (Redux's $A0:FFD0).</summary>
    public bool PassesFrozenEnemies { get; set; }

    /// <summary>A fresh press of jump in a plain jump or a fall starts a spin (VARIA's respin, #3028). Off where not given.</summary>
    public bool? JumpPressSpins { get; set; }

    /// <summary>A landing with speed across runs on at that speed (VARIA's speedkeep, #3029). Off where not given.</summary>
    public bool? LandingKeepsSpeed { get; set; }

    /// <summary>While the charge's glow shows at the end of the arm cannon it strikes what it touches as the charged spin does (#4687). Off where not given.</summary>
    public bool? ChargeGlowStrikes { get; set; }

    /// <summary>The Space Jump jumps again at any speed of falling, each medium's window set aside (VARIA's infinite Space Jump, #3030). Off where not given.</summary>
    public bool? SpaceJumpAtAnyFall { get; set; }

    /// <summary>She runs without the run held, as in the Game Boy Advance games (#4290). Off where not given.</summary>
    public bool? RunsUnheld { get; set; }
}
