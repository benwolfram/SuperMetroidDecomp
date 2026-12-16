namespace Rebirth.Values;

/// <summary>What the data file of a samus gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusValues : PlayerValues
{
    /// <summary>
    /// The counts of a hurt, from its first, that colour her with its flash: the hurt's colouring and her suit's turn
    /// about.
    /// </summary>
    public int HurtFlashColouredCounts { get; set; } = 6;

    /// <summary>How many updates a shinespark's glow lasts from its windup's start.</summary>
    public int SparkWindupGlowUpdates { get; set; } = 60;

    /// <summary>How many updates a shinespark's glow lasts from each update it flies or crashes.</summary>
    public int SparkGlowUpdates { get; set; } = 15;

    /// <summary>How many updates a shinespark's glow lasts from the end of its crash.</summary>
    public int SparkFinishedGlowUpdates { get; set; } = 1;

    /// <summary>The data files of her weapons, each by the weapon's name.</summary>
    [Rebirth.Json.JsonName("weapons")]
    public Dictionary<string, string> WeaponFiles { get; set; } = [];

    /// <summary>
    /// What she can take in her hand, by name, equipment or an amount she carries, in the order the choice goes round them,
    /// with what each fires. With nothing in her hand she fires the beam, and lays bombs in the ball.
    /// </summary>
    public Dictionary<string, HandItemData>? HandItems { get; set; }

    /// <summary>With the Varia suit on, a hit does its damage over this many.</summary>
    public int VariaDamageOver { get; set; } = 2;

    /// <summary>With the Gravity suit on, a hit does its damage over this many.</summary>
    public int GravityDamageOver { get; set; } = 4;

    /// <summary>The energy at or below which the warning sounds.</summary>
    public int LowEnergy { get; set; } = 30;

    /// <summary>How many updates each picture of her running stride lasts, from its first to its last.</summary>
    public int[] RunStrideUpdates { get; set; } = [];

    /// <summary>
    /// How many updates each picture of the stride lasts while a dash carries her, with the speed booster off.
    /// </summary>
    public int[] DashStrideUpdates { get; set; } = [];

    /// <summary>
    /// How many updates each picture of the stride lasts while the speed booster's dash carries her, at each stage of
    /// its boost: a stride's worth for the first stage, then the next stage's, to the last, at which she is boosting.
    /// </summary>
    public int[] BoostStrideUpdates { get; set; } = [];

    /// <summary>
    /// How many strides she must complete, dashing, at each stage of the boost before the stage is done.
    /// </summary>
    public int[] BoostStrideCounts { get; set; } = [];

    /// <summary>How many stages one done stage of the boost climbs, to the last at most.</summary>
    public int BoostStageStep { get; set; } = 1;

    /// <summary>
    /// How many updates each picture of her turn standing with her arm level is held, in order; every other turn's are
    /// the turn's own.
    /// </summary>
    public int[] StandingTurnPictures { get; set; } = [];

    /// <summary>How many updates a stored shine lasts.</summary>
    public int StoredShineUpdates { get; set; } = 180;

    /// <summary>How many updates after a shine is stored its sound is heard.</summary>
    public int StoredShineSoundUpdates { get; set; } = 10;

    /// <summary>The count of a hurt on which it is heard.</summary>
    public int HurtSoundCount { get; set; } = 2;

    /// <summary>The count a hurt reaches on which the sound it cut short is asked for again.</summary>
    public int HurtRecoveryCount { get; set; } = 40;

    /// <summary>The count a hurt ends on reaching.</summary>
    public int HurtEndCount { get; set; } = 60;

    /// <summary>The count a flying shinespark holds a hurt at, on every update it moves her.</summary>
    public int SparkHurtCount { get; set; } = 8;

    /// <summary>How many pixels a shinespark begun out of a jump lifts her as its windup starts.</summary>
    public int ShinesparkLift { get; set; } = 1;

    /// <summary>How many updates a shinespark winds up for before it launches straight up by itself.</summary>
    public int ShinesparkWindupUpdates { get; set; } = 30;

    /// <summary>The speed across a shinespark launches at, as a number of pixels.</summary>
    public double ShinesparkSpeed { get; set; } = 8;

    /// <summary>The most speed a shinespark reaches across; it gains the pull of gravity each update.</summary>
    public double ShinesparkTopSpeed { get; set; } = 15;

    /// <summary>
    /// The upward speed a rising shinespark gains in its first update; the gain itself grows by the pull of gravity
    /// each update.
    /// </summary>
    public double ShinesparkRiseGain { get; set; } = 7;

    /// <summary>The most whole pixels a shinespark rises in one update.</summary>
    public int ShinesparkMostRise { get; set; } = 14;

    /// <summary>The energy below which a shinespark ends.</summary>
    public int ShinesparkLeastEnergy { get; set; } = 30;

    /// <summary>How long holding down can go on winding a bomb spread up.</summary>
    public int BombSpreadWindUpUpdates { get; set; } = 192;

    /// <summary>How many updates of winding a bomb spread up throw it a pixel an update higher.</summary>
    public int BombSpreadUpdatesPerPixel { get; set; } = 64;

    /// <summary>How long each bomb of a spread lies before it bursts, left to right.</summary>
    public int[] BombSpreadFuses { get; set; } = [];

    /// <summary>How many updates into a charge its sound begins.</summary>
    public int ChargeSoundUpdates { get; set; } = 16;

    /// <summary>
    /// How many updates the attack must be held, with a beam that charges, before a special attack is let loose.
    /// </summary>
    public int SpecialAttackUpdates { get; set; } = 120;

    /// <summary>The bubble her breath lets out under water, by the data file of its timeline; empty for none.</summary>
    public string BreathBubbleEffect { get; set; } = "";

    /// <summary>A bubble may rise on every count of the clock that this divides.</summary>
    public int BreathBubbleEvery { get; set; } = 128;

    /// <summary>How many updates a bubble holds the next one off.</summary>
    public int BreathBubbleHoldUpdates { get; set; } = 1;

    /// <summary>
    /// How far above the top of her body her mouth is taken to be, when it is asked whether it is under water.
    /// </summary>
    public int BreathMouthAboveTop { get; set; } = 24;

    /// <summary>How far below the top of her body a bubble starts.</summary>
    public int BreathBubbleBelowTop { get; set; } = 6;

    /// <summary>The two sounds of a bubble, by name; a number drawn picks one.</summary>
    public string BreathLowSound { get; set; } = "";

    /// <summary>The two sounds of a bubble, by name; a number drawn picks one.</summary>
    public string BreathHighSound { get; set; } = "";

    /// <summary>The dust a wall jump kicks up as it begins, by the data file of its timeline; empty for none.</summary>
    public string WallJumpEffect { get; set; } = "";

    /// <summary>How many pixels behind her middle a wall jump's dust is left.</summary>
    public int WallJumpEffectBehind { get; set; } = 6;

    /// <summary>
    /// The echoes a shinespark throws off as it ends, by the data file of their shot; empty for none.
    /// </summary>
    public string ShinesparkEchoShot { get; set; } = "";

    /// <summary>The pool of her weapons' places an echo let go takes one of, by name.</summary>
    public string ShinesparkEchoPool { get; set; } = "";

    /// <summary>
    /// How many updates after something of the room itself hurts her, as a spike does, she cannot be hurt again.
    /// </summary>
    public int HazardInvincibleUpdates { get; set; } = 60;

    /// <summary>The sound of the room's heat or liquid wearing her down, by name; empty for none.</summary>
    public string RoomDamageSound { get; set; } = "";

    /// <summary>That sound is heard on every so many updates of the game's clock.</summary>
    public int RoomDamageSoundEvery { get; set; } = 8;

    /// <summary>The least energy she must have for that sound to be heard.</summary>
    public int RoomDamageSoundLeastEnergy { get; set; } = 71;

    /// <summary>How many updates such a hurt throws her back for.</summary>
    public int HazardKnockbackUpdates { get; set; } = 10;

    /// <summary>
    /// How many updates of its fuse a bomb she laid has left when it throws the morph ball lying against it.
    /// </summary>
    public int BombJumpFuseLeft { get; set; } = 8;

    /// <summary>
    /// The least falling speed, in whole pixels, at which her landing is a hard one, with its own sound.
    /// </summary>
    public int HardLandingSpeed { get; set; } = 5;

    /// <summary>How many updates she is held where a shinespark ended.</summary>
    public int ShinesparkCrashUpdates { get; set; } = 30;

    /// <summary>How much energy the reserve tanks give back each update while refilling her.</summary>
    public int ReserveRefillPerUpdate { get; set; } = 1;

    /// <summary>
    /// Whether her reserves keep what is left once she is full: a refill, by itself or poured on the pause screen,
    /// takes from them only what she needed and ends on the update after the last it gave, the first to give her
    /// nothing. The cartridge's empties them of the rest as she becomes full ($82:DC31, $82:AF4F).
    /// </summary>
    public bool ReservesKeepTheRest { get; set; }

    /// <summary>
    /// Whether a refill from her reserves holds what is left of her safety from a hurt: every update of it, its last
    /// too, adds one to the count of it before the count is taken down, so she comes out of it as safe as she went in.
    /// The cartridge's lets the count run down beneath the refill ($82:DC31, $A0:9169).
    /// </summary>
    public bool RefillHoldsInvincibility { get; set; }

    /// <summary>The energy below which a crystal flash can start.</summary>
    public int CrystalFlashEnergyBelow { get; set; } = 51;

    /// <summary>How much of each kind of ammunition a crystal flash uses up.</summary>
    public int CrystalFlashAmmunition { get; set; } = 10;

    /// <summary>How much energy each piece of ammunition becomes in a crystal flash.</summary>
    public int CrystalFlashEnergyEach { get; set; } = 50;

    /// <summary>How many updates pass between one piece of ammunition and the next in a crystal flash.</summary>
    public int CrystalFlashDrainEvery { get; set; } = 8;

    /// <summary>How many pixels a jump from a crouch with her arm level lifts her before it begins.</summary>
    public int CrouchJumpLift { get; set; } = 10;

    /// <summary>
    /// How many updates each picture of her settling after landing from a spin or a wall jump is held, in order.
    /// </summary>
    public int[] SpinLandingPictures { get; set; } = [];

    /// <summary>
    /// How many updates each picture of a spin that has found a wall to jump from is held, in order: the spin stays
    /// ready to jump off the wall as long as they last.
    /// </summary>
    public int[] WallJumpReadyPictures { get; set; } = [];

    /// <summary>How many updates of the charge it takes for a spin jump to hurt what it touches.</summary>
    public int ChargedSpinUpdates { get; set; } = 60;

    /// <summary>How many updates of the charge it takes for her suit to pulse with a full charge.</summary>
    public int ChargePulseUpdates { get; set; } = 60;

    /// <summary>How many updates of the charge it takes for a bomb spread to be let loose from the ball.</summary>
    public int BombSpreadChargeUpdates { get; set; } = 60;

    /// <summary>How far from her, in pixels, the ice special attack's lights circle her.</summary>
    public int IceSpecialAttackCircleRadius { get; set; } = 32;

    /// <summary>How long she is kept from firing each update the ice special attack's lights circle her.</summary>
    public int IceSpecialAttackCircleHoldUpdates { get; set; } = 2;

    /// <summary>
    /// How much faster the X-ray scope's cone opens each update, in 256ths of a turn: it opens by nothing at first, and
    /// each update by this much more than the update before.
    /// </summary>
    public double XrayWideningStep { get; set; } = 0.03125;

    /// <summary>
    /// The angles of the X-ray scope from straight up, in 256ths of a turn, at which her look changes: from looking up
    /// to raised, to level, to lowered, to looking down.
    /// </summary>
    public int[] XrayAimBands { get; set; } = [];

    /// <summary>How many updates the X-ray scope takes to open, in which the run action is not looked at.</summary>
    public int XrayWarmUpUpdates { get; set; } = 8;

    /// <summary>
    /// How many more updates the X-ray scope holds her and the room once the run action is found let go; the update
    /// after them lets go.
    /// </summary>
    public int XrayClosingUpdates { get; set; } = 2;

    /// <summary>The widest the X-ray scope's cone opens to each side of its middle, in 256ths of a turn.</summary>
    public int XrayWidestHalfWidth { get; set; } = 10;

    /// <summary>How far the X-ray scope's cone swings each update up or down is held, in 256ths of a turn.</summary>
    public int XraySwingStep { get; set; } = 1;

    /// <summary>How far the X-ray scope sees, in pixels.</summary>
    public int XrayReach { get; set; } = 256;

    /// <summary>
    /// Whether the X-ray scope shows in its cone, under the room's tiles, the backdrops that scroll with the room, the
    /// rock a room draws behind itself, in any room whose blocks it sees; and, as it then loses nothing of a room its
    /// Firefleas darken, sees the blocks of one as of any other, lifting their dark while it looks. The cartridge's
    /// shows none, and sees no blocks in a Fireflea room.
    /// </summary>
    public bool XrayShowsBackdropsScrollingWithRoom { get; set; }

    /// <summary>The whole pixels an update a plain fall must reach for its fast-fall pictures to be shown.</summary>
    public int FastFallLookSpeed { get; set; } = 5;

    /// <summary>How many updates each picture of a wall jump's launch is held, in order, before its spin begins.</summary>
    public int[] WallJumpLaunchPictures { get; set; } = [];

    /// <summary>How many updates a spin jump shows its first picture for, before it turns.</summary>
    public int SpinStartUpdates { get; set; } = 4;

    /// <summary>
    /// How many updates each picture of a turn of the plain spin is held, in order: they come round after its first.
    /// </summary>
    public int[] SpinTurnPictures { get; set; } = [];

    /// <summary>How many updates each picture of a turn of the space jump's spin is held, in order.</summary>
    public int[] SpaceJumpTurnPictures { get; set; } = [];

    /// <summary>How many updates each picture of a turn of the screw attack's spin is held, in order.</summary>
    public int[] ScrewAttackTurnPictures { get; set; } = [];

    /// <summary>
    /// The pictures of a spin, counted from its first (nothing) and on through its turns as they come round (a turn's
    /// first being one), on whose last update a spin wholly under a liquid that hinders her asks for the underwater
    /// spin's sound, as the cartridge's spin movement asks for it by the frame her pose's animation is on.
    /// </summary>
    public int[] UnderwaterSpinSoundPictures { get; set; } = [];
    /// <summary>Her timelines, each by its name.</summary>
    public Dictionary<string, TimelineData>? Timelines { get; set; }

    /// <summary>The powers of her body, each by its name.</summary>
    public Dictionary<string, BodyPowerData>? BodyPowers { get; set; }

    /// <summary>Where her shots leave her, by stance, facing and aim.</summary>
    public Dictionary<string, Dictionary<string, Dictionary<string, Point>>>? Muzzles { get; set; }

    /// <summary>Where her grapple leaves her, by stance, facing and aim.</summary>
    public Dictionary<string, Dictionary<string, Dictionary<string, Point>>>? GrappleOrigins { get; set; }

    /// <summary>The height of her shots, by her look.</summary>
    public Dictionary<string, int>? ShotHeights { get; set; }

    /// <summary>Her grapple beam.</summary>
    public SamusGrappleData? Grapple { get; set; }

    /// <summary>Her charge flare.</summary>
    public ChargeFlareData? ChargeFlare { get; set; }

    /// <summary>The cover of her arm cannon.</summary>
    public ArmCannonData? ArmCannon { get; set; }

    /// <summary>The roll of her ball.</summary>
    public BallRollData? BallRoll { get; set; }

    /// <summary>The light of her suit as she takes one up.</summary>
    public SuitLightData SuitLight { get; set; } = new();

    /// <summary>The special attacks, by the one beam she must carry for each: the data file of the shot of its four lights.</summary>
    public Dictionary<string, string>? SpecialAttacks { get; set; }

    /// <summary>How each bomb of a spread is thrown, left to right, across and down, in pixels an update.</summary>
    public List<FinePoint> BombSpreadThrows { get; set; } = [];

    /// <summary>The special attacks whose last two lights are shots of their own, by the beam: the data file of that shot.</summary>
    public Dictionary<string, string> SpecialAttackTrails { get; set; } = [];
}
