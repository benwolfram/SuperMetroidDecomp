using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Game.Compatibility;

namespace Game;

/// <summary>
/// The swing a latched grapple line holds Samus in, as the cartridge's line swings her (<c>$9B:C79D</c>): a line of a
/// set length that turns about what holds it, with her put where the line's end is. It is the line's: it runs on every
/// update the line swings, in her input's part of the update, whatever her own state, and her state is only what she
/// does with it. Swinging in her swinging pose (<see cref="GrapplingState"/>) she is nothing but the line's end. Held by
/// a line that took hold as a knockback's end gave her another pose, she keeps that pose and its movement, and the
/// swing puts her at the line's end before her own movement moves her on (the grapple speed keep).
/// <para>
/// She is put there by the whole pixel: the part of a pixel she had across and down stays hers, as the cartridge
/// writes her position and leaves her subposition. The line's angle is counted clockwise from straight up in 65536ths
/// of a turn, 256 to an angle step, and its turning in 256ths of a step an update.
/// </para>
/// <list type="bullet">
/// <item>A fresh press of up draws the line in and one of down lets it out, a few pixels an update from then on,
/// tried a pixel at a time against the ground at her hand's end or her feet's; the line draws itself in from the
/// moment it takes hold.</item>
/// <item>In the lower half of the turn a held direction pushes the swing, and kicks a still one hanging straight
/// down into motion.</item>
/// <item>Gravity is by quarter of the turn, not by the sine: whole in the lower two, a share in the upper two, and
/// none hanging straight down, where a slow swing stops. A small correction is added when the swing turns against
/// the side she hangs on.</item>
/// <item>The turn of an update is tried an angle step at a time against the ground at points along her body. A
/// strike leaves her in the middle of the last step that was clear and turns the swing back at half its speed, or
/// stops it when the line is at its shortest and the strike is by her hand; for a while after a bounce a fresh press
/// of the jump adds a kick the way the swing turns.</item>
/// <item>Under a liquid without the gravity suit the swing takes a share of gravity, of the push and of the kick,
/// and turns through a share of its speed. Whether she is under one is looked at after each update, for the next.</item>
/// </list>
/// </summary>
public sealed class GrappleSwing
{
    /// <summary>How many parts an angle step is divided into.</summary>
    private const int Parts = 256;

    /// <summary>The angle steps of a quarter, a half and three quarters of a turn, in parts.</summary>
    private const int QuarterTurn = Turns.PerTurn / 4 * Parts, HalfTurn = Turns.PerTurn / 2 * Parts, ThreeQuarterTurn = 3 * QuarterTurn;

    /// <summary>The parts in a whole turn.</summary>
    private const int WholeTurn = Turns.PerTurn * Parts;

    private readonly GrappleSwingRules _rules;

    /// <summary>The line's angle, clockwise from straight up, in parts of a step: none through a whole turn less one.</summary>
    private int _angle;

    /// <summary>How fast the angle changes each update, in parts of a step.</summary>
    private int _turning;

    /// <summary>What a held direction, gravity and the correction add to the turning on this update, and the jump's kick.</summary>
    private int _pushing;
    private int _pulling;
    private int _correcting;
    private int _kick;

    /// <summary>How long the line is, and how its length changes each update.</summary>
    private int _length;
    private int _lengthChange;

    /// <summary>The updates left of a bounce off the ground, in which the jump adds its kick.</summary>
    private int _bounceLeft;

    /// <summary>Whether the swing was last stopped by her hand on the shortest line, and has not turned freely since.</summary>
    private bool _restsByHand;

    /// <summary>Whether she was under a liquid, without the gravity suit, when last looked at.</summary>
    private bool _submerged;

    /// <summary>What holds the line, put within its block where the line leaves it when it is a block.</summary>
    private PixelPosition _anchor;

    /// <summary>Whether what holds the line is a block, within which its end is put, or an enemy, whose own place it is.</summary>
    private readonly bool _heldByBlock;

    /// <summary>
    /// The swing of a line of <paramref name="length"/> that took hold of <paramref name="anchor"/> with her at
    /// <paramref name="hungFrom"/>, held by a block or by an enemy (<paramref name="heldByBlock"/>): the angle is that
    /// of where she was, a whole step; a long line is shortened; and the line begins to draw itself in.
    /// </summary>
    public GrappleSwing(GrappleSwingRules rules, Player samus, PixelPosition anchor, bool heldByBlock, PixelPosition hungFrom, int length)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(samus);
        _rules = rules;
        (_anchor, _heldByBlock) = (anchor, heldByBlock);
        PixelOffset hanging = hungFrom - anchor;
        _angle = CartridgeAngles.AngleClockwiseFromUp(hanging.X.Whole, hanging.Y.Whole) * Parts;
        _length = length >= rules.Numbers.LongLine ? length - rules.Numbers.LongLineShortening : length;
        _lengthChange = rules.Numbers.Retraction;
        _submerged = IsSubmerged(samus);
    }

    /// <summary>The numbers the swing goes by.</summary>
    public GrappleSwingRules Rules => _rules;

    /// <summary>Whether the swing turns fast enough, either way, for the view to follow her slowly.</summary>
    public bool TurnsFast => Math.Abs(_turning) >= _rules.Numbers.FastTurning;

    /// <summary>
    /// Where the line ends by her as she swings: at the line's length from what holds it. Her body hangs from there,
    /// so it is where the line's pictures are laid from, not her arm's place for a shot. None before she is first placed.
    /// </summary>
    public PixelPosition? RopeStart { get; private set; }

    /// <summary>The whole angle step the line's angle lies in.</summary>
    public int WholeStep => _angle / Parts;

    /// <summary>Whether the swing hangs still and exactly straight down, from which letting go drops her.</summary>
    public bool HangsStill => _turning == 0 && _angle == HalfTurn;

    /// <summary>Which of <paramref name="ways"/> evenly spaced ways, counted round from straight up, lies nearest the line's whole step: one halfway between two is the later.</summary>
    public int Way(int ways) => (WholeStep * ways + Turns.PerTurn / 2) / Turns.PerTurn % ways;

    /// <summary>
    /// Stops <paramref name="owner"/> across and up and down as the line takes hold, and keeps a rise a rise: the
    /// cartridge clears her speeds there and leaves which way she was going up or down, so the view goes on leading
    /// a Samus caught on her way up for as long as she hangs.
    /// </summary>
    internal static void StopKeepingRise(Player owner)
    {
        bool rising = owner.IsRising;
        owner.Velocity = PixelVelocity.Zero;
        if (rising)
            owner.Rise(Pixels.Zero);
    }

    /// <summary>
    /// Takes her into her swinging pose: her speeds are cleared, the line's end is reckoned from where she now is in a
    /// liquid or not, and she is put at the line's end.
    /// </summary>
    public void TakeHer(Samus owner, SamusGrapple grapple)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(grapple);
        owner.LoseMomentum();
        _submerged = IsSubmerged(owner);
        StopKeepingRise(owner);
        PlaceFromLine(owner);
        grapple.ShowLineAs(WholeStep, _length);
    }

    /// <summary>
    /// Plays one update of the swing on <paramref name="owner"/>, whom <paramref name="grapple"/> holds: the input
    /// changes the line's length and pushes the swing, gravity pulls it, it turns, and she is put at the line's end.
    /// Returns the stop her hand came to, when it came to one of the exact angles the swing's data names; she is then
    /// not put at the line's end, and is left in that stop's pose.
    /// </summary>
    public GrappleSwingRules.Stop? Step(Samus owner, SamusGrapple grapple)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(grapple);

        // What holds the line may have moved; the line's end is reckoned from it afresh.
        _anchor = grapple.Anchor;
        TakeInput(owner);
        ChangeLength(owner);
        ReckonGravity();

        // The turning takes the push and gravity, and the correction where it turns against the side she hangs on:
        // turning back with the angle in the first half of the turn, or on with it in the second.
        int turning = _turning + _pushing + _pulling;
        if ((turning < 0) != (_angle >= HalfTurn))
            turning += _correcting;
        _turning = Math.Clamp(turning, -_rules.Numbers.MostTurning, _rules.Numbers.MostTurning);

        // A fresh press of the jump while a bounce lasts kicks the way the swing turns; a still swing takes none.
        if (_bounceLeft > 0 && owner.Input.WasPressed(GameAction.Jump))
            _kick = Math.Sign(_turning) * (_submerged ? _rules.Numbers.JumpKick / _rules.Numbers.SubmergedShare : _rules.Numbers.JumpKick);
        Turn(owner);

        // Stopped by her hand at one of the exact angles the swing's data names, she is left in that angle's pose.
        if (_restsByHand && _rules.Stops.FirstOrDefault(named => named.Angle == _angle) is { } stop)
            return stop;

        PlaceFromLine(owner);
        grapple.ShowLineAs(WholeStep, _length);
        _submerged = IsSubmerged(owner);
        return null;
    }

    /// <summary>Where a stop the swing came to leaves her: its place from what holds the line.</summary>
    public PixelPosition PlaceOf(GrappleSwingRules.Stop stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        return _anchor + stop.Place;
    }

    /// <summary>
    /// The speed she flies off at as she lets go of a swing that is not hanging still: twice the swing's speed, down by
    /// the sine of the line's angle, and across by the sine of the angle a quarter turn back, less a few steps for each
    /// whole step of the swing's speed; and the way she then faces, left when the swing turned on and right when it
    /// turned back.
    /// </summary>
    public (PixelVelocity Velocity, Facing Facing) Release()
    {
        int twice = _turning * 2;
        long down = (long)CartridgeAngles.SignedSine(WholeStep) * twice;
        int wholeSteps = Math.Abs(_turning) / Parts;
        int lead = _rules.Numbers.ReleaseLead - _rules.Numbers.ReleaseLeadPerStep * wholeSteps;
        long across = Math.Abs((long)CartridgeAngles.SignedSine(Turns.Wrap(WholeStep - lead)) * twice);
        Facing facing = _turning >= 0 ? Facing.Left : Facing.Right;
        return (new PixelVelocity(FromFractions(facing == Facing.Left ? -across : across), FromFractions(down)), facing);
    }

    /// <summary>
    /// The line's length changes on a fresh press of up or down, and stays changing; a held direction pushes the
    /// swing only through the lower half of the turn.
    /// </summary>
    private void TakeInput(Player owner)
    {
        if (owner.Input.WasPressed(GameAction.Up))
        {
            if (_length != 0)
                _lengthChange = -_rules.Numbers.LengthStep;
        }
        else if (owner.Input.WasPressed(GameAction.Down))
        {
            if (_length < _rules.Numbers.LengthCap)
                _lengthChange = _rules.Numbers.LengthStep;
            else
                _length = _rules.Numbers.LengthCap;
        }

        _pushing = 0;
        if (_angle < QuarterTurn || _angle >= ThreeQuarterTurn)
            return;
        int push = _submerged ? _rules.Numbers.Push / _rules.Numbers.SubmergedShare : _rules.Numbers.Push;
        bool still = HangsStraightDown && _turning == 0;
        if (owner.Input.IsHeld(GameAction.Left))
        {
            if (still)
                _turning = _rules.Numbers.StillKick;
            _pushing = push;
        }
        else if (owner.Input.IsHeld(GameAction.Right))
        {
            if (still)
                _turning = -_rules.Numbers.StillKick;
            _pushing = -push;
        }
    }

    /// <summary>
    /// Walks the line's length toward what its change asks, a pixel at a time, testing her hand's end when it shortens
    /// and her feet's when it lengthens, and keeps the last length that fitted. A bound reached ends the change; a
    /// strike leaves it, to be tried again on the next update.
    /// </summary>
    private void ChangeLength(Player owner)
    {
        if (_lengthChange == 0)
            return;
        int target = _length + _lengthChange, direction, probe;
        if (_lengthChange < 0)
        {
            (direction, probe) = (-1, _rules.Numbers.ShorteningProbe);
            if (target < _rules.Numbers.Shortest)
                (target, _lengthChange) = (_rules.Numbers.Shortest, 0);
        }
        else
        {
            (direction, probe) = (1, _rules.Numbers.LengtheningProbe);
            if (target >= _rules.Numbers.LongestLetOut)
                (target, _lengthChange) = (_rules.Numbers.LongestLetOut, 0);
        }

        int length = _length;
        while (length != target)
        {
            int candidate = length + direction;
            if (Strikes(owner, PointAt(WholeStep, candidate + probe)))
                break;
            length = candidate;
        }

        _length = length;
    }

    /// <summary>
    /// Gravity and the correction for this update, by the quarter of the turn the angle lies in: whole below the
    /// level of what holds the line and a share above it, each swinging her back toward hanging straight down, where
    /// there is neither and a slow swing stops. Under a liquid gravity is a share of itself first.
    /// </summary>
    private void ReckonGravity()
    {
        int gravity = _submerged ? _rules.Numbers.Gravity / _rules.Numbers.SubmergedShare : _rules.Numbers.Gravity;
        int correction = _rules.Numbers.Correction;
        if (_angle >= ThreeQuarterTurn)
        {
            (_correcting, _pulling) = (-(correction / _rules.Numbers.UpperShare), -(gravity / _rules.Numbers.UpperShare));
        }
        else if (_angle >= HalfTurn)
        {
            if (HangsStraightDown)
            {
                (_correcting, _pulling) = (0, 0);
                if (Math.Abs(_turning) < _rules.Numbers.RestingTurning)
                    _turning = 0;
            }
            else
            {
                (_correcting, _pulling) = (-correction, -gravity);
            }
        }
        else if (_angle >= QuarterTurn)
        {
            (_correcting, _pulling) = (correction, gravity);
        }
        else
        {
            (_correcting, _pulling) = (correction / _rules.Numbers.UpperShare, gravity / _rules.Numbers.UpperShare);
        }
    }

    /// <summary>
    /// Turns the line by this update's turning and kick, an angle step at a time, testing the points along her body
    /// at each step. A strike leaves the angle in the middle of the last step that was clear: on the shortest line, by
    /// her hand, the swing stops; otherwise it turns back at half its speed and the jump's kick may be added for a
    /// while. With nothing struck the whole turn is kept, a bounce ages and the kick dies away.
    /// </summary>
    private void Turn(Player owner)
    {
        int combined = _turning + _kick;
        int turn = _submerged ? combined * _rules.Numbers.SubmergedTurnShare / _rules.Numbers.SubmergedTurnParts : combined;
        if (turn == 0)
            return;
        int target = Wrapped(_angle + turn);
        int targetStep = target / Parts, safe = WholeStep, way = Math.Sign(combined);
        while (safe != targetStep)
        {
            int candidate = Turns.Wrap(safe + way);
            if (StruckPoint(owner, candidate) is { } struck)
            {
                _angle = safe * Parts + Parts / 2;
                if (_length == _rules.Numbers.Shortest && struck < _rules.Numbers.StoppingPoints)
                {
                    (_turning, _kick, _restsByHand) = (0, 0, true);
                }
                else
                {
                    _bounceLeft = _rules.Numbers.BounceUpdates;
                    (_turning, _kick) = (ReversedAtHalf(_turning), ReversedAtHalf(_kick));
                }

                return;
            }

            safe = candidate;
        }

        (_angle, _restsByHand) = (target, false);
        if (_bounceLeft > 0)
            _bounceLeft--;
        _kick = _kick < 0 ? Math.Min(0, _kick + _rules.Numbers.KickDecay) : Math.Max(0, _kick - _rules.Numbers.KickDecay);
    }

    /// <summary>Half a speed the other way, the half rounded toward below nothing before it is turned about.</summary>
    private static int ReversedAtHalf(int speed) => -(int)Math.Floor(speed / 2.0);

    /// <summary>Which of the points along her body, counted from her hand, first strikes the ground with the line at an angle step; none when all are clear.</summary>
    private int? StruckPoint(Player owner, int step)
    {
        for (int point = 0; point < _rules.Numbers.BodyPoints; point++)
        {
            // Each point felt for meets the block it lies in, up to the one that strikes: one that hurts whoever meets
            // it, a spike or spike air, hurts her as the cartridge's swing is hurt at the points it tries.
            PixelPosition felt = PointAt(step, _length + (point + 1) * _rules.Numbers.BodyPointSpacing);
            owner.MeetBlocksAt(felt);
            if (Strikes(owner, felt))
                return point;
        }

        return null;
    }

    /// <summary>
    /// The point a distance along the line's direction at an angle step, from what holds the line. A block that holds
    /// it is first put within itself where the line leaves it, a pixel nearer its start on an axis the line runs back
    /// along, and stays there; an enemy holds it at its own place (<c>$94:A957</c>).
    /// </summary>
    private PixelPosition PointAt(int step, int distance)
    {
        int across = CartridgeAngles.SignedSine(step), down = CartridgeAngles.SignedSine(step - Turns.PerTurn / 4);
        _anchor = Held(_rules, _anchor, _heldByBlock, across, down);
        return PixelPosition.FromWhole(_anchor.X.Whole + across * distance / 256, _anchor.Y.Whole + down * distance / 256);
    }

    /// <summary>
    /// Where the end of a line of a length lies, at an angle step from what holds it, a block that holds it put
    /// within itself where the line leaves it: for a connection that does not swing.
    /// </summary>
    internal static PixelPosition EndOfLine(GrappleSwingRules rules, PixelPosition anchor, bool heldByBlock, int step, int length)
    {
        int across = CartridgeAngles.SignedSine(step), down = CartridgeAngles.SignedSine(step - Turns.PerTurn / 4);
        PixelPosition held = Held(rules, anchor, heldByBlock, across, down);
        return PixelPosition.FromWhole(held.X.Whole + across * length / 256, held.Y.Whole + down * length / 256);
    }

    /// <summary>
    /// What holds the line, as the line's direction meets it: a block, within itself, a pixel nearer its start on an
    /// axis the line runs back along; an enemy, at its own place.
    /// </summary>
    private static PixelPosition Held(GrappleSwingRules rules, PixelPosition anchor, bool heldByBlock, int across, int down) =>
        !heldByBlock ? anchor : PixelPosition.FromWhole(
            BlockStart(anchor.X.Whole) + (across < 0 ? rules.Numbers.AnchorTowardNegative : rules.Numbers.AnchorTowardPositive),
            BlockStart(anchor.Y.Whole) + (down < 0 ? rules.Numbers.AnchorTowardNegative : rules.Numbers.AnchorTowardPositive));

    /// <summary>Where the block a pixel lies in starts.</summary>
    private static int BlockStart(int pixel) => pixel & ~15;

    /// <summary>Whether the block at a point stops the swing: anything solid does, a slope as a wall.</summary>
    private static bool Strikes(Player owner, PixelPosition point) =>
        owner.Room.Terrain.IsSolidIn(new PixelRect(point.X.Whole, point.Y.Whole, 1, 1), SlopeTreatment.Wall);

    /// <summary>
    /// Puts her where the line's end is: at the line's length from what holds it, and from there by the way the line
    /// runs and the way she faces. The view follows the placement by no more than its cap, as the cartridge's swing
    /// has it after every placement (<c>$9B:BE98</c>).
    /// </summary>
    private void PlaceFromLine(Samus owner)
    {
        PixelPosition end = PointAt(WholeStep, _length);
        IReadOnlyList<PixelOffset> places = owner.Facing == Facing.Left ? _rules.BodyLeft : _rules.BodyRight;
        PixelPosition place = end + places[Way(places.Count)];
        owner.Position = new PixelPosition(owner.Position.X.WithWhole(place.X.Whole), owner.Position.Y.WithWhole(place.Y.Whole));
        RopeStart = end;
        owner.CapViewAfterPlacing();
    }

    /// <summary>Whether a liquid slows her swing: she is in one without the suit that lets her move freely in it.</summary>
    private static bool IsSubmerged(Player owner) => owner.IsHinderedByLiquid;

    /// <summary>Whether the line's angle lies in the step of hanging straight down.</summary>
    private bool HangsStraightDown => WholeStep == Turns.PerTurn / 2;

    private static int Wrapped(int angle) => ((angle % WholeTurn) + WholeTurn) % WholeTurn;

    /// <summary>A distance from a count of 65536ths of a pixel.</summary>
    private static Pixels FromFractions(long fractions)
    {
        long whole = Math.DivRem(fractions, Pixels.FractionsPerPixel, out long fraction);
        if (fraction < 0)
        {
            fraction += Pixels.FractionsPerPixel;
            whole--;
        }

        return Pixels.FromParts((int)whole, (int)fraction);
    }
}
