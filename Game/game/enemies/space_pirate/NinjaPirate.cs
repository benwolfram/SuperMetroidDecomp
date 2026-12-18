using System.Globalization;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A ninja Space Pirate: it holds one of two posts at either end of a room. Roused, it throws its claws at Samus,
/// kicks her if she comes close, somersaults to its other post when she stands between them, and from there dives
/// at her with a kick and runs back. A shot coming near makes it flinch out of the way.
/// </summary>
/// <remarks>
/// Its timelines, each ending "_left" or "_right", are "awaiting", "active", "flinch", "kick", "claw_attack",
/// "spin_jump", "divekick_jump", "divekick_dive", "walk_to_post" and "land". Their cues are
/// "state:&lt;still|awaiting|active|ready&gt;", which sets what it is doing; "state:&lt;spin_rising|dive_jump|dive|
/// walk_to_post&gt;:&lt;left|right&gt;", which sets it moving that way; "start_active", which turns it to face Samus;
/// "reset_spin" and "start_dive", which ready a somersault and a dive; and "claw:&lt;left|right&gt;:&lt;across&gt;:
/// &lt;down&gt;", which throws a claw from that far off its middle; and "shade:&lt;gold|own&gt;", which shows it in
/// the colours of "gold_colours", the gold wall pirates' its dive-kick flashes in, or in its own again. Its shot is "claw".
/// </remarks>
public partial class NinjaPirate : SpacePirate, ITurnsShots
{
    /// <inheritdoc/>
    public override NinjaPirateValues Values => (NinjaPirateValues)base.Values;

    /// <inheritdoc/>
    protected override NinjaPirateValues NewValues() => new();

    /// <summary>What a box of the gold one's picture does with a beam or a missile.</summary>
    private enum Box
    {
        /// <summary>What its data's reactions say.</summary>
        Plain,

        /// <summary>What its data's reactions say where the shot would harm it; a shot that would not is turned away.</summary>
        Vulnerable,

        /// <summary>Every shot is turned away.</summary>
        Armour,
    }

    /// <summary>
    /// What each box of the gold one does with a shot, by its pose and the hurtbox struck. Only the gold one's data
    /// says ("shots" in a pose): the silver one's boxes all answer as its reactions say.
    /// </summary>
    private readonly Dictionary<(string Pose, string Part), Box> _boxes = [];

    /// <summary>The colours its dive-kick flashes it in ("gold_colours"), shown under <see cref="GoldColours"/>.</summary>
    private Engine.Ui.ColourChange _gold = Engine.Ui.ColourChange.None;

    /// <summary>The name its gold colours are shown under, which its gold glow glows with.</summary>
    private const string GoldColours = "Gold";

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _gold = Engine.Ui.ColourChange.From(Values.GoldColours);
        _boxes.Clear();
        foreach ((string name, PiratePoseData pose) in Values.Poses)
        {
            foreach ((string part, string answer) in pose.Shots ?? [])
            {
                _boxes[(name, part)] = answer switch
                {
                    "plain" => Box.Plain,
                    "vulnerable" => Box.Vulnerable,
                    "armour" => Box.Armour,
                    string other => throw new InvalidDataException($"The part \"{part}\" of the pose \"{name}\" answers shots as \"{other}\", which is not \"plain\", \"vulnerable\" or \"armour\"."),
                };
            }
        }
    }

    /// <summary>
    /// The gold one answers a hit by the box of its picture it lands on. A bomb's blast does nothing to it on any.
    /// A beam, missile or super missile on its armour is turned away, and so is one on a vulnerable box that would do
    /// it no harm; it then cannot be hit for a few updates. Anything else is answered as its reactions say.
    /// </summary>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        ArgumentNullException.ThrowIfNull(hit);
        ArgumentNullException.ThrowIfNull(part);
        if (IsDead || !_boxes.TryGetValue((Pose, part.Name.ToString()), out Box box))
            return base.TakeHit(hit, part);
        if (hit.Carries(new HitKind(HitKinds.Bomb)))
            return HitResult.Ignored;
        bool shot = hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]);
        if (!shot || box == Box.Plain || (box == Box.Vulnerable && DamageOf(ReactionTo(hit, part), hit) > 0))
            return base.TakeHit(hit, part);
        BeUnhittableFor(Values.ReflectUnhittableUpdates);
        Sound(Values.ReflectSound);
        return HitResult.TurnedBack;
    }

    /// <summary>A shot fired level goes up and away from the way it came; any other goes straight down.</summary>
    public (int Across, int Down) TurnedWay(Hit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        return hit.Direction.Y.IsZero && !hit.Direction.X.IsZero ? (hit.Direction.X.IsNegative ? 1 : -1, -1) : (0, 1);
    }

    /// <summary>Whether the post it starts at is the left one.</summary>
    [Export]
    public bool StartsAtLeftPost { get; set; }

    /// <summary>How far apart its two posts are, in pixels.</summary>
    [Export]
    public int PostDistance { get; set; } = 128;

    /// <inheritdoc/>
    protected override void OnDied()
    {
        // Each is placed by a fresh random number, as far as sixteen pixels off either way.
        for (int drop = 0; drop < Values.ScatteredDrops; drop++)
        {
            RandomDraw draw = Random.Draw();
            Drop(Drops, PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole) + PixelOffset.FromWhole(draw.Part(0, 5) - 16, draw.Part(8, 5) - 16));
        }
    }

    private enum Doing
    {
        Still,
        Awaiting,
        Active,
        SpinRising,
        SpinFalling,
        Ready,
        DiveJump,
        Dive,
        WalkToPost,
    }

    /// <summary>
    /// How its fall through a dive is tried, as the cartridge moves an enemy down: only where it would end, and sloped
    /// ground that holds things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Falls =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    private Doing _doing;
    private Facing _heading;
    private int _leftPost;
    private int _rightPost;
    private int _midpoint;
    private int _floorY;
    private Pixels _spinSpeed;
    private Pixels _diveSpeed;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play(StartsAtLeftPost ? "awaiting_right" : "awaiting_left");
        int left = StartsAtLeftPost ? Position.X.Whole : Position.X.Whole - PostDistance;
        _midpoint = left + PostDistance / 2;
        // Its posts are moved to where a somersault, gaining speed to the middle, really carries it.
        Pixels wanted = Pixels.FromWhole(PostDistance / 2), speed = Pixels.Zero, covered = Pixels.Zero, change = Pixels.FromNumber(Values.SpinSpeedChange);
        do
        {
            speed += change;
            covered += speed;
        }
        while (covered < wanted);
        _rightPost = _midpoint + covered.Whole;
        _leftPost = _midpoint - covered.Whole;
        Position = PixelPosition.FromWhole(StartsAtLeftPost ? _leftPost : _rightPost, Position.Y.Whole);
        _floorY = Position.Y.Whole;
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (TakePose(cue))
            return;
        string[] parts = cue.Split(':');
        switch (parts[0])
        {
            case "state":
                _doing = parts[1] switch
                {
                    "still" => Doing.Still,
                    "awaiting" => Doing.Awaiting,
                    "active" => Doing.Active,
                    "ready" => Doing.Ready,
                    "spin_rising" => Doing.SpinRising,
                    "dive_jump" => Doing.DiveJump,
                    "dive" => Doing.Dive,
                    "walk_to_post" => Doing.WalkToPost,
                    _ => throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no state named \"{parts[1]}\"."),
                };
                if (parts.Length > 2)
                    _heading = parts[2] == "left" ? Facing.Left : Facing.Right;
                break;
            case "start_active":
                Play(Sided("active", FacingSamus), restart: true);
                break;
            case "reset_spin":
                _spinSpeed = Pixels.Zero;
                break;
            case "start_dive":
                _diveSpeed = Pixels.FromWhole(Values.DiveStartSpeed);
                break;
            case "shade":
                ActorVisual visual = Visual ?? throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no visual to shade.");
                (parts[1] switch
                {
                    "gold" => _gold,
                    "own" => Engine.Ui.ColourChange.None,
                    _ => throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no shading named \"{parts[1]}\"."),
                }).ShowOn(visual, GoldColours);
                break;
            case "claw":
                Facing thrown = parts[1] == "left" ? Facing.Left : Facing.Right;
                PixelPosition from = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole)
                    + PixelOffset.FromWhole(int.Parse(parts[2], CultureInfo.InvariantCulture), int.Parse(parts[3], CultureInfo.InvariantCulture));
                Fire("claw", from, new PixelVelocity(thrown.Toward(Shot("claw").Speed), Pixels.Zero));
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Pixels spinChange = Pixels.FromNumber(Values.SpinSpeedChange), diveChange = Pixels.FromNumber(Values.DiveSpeedChange);
        bool right = _heading == Facing.Right;
        switch (_doing)
        {
            case Doing.Still:
                return;

            case Doing.Awaiting:
                if (Math.Abs(Position.X.Whole - Target.X.Whole) >= Values.ActivationDistance)
                    Flinches();
                else
                    Play(Sided("active", FacingSamus), restart: true);
                return;

            case Doing.Active:
                if (Flinches() || Kicks())
                    return;
                if (Math.Abs(_midpoint - Target.X.Whole) < Values.MidpointDistance)
                {
                    Play(Position.X.Whole == _leftPost ? "spin_jump_right" : "spin_jump_left", restart: true);
                    return;
                }

                // Every so often it throws its claws, if Samus is on the side its post faces.
                if (Updates % Values.ClawAttackEvery != 0)
                    return;
                if (Position.X.Whole == _leftPost)
                {
                    if (Position.X.Whole >= Target.X.Whole)
                        Play("claw_attack_left", restart: true);
                }
                else if (Position.X.Whole < Target.X.Whole)
                {
                    Play("claw_attack_right", restart: true);
                }

                return;

            case Doing.SpinRising:
                Position += PixelOffset.FromWhole(right ? _spinSpeed.Whole : -_spinSpeed.Whole, -Values.SpinClimbStep);
                _spinSpeed += spinChange;
                if (right ? Position.X.Whole >= _midpoint : Position.X.Whole < _midpoint)
                    _doing = Doing.SpinFalling;
                return;

            case Doing.SpinFalling:
                Position += PixelOffset.FromWhole(right ? _spinSpeed.Whole : -_spinSpeed.Whole, Values.SpinClimbStep);
                _spinSpeed -= spinChange;
                if (!_spinSpeed.IsZero)
                    return;
                _doing = Doing.Still;
                Position = new PixelPosition(Position.X.WithWhole(right ? _rightPost : _leftPost), Position.Y);
                Play(Sided("land", _heading), restart: true);
                LeaveDust();
                return;

            case Doing.Ready:
                if (Flinches() || Kicks() || Math.Abs(_midpoint - Target.X.Whole) >= Values.MidpointDistance)
                    return;
                // It draws until a number lets it go: one time in four it draws again.
                while (Random.Draw().Part(0, 2) == 0)
                {
                }

                Play(Position.X.Whole == _leftPost ? "divekick_jump_right" : "divekick_jump_left", restart: true);
                return;

            case Doing.DiveJump:
                Position -= PixelOffset.FromWhole(0, _diveSpeed.Whole);
                _diveSpeed -= diveChange;
                if (!_diveSpeed.IsNegative)
                    return;
                _doing = Doing.Dive;
                Play(Sided("divekick_dive", _heading), restart: true);
                _diveSpeed = Pixels.FromWhole(Values.DiveStartSpeed);
                return;

            case Doing.Dive:
                Position += PixelOffset.FromWhole(right ? Values.DiveStep : -Values.DiveStep, 0);
                // The cartridge falls by the speed's whole pixels and counts its 256ths of a pixel only as 65536ths.
                bool landed = Room.Mover.MoveDown(MovingBody(), Pixels.FromParts(_diveSpeed.Whole, _diveSpeed.Fraction / 256), Falls).Blocked;
                if (!landed)
                {
                    _diveSpeed -= diveChange;
                    landed = _diveSpeed.IsNegative || _diveSpeed.Whole == 0;
                }

                if (!landed)
                    return;
                _doing = Doing.WalkToPost;
                Play(Sided("walk_to_post", _heading), restart: true);
                Position = new PixelPosition(Position.X, Position.Y.WithWhole(_floorY));
                LeaveDust();
                return;

            case Doing.WalkToPost:
                Position += PixelOffset.FromWhole(right ? Values.ReturnStep : -Values.ReturnStep, 0);
                if (right ? Position.X.Whole < _rightPost : Position.X.Whole >= _leftPost)
                    return;
                Position = new PixelPosition(Position.X.WithWhole(right ? _rightPost : _leftPost), Position.Y);
                Play(Sided("land", _heading), restart: true);
                _doing = Doing.Still;
                return;

            default:
                throw new InvalidOperationException($"Undefined ninja pirate stage {_doing}.");
        }
    }

    /// <summary>The collider it moves by.</summary>
    private Collider MovingBody() => Body ?? throw new InvalidOperationException($"The ninja pirate \"{Name}\" has no body collider.");

    /// <summary>The name of one of its timelines for a side.</summary>
    private static string Sided(string timeline, Facing side) => side == Facing.Left ? $"{timeline}_left" : $"{timeline}_right";

    // Its own and not the engine's side of the player, which is right where the two stand in one pixel column.
    /// <summary>The way it turns to face Samus: right only while her whole pixel lies right of its own, as on the cartridge.</summary>
    private Facing FacingSamus => Position.X.Whole < Target.X.Whole ? Facing.Right : Facing.Left;

    /// <summary>
    /// Flinches, facing Samus, if the shot it watches has come near; returns whether it did. It watches one shot: the
    /// one still flying in the highest of her shots' places that holds one, and no other when that one is far off.
    /// </summary>
    private bool Flinches()
    {
        if (((IShoots)Room.Player).HighestShotStands(flyingOnly: true) is not { } shot
            || Math.Abs(shot.X.Whole - Position.X.Whole) >= Values.FlinchDistance || Math.Abs(shot.Y.Whole - Position.Y.Whole) >= Values.FlinchDistance)
        {
            return false;
        }

        Play(Sided("flinch", FacingSamus), restart: true);
        return true;
    }

    /// <summary>Kicks, facing Samus, if she is close by whole pixels; returns whether it did.</summary>
    private bool Kicks()
    {
        if (Math.Abs(Target.X.Whole - Position.X.Whole) >= Values.KickDistance || Math.Abs(Target.Y.Whole - Position.Y.Whole) >= Values.KickDistance)
            return false;
        Play(Sided("kick", FacingSamus), restart: true);
        return true;
    }

    /// <summary>Leaves a puff of dust to either side of its feet.</summary>
    private void LeaveDust()
    {
        if (Values.LandingDustEffect.Length == 0)
            return;
        LeaveEffect(Values.LandingDustEffect, PixelPosition.FromWhole(Position.X.Whole - Values.LandingDustSpread, Position.Y.Whole + Values.LandingDustDrop));
        LeaveEffect(Values.LandingDustEffect, PixelPosition.FromWhole(Position.X.Whole + Values.LandingDustSpread, Position.Y.Whole + Values.LandingDustDrop));
    }
}
