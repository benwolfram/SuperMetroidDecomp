using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Rebirth.Values;

namespace Game;

/// <summary>
/// The rules of how Samus moves that a physics profile may switch on (#4859): each is off in the game's own data, and
/// she is the cartridge's; a profile laid over it, a mod's <c>samus/samus.json</c>, switches on the ones it names
/// (<see cref="SamusRulesData"/>), and its values are hers. Super Metroid Redux's physics are such a profile (#4291).
/// </summary>
public partial class Samus
{
    /// <summary>The rules switched on for her, as her data gives them.</summary>
    public SamusRulesData Rules => Values.Rules;

    /// <summary>
    /// With the landing rule, she holds still while she settles from a landing out of a spin, a wall jump, a jump aiming
    /// level with her arm out or steering ahead, or a fall aiming level ($90:FA00): the patch skips standing's movement
    /// while the pose before her landing's is one of those.
    /// </summary>
    public override bool HoldsStillLanding(PlayerState from) => Rules.LandingHoldsStill && from switch
    {
        SpinJumpingState or WallJumpingState => true,
        JumpingState jump => jump.Stance.Aim == Aim.Forward && jump.Stance.Arm != AirArm.AtRest,
        FallingState fall => (fall.Stance?.Aim ?? Aim) == Aim.Forward,
        _ => false,
    };

    /// <summary>Her turn's pictures: her turn standing with her arm level has its own, and every other turn the turn's.</summary>
    public override int[] TurnPicturesFor(PlayerState turn) =>
        turn is TurningState { Crouched: false } && Aim == Aim.Forward ? Values.StandingTurnPictures : Values.TurnPictures;

    /// <inheritdoc/>
    public override bool KeepsSpeedOffFloor => Rules.FallKeepsSpeedOffFloor;

    /// <summary>With the rule, the spring ball rolling on the ground counts as running for her dash and her boost ($90:854D, $90:9774).</summary>
    public override bool DashBuildsRolling => Rules.SpringBallRollsAsRun && Inventory.IsOn(Equipment.SpringBall);

    /// <summary>With the rule, the spring ball falls as it moves in its own jump ($91:BA11, poses 7D and 7E).</summary>
    public override bool FallsInLowFormAsInJump => Rules.SpringBallFallsAsJump && Inventory.IsOn(Equipment.SpringBall);

    /// <inheritdoc/>
    public override bool JumpGatheringListens => !Rules.JumpGathersUnheard;

    /// <inheritdoc/>
    public override bool WallJumpGoesOnUnsteered => !Rules.WallJumpSteered;

    /// <inheritdoc/>
    public override bool AttackEndsSafety => !Rules.SafetyOutlastsAttack;

    /// <summary>With light sand, quicksand and fast sandfalls pull her as <see cref="SwitchedRules.SandPull"/> has them.</summary>
    protected override (Pixels Pull, Pixels RiseLimit) SandPull(BlockType sand, bool moving, bool eased, Pixels pull, Pixels riseLimit) =>
        Rules.LightSand ? SwitchedRules.SandPull(sand.File, moving, eased, pull, riseLimit) : (pull, riseLimit);

    /// <summary>The name of the game's one rule a block hurts under, by which a heavy spike of an area without power hurts.</summary>
    public const string HeavySpikesRule = "heavy_spikes_hurt_unpowered";

    /// <summary>The game's one rule a block hurts under: that a heavy spike of an area without power hurts (<see cref="SamusRulesData.HeavySpikesHurtUnpowered"/>).</summary>
    protected internal override bool HoldsRule(string rule) => rule == HeavySpikesRule
        ? Rules.HeavySpikesHurtUnpowered
        : throw new InvalidOperationException($"The game has no rule \"{rule}\" for a block to hurt under.");

    /// <summary>Whether she ends her momentum turning in a spin without losing her boost, as the rule has it ($91:F66F).</summary>
    private bool _boostOutlastsMomentum;

    /// <summary>
    /// Ends her momentum as a spin turns her: the dash is added into her speed, and her boost ends with it, unless the
    /// rule keeps the boost through the turn.
    /// </summary>
    internal void EndMomentumTurningInSpin()
    {
        _boostOutlastsMomentum = Rules.BoostOutlastsSpinTurn;
        try
        {
            EndMomentum();
        }
        finally
        {
            _boostOutlastsMomentum = false;
        }
    }

    /// <summary>
    /// Whether her input asks for the quick morph: the item cancel and down held together curl her up out of standing
    /// aiming level, a run aiming diagonally down, a jump aiming level with her arm out or aiming down, any fall, and a
    /// stop at a wall facing left aiming diagonally down, as Redux's lists have it (poses 01, 02, 11, 12, 13, 14, 17, 18,
    /// 6B, 6C, the falls and D2).
    /// </summary>
    private bool QuickMorphAsked(PlayerState current, Engine.Input.GameInput input) =>
        Rules.QuickMorph && MayCrawl && input.IsHeld(Actions.ItemCancel) && input.IsHeld(Engine.Input.GameAction.Down) && current switch
        {
            StandingState => Aim == Aim.Forward,
            RunningState => Aim == Aim.DiagonalDown,
            JumpingState jump => Aim is Aim.Down or Aim.DiagonalDown || (Aim == Aim.Forward && jump.Arm == AirArm.Out),
            FallingState => true,
            WallStoppedState => Facing == Facing.Left && Aim == Aim.DiagonalDown,
            _ => false,
        };

    /// <summary>Whether her input asks for the morph (<see cref="Actions.Morph"/>), pressed where she may crawl, which only a control style's or a mod's rule gives.</summary>
    private bool MorphAsked(Engine.Input.GameInput input) => MayCrawl && input.WasPressed(Actions.Morph);

    /// <summary>
    /// The count of updates her damage boost has lifted her for, which the patch keeps at $05D5: begun at nought by
    /// her standing, and at one by a shinespark's crash.
    /// </summary>
    private int _backflipCount;

    /// <summary>Whether she went into a damage boost on this update by her input, which lifts her six pixels as it begins.</summary>
    private bool _backflipBegun;

    /// <summary>
    /// Lets her go into a damage boost carrying her away from the way she faces, as Draygon's release does with the rule
    /// ($90:E2E9): the pose is set outright, not asked for, so the boost lifts her only as it goes on.
    /// </summary>
    internal void PutIntoDamageBoost() => ChangeState(new DamageBoostState(Facing.Opposite(), knockbackLeft: 0));

    /// <summary>Marks a shinespark's crash in the damage boost's count, as Redux's crash does on each of its updates ($90:D34C).</summary>
    internal void MarkCrashForBackflip() => _backflipCount = 1;

    /// <summary>
    /// Lifts her as a damage boost does with the rule, once her update has moved her ($A0:FF00): on the update she goes
    /// into it, six pixels, her way up or down turned down at the speed she had; on each update of it after, by its count
    /// (<see cref="SwitchedRules.BackflipLift"/>). Moving as she stands begins the count again.
    /// </summary>
    private void LiftInDamageBoost()
    {
        bool begun = _backflipBegun;
        _backflipBegun = false;
        if (!Rules.DamageBoostLifts)
            return;
        if (MovedAs is StandingState)
            _backflipCount = 0;
        if (State is not DamageBoostState)
            return;
        if (begun)
        {
            HeadDown();
            MoveDownBy(Pixels.FromWhole(-SwitchedRules.BackflipFirstLift));
            return;
        }

        _backflipCount++;
        int lift = SwitchedRules.BackflipLift(_backflipCount);
        if (lift > 0)
            MoveDownBy(Pixels.FromWhole(-lift));
    }

    /// <summary>
    /// Turns a horizontal shinespark that a slope has lifted her onto, the way it flies held, into a run at full boost
    /// ($94:B1F0): a dash of nine pixels, her momentum and her boost's last stage, her body an attack of the boost's, and
    /// two pixels up.
    /// </summary>
    internal PlayerState RunOnFromSpark()
    {
        BeGivenDash(DashSpeed.WithWhole(SwitchedRules.SparkRestartDash));
        HasMomentum = true;
        BoostFully();
        _stridesLeft = Values.BoostStrideCounts[FullBoostStage];
        Velocity = Velocity.WithY(Pixels.Zero);
        MoveDownBy(Pixels.FromWhole(-SwitchedRules.SparkRestartLift));
        if (Power(HitKinds.SpeedBoost) is { } boost)
            boost.IsActive = true;
        return new RunningState();
    }

    /// <summary>
    /// What firing does by the rules: a bomb laid on the ground with down held goes off on the next update ($90:F750),
    /// and a Super Missile fired straight down in the air sends her up at three pixels an update, the part of a pixel of
    /// her speed kept ($90:FAA0).
    /// </summary>
    private void FireByRules(WeaponStats weapon, IReadOnlyList<Projectile> shots)
    {
        if (Rules.InstantBomb && weapon.Name == Arsenal.Bomb && IsOnGround && Input.IsHeld(Engine.Input.GameAction.Down))
        {
            foreach (Projectile bomb in shots)
                bomb.EndsWithin(SwitchedRules.InstantBombFuse);
        }
        else if (Rules.SuperMissileRecoil && weapon.Name == Arsenal.SuperMissile && !IsOnGround && Aim == Aim.Down)
        {
            Rise(Pixels.FromParts(SwitchedRules.SuperMissileRecoil, Velocity.Y.Abs().Fraction));
        }
    }

    /// <summary>The picture of the spring ball's roll on the ground the boost's count is at, and the updates it has left.</summary>
    private int _rollAt, _rollLeft = 1;

    /// <summary>Whether she began this update rolling on the ground in the spring ball where the roll counts as a run, counting the boost's stages.</summary>
    private bool _rolledFromStart;

    /// <summary>
    /// Moves the spring ball's roll on the ground on by one update where it counts as a run ($90:F6A0, $90:F6DA): each
    /// picture lasts three updates less her dash's whole pixels, seven under water without the gravity suit, at least
    /// one; it holds while her own speed across has no part of a pixel; and each roll completed counts as a stride of a
    /// run toward her boost.
    /// </summary>
    private void StepRoll()
    {
        if (Velocity.X.Abs().Fraction == 0)
        {
            _rollLeft = 1;
            return;
        }

        if (--_rollLeft > 0)
            return;
        _rollLeft = RollPictureLength;
        if (++_rollAt < SwitchedRules.RollPictures)
            return;
        _rollAt = 0;
        _ = CountCompletedStride();
    }

    /// <summary>How long a picture of the spring ball's roll lasts now.</summary>
    private int RollPictureLength => SwitchedRules.RollPictureLength(DashSpeed.Whole,
        Room.Liquid is { } liquid && liquid.Type.Name == WaterName && IsWhollyInLiquid && !Inventory.IsOn(Equipment.GravitySuit));
}
