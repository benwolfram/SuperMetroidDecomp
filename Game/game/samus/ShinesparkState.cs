using Engine.Actors;
using Engine.Collision;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// A shinespark: with a shine stored, a jump taken up aiming level with her arm at rest, up or diagonally up winds
/// her up and then launches her in a straight line, across, up or diagonally, faster and faster, hurting what she
/// passes through and costing her energy as she goes. It ends against something solid, or when her energy runs low.
/// There she is held while two echoes of her circle out, round and back in; then, after a moment, the echoes are let
/// go and fly off, and she is free. How long they circle is counted on from what the last crash left
/// (<see cref="Compatibility.CrashOrbitTravel"/>). The circling echoes are no shots of hers; let go, each takes one of
/// her shots' places, the second while one is free and the first only while two are, and one with no place is gone.
/// </summary>
public sealed class ShinesparkState : PlayerState, ISamusLook
{
    private enum Stage
    {
        WindingUp,
        Flying,
        Crashed,
    }

    private enum Crash
    {
        Expanding,
        Circling,
        Contracting,
        Holding,
    }

    /// <summary>How far the echoes move out or in each update, how far out they circle from, and how far each turns an update.</summary>
    private const int CrashRadiusStep = 4, CrashCirclingRadius = 12, CrashTurn = 4;

    /// <summary>Whether the windup starts lifted, as one begun out of a jump does.</summary>
    private readonly bool _lifted;

    /// <summary>The way it is launched as it begins, with no wait for a direction; null for one that winds up first.</summary>
    private readonly (int Across, int Down)? _launched;

    /// <summary>A shinespark.</summary>
    /// <param name="lifted">Whether its windup starts lifted off where she is, as one begun out of a jump does.</param>
    public ShinesparkState(bool lifted) => _lifted = lifted;

    private ShinesparkState((int Across, int Down) launched) => _launched = launched;

    /// <summary>
    /// The spark a windup that went on beneath her pose launches as it runs out (<see cref="WindupBeneathAPose"/>):
    /// straight up, as any windup that runs out does, at once. The suit's light laid over the windup left the gain its
    /// flight rises by at nought, as the cartridge's light leaves the words the windup set it in, so it rises from rest
    /// by the pull of gravity alone.
    /// </summary>
    public static ShinesparkState LaunchedOutOfAWindupBeneathAPose() => new((0, -1)) { _gainLost = true };

    /// <summary>Whether a suit's light took the gain its flight rises by (<see cref="LaunchedOutOfAWindupBeneathAPose"/>).</summary>
    private bool _gainLost;

    /// <summary>What is left of the windup, while she is winding up.</summary>
    public Countdown WindupLeft => IsWindingUp ? _left : throw new InvalidOperationException("Only a windup has a windup left.");

    /// <summary>
    /// A shinespark already launched as it begins: its windup is set up and at once left for the flight, with no
    /// shine stored and no wait for a direction, as the title's two shinespark demos start her.
    /// </summary>
    /// <param name="across">The way it flies across: 1 right, -1 left, 0 neither.</param>
    /// <param name="down">The way it flies down: -1 up, 0 neither.</param>
    public static ShinesparkState Launched(int across, int down) => new((across, down));

    /// <summary>
    /// Whether its windup is left standing: begun on the very update a knockback ran out, the throw that carried her
    /// (<see cref="Player.ThrowRanOut"/>) or what she carried of one out of a damage boost, it is never
    /// counted down, and she stands wound up until a direction launches her. The cartridge's knockback, ending,
    /// gives her movement back to her pose, and takes it from the windup that had just been set up.
    /// </summary>
    private bool _leftStanding;

    /// <summary>
    /// Whether she flies as one falling: the knockback that ended as the windup began left her falling from rest
    /// (<see cref="_leftStanding"/>), and the flight, which moves her by speeds of its own, does not make a rise of
    /// it. The view follows such a flight as it follows a fall.
    /// </summary>
    private bool _fliesFalling;

    private Stage _stage;
    private Crash _crash;
    private int _crashRadius;
    private int _firstAngle, _secondAngle;
    private ShinesparkEcho? _firstEcho, _secondEcho;
    private Countdown _left;
    private int _across;
    private int _down;
    private Pixels _riseGain;

    /// <inheritdoc/>
    public string Look => _stage switch
    {
        Stage.WindingUp => "shinespark_windup",
        _ => _across == 0 ? "shinespark_vertical" : _down == 0 ? "shinespark_horizontal" : "shinespark_diagonal",
    };

    /// <summary>Whether she is still winding up.</summary>
    public bool IsWindingUp => _stage == Stage.WindingUp;

    /// <summary>Whether it has crashed and its crash is playing out.</summary>
    public bool IsCrashing => _stage == Stage.Crashed;

    /// <summary>The updates left before she falls drained out of the crash, when she has been let fall in it; none otherwise.</summary>
    private int? _fallsDrainedIn;

    /// <summary>
    /// Lets her fall drained while the crash plays out, as the giant Metroid does as its drain ends: she kneels, and the
    /// crash goes on carrying her. Should the crash end within <paramref name="updates"/> it stands her up, hers to steer
    /// again, as the cartridge's crash takes back the pose its drained fall had not yet taken over; otherwise, once
    /// they have passed, she falls drained.
    /// </summary>
    public void LetFallDrained(int updates)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(updates);
        if (!IsCrashing)
            throw new InvalidOperationException("Only a crash playing out can carry her as she is let fall.");
        _fallsDrainedIn = updates;
    }

    /// <summary>
    /// Whether her speed echoes have been sent off as she winds up: from the first update of the windup that launches
    /// nothing, as the cartridge lets her run's momentum go on each such update.
    /// </summary>
    public bool SendsEchoesOff { get; private set; }

    /// <summary>Whether she had her run's momentum as the windup began, which the first update of it that launches nothing lets go.</summary>
    private bool _momentumToLetGo;

    /// <summary>
    /// Where she stood before she moved this update, while she flies; none on the update she launches and once she
    /// has crashed. Her speed echoes are left from here.
    /// </summary>
    public PixelPosition? FlownFrom { get; private set; }

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>The movement is not her pose's own: it goes on moving her through her death's last pass of play, as the cartridge's does.</summary>
    public override bool MovesOnWhileDying => true;

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <summary>
    /// Winding up and crashed she has no movement of her own, and nothing moves her: what a block she stands in or
    /// something that carries her would give her to move by is not taken, as the cartridge's poses for them move
    /// her by nothing at all. So it is on the update that launches her, whose pose moves her by nothing yet. Flying,
    /// from her first update of flight, she takes it as part of her flight.
    /// </summary>
    public override bool MovedFromOutside => _stage == Stage.Flying && FlownFrom is not null;

    /// <summary>A knockback waits while she is in this state, as the cartridge refuses it here and tries again each update of its time.</summary>
    public override bool HoldsOffInterruptions => true;

    /// <summary>
    /// The windup's body, the jump's, hers at once, as the cartridge sets the windup pose's size as it is taken up. It
    /// is fitted about her middle as the jump's is: a windup begun out of a spin is the spin straightened out, whose
    /// taller body the cartridge fits first; out of a jump or a boost the body is the same.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(owner.FormOr(Player.Jumping), AroundMiddle: true, AtOnce: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        var samus = (Samus)owner;
        samus.SpendShine();

        // Her boost is held at its full stage until the windup lets her run's momentum go, so whether she had it is
        // kept for then.
        _momentumToLetGo = owner.HasMomentum;

        // Her speed across is brought to rest, but whether she was steering, coasting or reversing is left as it
        // was: the cartridge's windup does not touch that, so a spark begun out of a spin that was still turning back
        // goes on reading as turning back, to the view that leads the other way for it, until something else settles it.
        Steering steering = owner.Steering;
        owner.StopAcross();
        owner.Steering = steering;

        // A knockback she carries ends here, as the cartridge's windup clears it: a throw still carrying her, and what
        // was left of the one she let a damage boost go with, which would otherwise end her speed up or down as it ran
        // out. No bomb's throw is left waiting into it: one is refused in every state the windup is begun from, and
        // one given in any other is taken, ahead of what her input asks, before a windup can be begun.
        _leftStanding = samus.CarriedKnockbackEndsNow || owner.ThrowRanOut;
        _fliesFalling = _leftStanding;
        owner.EndThrow();
        samus.EndCarriedKnockback();
        owner.Velocity = PixelVelocity.Zero;

        // The windup sets her rising, at rest, whichever way she was going: the view follows what she moved on this
        // update, a fall the windup was begun out of among it, as it follows a rise.
        owner.Rise(Pixels.Zero);

        // The knockback ending then leaves her falling from rest, after the windup is set up.
        if (_leftStanding)
            owner.FallFromRest();
        samus.SpendChargeOnShinespark();

        // The lift moves her as she is, whatever is above her, as the cartridge's does, and the view takes her to
        // have stood where it leaves her: it is not a rise of hers for the view to follow.
        if (_lifted)
        {
            owner.Position += PixelOffset.FromWhole(0, -samus.Values.ShinesparkLift);
            owner.Room.Session.Camera.TakePlayerToHaveStoodAtY(owner.Position.Y.Whole);
        }

        // The spark's speed across is her dash from the windup's first update, as the cartridge's windup sets her run
        // speed: what ends her dash, lava or quicksand, ends it too, before she is launched or in flight.
        owner.BeGivenDash(Pixels.FromNumber(samus.Values.ShinesparkSpeed));
        samus.BoostFully();
        samus.BeginSparkColouring();
        samus.EndHurt();
        _stage = Stage.WindingUp;
        _left = Countdown.Of(samus.Values.ShinesparkWindupUpdates);

        // The gain the flight rises by is set as the windup begins, as the cartridge's windup sets the words it keeps
        // it in; a suit's light laid over the windup left them at nought.
        _riseGain = _gainLost ? Pixels.Zero : Pixels.FromNumber(samus.Values.ShinesparkRiseGain);
        if (_launched is { } way)
            Launch(samus, way.Across, way.Down);
    }

    /// <summary>How far behind her flight, in whole pixels, the view takes her to have stood at most: across, and upward.</summary>
    private const int ViewLagAcross = 15, ViewLagUp = 14;

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        switch (_stage)
        {
            case Stage.WindingUp:
                WindUp(samus);
                return null;
            case Stage.Flying:
                return Fly(samus);
            case Stage.Crashed:
                // Its glow is kept going through the crash, and outlasts its end by a moment.
                bool over = StepCrash(samus);
                samus.KeepSparkGlow(over ? samus.Values.SparkFinishedGlowUpdates : samus.Values.SparkGlowUpdates);
                if (!over)
                {
                    if (_fallsDrainedIn is int left && (_fallsDrainedIn = left - 1) == 0)
                        return new DrainedState(DrainedState.Pose.Kneeling, canStand: false);
                    return null;
                }

                // The crash ends with her stood by her feet where she is, in the air too, with no room felt for: one
                // crashed up against a ceiling ends with her head in it, and in the air she falls from her next update.
                // She stands in the plain pose of her facing, aiming ahead, whatever way the spark flew.
                samus.TakeFormOutright(Player.Standing, feetKept: true, atOnce: true);
                samus.Aim = Aim.Forward;
                return new StandingState();
            default:
                throw new InvalidOperationException($"Undefined shinespark stage {_stage}.");
        }
    }

    /// <summary>
    /// Waits for a direction, which launches her only with the jump held, the first of these that holds, as the
    /// cartridge has it: up launches her straight up, the angle-up action diagonally the way she faces, and the way she
    /// faces across. The way behind her does nothing. The windup running out launches her straight up, whatever is
    /// held on that update: the cartridge's launch then takes the place of what the input asked for. An update that
    /// launches nothing lets her run's momentum go. A windup left standing (<see cref="_leftStanding"/>) never runs
    /// out: only a direction launches her from it.
    /// </summary>
    private void WindUp(Samus samus)
    {
        if (!_leftStanding)
        {
            _left = _left.Stepped();
            if (_left.IsOver)
            {
                Launch(samus, 0, -1);
                return;
            }
        }

        GameInput input = samus.Input;
        int forward = samus.Facing == Facing.Right ? 1 : -1;
        if (samus.Decides(Decisions.SparkLaunchedAsHeld))
        {
            if (LaunchAsReduxAsks(samus, input, forward))
                return;
        }
        else if (input.IsHeld(GameAction.Jump))
        {
            if (input.IsHeld(GameAction.Up))
            {
                Launch(samus, 0, -1);
                return;
            }

            if (input.IsHeld(Actions.AngleUp))
            {
                Launch(samus, forward, -1);
                return;
            }

            if (input.IsHeld(forward > 0 ? GameAction.Right : GameAction.Left))
            {
                Launch(samus, forward, 0);
                return;
            }
        }

        // An update that launches nothing lets her run's momentum go, as the cartridge's windup does when her input
        // matches none of its launches: her boost ends with it, if she had it as the windup began, and her speed
        // echoes are sent off whether or not she had.
        if (_momentumToLetGo)
        {
            _momentumToLetGo = false;
            samus.EndBoost();
        }

        SendsEchoesOff = true;
    }

    /// <summary>
    /// Launches her as Redux's windup asks, the first of these that holds (poses C7 and C8): the way behind her pressed
    /// afresh turns her and launches her across that way; up with the jump straight up; the angle-up action, with the
    /// jump or without, diagonally the way she faces; and the way she faces, with the jump or without, across. Says
    /// whether it launched her.
    /// </summary>
    private bool LaunchAsReduxAsks(Samus samus, GameInput input, int forward)
    {
        if (input.WasPressed(forward > 0 ? GameAction.Left : GameAction.Right))
        {
            samus.Facing = samus.Facing.Opposite();
            Launch(samus, -forward, 0);
            return true;
        }

        if (input.IsHeld(GameAction.Up) && input.IsHeld(GameAction.Jump))
            Launch(samus, 0, -1);
        else if (input.IsHeld(Actions.AngleUp))
            Launch(samus, forward, -1);
        else if (input.IsHeld(forward > 0 ? GameAction.Right : GameAction.Left))
            Launch(samus, forward, 0);
        else
            return false;
        return true;
    }

    /// <summary>Launches her the given way.</summary>
    private void Launch(Samus samus, int across, int down)
    {
        _across = across;
        _down = down;
        _stage = Stage.Flying;
        FlownFrom = null;
        samus.Room.Session.Sounds.Request(Sounds.Shinespark, channel: "samus", priority: SoundPriority.High);
    }

    /// <summary>
    /// Flies one update: she moves, hurts what she touches, pays energy, and crashes if stopped or spent. Her body is
    /// an attack from an update she has flown until her next move, and only then: wound up and crashed she is hit as
    /// in any other state, as the cartridge makes her body an attack in the spark's flight alone. Under Redux it costs
    /// her nothing ($90:D0CE), and a flight across that a slope lifts her onto, the way it flies held, turns into a run
    /// (<see cref="Samus.RunOnFromSpark"/>), which is what it answers; otherwise null.
    /// </summary>
    private PlayerState? Fly(Samus samus)
    {
        if (samus.Power(HitKinds.Shinespark) is { } power)
            power.IsActive = true;
        _leftStanding = false;

        // While it flies no hurt colours her or is heard, and its glow is kept going.
        samus.HoldHurtForSpark();
        samus.KeepSparkGlow(samus.Values.SparkGlowUpdates);
        FlownFrom = samus.Position;
        Pixels gravity = Pixels.FromNumber(samus.Medium.Gravity);
        bool stoppedAcross = false, stoppedDown = false;
        if (_across != 0)
        {
            // Across, it gains the pull of gravity each update, up to its top speed, and then moves.
            Pixels faster = samus.DashSpeed + gravity;
            Pixels top = Pixels.FromNumber(samus.Values.ShinesparkTopSpeed);
            samus.BeGivenDash(faster >= top ? top : faster);

            // She moves as she always moves across: slowed by what clings to her, over slopes, and through what her
            // body breaks.
            Pixels height = samus.Position.Y;
            MoveResult across = samus.MoveAcrossBy(samus.Slowed(samus.DashSpeed) * _across);
            stoppedAcross = across.Blocked;
            if (samus.Decides(Decisions.SparkRunsOnFromSlopes) && _down == 0 && across.PutOnSlope && samus.Position.Y < height
                && samus.Input.IsHeld(_across > 0 ? GameAction.Right : GameAction.Left))
                return samus.RunOnFromSpark();

            // Flown straight across, what pulls her down, as quicksand does, does not move her: the cartridge's flight
            // across moves her by its own speed and what carries her across, and only its flights upward take the pull.
            if (_down == 0)
                _ = samus.TakeBlockPull();

            // The view lags her flight across by fifteen pixels at most.
            samus.Room.Session.Camera.CapFollowAcross(samus.Position.X, ViewLagAcross);
        }

        if (_down != 0)
        {
            // Upward its gain itself grows by gravity each update, gravity as it stands once she has moved across: a
            // block her move across reached that stops speed up and down stops gravity with it, as the cartridge's
            // submerging sand does. Its speed goes on growing, but it rises no more whole pixels in an update than its
            // most. The speed is her speed up or down, from rest at the launch: what limits that, as quicksand's rise
            // limit does, limits the spark's.
            _riseGain += samus.GravityNow;
            Pixels speed = (_fliesFalling ? samus.Velocity.Y : samus.Velocity.Y * _down) + _riseGain;
            Pixels rise = speed.Whole > samus.Values.ShinesparkMostRise ? speed.WithWhole(samus.Values.ShinesparkMostRise) : speed;

            // The speed it has gathered is her speed up or down, which a move across reads on the next update: a
            // rise's, or a fall's of that size where she flies as one falling.
            samus.Velocity = samus.Velocity.WithY(_fliesFalling ? speed : speed * _down);

            // Something solid in her way, that is no part of the room, is felt for first, and stops her where she is:
            // she is not brought up against it as an ordinary rise is, and nothing of the room is broken or met.
            // What a block that pulls gave her this update is part of the rise, as it is of any move of hers up or
            // down; the solid thing felt for is felt for over the same distance.
            Pixels climb = rise * _down + samus.TakeBlockPull();
            stoppedDown = samus.TryBodyDown(climb, samus.BodyMoves with { StoppedByTerrain = false }, out _).Blocked
                || samus.MoveDownBy(climb, clearsWay: true).Blocked;

            // And her flight upward by fourteen.
            samus.Room.Session.Camera.CapFollowUpOrDown(samus.Position.Y, ViewLagUp, risingOnly: true);
        }

        // A diagonal spark slides up a wall it meets, and ends only when it can rise no further.
        bool stopped = _down != 0 ? stoppedDown : stoppedAcross;

        // The tester's invincibility takes away only the spark's end for want of energy: it goes on costing her,
        // down to one.
        bool cannotDie = Assists.TesterAssists.Of(samus.Room.Session).Now(samus.Room.Session).Invincible;
        int energy = samus.Inventory.Amount(Amounts.Energy);
        bool spent = !cannotDie && energy < samus.Values.ShinesparkLeastEnergy;
        if (!samus.Decides(Decisions.SparkCostsNothing) && (cannotDie ? energy > 1 : !spent))
            samus.Inventory.Lose(Amounts.Energy, 1);
        if (!stopped && !spent)
            return null;
        _stage = Stage.Crashed;
        FlownFrom = null;

        // Her boost and her speed end as she crashes, and with them the rise the windup set her on, which a flight
        // across never turned into anything else. How far the echoes have circled is not started over.
        samus.EndBoost();
        samus.BeGivenDash(Pixels.Zero);
        samus.Velocity = PixelVelocity.Zero;
        samus.FallFromRest();
        samus.EndHurt();
        (_crash, _crashRadius) = (Crash.Expanding, 0);
        (_firstAngle, _secondAngle) = samus.Facing == Facing.Left ? (32, 160) : (224, 96);
        samus.Room.Session.Sounds.Request(Sounds.SamusHurt, channel: "samus");
        samus.Room.Session.Sounds.Request(Sounds.ShinesparkEnd, channel: "samus");
        if (samus.Values.ShinesparkEchoShot.Length == 0)
            return null;
        ShotType shot = ShotType.Read(samus.Room.Content, samus.Values.ShinesparkEchoShot);
        _firstEcho = Echo(samus, shot, _firstAngle);
        _secondEcho = Echo(samus, shot, _secondAngle);
        return null;
    }

    /// <inheritdoc/>
    public override void Exit(Player owner)
    {
        // Echoes the crash still has when she is taken out of it some other way go with it: circling, or drawn in
        // and waiting out its hold. Those it has let go are no longer its own.
        _firstEcho?.Dismiss(owner.Room);
        _secondEcho?.Dismiss(owner.Room);
        (_firstEcho, _secondEcho) = (null, null);

        // Taken out of a spark that has not crashed, as Draygon's claws take her out of a windup, she keeps the speed
        // across the spark had come to: it is her dash, from the windup's first update, and only the crash ends it. It
        // carries her on the first move of her own after it.

        // Her run's momentum, which no windup update had let go, is still hers: the cartridge's windup never clears its
        // flag. What she does next ends it as it would, and her boost with it, as standing does, where Draygon's death
        // stands her up out of a spark she ran into it with.
        if (_momentumToLetGo && !IsCrashing)
        {
            _momentumToLetGo = false;
            owner.HasMomentum = true;
        }
    }

    /// <summary>
    /// Lets the echoes go as far as her shots' places leave room: the second while a place is free, and the first only
    /// while two are. One let go takes a place until it has left the screen; one with no place is gone. The first, let
    /// go, leaves her height as what the next crash's echoes count their circling on from.
    /// </summary>
    private void LetGo(Samus samus, int firstAngle, int secondAngle)
    {
        if (_firstEcho is not { } first || _secondEcho is not { } second)
            return;
        // Each let go takes the cartridge's own place, over whatever shot holds it: the first the place before her
        // last, the second her last.
        int places = samus.Weapons.PlacesIn(samus.Values.ShinesparkEchoPool);
        // What is free goes by the count of her shots, as the cartridge's crash goes by its count and not by its slots.
        int free = places - samus.Weapons.PlacesCounted(samus.Values.ShinesparkEchoPool);
        if (free >= 2)
        {
            samus.Weapons.TakePlace(samus.Values.ShinesparkEchoPool, places - 2, first, samus.Room);
            first.Fly(firstAngle, samus.OrbitTravel);
            samus.OrbitTravel.LeaveHeight(samus.Position.Y.Whole);
        }
        else
        {
            first.Dismiss(samus.Room);
        }

        if (free >= 1)
        {
            samus.Weapons.TakePlace(samus.Values.ShinesparkEchoPool, places - 1, second, samus.Room);
            second.Fly(secondAngle, null);
        }
        else
        {
            second.Dismiss(samus.Room);
        }

        // Flying or gone, they are the crash's no longer.
        (_firstEcho, _secondEcho) = (null, null);
    }

    private static ShinesparkEcho Echo(Samus samus, ShotType shot, int angle)
    {
        var echo = shot.Launch(samus.Position, PixelVelocity.Zero, HitSide.Player, samus, samus) as ShinesparkEcho
            ?? throw new InvalidOperationException($"The shot \"{samus.Values.ShinesparkEchoShot}\" is not a shinespark echo's.");
        echo.Circle(samus, angle, 0);
        samus.Room.Spawn(echo);
        return echo;
    }

    /// <summary>Plays one update of the crash and returns whether it is over.</summary>
    private bool StepCrash(Samus samus)
    {
        // Under Redux each update of the echoes going out, round and in marks the backflip's count ($90:D34C).
        if (samus.Decides(Decisions.DamageBoostLifts) && _crash != Crash.Holding)
            samus.MarkCrashForBackflip();
        switch (_crash)
        {
            case Crash.Expanding:
                // They are out far enough once they had been before this step.
                bool farEnough = _crashRadius >= CrashCirclingRadius;
                _crashRadius += CrashRadiusStep;
                if (farEnough)
                    _crash = Crash.Circling;
                break;

            case Crash.Circling when samus.Decides(Decisions.SparkCrashDrawsIn):
                // Under Redux they draw in from the first update they would circle on ($90:D396).
                _crash = Crash.Contracting;
                break;

            case Crash.Circling:
                // Facing left they turn toward greater angles, facing right toward lesser ones.
                int turn = samus.Facing == Facing.Left ? CrashTurn : -CrashTurn;
                (_firstAngle, _secondAngle) = (_firstAngle + turn, _secondAngle + turn);
                if (samus.OrbitTravel.Advance())
                    _crash = Crash.Contracting;
                break;

            case Crash.Contracting:
                _crashRadius -= CrashRadiusStep;
                if (_crashRadius <= 0)
                {
                    (_crash, _crashRadius) = (Crash.Holding, 0);
                    _left = Countdown.Of(samus.Values.ShinesparkCrashUpdates);
                }

                break;

            default:
                // The hold is counted out in full, and the echoes are let go on the update after its last.
                if (_left.IsRunning)
                {
                    _left = _left.Stepped();
                    return false;
                }

                // The echoes are let go along the line the spark flew: to either side of it, or along a diagonal.
                (int first, int second) = _across == 0 ? (64, 192) : _down == 0 ? (0, 128) : _across > 0 ? (224, 96) : (32, 160);
                LetGo(samus, first, second);
                return true;
        }

        _firstEcho?.Circle(samus, _firstAngle, _crashRadius);
        _secondEcho?.Circle(samus, _secondAngle, _crashRadius);
        return false;
    }
}
