using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// This game's player: the engine's player controller plus what is hers. Her morph ball is the engine's low form,
/// which the morph ball switches on and the spring ball lets jump; wall jumping, crouching and the dash are the
/// engine's, switched on for her in her scene. Hers alone are the item she has selected, her suits and reserve tanks,
/// the speed booster's boost and stored shine, and her own states.
/// </summary>
public partial class Samus : Player
{
    /// <inheritdoc/>
    public override SamusValues Values => (SamusValues)base.Values;

    /// <inheritdoc/>
    protected override SamusValues NewValues() => new();

    /// <inheritdoc/>
    public override void _Ready()
    {
        base._Ready();
        if (!Godot.Engine.IsEditorHint())
        {
            AddChild(new VisorLight { Name = "VisorLight", Of = this }, forceReadableName: false, InternalMode.Back);
            AddChild(new BodyGlow { Name = "BodyGlow", Of = this }, forceReadableName: false, InternalMode.Back);
            AddChild(new AimSight { Name = "AimSight", Of = this }, forceReadableName: false, InternalMode.Back);
            _stepBubbles = new StepBubbles();
            AddChild(new Effects.ShotsInDepth { Name = "ShotsInDepth", Of = this }, forceReadableName: false, InternalMode.Back);
        }
    }

    /// <summary>The bubbles that rise where she steps running under water (#4411); none in the editor.</summary>
    private StepBubbles? _stepBubbles;

    /// <summary>The name of the form her body takes in a spin jump.</summary>
    public const string Spinning = "spinning";

    /// <summary>The name of the form her body takes swinging on the grapple beam.</summary>
    public const string Swinging = "swinging";

    /// <summary>The name of the form her body takes facing the screen: on an elevator, at a station, aboard her ship.</summary>
    public const string FacingForward = "facing_forward";

    /// <summary>How far the cartridge's turn to face the screen lifts her, out of a body of another height.</summary>
    private const int FrontViewLift = 3;

    /// <summary>
    /// What the cartridge's turn to face the screen where she stands does to her place, once she has the front view's
    /// form (taken with no feeling for room, as the cartridge sets the front pose outright): unless the body she had
    /// was the front view's already, she is lifted three pixels, whatever is above her, and the view takes her to have
    /// stood there. Her body keeps the shape it had until her next update, so it still says which she had. The states
    /// in which she turns so call it as they are entered.
    /// </summary>
    public void TurnToFaceForward()
    {
        if (Body.Rect.Height / 2 == HalfHeightOf(FacingForward))
            return;
        Position += PixelOffset.FromWhole(0, -FrontViewLift);
        Room.Session.Camera.TakePlayerToHaveStoodAtY(Position.Y.Whole);
    }

    /// <summary>
    /// A station she stands in turns her to face the screen as the cartridge's save station does: the front pose set
    /// outright, her arm let go, and lifted as that turn lifts her (<see cref="TurnToFaceForward"/>).
    /// </summary>
    public override void TurnToFaceOut()
    {
        Aim = Aim.Forward;
        TakeFormOutright(FacingForward);
        TurnToFaceForward();
    }

    /// <summary>
    /// At rest on the ground in the front view's body, as a save station lets her go, she stands facing the screen as
    /// she is, until right or left turns her: the cartridge leaves her in the front pose.
    /// </summary>
    public override PlayerState StateAtRest() =>
        Form == FacingForward && IsOnGround ? new StandingForwardState(turns: false) : base.StateAtRest();

    /// <summary>
    /// The special attacks, by the one beam she must carry for each: the data file of the shot of its four lights.
    /// </summary>
    public IReadOnlyDictionary<string, string> SpecialAttackShots => Values.SpecialAttacks ?? (IReadOnlyDictionary<string, string>)ReadOnlyDictionary<string, string>.Empty;

    /// <summary>How each bomb of a spread is thrown, left to right, across and down, in pixels an update.</summary>
    public IReadOnlyList<Vector2> BombSpreadThrows { get; private set; } = [];

    /// <summary>
    /// The special attacks whose last two lights are shots of their own, by the beam: the data file of that shot.
    /// </summary>
    public IReadOnlyDictionary<string, string> SpecialAttackTrailShots => Values.SpecialAttackTrails;

    /// <summary>
    /// How many pixels above where it is left a wall jump's dust is drawn: left where the cartridge leaves it, at the
    /// bottom row of her body, it showed too far beneath her as she rose (the owner's, 2026-12-03, #4383). Its place,
    /// which says when it leaves the view, is the cartridge's; only its picture is raised.
    /// </summary>
    private const int WallJumpDustRaised = 8;

    /// <summary>The updates left before another bubble may rise.</summary>
    private Countdown _bubbleWait = Countdown.Over;

    /// <summary>How far a crash's echoes have turned about her, which one crash leaves for the next.</summary>
    public Compatibility.CrashOrbitTravel OrbitTravel { get; } = new();

    private readonly Dictionary<string, BodyPower> _powers = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, Dictionary<string, Vector2I>>> _muzzles = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, Dictionary<string, Vector2I>>> _grappleOrigins = new(StringComparer.Ordinal);

    /// <summary>Where the flare at the end of her arm cannon lies from her place: by stance, facing and aim, and while she turns by the aim the turn holds.</summary>
    private readonly Dictionary<string, Dictionary<string, Dictionary<string, Vector2I>>> _flarePlaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Vector2I> _flareTurningPlaces = new(StringComparer.Ordinal);

    /// <summary>Where the grapple's flare lies from her place, and so where its line is laid from: by stance, facing and aim.</summary>
    private readonly Dictionary<string, Dictionary<string, Dictionary<string, Vector2I>>> _grappleFlarePlaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _shotHeights = new(StringComparer.Ordinal);
    private Countdown _shine = Countdown.Over;
    private int _boostStage = -1;
    private int _strideAt, _strideLeft, _stridesLeft;
    private bool _ranFromStart;

    /// <summary>Whether she was crouched or in the low form as the update began: one who is then neither, and ends it crouching down, has crouched down on it.</summary>
    private bool _lowFromStart;
    private bool _spunAtStart;
    private bool _boostSounding;
    private bool _autoCancel;
    private bool _spreadCharged;
    private int _spreadHeld;
    private bool _ballCharge;
    private bool _woreVaria;
    private bool _woreGravity;
    private bool _warningOfLowEnergy;
    private bool _chargeSounds;
    private string? _liquidLastEntered;
    private string _selectedShown = "";
    private Aim _aimAtUpdateStart;

    /// <summary>The jump from the ground she is in while it gathers itself; none once it has gathered.</summary>
    private JumpingState? _gatheringJump;

    /// <summary>
    /// The names in her shot heights of the heights she fires from while settling from a landing, while a jump
    /// gathers, and while she crouches down and stands up.
    /// </summary>
    private const string LandingHeights = "landing", JumpStartHeights = "jump_start",
        CrouchChangeHeights = "changing_to_crouch", StandChangeHeights = "changing_to_stand";

    /// <summary>
    /// What she has selected to use: the name of an ammunition amount, of the grapple beam or of the X-ray scope, or
    /// empty for the beam alone.
    /// </summary>
    public string Selected { get; private set; } = "";

    /// <summary>Her timelines, by name.</summary>
    public TimelineSet Timelines { get; private set; } = TimelineSet.None;

    /// <summary>Whether the speed booster has brought her to full speed: she is boosting.</summary>
    public bool IsBoosting => Values.BoostStrideCounts.Length > 0 && _boostStage >= FullBoostStage;

    /// <summary>How far through the speed booster's stages she is: 0 before the first is done, up to the last when boosting.</summary>
    public int BoostStage => Math.Max(0, _boostStage);

    /// <summary>The picture of her running stride she is at, counted from nought: the stride the boost is counted by, each picture lasting as her dash and the boost's stage have it.</summary>
    public int StridePicture => _strideAt;

    /// <summary>The last stage of the boost: the one at which she is boosting.</summary>
    private int FullBoostStage => Values.BoostStrideCounts.Length - 1;

    /// <summary>Whether she has a shine stored.</summary>
    public bool HasStoredShine => _shine.IsRunning;

    /// <summary>Whether something that has hold of her keeps her from her scope, as the giant Metroid does while it drains her.</summary>
    public bool ScopeWithheld { get; set; }

    /// <summary>
    /// Whether she was standing, running, crouching, stopped by a wall or looking through the scope as her last update
    /// ended, and as the one before it ended: the scope starts only from two such updates together. The scope counts
    /// as she stands or crouches in it, as the cartridge's poses for it are kinds of standing and crouching, so a scope
    /// closed may be taken up again on the update it lets go.
    /// </summary>
    private bool _atRestForScope, _atRestForScopeBefore;

    /// <summary>
    /// Whether the X-ray scope starts on this update, asked of a Samus who stands, runs, crouches or is stopped by a
    /// wall: it is the item chosen and the run action is held; time is not held still, as the cartridge's run handler
    /// takes the scope up only while it runs; she was so on her update before as well; she is not settling from a
    /// landing, nor moving up or down; her grapple beam is put away; nothing that has hold of her withholds it; and no
    /// power bomb's blast is under way.
    /// </summary>
    private bool ScopeStarts(GameInput input) =>
        Selected == Equipment.XrayScope && input.IsHeld(Actions.Run) && !Stops.HasFlag(Engine.World.Stopped.Enemies)
        && _atRestForScopeBefore && !ScopeWithheld
        && State is not StandingState { IsSettling: true }
        && Velocity.Y.IsZero
        && Grapple is not { IsOut: true }
        && !Room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.IsExploding);

    /// <summary>
    /// The scope taken up: she looks through it, unless its beam is still open from before, left on its course or
    /// stranded beneath her own control, when taking it up only finishes that beam, as the cartridge's second setup
    /// under direct G-Mode does, and she goes on as she is.
    /// </summary>
    private XrayState? TakeUpScope()
    {
        if (Xray is { IsOpen: true } beam)
        {
            beam.Finish(this);
            return null;
        }

        // Taken up on the last update of a throw, whose end outranks what her input asks, the scope's pose is not
        // taken: she stays in her own pose and control, and the scope opens holding time still about her, as the
        // cartridge's knockback's end outranks the scope's command on that update (X-Mode).
        if (Thrown is { UpdatesLeft: 1 } && Xray is { } scope)
        {
            scope.Open(this, holdsTime: true);
            return null;
        }

        return new XrayState();
    }

    /// <summary>
    /// Whether her own movement is held still: while her X-ray scope holds time still about her own control
    /// (<see cref="SamusXray.HoldsTime"/>), as the cartridge's frozen time skips her ordinary movement and runs her
    /// poses. A shinespark, its windup among it, moves all the same, and so does the scope's own state: each has a
    /// movement of its own on the cartridge, which frozen time does not skip.
    /// </summary>
    protected internal override bool HoldsOwnMovement => Xray is { HoldsTime: true } && State is not (ShinesparkState or XrayState);

    /// <summary>
    /// Stands her up as the scope ends that held time still about her own control: a crouched body is left for the
    /// crouch, in the scope's state or out of it, and anything else for standing, at once, as the cartridge's end of
    /// the scope puts her pose and her movement at rest whatever she was doing (the stand-up glitch), and leaves her
    /// speeds as they are. She takes the form outright, her feet where they were and no room felt for it, as the
    /// cartridge's end of the scope lifts her middle by as much as the new pose is taller.
    /// </summary>
    public void StandUpAsTheScopeEnds()
    {
        bool crouched = Form == Crouching;
        TakeFormOutright(crouched ? Crouching : Standing, feetKept: true, atOnce: true);
        ChangeState(crouched ? new CrouchingState() : new StandingState());
    }

    /// <summary>What she holds still: what her state does, and what her X-ray scope suspends, through any state (<see cref="SamusXray.Suspends"/>).</summary>
    public override Engine.World.Stopped Stops => base.Stops | (Xray?.Suspends ?? Engine.World.Stopped.Nothing);

    /// <summary>
    /// Whether she reads as holding a shine, as a jump into a windup and her body's flicker test it: a stored shine,
    /// or a crystal flash's colouring still showing, or what is left of a spark's glow standing uncounted, both of
    /// which the cartridge keeps in the stored shine's timer. A finished flash's colouring, ending, is not: the
    /// cartridge's finish clears that timer on the update it lets her go.
    /// </summary>
    public bool ReadsAsHoldingShine => HasStoredShine || _crystalFlashColouring == CrystalFlashColouring.Showing || SparkGlowStands;

    /// <summary>Where a crystal flash's colouring of her is.</summary>
    private enum CrystalFlashColouring
    {
        /// <summary>None is running.</summary>
        None,

        /// <summary>It runs, as it goes on doing when the flash is cut short.</summary>
        Showing,

        /// <summary>The flash is done: it runs until the end of the update after.</summary>
        EndingNext,

        /// <summary>It runs until the end of this update.</summary>
        Ending,
    }

    private CrystalFlashColouring _crystalFlashColouring;

    /// <summary>A crystal flash's colouring of her begins.</summary>
    public void BeginCrystalFlashColouring()
    {
        _crystalFlashColouring = CrystalFlashColouring.Showing;
        (_flashBody, _flashBubble) = (new SamusGlowPlay(Colours.Glow("crystal_flash_body")), new SamusGlowPlay(Colours.Glow("crystal_flash_bubble")));
    }

    /// <summary>The crystal flash is done, and its colouring ends at the end of the update after.</summary>
    public void FinishCrystalFlashColouring() => _crystalFlashColouring = CrystalFlashColouring.EndingNext;

    /// <summary>The power bomb of hers whose blast ended as this update opened; none if none.</summary>
    private PowerBomb? _blastEnded;

    /// <summary>The power bomb kept for the crystal flash its blast started, until the flash's own blast begins.</summary>
    private PowerBomb? _flashBomb;

    /// <summary>
    /// A power bomb of hers has ended its blast as this update opens: a crystal flash may start this update, if she
    /// lies exactly where it lies, and her sounds are then asked for again. The bomb waits to be told. Beneath a
    /// message, on an update she does not play, the flash is offered at once, by what was held on the last update she
    /// played, as the cartridge offers it whatever the game is doing; nothing is asked for again then.
    /// </summary>
    public void PowerBombBlastEnded(PowerBomb bomb)
    {
        ArgumentNullException.ThrowIfNull(bomb);
        if (Room.UpdateIsSuspended)
            OfferCrystalFlash(bomb);
        else
            _blastEnded = bomb;
    }

    /// <summary>
    /// The blast a crystal flash of hers started has ended: her sounds are asked for again, unless it ended beneath a
    /// message, and no flash is offered.
    /// </summary>
    public void CrystalFlashBlastEnded()
    {
        if (!Room.UpdateIsSuspended)
            ResumeSoundsAfterBlast();
    }

    /// <summary>The rise of her crystal flash is done: the flash's own blast begins where she has risen to, and the power bomb's hold is let go.</summary>
    public void BeginCrystalFlashBlast()
    {
        _flashBomb?.BeginFlashBlast(Position);
        _flashBomb = null;
    }

    /// <summary>A crystal flash that ends before its rise is done lets the bomb kept for it go.</summary>
    public void GiveUpCrystalFlashBlast()
    {
        _flashBomb?.LeaveAfterBlast(Room);
        _flashBomb = null;
    }

    /// <summary>
    /// After a message or the pause screen cut off every sound, asks again, as the cartridge does, for the speed
    /// booster's sound at full boost, a charge's that had begun to sound, the low-energy warning and the grapple's
    /// sound while it is out, in that order. A spin's sound is not asked for: the cartridge's test for a spin reads
    /// her facing in place of her movement and never passes.
    /// </summary>
    public override void ResumeSoundsAfterSilence()
    {
        if (IsBoosting)
            Room.Session.Sounds.Request(Sounds.SpeedBoosterResumed, channel: "samus");
        if (ChargeIsSounding)
            Room.Session.Sounds.Request(Sounds.ChargingResumed, channel: "weapons");
        if (Inventory.Amount(Amounts.Energy) <= Values.LowEnergy)
            Room.Session.Sounds.Request(Sounds.LowEnergy, channel: "warning");
        if (Grapple is { IsOut: true })
            Room.Session.Sounds.Request(Sounds.GrappleLatch, channel: "weapons");
    }

    /// <summary>As a blast ends, the sounds it turned away are asked for again.</summary>
    private void ResumeSoundsAfterBlast()
    {
        // The blast turned every sound away, so as it ends her spin's sound is asked for again, a wall jump's too, or
        // else a charge's that had begun to sound.
        if (SpinSound is { } spinSound)
            Room.Session.Sounds.Request(spinSound, channel: "samus", priority: SoundPriority.High);
        else if (ChargeIsSounding)
            Room.Session.Sounds.Request(Sounds.ChargingResumed, channel: "weapons", priority: SoundPriority.High);
    }

    /// <summary>
    /// Starts a crystal flash if a power bomb's blast ended where she lies as this update opened, as the cartridge
    /// offers one only then; she may be doing anything. Her sounds are then asked for again, by what she is doing
    /// once the flash has been offered: a flash begun from a spin asks for the charge's sound, not the spin's.
    /// </summary>
    private void StartCrystalFlashIfOffered()
    {
        if (_blastEnded is not { } bomb)
            return;
        _blastEnded = null;
        OfferCrystalFlash(bomb);
        ResumeSoundsAfterBlast();
    }

    /// <summary>
    /// Offers her the crystal flash as <paramref name="bomb"/>'s blast ends: it starts if she lies exactly where the
    /// bomb lies and may start one, and otherwise the bomb leaves.
    /// </summary>
    private void OfferCrystalFlash(PowerBomb bomb)
    {
        PixelPosition at = bomb.Position;
        if (at.X.Whole == Position.X.Whole && at.Y.Whole == Position.Y.Whole && CrystalFlashState.CanStart(this))
        {
            // The bomb is kept, and with it the hold that allows one power bomb at a time, until the flash's own blast begins.
            _flashBomb = bomb;
            ChangeState(new CrystalFlashState());
        }
        else
        {
            bomb.LeaveAfterBlast(Room);
        }
    }

    /// <summary>
    /// Pinned by a beam that drains her, as Mother Brain's great beam pins her (<see cref="DrainedState.Pose.Pinned"/>),
    /// able to get up later as <paramref name="canStand"/> says. A crystal flash she is in is held off beneath it, and
    /// goes on as the beam lets her go, as the cartridge's beam sets her pose and holds her movement without taking the
    /// flash's.
    /// </summary>
    public void PinInBeam(bool canStand)
    {
        var pinned = new DrainedState(DrainedState.Pose.Pinned, canStand);
        if (State is CrystalFlashState)
            CoverWith(pinned);
        else
            ChangeState(pinned);
    }

    /// <summary>
    /// Lets her fall drained, on her knees with her feet where they were, as the cartridge's drained setup raises her
    /// by the difference of the two heights as it lets her fall, in the air as on the ground: as the giant Metroid's
    /// drain ends and as Mother Brain's beam lets her go, which come to the same setting of her pose. A shinespark's crash
    /// still playing out, or a crystal flash, goes on carrying her until her fall comes, as the cartridge's setup leaves
    /// her movement to the drained pose's own later command; a crash that ends first stands her up as any crash's end
    /// does, and a flash that has not ends there, its colouring kept.
    /// </summary>
    public void LetFallDrained(bool canStand)
    {
        TakeFormOutright(Standing, feetKept: true);
        int updates = DrainedState.LetFallUpdates(Facing);
        if (State is ShinesparkState { IsCrashing: true } crash)
            crash.LetFallDrained(updates);
        else if (State is CrystalFlashState flash)
            flash.LetFallDrained(updates, canStand);
        else
            ChangeState(DrainedState.LetFall(Facing, canStand));
    }

    /// <summary>The body power of the given name, or null when her data gives her none of that name.</summary>
    public BodyPower? Power(string name) => _powers.GetValueOrDefault(name);

    /// <summary>What is left of a knockback she left a damage boost with, which still runs out.</summary>
    private Countdown _knockbackCarried = Countdown.Over;

    /// <summary>Whether the boost she left has counted this update of the knockback she carries already.</summary>
    private bool _knockbackCountedThisUpdate;

    /// <summary>
    /// Takes on what is left of the knockback a damage boost was counting as she leaves the boost. It goes on
    /// counting at the end of each of her updates, and as it runs out her rise is over, whatever she is doing by
    /// then. <paramref name="countedThisUpdate"/> says the boost has counted this update of it already, as one that
    /// is let go has and one left by landing has not: it is then next counted on the update after.
    /// </summary>
    public void CarryKnockbackOn(Countdown left, bool countedThisUpdate) =>
        (_knockbackCarried, _knockbackCountedThisUpdate) = (left, countedThisUpdate);

    /// <summary>Ends what she carries of a knockback she left a damage boost with, as a shinespark's windup ends a knockback.</summary>
    public void EndCarriedKnockback() => _knockbackCarried = Countdown.Over;

    /// <summary>Whether the knockback she carries runs out as this update ends: its last update is this one, not yet counted.</summary>
    public bool CarriedKnockbackEndsNow => _knockbackCarried.Remaining == 1 && !_knockbackCountedThisUpdate && LooksForKnockbackEnd;

    /// <summary>
    /// Whether a knockback she left for a damage boost is still the one she is in. Its movement went back to her
    /// pose, but, as the cartridge has it, only its time running out finishes it (or a shinespark's windup, which
    /// ends any knockback). Until then no hit knocks her back: a hit's time becomes the time it has left.
    /// </summary>
    private bool KnockbackIsHandedBack => State is DamageBoostState { KnockbackRuns: true } || _knockbackCarried.IsRunning;

    /// <summary>Whether a refill from her reserves ended as this update began.</summary>
    private bool _refillEndedThisUpdate;

    /// <summary>A refill from her reserves has ended as this update begins: she is her own again on it.</summary>
    public void NoteRefillEnded() => _refillEndedThisUpdate = true;

    /// <summary>
    /// Whether the end of a knockback she carries is looked for on this update: on an update of her own, and not
    /// while she is refilled from her reserves nor on the update that refill ends on. The cartridge's refill does not
    /// run the part of her update that finishes a knockback, though the knockback's time is counted through it; so
    /// its last update waits, and a hit taken before she is next her own gives it a hit's time to run again.
    /// </summary>
    private bool LooksForKnockbackEnd => State is not RefillingFromReservesState && !_refillEndedThisUpdate;

    /// <summary>
    /// On the update the knockback she carries runs out she stays in the state she is in: the cartridge's end of a
    /// hit outranks the pose her movement would have her take, a landing among them, and the pose her input chose;
    /// only a pose her own pictures end in is still taken. She has moved all the same, and is left falling from rest.
    /// </summary>
    protected internal override bool StaysInStateThisUpdate => CarriedKnockbackEndsNow;

    /// <summary>
    /// The view follows her slowly as her state says, and also while her grapple's line swings her fast in a pose
    /// other than her swinging one, as the cartridge's swing asks it to whatever her pose (<c>$9B:BD95</c>).
    /// </summary>
    public override SlowFollowing? ViewFollowsSlowly =>
        base.ViewFollowsSlowly ?? (Grapple?.Swinging is { TurnsFast: true } ? GrapplingState.FastSwingView : null);

    /// <summary>Whether the enemies' shots are being tried against her, all of which land once the trying has begun.</summary>
    private bool _shotsLand;

    /// <summary>
    /// The cartridge looks once at whether she was lately hurt before it tries the enemies' shots against her, and
    /// tries none while her body is a weapon: speed boosting, shinesparking, screw attacking or spinning charged, the
    /// pseudo screw among them (Classic: <c>ResolveEnemyProjectileSamusHits</c>, any contact damage at all).
    /// </summary>
    protected internal override bool BeginEnemyShots()
    {
        if (!base.BeginEnemyShots() || IsInvincible || BodyPowers.Any(power => power.IsActive))
            return false;
        _shotsLand = true;
        return true;
    }

    /// <inheritdoc/>
    protected internal override void EndEnemyShots() => _shotsLand = false;

    /// <summary>Every shot that overlaps her on one update lands: the first does not make her shrug off the rest.</summary>
    protected override bool ShrugsOff(Hit hit) => !_shotsLand && !_landsRegardless && base.ShrugsOff(hit);

    private bool _landsRegardless;

    /// <summary>
    /// Lands a hit on her whether or not a hit a moment ago has made her safe: the few things of the cartridge that
    /// test for her themselves and do not ask, as Mother Brain's rings. She is hurt, safe afresh and knocked back as
    /// by any hit.
    /// </summary>
    public HitResult TakeHitRegardless(Hit hit)
    {
        _landsRegardless = true;
        HitResult result = TakeHit(hit, Hurtbox);
        _landsRegardless = false;
        return result;
    }

    /// <summary>How many updates longer a weapon's hit makes an enemy flash than a blow of her body does.</summary>
    private const int WeaponFlashUpdates = 8;

    /// <inheritdoc/>
    protected override void ReadValues()
    {
        base.ReadValues();
        Timelines = TimelineSet.From(DataFile, Values.Timelines);

        _powers.Clear();
        foreach ((string name, BodyPowerData power) in Values.BodyPowers ?? [])
        {
            // An enemy her body harms makes no cry: the blow has a sound of its own (OnBodyPowerLanded). And it
            // flashes for its own count of updates, without the eight a weapon's hit adds, which its data counts in.
            var made = new BodyPower(name, power.Damage, [.. power.Kinds.Select(kind => new HitKind(kind))])
            {
                Quiet = true,
                FlashFewer = WeaponFlashUpdates,
            };
            _powers[name] = made;
            AddBodyPower(made);
        }

        ReadOrigins(Values.Muzzles, _muzzles);
        ReadOrigins(Values.GrappleOrigins, _grappleOrigins);

        _shotHeights.Clear();
        foreach ((string look, int height) in Values.ShotHeights ?? [])
            _shotHeights[look] = height;

        if (Values.Grapple is { } grapple)
            Grapple?.ReadValues(grapple);

        _flarePlaces.Clear();
        _flareTurningPlaces.Clear();
        if (Values.ChargeFlare is { } flare)
        {
            ReadOrigins(flare.Places, _flarePlaces);
            ReadOrigins(flare.GrapplePlaces, _grappleFlarePlaces);
            foreach ((string held, Point place) in flare.TurningPlaces)
                _flareTurningPlaces[held] = new Vector2I(place.X, place.Y);
            Flare?.ReadValues(flare);
        }

        if (Values.ArmCannon is { } armCannon)
            Visual?.ReadArmCannon(armCannon);
        if (Values.BallRoll is { } ballRoll)
            Visual?.ReadBallRoll(ballRoll);
        SuitLight.ReadValues(Values.SuitLight);

        BombSpreadThrows = [.. Values.BombSpreadThrows.Select(throws => new Vector2((float)throws.X.ToNumber(), (float)throws.Y.ToNumber()))];

        // Her weapons are read with her values, and again with them as what is laid over the assets changes, as a mod's
        // option is switched (#4859).
        WeaponStats[] weapons = [.. Values.WeaponFiles.Select(file => WeaponStats.Read(Room.Content, file))];
        if (Weapons.All.Count == 0)
        {
            foreach (WeaponStats weapon in weapons)
                Weapons.Add(weapon);
        }
        else
        {
            Weapons.ReadAgain(weapons);
        }
    }

    /// <inheritdoc/>
    protected override void OnReady()
    {
        _woreVaria = Inventory.Owns(Equipment.VariaSuit);
        _woreGravity = Inventory.Owns(Equipment.GravitySuit);
        ReadColours();
    }

    /// <inheritdoc/>
    protected override void OnEnteredRoom(Room room)
    {
        Visual?.Bind(room.Content);

        // A scope's beam stranded open does not come with her; what it suspended stays suspended.
        Xray?.LeaveRoom();

        // Her shots do not come with her into a room, and the count her crash's echoes left goes with them, as do
        // the hold a shot put on her bombs and the wait the last shot left before the next: the cartridge ends that
        // wait with the rest of her shots' record as the room is loaded.
        OrbitTravel.Clear();
        _bombsHeldOff = Countdown.Over;
        Weapons.SetWait(0);
        (_blastEnded, _flashBomb) = (null, null);

        // A room with no liquid forgets the medium she was last in; one with a liquid keeps it, as the cartridge does.
        if (!room.GetChildren().OfType<Liquid>().Any())
            _liquidLastEntered = null;

        // Unless the player has chosen to put items away themselves, a new room finds her with the beam alone
        // selected: the old option of icon cancel, whose one effect this is.
        if (PlayerSettings.IconCancel.In(room.Session.Settings))
            SelectBeam();
    }

    /// <summary>
    /// The medium she was in as her last update ended: that of the liquid her feet were then in, whatever her suit
    /// makes of it, or air. The cartridge remembers it as her animation runs, and her space jump reads it.
    /// </summary>
    public PlayerMedium MediumLastEntered => MediumsInForce.First(medium => medium.MediumName == (_liquidLastEntered ?? PlayerMedium.Air));

    /// <summary>
    /// Out of water in a spin or a wall jump, without the gravity suit, her spin's sound is asked for again, after the
    /// splash's own, as the cartridge asks as she leaves.
    /// </summary>
    protected override void OnSplashed(Liquid liquid, bool entered)
    {
        if (!entered && liquid.Type.Name == WaterName && !Inventory.IsOn(Equipment.GravitySuit)
            && MovedAs is SpinJumpingState or WallJumpingState)
        {
            Room.Session.Sounds.Request(Sounds.SpinJumpResumed, channel: "samus");
        }
    }

    /// <summary>
    /// Her landing leaves its dust and makes its sound, a harder one from a fast fall, on her feet or as a ball. A
    /// landing that is not a hard one and came down at a whole number of pixels an update, none included, does neither.
    /// </summary>
    protected override void OnLanded()
    {
        // Come down aiming straight down she is in the plain landing, which aims level from this update on. So she
        // is come down out of a damage boost, in which she cannot shoot, whatever she aimed at before she was hurt.
        if (State is DamageBoostState || (Aim == Aim.Down && State is JumpingState or FallingState))
            Aim = Aim.Forward;

        // Come down out of a spin or a wall jump, the spin's sound is stopped by the landing itself, whatever the
        // landing: the screw attack's by its own stop where she spun as one. The cartridge asks this as she lands
        // (`$91:F046`), besides the stop it asks once she has been shown out of the spin; a scene's showing of her
        // asks neither.
        if (State is SpinJumpingState or WallJumpingState && !IsShownByScene)
        {
            bool screw = State is SpinJumpingState { IsOfWallJump: false, ShownSound: Sounds.ScrewAttack };
            Room.Session.Sounds.Request(screw ? Sounds.ScrewAttackStop : Sounds.SpinJumpStop, channel: "samus");
        }

        bool hard = LandedAtLeast(Values.HardLandingSpeed);
        if (!hard && LandingSpeed.Fraction == 0)
            return;
        base.OnLanded();
        Room.Session.Sounds.Request(hard ? Sounds.HardLand : Sounds.Land, channel: "samus");
    }

    /// <summary>
    /// A landing out of a spin or a wall jump takes a spin's landing to settle. One come down in a stance that aims
    /// straight up settles without a landing's first picture: the cartridge starts a standing pose that aims up,
    /// taken up out of another pose that aims up, on its second picture. The stance is the one she held as she came
    /// down, whatever the update's input then asks.
    /// </summary>
    public override IReadOnlyList<int> SettlingPicturesAfter(PlayerState from)
    {
        if (from is SpinJumpingState or WallJumpingState)
            return Values.SpinLandingPictures;
        IReadOnlyList<int> landing = base.SettlingPicturesAfter(from);
        Aim held = from switch
        {
            JumpingState jump => jump.Stance.Aim,
            FallingState { Stance: { } fall } => fall.Aim,
            _ => Aim,
        };
        return held == Aim.Up ? [.. landing.Skip(1)] : landing;
    }

    /// <summary>
    /// With her feet under a liquid that does not hinder her, as with the gravity suit, a picture that follows another
    /// is held no longer at all, while the first picture of a change begun there is held as out of any liquid: the
    /// cartridge gives a pose it begins her slowing for its delay, and takes the delay away on every update she
    /// stands in such a liquid.
    /// </summary>
    public override int PictureHold(bool asChangeBegins, string? inForm = null) =>
        !asChangeBegins && FeetAreInLiquid && Medium.MediumName == PlayerMedium.Air ? 0 : base.PictureHold(asChangeBegins, inForm);

    /// <summary>
    /// How many updates a fired beam, and a fired missile or super missile, keep her own bombs from throwing her: the
    /// update it is fired on and those after it (the cartridge's ProjectileTimingDefinitions).
    /// </summary>
    private const int BeamHoldsBombsOff = 10, MissileHoldsBombsOff = 20;

    /// <summary>What is left of the hold a shot of hers put on her own bombs.</summary>
    private Countdown _bombsHeldOff = Countdown.Over;

    /// <summary>The longest wait between her shots a missile's explosion leaves.</summary>
    private const int MissileImpactWait = 20;

    /// <summary>
    /// A missile or a super missile of hers that explodes, on a wall or on an enemy, cuts a longer wait between her
    /// shots to twenty updates, and leaves a shorter one, as the cartridge's missile does as it becomes its explosion.
    /// </summary>
    protected internal override void OnShotEnded(Projectile shot)
    {
        if (shot.Hit.CarriesAny([new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]))
            Weapons.WaitAtMost(MissileImpactWait);
    }

    /// <summary>A beam or a missile fired holds her own bombs off her for its count.</summary>
    protected internal override void OnFired(WeaponStats weapon, IReadOnlyList<Projectile> shots)
    {
        StartFromShotPlaces(weapon, shots);
        FireByRules(weapon, shots);
        if (weapon.Name == Arsenal.Beam)
            _bombsHeldOff = Countdown.Of(BeamHoldsBombsOff);
        else if (weapon.Name is Arsenal.Missile or Arsenal.SuperMissile)
            _bombsHeldOff = Countdown.Of(MissileHoldsBombsOff);
    }

    /// <summary>
    /// Whether what she is doing is one of the cartridge's movements of the air, which is not whether anything lies
    /// under her: a jump, a spin, a fall, a wall jump, the flight out of a swing on the grapple beam, and the ball off
    /// the ground. Thrown by a bomb she is as she was thrown (<see cref="BombJumpingState.MovesAsAirborne"/>). Thrown
    /// back by a hurt or boosted by one, turning about in the air, changing her posture, on the grapple beam, or in
    /// any of her special moves she is not, wherever she is. What chooses by her movement and not by her place, as
    /// Mother Brain chooses her attacks, asks this.
    /// </summary>
    public bool MovesAsAirborne => State switch
    {
        JumpingState or SpinJumpingState or FallingState or WallJumpingState or GrappleReleasedState => true,
        CrawlingState crawling => crawling.IsAirborne,
        BombJumpingState thrown => thrown.MovesAsAirborne,
        _ => false,
    };

    /// <summary>
    /// Throws her as a bomb of her own lies against her: straight up when the bomb was beneath her middle, and to the
    /// side away from it otherwise. The ball in her control is thrown as it is, and one already being thrown is
    /// thrown afresh. Upright she is thrown in a jump's pose from standing, a wall stop, a run, a crouch, a fall,
    /// walking backwards, a wall jump or the grapple, where the jump's body fits as the throw is taken
    /// (<see cref="BombJumpingState.EntersIn"/>); a jump, a spin, a turn and every other state refuse the throw, an
    /// upright throw under way among them. Thrown back by a hurt she is thrown in the knockback's pose once it has run
    /// out (<see cref="BombJumpingState.WaitsOut"/>).
    /// </summary>
    public void BombJump(PixelPosition bomb)
    {
        // A shot just fired holds her own bombs off her, and so does her body being a weapon. A knockback waiting to
        // begin outranks the throw, as the cartridge's knockback clears the bomb's request as it begins.
        if (_bombsHeldOff.IsRunning || BodyPowers.Any(power => power.IsActive) || KnockbackWaits)
            return;

        // In another's hands, as a suit's light holds her, the throw waits and is asked for again as she is let go, as
        // the cartridge keeps a bomb's request until her movement next looks at it.
        if (State.InAnothersHands)
        {
            _bombThrowWaiting = bomb;
            return;
        }

        int away = Position.X.Whole - bomb.X.Whole;
        if (State is KnockedBackState)
        {
            Interrupt(_bombThrowAsked = new BombJumpingState(away, BombJumpingState.ThrowPose.Hurt));
            return;
        }

        // Any other hit's throw is not given up for a bomb's.
        if (Thrown is not null)
            return;
        if (State is CrawlingState or BombJumpingState { Pose: BombJumpingState.ThrowPose.Ball })
        {
            Interrupt(_bombThrowAsked = new BombJumpingState(away, ballWasAirborne: MovesAsAirborne,
                ball: State as CrawlingState ?? (State as BombJumpingState)?.Ball));
            return;
        }

        if (TakesUprightBombJump)
        {
            Interrupt(_bombThrowAsked = new BombJumpingState(away, BombJumpingState.ThrowPose.Jump)
            {
                OutOfTheFrontView = State is StandingForwardState or CrystalFlashState { IsInTheFrontView: true },
            });
        }
    }

    /// <summary>The throw her bombs last asked for, which may still wait to be taken (<see cref="BombJump"/>).</summary>
    private BombJumpingState? _bombThrowAsked;

    /// <summary>Where the bomb lay that asked to throw her while she was in another's hands, asked again as she is let go.</summary>
    private PixelPosition? _bombThrowWaiting;

    /// <summary>
    /// Has what is left of <paramref name="windup"/>, which a suit's light was laid over, go on beneath the poses she is
    /// let go in, moving her in their place (<see cref="WindupBeneathAPose"/>).
    /// </summary>
    public void CarryOnWindupBeneath(ShinesparkState windup) => MovedInsteadBy = new WindupBeneathAPose(windup.WindupLeft);

    /// <summary>
    /// Withdraws a throw her bombs asked for that has not been taken: a throw that ends by itself on the update a bomb
    /// asks for another loses the asking, as the cartridge's end of a bomb jump clears the bomb's request, made earlier
    /// in that update, before her pose changes are taken.
    /// </summary>
    public void WithdrawBombThrow()
    {
        if (_bombThrowAsked is { } asked)
            WithdrawInterruption(asked);
        _bombThrowAsked = null;
    }

    /// <summary>
    /// Whether what she is doing takes a bomb's throw upright: standing, in the front view too, stopped at a wall,
    /// running, crouching, falling, walking backwards, a wall jump or the grapple; and a crystal flash going on in the
    /// front view a suit left her in, as the cartridge goes by her pose, the suit's standing one, and not by the flash's movement. Every
    /// other state turns it down.
    /// </summary>
    public bool TakesUprightBombJump => State is StandingState or StandingForwardState or WallStoppedState or RunningState or CrouchingState
        or FallingState or MoonwalkingState or WallJumpingState or GrapplingState or CrystalFlashState { IsInTheFrontView: true };

    /// <summary>
    /// Whether this update's input, which asked <paramref name="asked"/> of the state she is in, asks her for a
    /// pose other than the one she is in: another state, the same one aiming another way, or a taller form her
    /// crouch had no room for, which is asked for all the same. Input that asks for nothing asks for none.
    /// </summary>
    public bool AsksAnotherPose(PlayerState? asked) =>
        asked is not null && (!ReferenceEquals(asked, State) || Aim != _aimAtUpdateStart || asked is CrouchingState { RefusedTaller: true });

    /// <summary>
    /// Where a shot starts: from her middle, raised by how high the pose she is in holds her arm, at the place her
    /// arm points for the way she faces and aims.
    /// </summary>
    public override PixelPosition MuzzlePoint
    {
        get
        {
            // A shot leaves her arm from a whole pixel: the fraction of a pixel her own place has is not the shot's.
            // What she lays as a ball is laid at the whole pixel she is at, as the cartridge's bomb and Power Bomb
            // take her place's whole words.
            // A shot handed out of a moonwalk's turn leaves from the muzzle of the way it is handed.
            // Aimed freely, it leaves from the end of her barrel, where her sight starts.
            PixelPosition at = FreeHeading is not null ? BarrelPoint : Origin(_muzzles, way: HandedWay);
            return PixelPosition.FromWhole(at.X.Whole, at.Y.Whole);
        }
    }

    /// <summary>
    /// How far, in whole pixels, the view takes her to have moved at most on an update something that holds her has
    /// placed her: a Yapping Maw, Draygon, or the grapple's line as it swings her, takes hold of her or stops her at an angle.
    /// </summary>
    public const int PlacedViewCap = 12;

    /// <summary>
    /// Has the view take her to have moved no more than <see cref="PlacedViewCap"/> each way on this update, once
    /// something has put her where she now is: the view follows the placement by that much and its one pixel more.
    /// </summary>
    public void CapViewAfterPlacing()
    {
        Room.Session.Camera.CapFollowUpOrDown(Position.Y, PlacedViewCap);
        Room.Session.Camera.CapFollowAcross(Position.X, PlacedViewCap);
    }

    /// <summary>
    /// Holds the view to following her by <see cref="PlacedViewCap"/> and its one pixel more, each way, once a Yapping
    /// Maw or Draygon has placed her, as the cartridge's cap for those two does: where she stands that far or further
    /// from where the view takes her to have stood, she is taken to have stood that far off, on the side she moved
    /// toward, past her and not behind her. Only the distance reaches the view, which goes the way she went; the
    /// side decides which of the two parts of a pixel is taken from the other. A view that has tracked nothing since
    /// it was placed is left as it is.
    /// </summary>
    public static void CapViewOfHeld(Player held)
    {
        ArgumentNullException.ThrowIfNull(held);
        Camera view = held.Room.Session.Camera;
        if (view.PlayerTakenToHaveStoodAt is not { } stood)
            return;
        int down = held.Position.Y.Whole - stood.Y, across = held.Position.X.Whole - stood.X;
        if (Math.Abs(down) >= PlacedViewCap)
            view.TakePlayerToHaveStoodAtY(held.Position.Y.Whole + Math.Sign(down) * PlacedViewCap);
        if (Math.Abs(across) >= PlacedViewCap)
            view.TakePlayerToHaveStoodAtX(held.Position.X.Whole + Math.Sign(across) * PlacedViewCap);
    }

    /// <summary>Whether a charge has been held long enough to have begun to sound.</summary>
    public bool ChargeIsSounding => ChargeReaches(Values.ChargeSoundUpdates);

    /// <summary>
    /// Whether a hyper shot's count runs: from the shot until her flare has counted its fast ring of sparks back onto
    /// its first picture (<see cref="SamusFlare"/>), the cartridge counts her as past every charge.
    /// </summary>
    private bool _hyperShotCounts;

    /// <summary>
    /// Whether her beam's charge reads as held for at least <paramref name="updates"/> updates, as every rule of hers
    /// that asks of it reads it: her weapons' charge, or past every count while a hyper shot's count runs. One update
    /// asks whether she holds a charge at all.
    /// </summary>
    public bool ChargeReaches(int updates) => _hyperShotCounts || Weapons.ChargedFor >= updates;

    /// <summary>
    /// Her flare has counted its fast ring of sparks back onto its first picture: a hyper shot's count is over, and a
    /// charge kept through the gift of the hyper beam is gone with it, as the cartridge clears it.
    /// </summary>
    public void FlareCountedBack() => ForgetCharge();

    /// <summary>
    /// Where what holds the first of her shots' places stands, a shot or what a shot left there, and the room's corner
    /// when nothing holds it. The cartridge's Metroids, struck by a shot or a bomb, are pushed away from here, and
    /// not from what struck them.
    /// </summary>
    public PixelPosition FirstShotStands => Weapons.StandsIn(ShotsPool, 0) ?? PixelPosition.FromWhole(0, 0);

    /// <summary>
    /// Where what holds the highest of her shots' places that holds anything stands; null when none does. The
    /// cartridge's pirates watch that one alone, and look no lower when it is far off: a walking pirate counts a shot
    /// and what a shot left, a ninja only a shot still flying (<paramref name="flyingOnly"/>).
    /// </summary>
    public PixelPosition? HighestShotStands(bool flyingOnly)
    {
        string pool = ShotsPool;
        for (int place = Weapons.PlacesIn(pool) - 1; place >= 0; place--)
        {
            if (Weapons.StandsIn(pool, place, flyingOnly) is { } stands)
                return stands;
        }

        return null;
    }

    /// <summary>Empties one of her shots' places, counted from nought: what holds it is gone with no ending of its own.</summary>
    public void ClearShotPlace(int place) => Weapons.ClearPlace(ShotsPool, place, Room);

    /// <summary>The pool her beams, missiles and super missiles share their places in.</summary>
    private string ShotsPool => Weapons.All.First(weapon => weapon.Name == Arsenal.Beam).Pool;

    /// <summary>
    /// The view also leads the other way for as long as a knockback she has left still has time to run: through the
    /// first of a damage boost, and through whatever she left the boost for. Once that time is up it leads the way
    /// she faces, which in a boost is the way it carries her. Walking backwards it leads the way she faces, not the
    /// way she goes. Facing out of the screen she faces neither way, and the view leads as it does for anyone not
    /// facing left: to the right.
    /// </summary>
    public override Facing ViewFacing =>
        SamusLooks.FacesOut(this) ? Facing.Right
        : State is DamageBoostState { KnockbackRuns: true } || _knockbackCarried.IsRunning ? Facing.Opposite()
        : base.ViewFacing;

    /// <summary>Where her grapple beam starts: as a shot does, at the places her data gives the line.</summary>
    public PixelPosition GrapplePoint => FreeHeading is not null ? BarrelPoint : Origin(_grappleOrigins);

    /// <summary>
    /// How far, in 256ths of a turn clockwise on the screen, her arm turns at the shoulder in the control style's free aim,
    /// from the way her pose holds it to the angle she aims along; 0 out of it.
    /// </summary>
    public int ArmTurn => InFreeAim ? _armTurn : 0;

    /// <summary>How far her arm turns (<see cref="ArmTurn"/>) as she was last aimed freely.</summary>
    private int _armTurn;

    /// <summary>
    /// Whether the free aim shows: she was aimed freely and still stands. A state she goes into out of it, a jump,
    /// the scope, the grapple's swing or a hit, shows her own pictures and aims her own ways from its first update.
    /// </summary>
    private bool InFreeAim => _freeAngle is not null && State is StandingState;

    /// <summary>
    /// Her arm in one of the free aim's poses, facing one side, from her place, in pixels, measured from her pictures:
    /// where her arm cannon's barrel ends; the joint it turns about; the shape, about that joint, of what her picture
    /// shows of it, taken out as it turns; and, where her picture shows too little of it, the timeline whose picture's
    /// arm is drawn in its place, mirrored (<see cref="PoseArm.From"/>, with that arm), whether it is drawn behind
    /// her, and whether it leans, row by row, in place of turning (<see cref="PictureBend.Leans"/>).
    /// </summary>
    private sealed record PoseArm(Vector2 Tip, Vector2 Joint, Vector2[] Limb, bool Behind = false, string? From = null, PoseArm? FromArm = null, bool Leans = false);

    /// <summary>
    /// Diagonally up, facing right, her arm is on her near side, beyond her shoulder pad, whole from the shoulder out:
    /// turning it down a quarter turn takes the pose onto her diagonally down one.
    /// </summary>
    private static readonly PoseArm RightArm =
        new(new(19.6f, -25.6f), new(5, -13), [new(1, -10.2f), new(1, 1), new(4.6f, 4.6f), new(32.9f, -23.7f), new(23.7f, -32.9f)]);

    /// <summary>
    /// Diagonally up, facing left, it is on her far side: her picture shows only what of it clears her helmet, her arm
    /// cannon and her hand, so her whole arm facing right is drawn behind her.
    /// </summary>
    private static readonly PoseArm LeftArm =
        new(new(-19.6f, -26.6f), new(-5, -14),
            [new(-17, -14), new(-1, -14), new(-1, -3), new(-5, -3), new(-5, -2), new(-9, -2), new(-9, -3), new(-17, -3)],
            Behind: true, From: "standing_right_diagonal_up", FromArm: RightArm);

    /// <summary>Diagonally down, facing right: her near arm, from under her shoulder pad down to her arm cannon's end.</summary>
    private static readonly PoseArm RightLowArm =
        new(new(18.5f, 1.5f), new(6, -12),
            [new(1.5f, -0.5f), new(5, -0.5f), new(15, 10), new(15, 16), new(9, 16), new(0, 8), new(-2.5f, 6.5f), new(-2.5f, 4), new(-0.5f, 3), new(-0.5f, 2), new(1, 1)]);

    /// <summary>Diagonally down, facing left: her far arm, taken out from under her chest, her arm facing right drawn behind her.</summary>
    private static readonly PoseArm LeftLowArm =
        new(new(-21.5f, 1.5f), new(-9, -12),
            [new(-4, 0.5f), new(1, 0.5f), new(1, 6), new(0, 8), new(-6, 16), new(-18, 16), new(-18, 11), new(-5, 0.5f)],
            Behind: true, From: "standing_right_diagonal_down", FromArm: RightLowArm);

    /// <summary>
    /// Straight up, her picture shows her arm cannon alone, over her helmet: it leans from her hand, behind her, every
    /// pixel of it kept, as it is too small to turn whole.
    /// </summary>
    private static readonly PoseArm RightHighArm =
        new(new(1.5f, -33), new(2, -20), [new(-3, -13), new(3, -13), new(3, -1), new(-3, -1)], Behind: true, Leans: true);

    /// <inheritdoc cref="RightHighArm"/>
    private static readonly PoseArm LeftHighArm =
        new(new(-1.5f, -33), new(-2, -20), [new(-3, -13), new(3, -13), new(3, -1), new(-3, -1)], Behind: true, Leans: true);

    /// <summary>Her arm in the pose <paramref name="aim"/>, facing <paramref name="facing"/>.</summary>
    private static PoseArm ArmOf(Aim aim, Facing facing) => (aim, facing == Facing.Right) switch
    {
        (Aim.Up, true) => RightHighArm,
        (Aim.Up, false) => LeftHighArm,
        (Aim.DiagonalDown, true) => RightLowArm,
        (Aim.DiagonalDown, false) => LeftLowArm,
        (_, true) => RightArm,
        _ => LeftArm,
    };

    /// <summary>Her arm (<see cref="PoseArm"/>) in the pose she holds, as she faces.</summary>
    private PoseArm Arm => ArmOf(Aim, Facing);

    /// <summary>
    /// The arm drawn in place of <paramref name="arm"/>'s own (<see cref="PoseArm.From"/>): the other picture's,
    /// mirrored, in that picture's own pixels, from the timeline of it she would show now, for her suit and energy, so
    /// her arm is of the same pictures as her body; none where her data has no such timeline. Read from her pictures
    /// the first time each is asked for.
    /// </summary>
    private PictureLimb? FarArm(PoseArm arm)
    {
        if (arm.From is not { } from || arm.FromArm is not { } other || SamusVisual.Worn(this, from) is not { } name)
            return null;
        if (_farArms.TryGetValue(name, out PictureLimb? made))
            return made;
        if (Timelines.Get(name).Steps is not [var pose, ..])
            return null;
        var corner = new Vector2(pose.Offset.X, pose.Offset.Y);
        return _farArms[name] = new PictureLimb(pose.Picture, other.Joint - corner, [.. other.Limb.Select(at => other.Joint + at - corner)], Mirrored: true);
    }

    private readonly Dictionary<string, PictureLimb> _farArms = [];

    /// <summary>
    /// Her arm as it turns in the free aim (<see cref="ArmTurn"/>), from her place, about its joint
    /// (<see cref="PoseArm"/>): her picture's own, or another picture's drawn behind her where hers shows too little
    /// of it, facing left. None where her pose's own arm points along her aim.
    /// </summary>
    public PictureBend? ArmBend
    {
        get
        {
            if (!InFreeAim)
                return null;
            PoseArm arm = Arm;
            PictureLimb? far = FarArm(arm);
            return far is null && ArmTurn == 0 ? null
                : new(arm.Joint, arm.Limb, ArmTurn * Mathf.Tau / Turns.PerTurn, far, arm.Behind, arm.Leans);
        }
    }

    /// <summary>
    /// What lies over her arm cannon (its open hatch) turned with her arm (<see cref="ArmBend"/>), from her place: all
    /// of it within <see cref="CoverReach"/> of her shoulder; none while her arm does not turn.
    /// </summary>
    public PictureBend? ArmCoverBend => ArmBend is not { } arm || arm.Angle == 0 ? null
        : new(arm.Joint, CoverReach, arm.Angle, Leans: arm.Leans);

    /// <summary>A square about her shoulder that holds what lies over her arm cannon, as far as her arm reaches.</summary>
    private static readonly Vector2[] CoverReach = [new(-40, -40), new(40, -40), new(40, 40), new(-40, 40)];

    /// <summary>
    /// The end of her arm cannon's barrel as her picture draws it, from her place, in pixels, her arm turned to her aim in
    /// the free aim: where her shots and her grapple leave.
    /// </summary>
    public Vector2 BarrelTip => InFreeAim ? TurnedTip(Facing) : Arm.Tip;

    /// <summary>
    /// Where the sight starts, from her place: at her barrel's end (<see cref="BarrelTip"/>), gliding there from where it
    /// was over <see cref="SightGlideUpdates"/> updates when a change of pose or side moves her arm cannon, so the sight
    /// never jumps.
    /// </summary>
    public Vector2 SightStart => BarrelTip + SightGlide;

    /// <summary>How far the sight's start is from her arm cannon as it glides there (<see cref="SightStart"/>).</summary>
    public Vector2 SightGlide => _sightGlideLeft == 0 ? Vector2.Zero : _sightGlideFrom * _sightGlideLeft / SightGlideUpdates;

    /// <summary>The updates the sight's start takes to glide to her arm cannon after a change of pose or side.</summary>
    public const int SightGlideUpdates = 6;

    private Vector2 _sightGlideFrom;
    private int _sightGlideLeft;
    private (Aim, Facing) _poseShown;
    private Vector2 _tipShown;

    /// <summary>
    /// Starts the sight gliding from where it was to her arm cannon when her pose or side has changed this update, and
    /// moves it on; out of the free aim, it is at her arm cannon.
    /// </summary>
    private void GlideSight(bool wasFree)
    {
        if (_sightGlideLeft > 0)
            _sightGlideLeft--;
        if (!wasFree)
            _sightGlideLeft = 0;
        else if ((Aim, Facing) != _poseShown)
            (_sightGlideFrom, _sightGlideLeft) = (_tipShown - BarrelTip, SightGlideUpdates - 1);
        _poseShown = (Aim, Facing);
        _tipShown = SightStart;
    }

    /// <summary>How far past straight up or straight down she keeps the side she faces, in 256ths of a turn.</summary>
    private const int SideHeld = Turns.PerTurn / 32;

    /// <summary>Where her barrel ends in the pose she holds, facing <paramref name="facing"/>, turned to the angle she aims along.</summary>
    private Vector2 TurnedTip(Facing facing)
    {
        PoseArm arm = ArmOf(Aim, facing);
        return Tip(arm, ArmTurnFor(_freeAngle ?? 0, facing, Aim) * Mathf.Tau / Turns.PerTurn);
    }

    /// <summary>Where <paramref name="arm"/>'s barrel ends turned <paramref name="turn"/> radians about its joint: a leaning arm's end slides across with its row.</summary>
    private static Vector2 Tip(PoseArm arm, float turn) =>
        arm.Leans ? arm.Tip - new Vector2(MathF.Round((arm.Tip.Y - arm.Joint.Y) * MathF.Tan(turn)), 0)
            : arm.Joint + (arm.Tip - arm.Joint).Rotated(turn);

    /// <summary>
    /// How far her arm turns from the way the pose <paramref name="aim"/> holds it to <paramref name="angle"/>, facing
    /// <paramref name="facing"/>, in 256ths of a turn, clockwise on the screen.
    /// </summary>
    private static int ArmTurnFor(int angle, Facing facing, Aim aim)
    {
        int fromAhead = FromAhead(angle, facing);
        int poseAhead = aim switch { Aim.Up => -Turns.PerTurn / 4, Aim.DiagonalDown => Turns.PerTurn / 8, _ => -Turns.PerTurn / 8 };
        return facing == Facing.Right ? fromAhead - poseAhead : poseAhead - fromAhead;
    }

    /// <summary>
    /// <paramref name="angle"/> from straight ahead as she faces <paramref name="facing"/>, in 256ths of a turn:
    /// upward below nothing, downward above, to half a turn either way.
    /// </summary>
    private static int FromAhead(int angle, Facing facing)
    {
        int ahead = facing == Facing.Right ? angle : (Turns.PerTurn / 2) - angle;
        return Turns.Wrap(ahead + (Turns.PerTurn / 2)) - (Turns.PerTurn / 2);
    }

    /// <summary>
    /// The pose her body takes in the free aim, aimed <paramref name="fromAhead"/> (<see cref="FromAhead"/>), having held
    /// <paramref name="held"/>: looking up, her arm cannon over her helmet, within 8 of straight up, as far past it as
    /// she keeps her side, where her arm cannon leans three pixels at most; leaning down past 16 under level, where the
    /// arm of that pose first sits whole under her shoulder; else diagonally up. She keeps the pose she holds a little
    /// past where she would take it, so an aim held about either edge does not switch her back and forth.
    /// </summary>
    public static Aim FreeAimPose(int fromAhead, Aim held)
    {
        int up = -Turns.PerTurn / 4;
        if (Math.Abs(fromAhead - up) <= (held == Aim.Up ? 10 : 8))
            return Aim.Up;
        return fromAhead > (held == Aim.DiagonalDown ? 11 : 16) ? Aim.DiagonalDown : Aim.DiagonalUp;
    }

    /// <summary>The end of her barrel (<see cref="BarrelTip"/>) in the room, at the whole pixel nearest it.</summary>
    private PixelPosition BarrelPoint => PixelPosition.FromWhole(Position.X.Whole + (int)MathF.Round(BarrelTip.X), Position.Y.Whole + (int)MathF.Round(BarrelTip.Y));

    /// <summary>
    /// Where the grapple's line leaves a standing body from its place, for the way she faces and aims, with nothing
    /// taken off for how high her pose holds her: what a line that holds her in place puts her by.
    /// </summary>
    public PixelOffset StandingGrappleOrigin =>
        _grappleOrigins.TryGetValue("standing", out var facings) && facings.TryGetValue(Facing == Facing.Right ? "right" : "left", out var aims) &&
        aims.TryGetValue(AimName(Aim), out Vector2I offset)
            ? PixelOffset.FromWhole(offset.X, offset.Y)
            : throw new InvalidOperationException($"Samus's data gives the grapple no place to leave a standing body aiming {AimName(Aim)}.");

    /// <summary>
    /// The place of <paramref name="origins"/> for how she stands, faces and aims, raised by how high her pose holds her
    /// arm. Her running places hold while she runs, and while she moonwalks aiming diagonally up. Given a
    /// <paramref name="way"/>, the place is that of its facing and aim in place of hers.
    /// </summary>
    private PixelPosition Origin(Dictionary<string, Dictionary<string, Dictionary<string, Vector2I>>> origins, bool moonwalkRuns = true,
        (Facing Facing, Aim Aim)? way = null)
    {
        // In the morph ball there is no arm to fire from: what she lays, she lays where she is.
        if (Form == Crawling)
            return Position;
        (Facing faces, Aim aims) = way ?? (Facing, Aim);
        string stance = State is RunningState || (moonwalkRuns && State is MoonwalkingState && Aim == Aim.DiagonalUp) ? "running" : "standing";
        string facing = faces == Facing.Right ? "right" : "left";
        if (!origins.TryGetValue(stance, out var facings) || !facings.TryGetValue(facing, out var aimed) ||
            !aimed.TryGetValue(AimName(aims), out Vector2I offset))
            return base.MuzzlePoint;
        return Raised(offset, way?.Aim);
    }

    /// <summary>
    /// Whether her pose holds her arm cannon out, so that what shows at its end shows: standing, running, crouching,
    /// in a plain jump or a fall, moonwalking and turning; not in the ball, a spin or a wall jump, nor while she is
    /// thrown, held, facing forward or doing anything else that keeps her from firing.
    /// </summary>
    public bool HoldsArmOut =>
        Form != Crawling && State is StandingState or RunningState or CrouchingState or JumpingState or FallingState or MoonwalkingState or TurningState or AirTurningState;

    /// <summary>
    /// Where the flare at the end of her arm cannon lies: at the place her data gives it for how she stands, faces
    /// and aims, raised as a shot's start is. Its running places hold only while she runs; while she turns it lies at
    /// the place of the aim the turn holds, the same whichever way she turns.
    /// </summary>
    public PixelPosition FlarePoint
    {
        get
        {
            if (State is not (TurningState or AirTurningState))
                return Origin(_flarePlaces, moonwalkRuns: false);
            string held = Aim switch { Aim.Up or Aim.DiagonalUp => "up", Aim.Forward => "neutral", _ => "down" };
            return _flareTurningPlaces.TryGetValue(held, out Vector2I turning)
                ? Raised(turning)
                : throw new InvalidOperationException($"Samus's data gives the flare no place while she turns aiming {held}.");
        }
    }

    /// <summary>
    /// Where the flare of her grapple beam lies, and its line is laid from. Swinging, it is the point her body hangs
    /// from. Held in place by the line, it is the place her data gives the flare for a standing body, as it stands.
    /// Otherwise, as the line reaches out, it is that place for how she stands, faces and aims, raised as a shot's
    /// start is; the running places hold only while she runs.
    /// </summary>
    public PixelPosition GrappleFlarePoint => State switch
    {
        GrapplingState { RopeStart: { } hangsFrom } => hangsFrom,
        GrappleLockedState => _grappleFlarePlaces.TryGetValue("standing", out var facings) && facings.TryGetValue(Facing == Facing.Right ? "right" : "left", out var aims)
            && aims.TryGetValue(AimName(Aim), out Vector2I standing)
                ? Position + PixelOffset.FromWhole(standing.X, standing.Y)
                : throw new InvalidOperationException($"Samus's data gives the grapple's flare no place on a standing body aiming {AimName(Aim)}."),
        _ => Origin(_grappleFlarePlaces, moonwalkRuns: false),
    };

    /// <summary>
    /// A place her data gives from her own, raised by how high her pose holds her arm; for a shot handed to her turn,
    /// by the height of the <paramref name="handedAim"/> it was handed with, as the cartridge's turn took its pose from it.
    /// </summary>
    private PixelPosition Raised(Vector2I offset, Aim? handedAim = null)
    {
        // Settling from a landing, gathering a jump, crouching down and standing up hold her arm at heights of their
        // own, as the cartridge's poses do; the turn a moonwalk makes with the jump has its own look, and its heights
        // with it. Coming out of the ball is a change she cannot fire through, and has none.
        string look = State switch
        {
            StandingState { IsSettling: true } => LandingHeights,
            JumpingState jump when ReferenceEquals(jump, _gatheringJump) => JumpStartHeights,
            ChangingPostureState { CanAttack: true, Then: CrouchingState } => CrouchChangeHeights,
            ChangingPostureState { CanAttack: true, Then: StandingState } => StandChangeHeights,
            _ => SamusLooks.Of(this),
        };
        string hold = handedAim is { } handed ? AimName(handed) : HoldName;
        int height = _shotHeights.TryGetValue($"{look}_{hold}", out int aimed) ? aimed : _shotHeights.GetValueOrDefault(look, 0);
        return Position + PixelOffset.FromWhole(offset.X, offset.Y - height);
    }

    /// <summary>Reads a group of places by stance, the way she faces and her aim.</summary>
    private static void ReadOrigins(
        Dictionary<string, Dictionary<string, Dictionary<string, Point>>>? given, Dictionary<string, Dictionary<string, Dictionary<string, Vector2I>>> into)
    {
        into.Clear();
        foreach ((string stance, Dictionary<string, Dictionary<string, Point>> facings) in given ?? [])
        {
            into[stance] = new(StringComparer.Ordinal);
            foreach ((string facing, Dictionary<string, Point> aims) in facings)
            {
                into[stance][facing] = new(StringComparer.Ordinal);
                foreach ((string aim, Point offset) in aims)
                    into[stance][facing][aim] = new Vector2I(offset.X, offset.Y);
            }
        }
    }

    /// <summary>Whether she is in a jump's or a fall's pose: jumping, falling, or thrown upright by a bomb, which keeps her jump's pose.</summary>
    private bool InAJumpsPose => State is JumpingState or FallingState or BombJumpingState { Pose: BombJumpingState.ThrowPose.Jump };

    /// <summary>
    /// Sets her aim: the angle actions aim diagonally, and both together straight up on the ground; crouched, the way she
    /// faces held (with no new press of up) aims level, for it stands her up; up aims up, or diagonally up
    /// while she steers, except in a crouch, where it does not aim; down aims down in the air, or diagonally down while she steers. On the ground down aims only
    /// with a direction. Running with a direction held, she aims level or diagonally and never straight up; running,
    /// she aims level on the update a fresh press of down crouches her, a direction held or not. In a jump
    /// or a fall up and down win over the angle actions, and standing still up does; elsewhere the angle actions win.
    /// In a jump or a fall an aim straight down stays, with nothing held or only the jump, until something else is asked.
    /// </summary>
    public override void AimFromInput()
    {
        // Her free aim's angle was turned already this update, before she attacked (BeforeState): it is not turned
        // twice, and her body now follows it.
        if (_aimedFreely is { } aimedFreely ? aimedFreely && _freeAngle is not null && PoseFreely() : AimFreely())
        {
            _aimedFreely = null;
            return;
        }

        _aimedFreely = null;
        bool up = Input.IsHeld(GameAction.Up), down = Input.IsHeld(GameAction.Down);
        bool angleUp = Input.IsHeld(Actions.AngleUp), angleDown = Input.IsHeld(Actions.AngleDown);
        bool steering = Intent != 0;
        bool grounded = IsOnGround;

        // In the air an aim straight down stays until something else is asked: a direction, another aim, or the attack.
        bool staysDown = !grounded && Aim == Aim.Down && InAJumpsPose
            && !up && !angleUp && !angleDown && !steering && !Input.IsHeld(GameAction.Attack);
        if (staysDown)
            return;
        if (State is RunningState && Values.CanCrouch && Values.CrouchWhileRunning && Input.WasPressed(GameAction.Down))
            // A fresh press of down crouches her out of the run with her arm level, whatever else is held, a direction
            // or none: down aims her diagonally only once it has been held into the run.
            Aim = Aim.Forward;
        else if (State is RunningState && steering)
            Aim = angleUp ? Aim.DiagonalUp : angleDown ? Aim.DiagonalDown : up ? Aim.DiagonalUp : down ? Aim.DiagonalDown : Aim.Forward;
        else if (InAJumpsPose)
            // In a jump or a fall up and down are tested before the angle actions, the angle-up action first of those.
            Aim = up ? (steering ? Aim.DiagonalUp : Aim.Up) : down ? (steering ? Aim.DiagonalDown : Aim.Down)
                : angleUp ? Aim.DiagonalUp : angleDown ? Aim.DiagonalDown : Aim.Forward;
        else if (angleUp && angleDown)
            // On the ground both angle actions aim straight up; in the air the angle-up action is tested first.
            Aim = grounded ? Aim.Up : Aim.DiagonalUp;
        else if (State is CrouchingState && !Input.WasPressed(GameAction.Up) && Input.IsHeld(Facing == Facing.Right ? GameAction.Right : GameAction.Left))
            // Crouched, the way she faces held stands her up with her arm level, whatever angle or down is held with it.
            Aim = Aim.Forward;
        else if (up && !steering && State is StandingState or RunningState)
            // Standing, up alone is tested before either angle action.
            Aim = Aim.Up;
        else if (angleUp)
            Aim = Aim.DiagonalUp;
        else if (angleDown)
            Aim = Aim.DiagonalDown;
        else if (up && State is not CrouchingState)
            // Crouched, up alone stands her up with her arm level; she aims up once she has stood.
            Aim = steering ? Aim.DiagonalUp : Aim.Up;
        else if (down && steering)
            // Standing, running and crouching never aim straight down, on the ground or for the update one of them
            // is in the air: only a jump or a fall does, and those have settled their aim above.
            Aim = Aim.DiagonalDown;
        else
            Aim = Aim.Forward;
    }

    /// <summary>The name of the liquid type that ends a boosted run.</summary>
    private const string LavaName = "lava";

    /// <summary>The name of the liquid she breathes bubbles in.</summary>
    private const string WaterName = "water";

    /// <summary>The name of a room's heat among what does her ongoing damage.</summary>
    private const string HeatName = "heat";

    /// <summary>Up, down and her two angle actions aim.</summary>
    public override bool AimIsHeld => base.AimIsHeld || Input.IsHeld(Actions.AngleUp) || Input.IsHeld(Actions.AngleDown);

    /// <summary>The poses she runs in. Each is the same run; changing from one to another is what moves her a pixel on.</summary>
    private enum RunPose
    {
        /// <summary>Running with her arm at her side.</summary>
        Plain,

        /// <summary>Running with her arm held out, having fired.</summary>
        Firing,

        /// <summary>Running aiming diagonally up.</summary>
        AimedUp,

        /// <summary>Running aiming diagonally down.</summary>
        AimedDown,
    }

    /// <summary>The pose she last ran in.</summary>
    private RunPose _runPose;

    /// <summary>
    /// The pose she runs in next: as she aims; else with her arm out once she has fired, for as long as she runs on
    /// without aiming; a run just begun has not fired yet.
    /// </summary>
    private RunPose NextRunPose(bool alreadyRunning) => Aim switch
    {
        Aim.DiagonalUp => RunPose.AimedUp,
        Aim.DiagonalDown => RunPose.AimedDown,
        _ => alreadyRunning && (_runPose == RunPose.Firing || Input.IsHeld(GameAction.Attack)) ? RunPose.Firing : RunPose.Plain,
    };

    /// <summary>
    /// The side her pose is on as the cartridge has it, which is what its enemies read when they ask which way she
    /// faces. It is the way she looks in every pose but a moonwalk's, whose side is the way she walks: walking
    /// backwards to the left she looks right, and to an enemy that hides from her gaze she faces left.
    /// </summary>
    public override Facing PoseFacing => State is MoonwalkingState ? Facing.Opposite() : Facing;

    /// <inheritdoc/>
    protected override void Leaving(PlayerState from, PlayerState to)
    {
        // Knocked back out of a moonwalk she is turned to face the way she walked: the cartridge's moonwalk pose
        // faces that way (PoseFacing), and its knockback takes the pose's side. The knockback itself goes the way the
        // hit sent it.
        if (from is MoonwalkingState && to is KnockedBackState)
            Facing = Facing.Opposite();
    }

    /// <summary>
    /// As the cartridge does, a run about to be taken up in a pose she is not already running in first moves her one
    /// pixel on, the way she was headed: as a run starts, as her running pose changes (her arm coming out or her aim
    /// changing), and on each update she runs on with nothing asked of her. A wall in that pixel stops the run and she
    /// stands against it.
    /// </summary>
    protected override PlayerState Entering(PlayerState from, PlayerState to, bool unasked)
    {
        // A damage boost her input takes her into is lifted as it begins under Redux (LiftInDamageBoost).
        _backflipBegun = to is DamageBoostState && from is not DamageBoostState;

        // Standing up from a crouch, the cartridge's change of pose tests the ground a little below her feet, among the
        // blocks she stands on, as the standing pose: on an elevator's blocks that is a stand at its door, an update
        // before her first move upright makes one. The test is made for a stand-up refused for want of room too.
        if (from is CrouchingState && (to is StandingState or ChangingPostureState { Then: StandingState } || (!unasked && StandUpRefused(to))))
            NoteElevatorStand(new PixelRect(BodyRect.Left, BodyRect.Bottom, BodyRect.Width, 1));

        // A jump from a crouch with her arm level starts lifted off the ground, as the cartridge has it: by the lift,
        // once the taller body of the jump has been fitted. Her arm is as it was before this update's input, as the
        // old pose she jumped from was.
        if (from is CrouchingState && to is JumpingState)
        {
            // The jump's taller body is fitted first, her feet where they were; with no room for it she stays crouched.
            if (!TrySetForm(FormOr(Jumping)))
                return from;

            // Then she is lifted as she is, whatever is above her: a plain change of where she is, which the view
            // follows as it follows a move.
            if (_aimAtUpdateStart == Aim.Forward)
                Position += PixelOffset.FromWhole(0, -Values.CrouchJumpLift);
        }

        // A crouched turn made aiming, up or on a slant, is given up on an update with nothing held: every one of
        // the cartridge's aimed crouched turns, to the left and to the right alike, names the plain crouch facing
        // left as the pose it falls back to. A crouched turn made with her arm level goes on.
        if (unasked && ReferenceEquals(from, to) && from is TurningState { Crouched: true } && Aim != Aim.Forward)
        {
            (Facing, Aim) = (Facing.Left, Aim.Forward);
            return new CrouchingState();
        }

        // A fresh press of the attack on the update a jump's pose is taken up, or changed, hands the shot to the
        // next update's firing.
        if (to is JumpingState handing && Input.WasPressed(GameAction.Attack) && (!ReferenceEquals(from, to) || handing.TookUpStance))
            _shotHanded = true;

        // Every turn out of a moonwalk hands a shot to the next update's firing, whatever is pressed, to leave the way
        // the moonwalk aimed: the way she faced and her aim as this update began, as the moonwalk's pose had them.
        // The turn the jump makes of it fires that shot from heights of its own.
        if (from is MoonwalkingState moonwalk && to is TurningState turn)
        {
            (_shotHanded, _wayHanded) = (true, (Facing, _aimAtUpdateStart));
            _moonwalkJumpTurn = ReferenceEquals(moonwalk.JumpTurn, turn) ? turn : null;
        }

        if (to is JumpingState jump)
        {
            if (ReferenceEquals(from, to))
            {
                // A stance taken up within a jump spends the shine, and the windup starts lifted.
                if (jump.TookUpStance && SpendsShine(jump.Stance))
                    return new ShinesparkState(lifted: true);
            }
            else if (jump.FromGround)
            {
                Aim = FirstJumpAim(from);
                _gatheringJump = jump;
            }
            else if (from is SpinJumpingState or WallJumpingState or DamageBoostState or AirTurningState && SpendsShine(jump.Stance) &&
                CanTakeForm(FormOr(Jumping), aroundMiddle: true))
            {
                // Straightened out of a spin or a wall jump where the taller body fits, let go of a damage boost, or
                // come out of a turn in the air aiming up.
                return new ShinesparkState(lifted: false);
            }
        }

        if (to is not RunningState)
            return to;
        bool alreadyRunning = from is RunningState;

        // A run taken up afresh starts its stride again.
        if (!alreadyRunning && Values.RunStrideUpdates.Length > 0)
            (_strideAt, _strideLeft) = (0, Values.RunStrideUpdates[0] + PictureHold(asChangeBegins: true));

        // A run that goes on with nothing asked of it stays in the pose it has: fire held with no way held brings no
        // arm out, so that fire held with a way afterwards still does, and steps her on for it. A run taken up out of
        // a moonwalk begins in the plain running pose, aiming level, whatever aim is held: the moonwalk's poses give
        // way to that one alone, and the aim held is taken up, with its step, on the update after.
        bool fromMoonwalk = from is MoonwalkingState;
        if (fromMoonwalk)
            Aim = Aim.Forward;
        RunPose pose = fromMoonwalk ? RunPose.Plain : alreadyRunning && unasked ? _runPose : NextRunPose(alreadyRunning);
        bool stepsOn = !alreadyRunning || unasked || pose != _runPose;
        _runPose = pose;
        if (!stepsOn)
            return to;
        Facing headed = from is MoonwalkingState ? Facing.Opposite() : Facing;

        // Stopped by a wall or by something solid, the run does not begin: she is left in the wall-stop pose, aiming
        // as she was. The step is a move of her own across, made after the update's move by the body that move left
        // her: sloped ground ahead of it takes its share of the pixel, as of any move, and her body being a weapon
        // breaks what it can ahead of it. It is not put on a slope's surface afterwards, as the cartridge's is not.
        PixelPosition stood = Position;
        MoveResult step = MoveBodyAcross(OverSlopes(headed.Toward(Pixels.FromWhole(1))), BodyMoves with { Slopes = SlopeTreatment.IgnoreMiddleHeld }, clearsWay: true);
        if (!step.Blocked)
            return to;

        // Something solid found ahead, an enemy frozen or solid, stops the run without moving her across at all: the
        // cartridge only feels for it. What lying exactly against it does to her place down stays done. Terrain's
        // stop leaves her brought up against it.
        if (!step.BlockedByTerrain)
            Position = Position with { X = stood.X };
        return from is WallStoppedState ? from : new WallStoppedState();
    }

    /// <summary>
    /// The aim of the first pose of a jump from the ground, as the cartridge chooses it on the press: from standing,
    /// up with up held, else diagonally up with the angle-up action held, else diagonally down with the angle-down
    /// action held, else level; from anything else, level.
    /// </summary>
    private Aim FirstJumpAim(PlayerState from)
    {
        if (from is not StandingState)
            return Aim.Forward;
        return Input.IsHeld(GameAction.Up) ? Aim.Up
            : Input.IsHeld(Actions.AngleUp) ? Aim.DiagonalUp
            : Input.IsHeld(Actions.AngleDown) ? Aim.DiagonalDown
            : Aim.Forward;
    }

    /// <summary>A wall she runs into leaves her in the wall-stop pose, whose input is asked in its own order.</summary>
    protected internal override PlayerState StoppedByWall() => new WallStoppedState();

    /// <summary>She has run into a wall once she moves in the wall-stop pose: from the update after the wall stopped her.</summary>
    public override bool MovedAgainstWall => MovedAs is WallStoppedState;

    /// <summary>
    /// Whether taking up <paramref name="stance"/> in a jump spends a stored shine on a shinespark: aiming level with
    /// her arm at rest, aiming up, or aiming diagonally up.
    /// </summary>
    private bool SpendsShine(AirStance stance) =>
        ReadsAsHoldingShine && (stance.Aim is Aim.Up or Aim.DiagonalUp || stance == new AirStance(Aim.Forward));

    /// <summary>
    /// The jump a gathering gives way to spends a stored shine as it is taken up, and the windup starts lifted. It is
    /// the stance she is then taking up that says so, as the cartridge's change of pose does: a gathering that the
    /// way ahead cut short gives way to a jump steered ahead, which spends none.
    /// </summary>
    protected override PlayerState? JumpGathered(JumpingState jump)
    {
        _gatheringJump = null;
        return SpendsShine(jump.StanceAsked) ? new ShinesparkState(lifted: true) : null;
    }

    /// <summary>Selects one of the things she can select; given nothing, the beam alone.</summary>
    /// <exception cref="ArgumentException">She cannot select it now.</exception>
    public void Select(string item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Length > 0 && !CanSelect(item))
            throw new ArgumentException($"Samus cannot select \"{item}\" now.", nameof(item));
        Selected = item;
    }

    /// <summary>Selects the beam alone.</summary>
    public void SelectBeam()
    {
        Selected = "";
        _autoCancel = false;
    }

    /// <summary>
    /// Takes one of a count that holds any, as Mother Brain's beam drains her: one run below nought, as a crystal flash
    /// can leave it, is emptied. Emptying a count puts that item away where it is chosen, and forgets the item chosen
    /// with cancel held whatever it is, as the cartridge's drain does as it takes the last.
    /// </summary>
    public void LoseOneToDrain(string amount)
    {
        int left = Inventory.Amount(amount);
        if (left == 0)
            return;
        Inventory.Lose(amount, 1);
        if (left >= 2)
            return;
        if (Selected == amount)
            SelectBeam();
        _autoCancel = false;
    }

    /// <summary>Stores a shine, as crouching at full boost does.</summary>
    public void StoreShine()
    {
        _shine = Countdown.Of(Values.StoredShineUpdates);
        _crystalFlashColouring = CrystalFlashColouring.None;
        _shineGlowPlace = 0;

        // The stored shine's time takes the place of whatever stood of a spark's glow.
        (_sparkGlow, _sparkGlowCounts) = (Countdown.Over, false);
    }

    /// <summary>
    /// Counts the stored shine's time down, once an update, and asks for its sound a while after it is stored. As on
    /// the cartridge, neither is done while a drained Samus glows, nor on the update a charged shot's or a hyper
    /// shot's glow ends and her suit is shown again.
    /// </summary>
    private void CountStoredShine()
    {
        if (!_shine.IsRunning)
            return;
        if (State is DrainedState { Glows: true } || _shotGlow is { EndsOnNextStep: true })
            return;
        if (_shine.Remaining == Values.StoredShineUpdates - Values.StoredShineSoundUpdates)
            Room.Session.Sounds.Request(Sounds.StoredShine, channel: "samus", priority: SoundPriority.High);
        _shine = _shine.Stepped();
    }

    /// <summary>
    /// The count of the updates of a hurt: none while she is not hurt. A knockback starts it at one, and so does energy
    /// found lost after she is shown while there is none; a flying shinespark holds it, and its windup and its crash
    /// end it.
    /// </summary>
    private int _hurt;

    /// <summary>A flying shinespark holds a hurt at its own count: none is heard while it flies, nor colours her.</summary>
    public void HoldHurtForSpark() => _hurt = Values.SparkHurtCount;

    /// <summary>A shinespark's windup and its crash end a hurt.</summary>
    public void EndHurt() => _hurt = 0;

    /// <summary>
    /// Counts a hurt on, once an update, just before her colours are chosen, and says the count it stood at, which her
    /// colours read for its flash (none with no hurt): on its count of the sound she is heard to be hurt; the count it
    /// reaches for recovery asks again for the sound the hurt cut short; and it ends on reaching its last. While a
    /// suit is being put on it is not counted, as nothing but the suit colours her.
    /// </summary>
    private int CountHurt()
    {
        if (_hurt == 0 || State is CollectingSuitState)
            return 0;
        int before = _hurt;

        // Pinned in a beam, thrown back, her hurt is not heard: it is still counted and colours her. Nor is it heard
        // while a scene shows her, as the opening's flashbacks do.
        if (before == Values.HurtSoundCount && !IsShownByScene && State is not DrainedState { Posed: DrainedState.Pose.Pinned })
            Room.Session.Sounds.Request(Sounds.SamusHurt, channel: "samus");
        int after = ++_hurt;
        if (after == Values.HurtRecoveryCount)
            RecoverSoundAfterHurt();
        if (after >= Values.HurtEndCount)
            _hurt = 0;
        return before;
    }

    /// <summary>
    /// Asks again, at the priority that gives way late, for the sound a hurt cut short: her spin's while she spins, or
    /// else arms the charge's sound to be asked for again where a charge has begun to sound and the attack is held;
    /// with her grapple beam out, the grapple's own sound and nothing else. A wall jump asks for neither: which of the
    /// spin's sounds is its own is not kept.
    /// </summary>
    private void RecoverSoundAfterHurt()
    {
        if (Grapple is { IsOut: true })
        {
            Room.Session.Sounds.Request(Sounds.GrappleLatch, channel: "weapons", priority: SoundPriority.High);
            return;
        }

        if (SpinSound is { } spinSound)
            Room.Session.Sounds.Request(spinSound, channel: "samus", priority: SoundPriority.High);
        else if (ChargeIsSounding && Input.IsHeld(GameAction.Attack))
            _chargingSoundArmed = true;
    }

    /// <summary>
    /// Ends the stored shine, and with it any crystal flash's colouring that read as one: used up by a shinespark or a
    /// crystal flash, or ended as the X-ray's colouring of her takes their place.
    /// </summary>
    public void SpendShine() => (_shine, _crystalFlashColouring) = (Countdown.Over, CrystalFlashColouring.None);

    /// <summary>Whether the spring ball was switched on in the last update she played: what a pause's end compares with.</summary>
    private bool _springBallWasOn;

    /// <summary>Brings her straight to full boost, as a shinespark does.</summary>
    public void BoostFully() => _boostStage = FullBoostStage;

    /// <summary>Ends her boost.</summary>
    public void EndBoost() => _boostStage = -1;

    /// <summary>
    /// What follows, as a pause ends, from what was switched on or off on its pages. Her beams show the colours of
    /// those now switched on. With the speed booster switched on, a run that has its momentum and no boost begun
    /// begins one; with it switched off her boost and her run's momentum end and her echoes are gone at once. With
    /// the spring ball switched either way, the ball is taken to be on the ground where it is.
    /// </summary>
    public void ReconcileAfterPause()
    {
        ShowBeamColours();

        // The spring ball switched on or off puts the ball in its pose of the ground where it is, in the air too,
        // with its speed left as it was: so a ball in the air may then jump as from the ground.
        if (State is CrawlingState ball && Inventory.IsOn(Equipment.SpringBall) != _springBallWasOn)
            ball.TakeAsOnGround();
        if (Inventory.IsOn(Equipment.SpeedBooster))
        {
            if (HasMomentum && _boostStage < 0)
                OnMomentumBegan();
            return;
        }

        // Her run's speed stays until her next move looks at it, as the cartridge's does.
        EndBoost();
        EndMomentum();
        Visual?.ClearEchoes();
    }

    /// <inheritdoc/>
    protected override void BeforeMoving()
    {
        // Her shots have been fired: the record of her moves that they inherit from starts over before she moves. Not
        // while her reserves refill her or she is dying: the cartridge clears it only where it handles her firing,
        // which it does not then (it does under the X-ray scope), so what her last moves recorded is still there for
        // the first shot afterwards.
        if (State is not (RefillingFromReservesState or DyingState))
            _shotInheritance.Clear();

        // Each update's movement says anew which of her body's powers are at work; they stay so for what touches her
        // afterwards, the enemies of the next update among it. The speed booster's breaks the blocks in her way for
        // as long as she is boosting, whatever her movement: the cartridge's blocks go by the boost's count.
        foreach (BodyPower power in BodyPowers)
            (power.IsActive, power.ClearsWay) = (false, false);
        if (IsBoosting && State is not ShinesparkState && Power(HitKinds.SpeedBoost) is { } boost)
            boost.ClearsWay = true;
        StrikeInWallJump();
    }

    /// <summary>
    /// The speed booster's power makes her body an attack on what touches it on an update whose movement steps her
    /// dash, from the update after she reaches full boost: running, in the air, turning, as a ball on the ground.
    /// Movement that steps no dash, a change of posture, standing, a crouch, a knockback, leaves her body no attack
    /// though the boost's count stands at full: the cartridge's enemies go by what her last movement left.
    /// </summary>
    protected override void OnDashStepped()
    {
        if (IsBoosting && Power(HitKinds.SpeedBoost) is { } boost)
            boost.IsActive = true;
    }

    /// <inheritdoc/>
    protected override void BeforeState()
    {
        // The tester's assists keep her ammunition from being found at none within her update.
        Assists.TesterAssists.Of(Room.Session).LendAmmo(Room.Session);

        // The scope's beam takes its step before anything of her input: whoever has hold of her, it goes on.
        Xray?.StepBeam(this);
        _springBallWasOn = Inventory.IsOn(Equipment.SpringBall);
        _bombsHeldOff = _bombsHeldOff.Stepped();
        // A shot handed over by the last update's change of pose is this update's to fire, or is lost.
        (_shotHandedNow, _shotHanded) = (_shotHanded, false);
        (_wayHandedNow, _wayHanded) = (_wayHanded, null);
        // The free aim's angle is turned before she attacks, so a shot leaves along the aim of its own update; her body
        // follows it only as her state reads her aim (AimFromInput), so an update that reads none leaves her as she is.
        _aimedFreely = TurnFreely();
        StartCrystalFlashIfOffered();

        // A windup going on beneath her pose is hers only while her own input poses her: put out of her own control, as
        // the scope and a knockback put her, or thrown by a bomb, she is moved as those move her, as the cartridge's
        // movement of theirs takes the windup's place.
        if (MovedInsteadBy is WindupBeneathAPose && (!State.InControl || State is BombJumpingState))
            MovedInsteadBy = null;
        _ranFromStart = State is RunningState;
        _rolledFromStart = Rules.SpringBallRollsAsRun && State is CrawlingState { IsAirborne: false } && Inventory.IsOn(Equipment.SpringBall);
        _lowFromStart = Form is Crouching or Crawling;
        _spunAtStart = State is SpinJumpingState or WallJumpingState;
        _aimAtUpdateStart = Aim;
        ChooseItem();

        // The suits she owns as her turn begins are what an item collected this update is told from. A beam that
        // became hers otherwise than by an item, as the hyper beam does, shows its colours now.
        (_woreVaria, _woreGravity) = (Inventory.Owns(Equipment.VariaSuit), Inventory.Owns(Equipment.GravitySuit));
        ShowNewBeamColours();
    }

    /// <summary>Whether an item collected this update gave her a suit, which is put on as the item's message closes.</summary>
    private bool _suitToPutOn;

    /// <summary>
    /// The suit that is hers but is not seen on her yet: one just collected, from the item's touch until the light
    /// that puts it on shows it. Empty when every suit she wears is seen.
    /// </summary>
    private string _suitUnseen = "";

    /// <summary>The suit being put on is seen on her from now, as its light shows it.</summary>
    public void ShowSuitPutOn() => _suitUnseen = "";

    /// <summary>The suit that is hers but not yet seen on her, by its equipment's name; empty when none is.</summary>
    public string SuitBeingPutOn => _suitUnseen;

    /// <summary>Shows the colours of the beams she has switched on, if she owns a beam she did not when this last looked.</summary>
    private void ShowNewBeamColours()
    {
        int beams = BeamsOwned;
        if (beams > _beamsOwned)
            ShowBeamColours();
        _beamsOwned = beams;
    }

    /// <inheritdoc/>
    public override void OnItemCollected()
    {
        // A suit clears the beam's charge as it becomes hers, before its message; a beam's colours show as its
        // message opens.
        bool varia = Inventory.Owns(Equipment.VariaSuit), gravity = Inventory.Owns(Equipment.GravitySuit);
        if ((varia && !_woreVaria) || (gravity && !_woreGravity))
        {
            ForgetCharge();
            _suitToPutOn = true;
            _suitUnseen = gravity && !_woreGravity ? Equipment.GravitySuit : Equipment.VariaSuit;
        }

        (_woreVaria, _woreGravity) = (varia, gravity);
        ShowNewBeamColours();
    }

    /// <inheritdoc/>
    public override void OnItemPickupEnded()
    {
        if (!_suitToPutOn)
            return;
        _suitToPutOn = false;

        // A suit that has just become hers holds her while it is put on, from the update its message closes. Putting
        // it on ends an elevator's ride and disarms its door. A crystal flash she is in, or a spark's windup, is held
        // off beneath it, and goes on as the suit is on, as the cartridge's suit leaves their movement in place.
        ElevatorJourney.Of(Room.Session).End();
        if (State is CrystalFlashState or ShinesparkState { IsWindingUp: true })
            CoverWith(new CollectingSuitState());
        else
            ChangeState(new CollectingSuitState());
    }

    /// <inheritdoc/>
    protected override PlayerState? ChooseState(PlayerState current)
    {
        GameInput input = Input;

        // Crouched or stopped by a wall while her scope holds time still about her own control (X-Mode), her input is
        // the scope's turn alone, as the cartridge's frozen time gives those poses' input to the scope's turning
        // ($91:FCAF) and not to their lists: the way behind her held turns her in the scope, under its beam, and
        // nothing else is answered, so a crouch is locked.
        if (current is CrouchingState or WallStoppedState && Xray is { HoldsTime: true })
            return input.IsHeld(Facing == Facing.Right ? GameAction.Left : GameAction.Right) ? XrayState.UnderItsOpenBeam() : current;

        switch (current)
        {
            case StandingState or RunningState or CrouchingState:
                if (QuickMorphAsked(current, input) || MorphAsked(input))
                    return TakeLowForm();

                // Redux's backflip: crouched aiming up, the run and the jump held carry her off backward in a damage
                // boost, once nothing pressed afresh has turned, raised or curled her (pose 85, #4291).
                if (Rules.Backflip && current is CrouchingState && Aim == Aim.Up && input.IsHeld(Actions.Run) && input.IsHeld(GameAction.Jump) &&
                    !input.WasPressed(GameAction.Up) && !input.WasPressed(GameAction.Down) && !input.WasPressed(Facing == Facing.Right ? GameAction.Left : GameAction.Right))
                    return new DamageBoostState(Facing.Opposite(), knockbackLeft: 0);
                if (JumpPressed)
                {
                    // A jump from a run is a spin; from standing or a crouch it is a plain jump, whatever is held. A
                    // press of down in the same update crouches her instead.
                    if (current is RunningState && !(Values.CanCrouch && Values.CrouchWhileRunning && input.WasPressed(GameAction.Down)))
                        return new SpinJumpingState();
                    return null;
                }

                // On the update her landing's own end falls, that end outranks what the input asks of her stance: the
                // moonwalk and the aim straight up wait an update, as a run and a turn do. A press of down crouches her
                // before the moonwalk is tried, as the cartridge's list has it: the standing state crouches her.
                bool crouchAsked = Values.CanCrouch && input.WasPressed(GameAction.Down);
                if (current is StandingState { LandingEndsNow: false } && !crouchAsked && PlayerSettings.Moonwalk.In(Room.Session.Settings) &&
                    input.IsHeld(GameAction.Attack) && Intent != 0 && Intent > 0 != (Facing == Facing.Right))
                {
                    // The moonwalk is taken up aiming as asked, angle-down tested first whichever way she faces.
                    Aim = MoonwalkingState.AimOf(this, angleDownFirst: true);
                    return new MoonwalkingState();
                }

                // Standing with both angle actions held she aims straight up, and a direction the way she faces does not
                // start a run; a press of down still crouches her first.
                if (current is StandingState { LandingEndsNow: false } && !crouchAsked && input.IsHeld(Actions.AngleUp) && input.IsHeld(Actions.AngleDown) &&
                    Intent != 0 && Intent > 0 == (Facing == Facing.Right))
                {
                    AimFromInput();
                    return current;
                }

                // Crouched with both angle actions held she goes on aiming straight up, and the way she faces held does
                // not stand her up: the cartridge's list for the crouch tries the two angle actions together before
                // it tries a direction with either. What is pressed afresh is tried first, as the crouch tries it: up,
                // the way behind her, and down.
                if (current is CrouchingState && input.IsHeld(Actions.AngleUp) && input.IsHeld(Actions.AngleDown) &&
                    Intent != 0 && Intent > 0 == (Facing == Facing.Right) && !input.WasPressed(GameAction.Up) && !input.WasPressed(GameAction.Down) &&
                    !input.WasPressed(Facing == Facing.Right ? GameAction.Left : GameAction.Right))
                {
                    AimFromInput();
                    return current;
                }

                if (ScopeStarts(input))
                    return TakeUpScope();
                if (Selected == Equipment.GrappleBeam && GrappleAsked(input) && Grapple is { } grapple)
                    grapple.Fire(this);

                // Settling from a landing she keeps the aim she came down in while nothing is asked of her that the
                // landing answers: the standing state, asked, would lower it.
                return KeepsLandingAim(current) ? current : null;

            case WallStoppedState:
                if (QuickMorphAsked(current, input) || MorphAsked(input))
                    return TakeLowForm();

                // Stopped against a wall she may still look through the scope or fire the grapple.
                if (ScopeStarts(input))
                    return TakeUpScope();
                if (Selected == Equipment.GrappleBeam && GrappleAsked(input) && Grapple is { } againstWall)
                    againstWall.Fire(this);
                return null;

            case TurningState { Crouched: false } turn:
                // A turn holding a shot handed out of a moonwalk takes a fresh press of the attack, with the grapple
                // beam selected, as a firing of it, which the turn's pose, aiming nowhere, gives up at once.
                if (HandedWay is not null && Selected == Equipment.GrappleBeam && input.WasPressed(GameAction.Attack) && Grapple is { } fromTurn)
                    fromTurn.FireAimingNowhere(this);

                // A turn becomes a spin jump while the jump and the way she now faces are held; a turn begun aiming
                // needs the jump pressed afresh. One that takes no jump, begun aiming diagonally up, becomes no spin.
                if (!turn.TakesJump)
                    return null;
                bool towardFacing = Intent != 0 && Intent > 0 == (Facing == Facing.Right);
                bool jumps = Aim == Aim.Forward ? input.IsHeld(GameAction.Jump) : JumpPressed;
                return towardFacing && jumps ? new SpinJumpingState() : null;

            case WallJumpingState:
                // The first of these that holds, as the cartridge has it: a press of down curls her up; the direction
                // behind her turns the wall jump into a spin that way; the angle-up action makes it a jump aiming
                // diagonally up, the angle-down action one aiming diagonally down, the attack one with her arm held
                // out level; the jump held keeps it; anything else lets it go into a spin.
                if (input.WasPressed(GameAction.Down) && MayCrawl)
                    return TakeLowForm();
                if (input.IsHeld(Facing == Facing.Right ? GameAction.Left : GameAction.Right))
                    return new SpinJumpingState(SpinJumpingState.Start.Turning);
                if (input.IsHeld(Actions.AngleUp))
                    return new JumpingState(new AirStance(Aim.DiagonalUp));
                if (input.IsHeld(Actions.AngleDown))
                    return new JumpingState(new AirStance(Aim.DiagonalDown));
                if (input.IsHeld(GameAction.Attack))
                    return new JumpingState(new AirStance(Aim.Forward, AirArm.Out));
                return input.IsHeld(GameAction.Jump) ? current : new SpinJumpingState(SpinJumpingState.Start.AfterWallJump);

            case JumpingState { GatheringListens: true } when Facing == Facing.Left && input.IsHeld(GameAction.Right) && !Rules.JumpGathersUnheard:
                // The cartridge's left-facing list for a jump's first pose alone turns her on Right held without the
                // jump too; the right-facing one has no such rule for Left.
                return new AirTurningState(fromJump: true);

            case JumpingState or FallingState or SpinJumpingState:
                // Redux's respin: a fresh press of jump in any fall, or in a jump aiming level, spins her on the path
                // she was on, before anything else her input asks ($91:FC99, #4291).
                if (Rules.Respin && JumpPressed && (current is FallingState || (current is JumpingState && Aim == Aim.Forward)))
                    return new SpinJumpingState(SpinJumpingState.Start.Respin);
                if (QuickMorphAsked(current, input) || MorphAsked(input))
                    return TakeLowForm();

                // Down pressed again while she aims straight down curls her into the ball in the air: her aim here
                // is the one the last update left her with, for she aims once her state is chosen.
                if (input.WasPressed(GameAction.Down) && Aim == Aim.Down && MayCrawl)
                    return TakeLowForm();

                // VARIA's respin (#3028): a fresh press of jump in a plain jump or a fall spins her, unless she aims
                // down with down held, which keeps the aim.
                if (current is not SpinJumpingState && JumpPressed && !(Aim == Aim.Down && input.IsHeld(GameAction.Down)) &&
                    Rules.JumpPressSpins == true)
                    return new SpinJumpingState(SpinJumpingState.Start.Respin);
                // A spin jump fires no line: the press turns it into an aimed jump, and the line fires on the next
                // update, from the jump's pose, as the cartridge's spin, out of reach of the line, does.
                if (current is not SpinJumpingState && Selected == Equipment.GrappleBeam && GrappleAsked(input) && Grapple is { } inAir)
                    inAir.Fire(this);
                return null;

            case GrappleReleasedState:
                // A line fired out of the flight a swing let her go into ends the flight there: she is in an
                // ordinary jump from this update and moves as one, as the cartridge hands her movement back to her
                // pose as the line is fired.
                if (Selected == Equipment.GrappleBeam && GrappleAsked(input) && Grapple is { } fromFlight)
                {
                    fromFlight.Fire(this);

                    // The jump's body is hers outright, as the flight would have given it her: the jump fits nothing.
                    TakeFormOutright(FormOr(Jumping), atOnce: true);
                    return new JumpingState(keepsSpeed: true, keepsSteering: true);
                }

                return null;

            case KnockedBackState:
                // Holding the jump and the direction behind her in a knockback carries her off that way in a damage
                // boost. The ball is never in this state: it is thrown as it is, and has no boost. Locked from her
                // input, as a bomb's throw the knockback cut short leaves her, she is not asked for it.
                bool behind = input.IsHeld(Facing == Facing.Right ? GameAction.Left : GameAction.Right);
                // The throw she leaves still has this update of its own to run.
                if (behind && input.IsHeld(GameAction.Jump) && !IsInputLockedFromState)
                    return new DamageBoostState(Facing.Opposite(), Math.Max(0, (Thrown?.UpdatesLeft ?? 0) - 1));
                return null;

            default:
                return null;
        }
    }

    /// <summary>
    /// Whether she keeps, on this update, the aim she landed in: she is settling from a landing she came down aiming up
    /// or diagonally in, and nothing is held that the landing's pose answers (no direction, no aim, no fresh jump and
    /// no fresh press of down; the attack alone is nothing to it), as the cartridge's aimed landings keep their aim
    /// until they end in the aimed stand. On the update the landing's own end falls the standing state asks nothing of
    /// her aim itself.
    /// </summary>
    private bool KeepsLandingAim(PlayerState current)
    {
        if (current is not StandingState { IsSettling: true, LandingEndsNow: false } || Aim is not (Aim.Up or Aim.DiagonalUp or Aim.DiagonalDown))
            return false;
        GameInput input = Input;
        return Intent == 0 && !JumpPressed && !input.WasPressed(GameAction.Down) &&
            !input.IsHeld(GameAction.Up) && !input.IsHeld(Actions.AngleUp) && !input.IsHeld(Actions.AngleDown);
    }

    /// <summary>Her grapple beam, when her scene gives her one.</summary>
    public SamusGrapple? Grapple => Parts.Grapple;

    /// <summary>The flare at the end of her arm cannon while she holds a charge.</summary>
    public SamusFlare? Flare => Parts.Flare;

    /// <summary>Her X-ray scope, when her scene gives her one.</summary>
    public SamusXray? Xray => Parts.Xray;

    /// <summary>The light that puts a suit on her as she collects it, which her scene must give her: it says how long collecting one lasts.</summary>
    public SamusSuitLight SuitLight => Parts.SuitLight ?? throw new InvalidOperationException("Samus's scene gives her no SuitLight.");

    /// <summary>How she is drawn, when her scene gives her a picture.</summary>
    private SamusVisual? Visual => Parts.Visual;

    /// <summary>
    /// Her parts, as her scene gives them: found by name the first time any is asked for, and kept, as they never change.
    /// Each was found by its name every time it was asked for, several times an update, a Godot path made from the name
    /// each time (#4439).
    /// </summary>
    private SceneParts Parts => _parts ??= new SceneParts(
        GetNodeOrNull<SamusGrapple>("Grapple"), GetNodeOrNull<SamusFlare>("Flare"), GetNodeOrNull<SamusXray>("Xray"),
        GetNodeOrNull<SamusSuitLight>("SuitLight"), GetNodeOrNull<SamusVisual>("Visual"));

    private SceneParts? _parts;

    /// <summary>The parts her scene gives her, each null where it gives none.</summary>
    private sealed record SceneParts(SamusGrapple? Grapple, SamusFlare? Flare, SamusXray? Xray, SamusSuitLight? SuitLight, SamusVisual? Visual);

    /// <summary>The wait between her shots that the X-ray scope holds her weapons at, on every update its time stands still.</summary>
    private const int ScopeShotWait = 32;

    /// <summary>
    /// The wait between her shots counts down whatever she is doing, as the cartridge counts it before it asks what
    /// her movement lets her weapons do. It stands where the cartridge does nothing of her weapons at all: facing
    /// out of the screen, through the refill from her reserves and through her death. Under the X-ray scope it is
    /// put back to a wait of its own on every update, so the first shot after the scope waits that out.
    /// </summary>
    protected override void WaitToAttack()
    {
        // Her grapple's line is played first, before anything of her weapons and before the enemies act.
        Grapple?.StepBeforeEnemies(this);
        if (State is RefillingFromReservesState or DyingState)
            return;
        if (State is XrayState)
        {
            Weapons.SetWait(ScopeShotWait);
            return;
        }

        if (!SamusLooks.FacesOut(this))
            base.WaitToAttack();
    }

    /// <inheritdoc/>
    protected override void Attack(GameInput input)
    {
        // Her grapple's line is played first, before her weapons fire and before the enemies act. A line that takes
        // hold there puts her in her swing at once, and she fires nothing on that update: her weapons only wait.
        PlayerState before = State;
        Grapple?.StepBeforeEnemies(this);
        if (!ReferenceEquals(State, before))
        {
            WaitToAttack();
            return;
        }

        string weapon = WeaponInHand();

        // A turn out of a moonwalk fires only the beam handed to it: the cartridge's turning pose has no aim of its own
        // for a missile or for the hyper beam, which take no handed shot, so it launches neither and waits as a turn
        // does otherwise.
        if (HandedWay is not null && (weapon != Arsenal.Beam || Inventory.IsOn(Equipment.HyperBeam)))
        {
            WaitToAttack();
            return;
        }

        // A full charge is remembered for as long as the button stays down, even into the morph ball.
        bool held = input.IsHeld(GameAction.Attack);
        bool beamCharged = Weapons.Selected is { Name: Arsenal.Beam, ChargeUpdates: > 0 } selectedBeam && ChargeReaches(selectedBeam.ChargeUpdates);
        if (!held)
            (_spreadCharged, _spreadHeld) = (false, 0);
        else if (beamCharged)
            _spreadCharged = true;

        // A beam charge carried into the morph ball stays there until the ball uses it up.
        _ballCharge = Form == Crawling && (_ballCharge || (Weapons.Selected?.Name == Arsenal.Beam && ChargeReaches(1)));

        // A handed shot lets the charge go before a special attack is tried, as the cartridge's beam input has it.
        if (!_shotHandedNow && weapon == Arsenal.Beam && held && Weapons.Selected?.Name == Arsenal.Beam && Weapons.ChargedFor >= Values.SpecialAttackUpdates &&
            Selected == Amounts.PowerBombs)
        {
            if (SpecialAttackBeam() is { } special)
            {
                LetLooseSpecialAttack(special);
                return;
            }

            // With no attack for her beams nothing is spent, but a try with none left chooses the beam alone, as the
            // cartridge's dispatch does whatever her beams.
            if (Inventory.Amount(Amounts.PowerBombs) == 0)
                SelectBeam();
        }

        // A spread is thrown only with no bomb of hers out, a Power Bomb as much as a bomb, as the cartridge's one count
        // of her bombs holds both.
        if (weapon == Arsenal.Bomb && _spreadCharged && Inventory.IsOn(Equipment.Bombs) && Weapons.PlacesHeld(Weapons.Named(Arsenal.Bomb).Pool) == 0)
        {
            // Holding down winds the throw up higher, for a while; otherwise the five bombs go at once.
            Weapons.StepCooldown();
            if (input.IsHeld(GameAction.Down) && _spreadHeld < Values.BombSpreadWindUpUpdates)
            {
                _spreadHeld++;
                return;
            }

            ThrowBombSpread();
            return;
        }

        if (BallUsesUpCharge(held))
        {
            ForgetCharge();
            Room.Session.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.High);
        }

        // With the grapple beam chosen, the X-ray scope with the run held, or in a spin or a wall jump, the beam's own
        // input does not run, so its charge stands as it is, as the cartridge has it.
        if (weapon.Length == 0)
        {
            Weapons.StepCooldown();
            return;
        }

        if (Weapons.All.All(owned => owned.Name != weapon))
        {
            // With no such weapon nothing fires. A charge carried into the ball stands, as the ball's own rules left it.
            Weapons.StepCooldown();
            if (!_ballCharge)
                Weapons.DropCharge();
            return;
        }

        Weapons.Select(weapon);
        Engine.Actors.Projectile[] liveBefore = [.. Weapons.LiveOf(weapon)];
        int chosenBefore = Amounts.All.Contains(Selected) ? Inventory.Amount(Selected) : 0;
        bool fullyCharged = Weapons.IsCharged;
        if (_shotHandedNow && weapon == Arsenal.Beam && Weapons.Selected is { } beam && beam.Charges(Inventory))
        {
            // A handed shot makes a beam that charges let its charge go at once, before the hold is asked about: a
            // full charge as a charged shot, anything less as a plain one, if the wait and the places allow one at
            // all. The charge starts over either way.
            // The attack still held remembers no full charge after it, for the ball's spread of bombs.
            bool full = Weapons.IsCharged;
            Weapons.StepCooldown();
            Weapons.DropCharge();
            (_spreadCharged, _spreadHeld) = (false, 0);
            Weapons.Fire(this, beam, full);
        }
        else
        {
            base.Attack(input);
        }

        bool fired = Weapons.LiveOf(weapon).Count > liveBefore.Length;

        // A shot is shown in her colours where they change its pictures, and so is what it leaves as it ends, its
        // effect and its burst: the opening's flashbacks show her missiles and their blasts in the opening's colours.
        if (fired)
        {
            foreach (Engine.Actors.Projectile shot in Weapons.LiveOf(weapon).Except(liveBefore))
            {
                Colours.ShowOnNew(shot);
                shot.LeftOnEnding += left =>
                {
                    if (left is Engine.Ui.IRecoloured hers)
                        Colours.ShowOnNew(hers);
                };
            }
        }

        if (fired && weapon == Arsenal.Beam)
        {
            // A beam fired takes back the asking again of a charge's sound.
            _chargingSoundArmed = false;

            // A hyper shot starts the hyper beam's glow of her suit, and a charged shot its flash. A hyper shot also
            // takes the place of whatever charge she held with its own count, which reads as past every charge until
            // her flare has counted back.
            if (Inventory.IsOn(Equipment.HyperBeam))
            {
                BeginShotGlow("hyper_shot_glow", rainbow: true);
                ForgetCharge();
                _hyperShotCounts = true;
                (Flare ?? throw new InvalidOperationException("A hyper shot's count is kept by her flare, and she has none.")).CountBackFromLast();
            }
            else if (fullyCharged)
                BeginShotGlow("charged_shot_flash", rainbow: false);
        }

        // The charge begins to sound a little way into it, on the weapons' channel, so that the shot's own sound
        // takes its place. A charge let go that fires nothing is hushed, as the cartridge hushes a release that makes
        // no shot; a charge that ends any other way, another weapon chosen or Samus caught, is not, and whatever her
        // sounds then play sounds on (the scream of Mother Brain drained by the Metroid among them).
        if (weapon == Arsenal.Beam && Weapons.ChargedFor == Values.ChargeSoundUpdates)
        {
            Room.Session.Sounds.Request(Sounds.Charging, channel: "weapons", priority: SoundPriority.High);
            _chargeSounds = true;
        }
        else if (_chargeSounds && Weapons.ChargedFor < Values.ChargeSoundUpdates)
        {
            if (!fired && weapon == Arsenal.Beam && (!held || _shotHandedNow))
                Room.Session.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.Essential);
            _chargeSounds = false;
        }
        // An item used puts itself away where it was chosen with cancel held, or where that was the last of it, as
        // the cartridge's missile and Power Bomb routines do as they fire, a shot that ends at once as much as one
        // that flies. Besides these only Mother Brain's drain puts it away (LoseOneToDrain): what a crystal flash
        // drains leaves it chosen, as the cartridge's does.
        bool usedUp = Amounts.All.Contains(Selected) && Inventory.Amount(Selected) == 0 && chosenBefore > 0;
        if (fired && _autoCancel && weapon != Arsenal.Beam || usedUp)
            SelectBeam();
    }

    /// <summary>
    /// The beam whose special attack she can let loose: she must carry just one of the wave, ice, spazer and plasma
    /// beams. Null when she carries none of them or more than one.
    /// </summary>
    private string? SpecialAttackBeam()
    {
        string[] carried = [.. new[] { Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam }.Where(Inventory.IsOn)];
        return carried.Length == 1 && SpecialAttackShots.ContainsKey(carried[0]) ? carried[0] : null;
    }

    /// <summary>
    /// Spends a power bomb on a special attack, as the cartridge spends it before the attack is tried, and puts the
    /// attack's lights out: the charge is forgotten when they go. With none to spend the attack is had for nothing, as
    /// the cartridge's count stops at nought; with none left the beam is chosen alone, whether or not the lights went.
    /// </summary>
    private void LetLooseSpecialAttack(string beam)
    {
        Inventory.Spend(Amounts.PowerBombs, 1);
        if (PutOutSpecialAttack(beam))
            ForgetCharge();
        if (Inventory.Amount(Amounts.PowerBombs) == 0)
            SelectBeam();
    }

    /// <summary>
    /// The special attack of <paramref name="beam"/> puts its four lights out about her, each taking the place of its
    /// part among her shots: an attack with a trailing pair lets its last two loose as that shot. It sets her wait to
    /// that of her beams' charged shot and sounds. False, and nothing put out, where its kind is refused while a light
    /// of its own holds the first place (<see cref="SpecialAttack.RefusedBy"/>).
    /// </summary>
    public bool PutOutSpecialAttack(string beam)
    {
        ShotType shot = ShotType.Read(Room.Content, SpecialAttackShots[beam]);
        ShotType trailing = SpecialAttackTrailShots.TryGetValue(beam, out string? trail) ? ShotType.Read(Room.Content, trail) : shot;
        var lights = new SpecialAttack[4];
        for (int part = 0; part < lights.Length; part++)
        {
            lights[part] = (part < 2 ? shot : trailing).Launch(Position, PixelVelocity.Zero, HitSide.Player, this, this) as SpecialAttack
                ?? throw new InvalidOperationException($"The special attack of \"{beam}\" has a shot that is not a special attack's.");
        }

        // The lights hold places among her shots alone: one holding the first is the light at the first of them.
        SpecialAttack? first = Room.Projectiles.OfType<SpecialAttack>().FirstOrDefault(light => !Room.IsLeaving(light) && Weapons.PlaceOf(light) == 0);
        if (lights[0].RefusedBy(first))
        {
            foreach (SpecialAttack unused in lights)
                unused.Free();
            return false;
        }

        for (int part = 0; part < lights.Length; part++)
        {
            lights[part].Begin(part, Facing == Facing.Right, lights);

            // The leading pair become the trailing pair's shot as they start to fall, as the cartridge's do.
            if (part < 2 && !ReferenceEquals(trailing, shot))
                lights[part].FallsAs = trailing;

            // Each light takes the place of its part among her shots, the first four: a shot there, flying or burst,
            // is gone without a sound.
            Weapons.TakePlace(ShotsPool, part, lights[part], Room);
            Room.Spawn(lights[part]);
        }

        // Her shots are counted as the attack's lights alone, whatever else of hers is out, as the cartridge's attack
        // puts its count of her shots at four: one still out is counted off it as it ends all the same.
        Weapons.CountPlacesAs(ShotsPool, lights.Length);
        if (shot.Sound.Length > 0)
            Room.Session.Sounds.Request(shot.Sound, channel: "weapons");

        // The attack sets her wait to that of her beams' charged shot, whatever it stood at.
        Weapons.SetWait(Weapons.Named(Arsenal.Beam).CooldownFor(Inventory, charged: true));
        return true;
    }

    /// <summary>
    /// Throws the five bombs of a spread from where she is, in whole pixels as the cartridge starts them, higher the
    /// longer down was held.
    /// </summary>
    private void ThrowBombSpread()
    {
        WeaponStats bomb = Weapons.Named(Arsenal.Bomb);
        ProjectileSettings settings = bomb.ShotsFor(Inventory, charged: false)[0].Projectile;
        if (Values.BombSpreadFuses.Length != BombSpreadThrows.Count)
            throw new InvalidOperationException($"A bomb spread has {Values.BombSpreadFuses.Length} fuses and {BombSpreadThrows.Count} throws.");
        int higher = _spreadHeld / Values.BombSpreadUpdatesPerPixel;
        var from = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        for (int each = 0; each < Values.BombSpreadFuses.Length; each++)
        {
            var thrown = Weapons.Launch(this, bomb, from, PixelVelocity.Zero, settings with { LastsUpdates = Values.BombSpreadFuses[each] }) as Bomb
                ?? throw new InvalidOperationException("Samus's bomb is not a bomb.");
            Vector2 throws = BombSpreadThrows[each];
            thrown.Throw(new PixelVelocity(Pixels.FromNumber(throws.X), Pixels.FromNumber(throws.Y - higher)));
        }

        Weapons.WaitAtLeast(bomb.CooldownFor(Inventory, charged: false));
        ForgetCharge();
        Room.Session.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.High);
    }

    /// <summary>
    /// Whether the morph ball uses up the beam charge carried into it this update, as the cartridge has it: letting the
    /// attack go does; with it held, a bomb refused for want of a fresh press does, unless she has no bombs to lay or a
    /// power bomb of hers is still out.
    /// </summary>
    private bool BallUsesUpCharge(bool held)
    {
        if (!_ballCharge)
            return false;
        if (!held)
            return true;
        if (Selected == Amounts.PowerBombs)
            return !Weapons.LiveOf(Arsenal.PowerBomb).Any(bomb => !bomb.HasEnded);
        return Inventory.IsOn(Equipment.Bombs);
    }

    /// <summary>
    /// A shinespark's windup uses up her charge; one that had begun to sound stops her sounds, at a priority that
    /// gives way late, as the cartridge does.
    /// </summary>
    public void SpendChargeOnShinespark()
    {
        if (ChargeIsSounding)
            Room.Session.Sounds.Request(Sounds.SamusStop, channel: "weapons", priority: SoundPriority.High);
        ForgetCharge();
    }

    /// <summary>
    /// Throws the beam's charge away, and everything that remembers it: a charge dropped so is never hushed later, as
    /// the cartridge hushes only a charge let go that fires nothing.
    /// </summary>
    public void ForgetCharge()
    {
        Weapons.DropCharge();
        (_spreadCharged, _spreadHeld, _ballCharge, _chargeSounds, _hyperShotCounts) = (false, 0, false, false, false);
    }

    /// <summary>
    /// The weapon the attack uses right now: bombs in the morph ball, and otherwise what she has selected. The grapple
    /// beam fires none; the X-ray scope fires the beam while the run is let go, as the cartridge's does, and none while
    /// the run is held. A spin jump and a wall jump fire none and leave the charge as it is, as the cartridge's do: the
    /// attack straightens a spin out instead, and the jump it becomes fires.
    /// </summary>
    private string WeaponInHand()
    {
        if (State is SpinJumpingState or WallJumpingState)
            return "";
        if (Form == Crawling)
            return Selected == Amounts.PowerBombs ? Arsenal.PowerBomb : Arsenal.Bomb;
        return Selected switch
        {
            Amounts.Missiles => Arsenal.Missile,
            Amounts.SuperMissiles => Arsenal.SuperMissile,
            Equipment.GrappleBeam => "",
            Equipment.XrayScope => Input.IsHeld(Actions.Run) ? "" : Arsenal.Beam,
            _ => Arsenal.Beam,
        };
    }

    /// <summary>
    /// Handles the item actions: cancel selects the beam alone; select moves on to the next thing she can use; an item's
    /// icon on the HUD pressed by the pointer chooses it or puts it away (#4627). An item
    /// chosen while cancel is held is put away again once it has been used. Either press forgets the charge, even one
    /// that leaves the choice as it was, unless it lands on the grapple beam while the line is out. Not the cartridge's:
    /// the X-ray scope holds the choice while it is out, where the cartridge's HUD goes on taking it while the X-ray holds
    /// time still, the owner's ruling on a player's report (#4538); while play is held to the cartridge's
    /// (<see cref="CartridgePlay"/>) the cartridge's goes, the scope out or not.
    /// </summary>
    private void ChooseItem()
    {
        // Being in another's hands stops the choice, and the scope out unless play is held to the cartridge's (#4538). A
        // state that merely takes her pose out of her control (a knockback, a shinespark, a crystal flash, a boss's grip)
        // still lets her choose.
        if (State.InAnothersHands || (State is XrayState && !CartridgePlay.Holds(Room.Session)))
            return;

        // The control style has its say (Samus.Controls.cs): the GBA style chooses apart from what is in her hand, and
        // the item buttons of the others are taken where neither cancel nor select was pressed.
        _choice = Game.Settings.ControlStyle.Of(Room.Session).Choice;
        if (_choice == Game.Settings.ItemChoice.Armed)
        {
            ChooseArmed();
            return;
        }

        if (Input.WasPressed(Actions.ItemCancel))
        {
            SelectBeam();
        }
        else if (Input.WasPressed(Actions.ItemSelect))
        {
            Selected = NextOnRing(Selected);
            _autoCancel = Selected.Length > 0 && Input.IsHeld(Actions.ItemCancel);
        }
        else if (!ChooseOnHud() && !UseItemButtons())
        {
            return;
        }

        // As the cartridge's HUD does, the charge is dropped with no sound, and with it the marks of a charge that a bomb
        // spread and the morph ball read: its sound is not hushed now or later.
        if (Selected != Equipment.GrappleBeam || Grapple is not { IsOut: true })
            ForgetCharge();
    }

    /// <summary>
    /// Sounds a change of what she has selected as the HUD comes to show it, however it came about, as the cartridge's
    /// HUD does: silently in a spin or a wall jump, with the grapple beam out, or while the X-ray holds time still.
    /// </summary>
    private void ShowSelection()
    {
        if (ShownSelected == _selectedShown)
            return;
        _selectedShown = ShownSelected;
        if (State is not (SpinJumpingState or WallJumpingState or XrayState) && Grapple is not { IsOut: true })
            Room.Session.Sounds.Request(Sounds.ItemSelect, channel: "hud");
    }

    /// <summary>
    /// The item whose icon on the HUD the pointer pressed this update (#4627), the first of them; none when none was, or
    /// play is held to the cartridge's, whose HUD is pressed by nothing.
    /// </summary>
    private string? ChosenOnHud() => CartridgePlay.Holds(Room.Session) ? null
        : Actions.HudChoices.Where(choice => Input.WasPressed(choice.Action)).Select(choice => choice.Item).FirstOrDefault();

    /// <summary>
    /// The item chosen on the HUD, in any control style but the GBA's, which chooses apart from her hand: into her hand,
    /// or, in her hand already, put away for the beam. Returns whether what is in her hand changed.
    /// </summary>
    private bool ChooseOnHud()
    {
        if (ChosenOnHud() is not { } item)
            return false;
        string before = Selected;
        Selected = Selected == item ? "" : CanSelect(item) ? item : Selected;
        if (Selected == before)
            return false;
        _autoCancel = false;
        return true;
    }

    /// <summary>Whether she can select something: ammunition she has some of, or equipment that is switched on.</summary>
    private bool CanSelect(string item) =>
        // A count is some while it is not nought: one a crystal flash has drained below nought is too, as the
        // cartridge's word reads.
        item.Length == 0 || (Amounts.All.Contains(item) ? Inventory.Amount(item) != 0 : Inventory.IsOn(item));

    /// <inheritdoc/>
    protected override bool AcceptsHit(Hit hit) => State is not IUntouchable;

    /// <summary>
    /// A hit's damage, so many times over on a difficulty that says so (<see cref="Game.Settings.Difficulty"/>), then lessened by her suit: the
    /// Gravity suit's share when it is on, else the Varia suit's.
    /// </summary>
    protected override int DamageFrom(Hit hit) => Game.Settings.Difficulty.DamageToSamus(Room.Session, hit.Damage) / SuitDivisor;

    /// <summary>A liquid adds its damage, or what the difficulty leaves of it (<see cref="Game.Settings.Difficulty.LiquidAdds"/>).</summary>
    protected override int LiquidDamageAdded(int gathered, int hundredths) =>
        Game.Settings.Difficulty.LiquidAdds(Room.Session, gathered, hundredths);

    /// <summary>The part of one energy she holds beyond her whole energy, which ongoing damage is taken from first.</summary>
    private readonly Compatibility.EnergyFraction _energyFraction = new();

    /// <summary>Her suit divides ongoing damage, and it comes off the part of an energy she holds, a whole energy borrowed at once.</summary>
    protected override int OngoingPointsTaken(int hundredths) =>
        _energyFraction.Take(hundredths, SuitDivisor, Inventory.Amount(Inventory.Energy));

    /// <summary>
    /// Each thing of the room that burns her asks for the sound of her energy counting down, on the clock's cadence,
    /// while she has energy enough: its heat at the usual priority, and a liquid at the one that gives way sooner. In
    /// a liquid that burns in a heated room both ask, as on the cartridge.
    /// </summary>
    protected override void OnRoomDamage(string source)
    {
        if (Values.RoomDamageSound.Length > 0 && Values.RoomDamageSoundEvery > 0 && Room.Session.Clock.Updates % Values.RoomDamageSoundEvery == 0
            && Inventory.Amount(Inventory.Energy) >= Values.RoomDamageSoundLeastEnergy)
        {
            Room.Session.Sounds.Request(Values.RoomDamageSound, channel: "samus", priority: source == HeatName ? SoundPriority.Normal : SoundPriority.Low);
        }
    }

    /// <summary>What her suit divides damage by: a hit's, her ongoing damage's and a Metroid's drain.</summary>
    public int SuitDivisor =>
        Inventory.IsOn(Equipment.GravitySuit) ? Values.GravityDamageOver : Inventory.IsOn(Equipment.VariaSuit) ? Values.VariaDamageOver : 1;

    /// <summary>With energy gone, reserve tanks that are switched on refill her before she can die.</summary>
    protected override bool SurvivesEmptyEnergy()
    {
        if (!Inventory.IsOn(Equipment.ReserveTank) || Inventory.Amount(Amounts.ReserveEnergy) == 0)
            return false;
        // The refill stops her as she is: what she was doing is kept beneath it, and she goes on in it afterwards.
        if (State is not RefillingFromReservesState)
            CoverWith(new RefillingFromReservesState());
        return true;
    }

    /// <summary>
    /// Her body's blow on an enemy asks for the contact's sound, only when no sound of the enemies' waits, on every
    /// blow that harms. A charged spin's touch on an enemy spends its charge whether or not it harmed. The safety a
    /// hurt left her is ended by the enemies' own turns while her body is an attack, not here. A blow that harms
    /// ends the time of a knockback of her own, as the cartridge's does: one that waits never begins, and one under
    /// way, hers still or handed back to her pose, moves her on this update and is finished on her next.
    /// </summary>
    protected override void OnBodyPowerLanded(BodyPower power, IHittable target, HitResult result)
    {
        if (target is not Enemy || result == HitResult.Ignored)
            return;
        if (power.Name == HitKinds.ChargedSpin)
        {
            Weapons.DropCharge();
            _hyperShotCounts = false;
        }
        if (result is not (HitResult.Hurt or HitResult.Destroyed))
            return;
        Room.Session.Sounds.Request(Sounds.EnemyContactKill, channel: "enemies", priority: SoundPriority.WhenIdle);

        // An enemy is struck in its own turn, before she moves on this update: the knockback has this update's
        // movement and the next one's, on which it ends. What she carries of one has this update's count still to
        // come unless it was counted already.
        const int ThisUpdateAndTheNext = 2;
        EndKnockbackWithin(ThisUpdateAndTheNext);
        if (State is DamageBoostState boost)
            boost.EndKnockbackWithin(ThisUpdateAndTheNext);
        else if (_knockbackCarried.Remaining > (_knockbackCountedThisUpdate ? 1 : ThisUpdateAndTheNext))
            _knockbackCarried = Countdown.Of(_knockbackCountedThisUpdate ? 1 : ThisUpdateAndTheNext);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// A knockback she left for a damage boost, or carries out of one, is the one she is still in until its time runs
    /// out, as the cartridge has one installed: a knockback asked for meanwhile, by a hit or outright, only gives it
    /// its time anew, counted from her next update.
    /// </remarks>
    protected override bool RenewsKnockbackCarried(int updates)
    {
        if (!KnockbackIsHandedBack)
            return false;
        if (State is DamageBoostState boost)
            boost.RenewKnockbackTime(updates);
        else
            (_knockbackCarried, _knockbackCountedThisUpdate) = (Countdown.Of(updates), true);
        return true;
    }

    /// <summary>The grip that holds her, as Draygon's claws do, until she breaks free or it lets her go; none when nothing grips her.</summary>
    public Grip? Grip { get; private set; }

    /// <summary>
    /// Seizes her in <paramref name="grip"/>: she is grabbed, and the count her struggles are counted on is cleared,
    /// as the cartridge's grab clears the word it shares with a crystal flash's drain.
    /// </summary>
    public void Seize(Grip grip)
    {
        ArgumentNullException.ThrowIfNull(grip);
        Grip = grip;
        Compatibility.EscapeAndDrainCount.Of(Room.Session).ClearStruggles();
        ChangeState(new GrabbedState());
    }

    /// <summary>
    /// Lets her go from <paramref name="grip"/>, by her struggle or by what held her: she stands, on the ground or not,
    /// with no speed of her own across and at rest up and down, whatever she was doing in it, a crystal flash too, as
    /// the cartridge's release takes her movement from all of them. A dash's speed is left her, as the release keeps
    /// her extra run speed. A grip that no longer holds her lets nothing go.
    /// </summary>
    public void LetGoOf(Grip grip)
    {
        ArgumentNullException.ThrowIfNull(grip);
        if (!ReferenceEquals(Grip, grip))
            return;
        Grip = null;
        ChangeState(new StandingState());

        // It lets her go in the plain standing pose of her facing, aiming ahead, whatever she aimed at in its hold, as
        // the cartridge's release does (Classic's SamusDraygonGrabbedState.LetGo).
        Aim = Aim.Forward;
        Velocity = Velocity.WithX(Pixels.Zero);
        Drift();
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Facing from)
    {
        // A hurt keeps her charge, as the cartridge's does: a knockback neither counts it on nor lets it go. Her hurt
        // is heard from the hurt's flash, on its second count.

        if (State is RefillingFromReservesState)
            return;

        // A knockback handed back to her pose and not yet finished is still the one she is in: the hit starts no
        // other, and its time is what the handed-back one now has left to run, counted from her next update.
        if (KnockbackIsHandedBack)
        {
            bool spiked = hit.Carries(HitKind.Hazard);
            if (spiked)
                BeInvincibleFor(Values.HazardInvincibleUpdates);
            RenewsKnockbackCarried(spiked ? Values.HazardKnockbackUpdates : Values.KnockbackUpdates);
            return;
        }

        // A state that holds a knockback off still has it waiting: it begins once she is out of that state, if its
        // time has not run out by then.
        // A ball already being thrown is not thrown afresh, as an upright Samus already knocked back is not.
        bool takesKnockback = (State.InControl || State.HoldsOffInterruptions) && Thrown is null;
        if (!hit.Carries(HitKind.Hazard))
        {
            // A hit while a knockback's throw carries her renews that throw, its way and its time, as the cartridge's
            // touch renews the hold of the knockback under way whatever moves her; it starts none afresh.
            if (Thrown is not null)
                KnockBack(from, Values.KnockbackUpdates);
            else if (takesKnockback)
                KnockBack(from, Values.KnockbackUpdates);
            return;
        }

        // A spike's hurt has its own lengths. It renews a throw under way as any other hit does: the cartridge's spike
        // sets the knockback's time, and the knockback carrying her goes on by it, as when a refill has held her
        // throw past the safety of the spike before.
        BeInvincibleFor(Values.HazardInvincibleUpdates);
        if (Thrown is not null)
            KnockBack(from, Values.HazardKnockbackUpdates);
        else if (takesKnockback)
            KnockBack(from, Values.HazardKnockbackUpdates);
    }

    /// <summary>
    /// A knockback beginning starts a hurt from its first count, whatever count one had reached. It begins as her
    /// movement ends, before a hurt is counted, so it is counted on once on this same update, as the cartridge's is:
    /// its knockback is set up before it draws her, and the hurt's count moves on as she is drawn.
    /// </summary>
    /// <remarks>
    /// The knockback ends her body's being an attack at once, as the cartridge's knockback setup cancels her screw
    /// attack's, shinespark's or boost's contact before it moves her: what touches her before her next movement finds
    /// her body no attack, and so leaves the safety the hit gave her alone.
    /// </remarks>
    protected override void OnThrown()
    {
        _hurt = 1;
        foreach (BodyPower power in BodyPowers)
            power.IsActive = false;
    }

    /// <inheritdoc/>
    protected override void OnMomentumBegan()
    {
        if (!Inventory.IsOn(Equipment.SpeedBooster) || Values.BoostStrideCounts.Length == 0)
            return;
        _boostStage = 0;
        _stridesLeft = Values.BoostStrideCounts[0];
    }

    /// <summary>
    /// Her boost ends with her momentum, except in a shinespark, as an elevator's ride takes her, and as the X-ray
    /// Scope is taken up: the cartridge's setups for the ride and the scope clear her run's speed and leave the boost's
    /// count as it stood, so a boost she had, half or full, a shinespark's not yet spent among them, outlasts them.
    /// </summary>
    protected override void OnMomentumLost()
    {
        if (State is not (ShinesparkState or RidingElevatorState or XrayState) && !_boostOutlastsMomentum)
            EndBoost();
    }

    /// <summary>The engine's gravity, except that her fall stops gaining speed once its whole pixels reach the limit, as the original's does.</summary>
    protected override Pixels AfterGravity(Pixels speed, PlayerMedium medium)
    {
        if (!speed.IsNegative && speed.Whole == (int)medium.FallSpeedLimit)
            return speed;
        return speed + Pixels.FromNumber(medium.Gravity);
    }

    /// <summary>
    /// A jump's launch speed, raised by her dash while the speed booster is switched on. As in the original, half the
    /// dash's whole pixels, an odd one dropped, are added to the jump's whole pixels, and the dash's fraction to the
    /// jump's fraction, with nothing carried from the one sum to the other. Under Redux a jump off the ground adds
    /// exactly half the dash, carried as any sum is ($90:9927); a wall jump's is as the original's.
    /// </summary>
    public override Pixels LaunchSpeed(bool offWall, string form)
    {
        Pixels speed = base.LaunchSpeed(offWall, form);
        if (!Inventory.IsOn(Equipment.SpeedBooster))
            return speed;
        if (Rules.JumpAddsHalfDash && !offWall)
        {
            long half = ((long)DashSpeed.Whole * Pixels.FractionsPerPixel + DashSpeed.Fraction) / 2;
            return speed + Pixels.FromParts((int)(half / Pixels.FractionsPerPixel), (int)(half % Pixels.FractionsPerPixel));
        }

        return Pixels.FromParts(speed.Whole + DashSpeed.Whole / 2, (speed.Fraction + DashSpeed.Fraction) % Pixels.FractionsPerPixel);
    }

    private readonly Compatibility.ShotInheritance _shotInheritance = new();

    /// <summary>Whether this update's change of pose handed a shot to the next update's firing, and whether the last one's did.</summary>
    /// <summary>
    /// Whether the attack asks for the grapple's line: pressed afresh on this update or on the one before, as the
    /// cartridge's line, out of reach of the pose a press found her in, as a turn's, fires on the next update if her
    /// pose then lets it. A line out takes no second press.
    /// </summary>
    private bool GrappleAsked(GameInput input) => input.WasPressed(GameAction.Attack) || InputBefore.WasPressed(GameAction.Attack);

    private bool _shotHanded, _shotHandedNow;

    /// <summary>
    /// The way a shot handed out of a moonwalk's turn leaves, the moonwalk's facing and aim, handed this update and
    /// handed by the last; none for a jump's, which leaves the way she aims.
    /// </summary>
    private (Facing Facing, Aim Aim)? _wayHanded, _wayHandedNow;

    /// <summary>The last turn a moonwalk made with the jump, which has a look of its own and its shots' heights with it.</summary>
    private TurningState? _moonwalkJumpTurn;

    /// <summary>Whether <paramref name="state"/> is the turn a moonwalk made with the jump.</summary>
    public bool IsMoonwalkJumpTurn(PlayerState state) => state is TurningState && ReferenceEquals(state, _moonwalkJumpTurn);

    /// <summary>The way the shot handed to the turn she is in leaves; none when she is in no such turn.</summary>
    private (Facing Facing, Aim Aim)? HandedWay => State is TurningState ? _wayHandedNow : null;

    /// <summary>
    /// A turn out of a moonwalk fires the shot handed to it, though a turn cannot attack, as the cartridge's turning
    /// pose runs the beam's input while it holds one.
    /// </summary>
    protected override bool AttacksNow => (base.AttacksNow || HandedWay is not null) && !HoldsOwnMovement;

    /// <summary>The angle she aims along in the control style's free aim, in 256ths of a turn; none while it is not in force.</summary>
    private int? _freeAngle;

    /// <summary>Whether her free aim's angle was turned before she attacked on this update; none once her aim has been read.</summary>
    private bool? _aimedFreely;

    /// <summary>Whether her body has followed her free aim since it was last out of force (<see cref="PoseFreely"/>).</summary>
    private bool _posedFreely;

    /// <summary>The angle her shots leave along while the control style's free aim is in force (<see cref="AimFreely"/>).</summary>
    public override int? FreeHeading => HandedWay is null && InFreeAim ? _freeAngle : null;

    /// <summary>The input of the update as the free aim read it, its directions still in it, while the free aim is in force; none while it is not.</summary>
    private GameInput? _freeAimInput;

    /// <summary>
    /// The input of a played update as the control style's free aim (<see cref="Settings.FreeAim"/>) leaves it: where it
    /// is in force, its actions held while she stands on the ground, the directions turn her aim and do not move her, so
    /// they are taken out. Asked once each played update, before she reads her input.
    /// </summary>
    internal GameInput FreeAimIn(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        Settings.FreeAim? free = Settings.ControlStyle.Of(Room.Session).Aim;
        if (free is null || State is not StandingState || !IsOnGround || !free.IsHeld(input))
        {
            // Out of it, in any state, the free aim is forgotten: it begins afresh when she is planted again.
            _freeAimInput = null;
            (_freeAngle, _posedFreely) = (null, false);
            return input;
        }

        _freeAimInput = input;
        foreach (GameAction way in new[] { free.Up, free.Down, free.Left, free.Right, GameAction.Up, GameAction.Down, GameAction.Left, GameAction.Right })
            input = input.Without(way);
        return input;
    }

    /// <summary>Aims her in the control style's free aim where it is in force: turns its angle, and her body follows it.</summary>
    private bool AimFreely() => TurnFreely() && PoseFreely();

    /// <summary>
    /// Turns her free aim's angle where the control style's free aim is in force (<see cref="FreeAimIn"/>), once an
    /// update, before she attacks, so a shot leaves along the aim of its own update. The angle begins at the way she
    /// aimed and turns toward the way held, anywhere round. Returns whether it is in force; out of it the angle is
    /// forgotten.
    /// </summary>
    private bool TurnFreely()
    {
        Settings.FreeAim? free = Settings.ControlStyle.Of(Room.Session).Aim;
        if (free is null || _freeAimInput is not { } held || State is not StandingState)
        {
            (_freeAngle, _posedFreely) = (null, false);
            return false;
        }

        (int across, int down) = AimDirection;
        _freeAngle = free.Turned(_freeAngle ?? Settings.FreeAim.AngleOf(across, down), held, Facing == Facing.Right);
        return true;
    }

    /// <summary>
    /// Her body follows her free aim's angle (<see cref="TurnFreely"/>) as her state reads her aim: she faces the side it
    /// points to, takes the pose nearest it, and turns her arm along it. Returns true.
    /// </summary>
    private bool PoseFreely()
    {
        int angle = _freeAngle ?? 0;
        bool wasFree = _posedFreely;
        _posedFreely = true;
        Aim pose = wasFree ? Aim : Aim.DiagonalUp;
        (int cosine, _) = Settings.FreeAim.Along(angle);
        // Past straight up or straight down she keeps the side she faces until the angle is an eighth of a quarter turn
        // beyond it, her arm reaching on over, so an aim held about it does not flip her back and forth; then she faces
        // the other way at once, the sight gliding to her arm cannon (GlideSight).
        bool nearUpright = Math.Abs((angle % (Turns.PerTurn / 2)) - (Turns.PerTurn / 4)) <= SideHeld;
        Facing faced = cosine > 0 ? Facing.Right : Facing.Left;
        if (cosine != 0 && !(wasFree && nearUpright) && faced != Facing)
            Facing = faced;

        // Her body follows her aim: looking up, diagonally up, or leaning down.
        Aim = FreeAimPose(FromAhead(angle, Facing), pose);

        // Her arm turns at its joint from the way her pose holds it to the angle, so her arm cannon points along it.
        _armTurn = ArmTurnFor(angle, Facing, Aim);
        GlideSight(wasFree);
        return true;
    }

    /// <summary>A shot handed out of a moonwalk's turn leaves the way the moonwalk aimed, not the way she now faces.</summary>
    public override (int Across, int Down) AimDirection
    {
        get
        {
            if (HandedWay is not { } way)
                return base.AimDirection;
            int forward = way.Facing == Facing.Right ? 1 : -1;
            return way.Aim switch
            {
                Aim.Forward => (forward, 0),
                Aim.DiagonalUp => (forward, -1),
                Aim.DiagonalDown => (forward, 1),
                _ => throw new InvalidOperationException($"A moonwalk does not aim {way.Aim}."),
            };
        }
    }

    /// <inheritdoc/>
    protected override void OnBodyMoved(bool across, Pixels asked, Pixels moved) => _shotInheritance.Record(across, asked, moved);

    /// <summary>A shot of hers inherits of her movement what the cartridge's does, whichever way it is fired.</summary>
    public override PixelVelocity ShotVelocity(WeaponStats weapon, PixelVelocity own, int across, int down)
    {
        Pixels along = across != 0 ? own.X.Abs() : own.Y.Abs();
        return _shotInheritance.Launch(across, down, along, Room.Session.Camera.Speed.Y);
    }

    /// <summary>
    /// Her step down was stopped over <paramref name="under"/>, the row of pixels beneath her feet: when what stopped
    /// it first is the blocks an elevator rests on, she has stood at its door, which the elevator hears of on its
    /// next turn. Her blocks are tried from the left on an even update and from the right on an odd one.
    /// </summary>
    public void NoteElevatorStand(PixelRect under)
    {
        bool fromLeft = Room.Session.Clock.Updates % 2 == 0;
        if (Room.Objects.OfType<Elevator>().Any(elevator => elevator.IsStoodOn(under, fromLeft)))
            ElevatorJourney.Of(Room.Session).NoteStand();
    }

    /// <summary>
    /// Whether a crouch the input asked to carry on, <paramref name="to"/>, is a stand-up refused for want of room: a
    /// fresh press of up, or the way she faces held, asks a crouch to stand.
    /// </summary>
    private bool StandUpRefused(PlayerState to) =>
        to is CrouchingState && !CanTakeForm(Standing) &&
        (Input.WasPressed(GameAction.Up) || Input.IsHeld(Facing == Facing.Right ? GameAction.Right : GameAction.Left));

    /// <summary>
    /// Lets a bubble out, on the clock's cadence, while her mouth is under water and no bubble holds it off: the bubble
    /// rises from by her head, and a number is drawn for which of its two sounds is heard. In a room with no water her
    /// mouth is under unless it is above the room, as the cartridge reads the water's line there.
    /// </summary>
    private void Breathe()
    {
        int top = Head.Y.Whole, mouth = top - Values.BreathMouthAboveTop;
        bool under = Room.Liquid is { } liquid && liquid.Type.Name == WaterName ? mouth >= liquid.Surface.Whole : mouth >= -1;
        if (!under || Room.Session.Clock.Updates % Values.BreathBubbleEvery != 0 || _bubbleWait.IsRunning)
            return;
        if (Values.BreathBubbleEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.BreathBubbleEffect), PixelPosition.FromWhole(Position.X.Whole, top + Values.BreathBubbleBelowTop)));
        _bubbleWait = Countdown.Of(Values.BreathBubbleHoldUpdates);
        string sound = Room.Session.Random.Draw().Part(0, 1) == 1 ? Values.BreathLowSound : Values.BreathHighSound;
        if (sound.Length > 0)
            Room.Session.Sounds.Request(sound, channel: "samus");
    }

    /// <summary>
    /// Leaves a wall jump's dust at the bottom row of her body, behind the way she now faces, as the cartridge does;
    /// none with her feet in a liquid, whatever her suit.
    /// </summary>
    private void KickUpWallJumpDust()
    {
        if (Values.WallJumpEffect.Length == 0 || FeetAreInLiquid)
            return;
        int x = Position.X.Whole + Facing.Opposite().Toward(Pixels.FromWhole(Values.WallJumpEffectBehind)).Whole;
        Effect dust = Effect.Of(FrameTimeline.Read(Room.Content, Values.WallJumpEffect), PixelPosition.FromWhole(x, Feet.Y.Whole));
        dust.PictureOffset += new Vector2I(0, -WallJumpDustRaised);
        Room.Spawn(dust);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Lava ends a run the speed booster has begun to boost, and the dash with it, whatever suit she wears: the
    /// cartridge's liquid step does so after her movement and before her pose changes, so a fall the run met is taken
    /// up with no dash to carry her on. A shinespark's speed across is her dash, and goes with it, wound up or flying:
    /// in lava the spark creeps on by what gravity adds each update.
    /// </remarks>
    protected override void OnMovementSettled()
    {
        if (_boostStage >= 0 && Room.Liquid is { } liquid && liquid.Type.Name == LavaName && FeetAreInLiquid)
            LoseMomentum();
    }

    /// <inheritdoc/>
    protected override void AfterState()
    {
        // Let go out of another's hands, she answers the bomb's throw that waited for her, as her movement next does.
        if (_bombThrowWaiting is { } waiting && !State.InAnothersHands)
        {
            _bombThrowWaiting = null;
            BombJump(waiting);
        }

        // Her struggle against a grip is tried once she has moved, whatever she does in it: free, she stands.
        if (Grip is { } grip && grip.Struggle(Input, Compatibility.EscapeAndDrainCount.Of(Room.Session)))
            LetGoOf(grip);

        // A refill from the reserves leaves her pose as it was: what it covers is what the scope asks after.
        PlayerState posed = State is RefillingFromReservesState && Covered is { } beneath ? beneath : State;
        (_atRestForScopeBefore, _atRestForScope) =
            (_atRestForScope, posed is StandingState or RunningState or CrouchingState or WallStoppedState or XrayState { IsTurning: false });

        // Having moved upright and settled, on the ground, she stands on whatever is under her feet.
        if (MovedAs is StandingState { MovedSettling: false } && IsOnGround)
            NoteElevatorStand(new PixelRect(BodyRect.Left, BodyRect.Bottom, BodyRect.Width, 1));

        // Her breath: with her feet in water, and on the update they leave it for the air, a bubble may rise. It is
        // part of her animation, with the liquid she last entered, which the cartridge does not run while a station or
        // a suit's pickup holds her: she neither moves nor animates there. The wait a bubble holds the next off for
        // goes on, as the bubble does.
        if (State is not (UsingStationState or CollectingSuitState))
        {
            bool feetInLiquid = Room.Liquid is not null && FeetAreInLiquid;
            if (feetInLiquid ? Room.Liquid!.Type.Name == WaterName : _liquidLastEntered == WaterName)
                Breathe();
            _liquidLastEntered = Room.Liquid is { } around && FeetAreInLiquid ? around.Type.Name : null;
        }

        _bubbleWait = _bubbleWait.Stepped();
        // The stride of the run she was in as the update began moves on, on the update she leaves the run too: the
        // cartridge plays the pose she is in before it takes up the next, so a stride that ends as she jumps is
        // counted, and the boost's stage with it.
        if (_ranFromStart)
        {
            StepStride();
            StepFootsteps();
        }

        if (_rolledFromStart)
            StepRoll();

        // Crouching down at full boost stores a shine, out of whatever she crouches from: a run, or standing, a
        // moonwalk or a stop at a wall with a boost that was kept, as the one Draygon seizes her with is. The boost
        // is asked about once a run's last stride has been counted, as the cartridge asks as it takes up the crouch,
        // after the run's own update: the stride that ends as she crouches can be the one that brings the boost to
        // its full stage. Coming to a crouch any other way, as out of the low form or a turn, stores none.
        if (!_lowFromStart && IsBoosting && State is ChangingPostureState { Then: CrouchingState } or CrouchingState)
            StoreShine();

        WarnOfLowEnergy();
        Grapple?.Step(this);
        Flare?.Step(this);
        StrikeWithCharge();
        ShowSelection();
        Assists.TesterAssists.Of(Room.Session).TakeAmmoBack(Room.Session);
        // The time of a knockback she carries is counted on every update, but its last update waits for one on which
        // its end is looked for.
        bool looksForEnd = LooksForKnockbackEnd;
        _refillEndedThisUpdate = false;
        if (_knockbackCountedThisUpdate)
        {
            _knockbackCountedThisUpdate = false;
        }
        else if (_knockbackCarried.IsRunning && (looksForEnd || _knockbackCarried.Remaining > 1))
        {
            _knockbackCarried = _knockbackCarried.Stepped();
            if (_knockbackCarried.IsOver)
            {
                // The knockback's end keeps her feet where the body she began this update with had them, when the
                // form she has taken since is of another height: the cartridge aligns her by the pose she was in
                // an update before, whatever is there, so a turn in the air that ends in the short body of an aim
                // down moves her down by what the body lost. The view takes her to have stood that much lower too.
                int kept = Body.Rect.Height / 2 - HalfHeight;
                if (kept != 0)
                {
                    Position += PixelOffset.FromWhole(0, kept);
                    Room.Session.Camera.ShiftWherePlayerStoodDown(kept);
                }

                FallFromRest();
            }
        }

        // A wall jump begun on this update kicks up its dust, once its body has been taken.
        if (State is WallJumpingState && !ReferenceEquals(State, _spinSeen))
            KickUpWallJumpDust();

        // Redux's damage boost lifts her once she has moved.
        LiftInDamageBoost();

        // Her spin, her stored shine and a hurt are counted on, and then what colours her is chosen, just before she is shown.
        CountSpin();
        CountStoredShine();
        int hurt = CountHurt();
        StepColours(hurt);
        _crystalFlashColouring = _crystalFlashColouring switch
        {
            CrystalFlashColouring.EndingNext => CrystalFlashColouring.Ending,
            CrystalFlashColouring.Ending => CrystalFlashColouring.None,
            _ => _crystalFlashColouring,
        };
        KeepRunningArm();
        Colours.ShowOnShots(Arsenal.All.SelectMany(Weapons.LiveOf));
        Visual?.Show(this);
        SuitLight.Show(this);
        _stepBubbles?.Show(this);

        // Once she is dying the cartridge no longer shows her the usual way, so nothing is looked at after she is shown,
        // and a spin or a boost her death ends asks for no stop.
        if (State is not DyingState)
        {
            LookAfterShown(Input);
            StopEndedSounds(Input);
        }
    }

    /// <inheritdoc/>
    /// <remarks>Her effects animate as she is drawn, so the wait a bubble of her breath holds the next one off for counts down.</remarks>
    protected override void WhileShownUnplayed() => _bubbleWait = _bubbleWait.Stepped();

    /// <summary>
    /// Shows her on an update she is not played on, as a door's waits and fades show her: what is looked at once she
    /// has been shown is looked at then too, by the attack as <paramref name="input"/>, that update's, holds it, and
    /// by how the last update she was played on began. So a spin that update ended has its sound's stop asked for
    /// again on every such update, as the cartridge asks it, and the first of a door's, on which sounds are still
    /// let in, puts it in the queue once more.
    /// </summary>
    public void BeShownUnplayed(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        LookAfterShown(input);
        StopEndedSounds(input);
    }

    /// <summary>
    /// As the cartridge does once she has been shown: on the update her boost ends the speed booster's sound is
    /// stopped, and on the update a spin or a wall jump ends the spin's is. Quicksand that stops her momentum forgets
    /// the boost's sound without stopping it. The attack is as <paramref name="input"/> holds it: the input of the
    /// update she is shown on.
    /// </summary>
    private void StopEndedSounds(GameInput input)
    {
        if (Room.Terrain.BlocksIn(BodyRect).Any(block => block.Type.Contact == BlockContact.PullsDown && block.Type.StopsMomentum))
            _boostSounding = false;
        if (_boostSounding && !IsBoosting)
        {
            _boostSounding = false;
            Room.Session.Sounds.Request(Sounds.SpeedBoosterStop, channel: "samus", priority: SoundPriority.Essential);
        }

        if (_spunAtStart && State is not (SpinJumpingState or WallJumpingState))
        {
            // A scene's showing of her asks for no stop of a spin's sound, having asked for none of the sound.
            if (!IsShownByScene)
                Room.Session.Sounds.Request(Sounds.SpinJumpStop, channel: "samus", priority: SoundPriority.Essential);

            // A charge that had begun to sound is asked for again at the next look after she is shown, if the attack
            // is held now and still held then.
            if (ChargeIsSounding && input.IsHeld(GameAction.Attack))
                _chargingSoundArmed = true;
        }
    }

    /// <summary>The pictures of her stride on which a foot comes down, counted from nought.</summary>
    private static readonly int[] FootContacts = [2, 7];

    /// <summary>
    /// Asks for her footsteps' sound on the last update of each picture of her stride that brings a foot down, as the
    /// cartridge does: not in a boss's room, not while she holds a shine as the game's tests see it, not once the
    /// boost is at its full stage, and not while a scene is showing her. The request counts among the sounds waiting
    /// whether or not it is heard.
    /// </summary>
    private void StepFootsteps()
    {
        if (_strideLeft != 1 || !FootContacts.Contains(_strideAt))
            return;
        if (Room.HasBoss || ReadsAsHoldingShine || IsBoosting || IsShownByScene)
            return;
        Room.Session.Sounds.Request(Sounds.Footsteps, channel: "samus");
    }

    /// <summary>The strides a boost taken down a stage has to complete before it climbs back, as many as the cartridge's count of them holds.</summary>
    private const int StridesToClimbBack = 255;

    /// <summary>
    /// The stage whose pace the stride takes after the boost's echo was turned away: the cartridge picks it by the
    /// number the echo's sound has, which is what the request leaves where it would leave how many were waiting.
    /// </summary>
    private const int PaceAfterEchoTurnedAway = 3;

    /// <summary>
    /// Moves her running stride on by one update. The speed booster's boost is counted in strides: each one completed
    /// with momentum and the dash held counts one off the stage she is at, and with none left the stage is done. How
    /// long each picture of the stride lasts depends on what carries her, so the stages come quicker as they go.
    /// </summary>
    private void StepStride()
    {
        if (Values.RunStrideUpdates.Length == 0 || --_strideLeft > 0)
            return;
        _strideAt++;
        if (_strideAt < Values.RunStrideUpdates.Length)
        {
            _strideLeft = StridePictureUpdates(_strideAt);
            return;
        }

        // The stride is complete, and begins again.
        _strideAt = 0;
        _strideLeft = CountCompletedStride() + StrideSlowing;
    }

    /// <summary>
    /// Counts a completed stride toward the boost, and says how long the first picture of the next lasts before her
    /// slowing. The boost is counted in strides: each one completed with momentum and the dash held counts one off
    /// the stage she is at, and with none left the stage is done. Under Redux a stage done climbs two (M1), and the
    /// stride starts again at the pace of the stage reached, with no echo's request in its way (M2).
    /// </summary>
    private int CountCompletedStride()
    {
        bool dashing = MovedWithMomentum && DashIsHeld;
        if (!dashing)
            return Values.RunStrideUpdates[0];
        if (_boostStage < 0)
            return Values.DashStrideUpdates[0];

        // A stride counted off a stage with none left takes the boost down a stage, to climb back from there.
        if (_stridesLeft > 0)
            _stridesLeft--;
        else if (_boostStage > 0)
            (_boostStage, _stridesLeft) = (_boostStage - 1, StridesToClimbBack);
        else
            throw new InvalidOperationException("The boost's first stage has no strides left and no stage to go down to.");
        if (_stridesLeft > 0)
            return Values.RunStrideUpdates[0];

        // The stage is done. Reaching the last, she is boosting, and the stride starts again at the pace the echo's
        // request picks by how many sounds it found waiting.
        int pace = _boostStage;
        if (!IsBoosting)
        {
            _boostStage = Math.Min(_boostStage + Values.BoostStageStep, FullBoostStage);
            pace = _boostStage;
            if (IsBoosting)
            {
                SoundAdmission echo = Room.Session.Sounds.Request(Sounds.SpeedBooster, channel: "samus");
                _boostSounding = true;
                if (!Rules.BoostPacedByStage && echo.Admitted && echo.Waiting == Values.BoostStrideCounts.Length)
                {
                    // A stage past the last: no strides to count, and a first picture as long as whatever lies there.
                    _stridesLeft = 0;
                    return Room.Session.Service<Compatibility.LeftoverStridePace>().Updates(0);
                }

                if (!Rules.BoostPacedByStage)
                    pace = echo.Admitted ? echo.Waiting : PaceAfterEchoTurnedAway;
            }
        }

        _stridesLeft = Values.BoostStrideCounts[pace];
        return Values.BoostStrideUpdates[pace * Values.RunStrideUpdates.Length];
    }

    /// <summary>
    /// How many updates a picture of her stride lasts now: by her dash and the boost's stage while her movement left
    /// her momentum, and otherwise its own length, each slowed as she is. As the cartridge animates her before it
    /// answers her input, a run whose input asks nothing, which ends her momentum, is timed as she moved.
    /// </summary>
    private int StridePictureUpdates(int picture)
    {
        if (!MovedWithMomentum)
            return Values.RunStrideUpdates[picture] + StrideSlowing;
        return StrideSlowing + (Inventory.IsOn(Equipment.SpeedBooster)
            ? Values.BoostStrideUpdates[BoostStage * Values.RunStrideUpdates.Length + picture]
            : Values.DashStrideUpdates[picture]);
    }

    /// <summary>
    /// The updates added to each picture of her stride that follows another: as many as her pictures are then held
    /// longer, by the liquid she is in or by what clings to her, as the cartridge adds its delay to every picture of
    /// her animation.
    /// </summary>
    private int StrideSlowing => PictureHold(asChangeBegins: false);

    /// <summary>
    /// Turns the low-energy warning off and stops what sounds on its channel, as a save station that refills her in hard
    /// mode does as it begins (#3038): while her energy is still low the warning starts again on her next update.
    /// </summary>
    public void SilenceLowEnergyWarning()
    {
        _warningOfLowEnergy = false;
        Room.Session.Sounds.Request(Sounds.RoomStop, channel: "warning");
    }

    /// <summary>Starts the warning as her energy falls low and stops it as her energy recovers. The warning goes on by itself in between.</summary>
    private void WarnOfLowEnergy()
    {
        bool low = Inventory.Amount(Amounts.Energy) <= Values.LowEnergy && State is not DyingState;
        if (low == _warningOfLowEnergy)
            return;
        _warningOfLowEnergy = low;
        Room.Session.Sounds.Request(low ? Sounds.LowEnergy : Sounds.RoomStop, channel: "warning");
    }

    /// <summary>Whether she runs with her arm held out: the attack was held in a run aiming level, and the run has aimed level since.</summary>
    private bool _runsArmOut;

    /// <summary>Whether a plain fall has reached that speed, and has been a plain fall since.</summary>
    private bool _fallsFast;

    /// <summary>
    /// The name of how she holds her weapon, for her looks and the heights her shots leave from: her aim's, or,
    /// aiming level, how her arm is held where that has pictures of its own. In a jump steering the way she faces it
    /// is "moving"; in a jump or a fall with the attack held, or once it has been held in a run, "arm_out"; in a
    /// plain fall that has reached its fast-fall speed, "fast". Seized, it is the grab's own.
    /// </summary>
    internal string HoldName => State is GrabbedState grabbed
        ? grabbed.Hold
        : Aim != Aim.Forward
            ? AimName(Aim)
            // Held, it is that of what she was doing as she was taken hold of.
            : (State is HeldState held ? held.Was : State) switch
            {
                JumpingState { Arm: AirArm.Forward } => "moving",
                JumpingState { Arm: AirArm.Out } or FallingState { Arm: AirArm.Out } => "arm_out",
                FallingState when _fallsFast => "fast",
                RunningState when _runsArmOut => "arm_out",
                _ => AimName(Aim),
            };

    /// <summary>
    /// Keeps whether she runs with her arm held out, as the cartridge's running poses do: the attack held with her
    /// aim level takes the pose up, and it is kept, whether or not the attack is still held, until the run ends or
    /// aims another way.
    /// </summary>
    private void KeepRunningArm()
    {
        _runsArmOut = State is RunningState && Aim == Aim.Forward && (_runsArmOut || Input.IsHeld(GameAction.Attack));

        // A plain fall, her arm at rest and her aim level, takes up its fast-fall pictures once it falls fast enough
        // and keeps them while it stays a plain fall, as the cartridge's fall does once its animation has got there.
        _fallsFast = State is FallingState { Arm: AirArm.AtRest } && Aim == Aim.Forward && (_fallsFast || MovesUpOrDownAtLeast(Values.FastFallLookSpeed));
    }

    /// <summary>The name an aim has in her data file.</summary>
    internal static string AimName(Aim aim) => aim switch
    {
        Aim.Forward => "forward",
        Aim.DiagonalUp => "diagonal_up",
        Aim.Up => "up",
        Aim.DiagonalDown => "diagonal_down",
        Aim.Down => "down",
        _ => throw new InvalidOperationException($"Undefined aim {aim}."),
    };
}
