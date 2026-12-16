using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Samus's grapple beam: a line fired the way she aims that reaches out until it finds something to latch onto, runs
/// out of reach, or meets a wall. Latched, it holds her while she swings: the swing is the line's
/// (<see cref="Swinging"/>), and her swinging pose is her <see cref="GrapplingState"/>. It is a child of Samus, and
/// what it latches onto it asks only through <see cref="ILatchable"/> and the terrain's block rules.
/// </summary>
/// <remarks>
/// Reaching out, it goes as the cartridge's does. The update it is fired on only begins it. On each update after, with
/// the attack still held, its length is counted on by a set amount, and at its reach it is given up; what can be
/// latched or is hurt by it is looked for at its end as it stands, and an enemy it neither holds nor destroys stops
/// it there; then its end moves in equal substeps, a quarter of
/// its speed each, and the block at the end is asked after each: one that holds the line takes it at once, but one
/// that only stops it gives the line up only if it is the last substep's, so a thin wall crossed within an update
/// does not stop it. A line given up while reaching out ends on the update after, when its end is heard. While it is
/// out her beams' colours are those of the beams its data names, and her own again as it ends.
/// <para>
/// Before each of those steps the line looks at her, as the cartridge's looks at her pose (<c>$9B:B861</c>). In a
/// state it cannot reach out of it ends at once. Aiming or facing another way than it was fired, it is fired
/// afresh that way if it was fired within the last few updates (<see cref="RefireUpdates"/>), its end heard and
/// then its firing, and ends at once if it was fired longer ago.
/// </para>
/// <para>
/// It is shown by the cartridge's own pictures, in her colours, in front of every tile of the room: a chain of the line's pictures from where it leaves
/// her toward its end, one for every so many pixels of its counted length and at least one, each showing the
/// picture before its neighbour's in a pattern that steps on as one; and its end's picture at its end, stepping
/// through its own. Which set of the line's pictures shows is by the line's angle. Nothing of it shows on the
/// update it is given up or let go.
/// </para>
/// </remarks>
public partial class SamusGrapple : Node2D
{
    /// <summary>How far the line reaches out each update, as a number of pixels, fired straight across, up or down.</summary>
    [Export]
    public double ExtendSpeed { get; set; } = 11.953125;

    /// <summary>How far the line reaches out along each axis each update, fired diagonally.</summary>
    [Export]
    public double DiagonalExtendSpeed { get; set; } = 8.484375;

    /// <summary>How much its length is counted on each update it reaches out.</summary>
    [Export]
    public int LengthEachUpdate { get; set; } = 12;

    /// <summary>How many equal substeps its end moves in each update, the block at the end asked after each.</summary>
    [Export]
    public int Substeps { get; set; } = 4;

    /// <summary>The length at which a line that has met nothing is given up.</summary>
    [Export]
    public int Reach { get; set; } = 128;

    /// <summary>
    /// How many updates from its firing a line still reaching out is fired afresh when she aims another way: the
    /// update it is fired on is the first of them.
    /// </summary>
    [Export]
    public int RefireUpdates { get; set; } = 10;

    /// <summary>How far past an enemy's own size, each way, the line's end still reaches it, in pixels: the size of the line's end itself.</summary>
    private const int EnemyReach = 8;

    /// <summary>The damage the tip of the line does to what it touches.</summary>
    [Export]
    public int Damage { get; set; } = 1;

    /// <summary>The beams whose colours her beams' colours show while the line is out, as her colours name them.</summary>
    [Export]
    public string FiringBeams { get; set; } = "ice";

    /// <summary>How near the line's end a pickup must lie, across and down, for the line to take it up.</summary>
    [Export]
    public int PickupReach { get; set; } = 16;

    /// <summary>How many updates she is safe, and how many knocked back, once the line has touched what shocks it.</summary>
    [Export]
    public int ShockInvincibleUpdates { get; set; } = 96;

    /// <inheritdoc cref="ShockInvincibleUpdates"/>
    [Export]
    public int ShockKnockbackUpdates { get; set; } = 5;

    /// <summary>How many updates a pickup must have lain before the line can take it up.</summary>
    [Export]
    public int PickupDelay { get; set; } = 16;

    private enum Phase
    {
        /// <summary>Not out.</summary>
        Inactive,

        /// <summary>Reaching out.</summary>
        Firing,

        /// <summary>Given up while reaching out: it ends on the next update.</summary>
        CancelPending,

        /// <summary>Holding something.</summary>
        Latched,
    }

    private Samus? _samus;
    private Phase _phase;
    private PixelPosition _tip;
    private int _across;
    private int _down;

    /// <summary>The angle the line was fired along in a free aim, in 256ths of a turn (<see cref="Player.FreeHeading"/>); none where it went one of the eight ways.</summary>
    private int? _heading;

    /// <summary>The way she faced as the line was fired: a line fired straight up or down is another line facing the other way.</summary>
    private Facing _firedFacing;

    /// <summary>How many more of the line's steps find it still fired lately enough to be fired afresh.</summary>
    private int _refireLeft;

    /// <summary>Where the line leaves her, from her place, as it was fired.</summary>
    private PixelOffset _fromHer;

    /// <summary>How far the line's end has moved from where it left her, its part of a pixel kept.</summary>
    private PixelOffset _reached;

    /// <summary>The line's length as it is counted while it reaches out.</summary>
    private int _length;

    /// <summary>
    /// The update on which the line's step was spent by something else: its firing, which only begins it, or its being
    /// let go. The line's own step is not played on that update.
    /// </summary>
    private long _spentOn = -1;

    /// <summary>The update the line's own step was last played on: it is played once an update.</summary>
    private long _steppedOn = -1;

    /// <summary>
    /// Whether the line stands her where she is as it ends, on her next update: an enemy died with the line's end on
    /// it, or something asked the line to drop her (<see cref="Drop"/>), which it does whether it is out or not.
    /// </summary>
    private bool _standsHerAsItEnds;

    /// <summary>The least her body reaches above and below its middle for the line's end to stand her; lower, it crouches her.</summary>
    private const int StandsFromHalfHeight = 17;
    private ILatchable? _held;
    private Block? _heldBlock;
    private GrappleSwingRules? _swing;

    /// <summary>
    /// The line's pictures: how many pixels of its length each stands for, the updates each picture of its pattern
    /// shows and its first, the sets of its pictures with the set each angle step shows, its end's pictures and the
    /// updates each shows, and where a picture's corner lies from its middle.
    /// </summary>
    private sealed record LinePictures(
        int Spacing, int PictureUpdates, int FirstPictureUpdates, IReadOnlyList<IReadOnlyList<string>> Rope, IReadOnlyList<int> RopeOfAngle,
        IReadOnlyList<string> End, int EndUpdates, Vector2I Offset);

    private LinePictures? _line;
    private readonly List<ActorVisual> _links = [];
    private ActorVisual? _end;

    /// <summary>Where the line's pattern and its end's pictures stand, and the updates each has left.</summary>
    private int _ropePicture;
    private int _ropeLeft;
    private int _endPicture;
    private int _endLeft;

    /// <summary>The line's angle step and its length as whoever holds her by it last gave them, for its pictures.</summary>
    private int _lineAngle;
    private int _lineLength;

    /// <summary>Whether the line is out: reaching, given up and not yet ended, or latched.</summary>
    public bool IsOut => _phase != Phase.Inactive;

    /// <summary>Whether the line has hold of something.</summary>
    public bool IsLatched => _phase == Phase.Latched;

    /// <summary>Whether the flare where the line leaves her shows: while it reaches out and while it holds, and not on the update a line given up ends.</summary>
    public bool ShowsFlare => _phase is Phase.Firing or Phase.Latched;

    /// <summary>Where the line holds, when latched.</summary>
    public PixelPosition Anchor => _held?.LatchPoint ?? _tip;

    /// <summary>Whether what the line holds is a block, and not an enemy.</summary>
    public bool HoldsBlock => _heldBlock is not null;

    /// <summary>
    /// The line as it shows now, from where it leaves her to its end, in the room's pixels; null while none shows. What
    /// draws it otherwise than by its pictures (a bolt of lightning, the experiment of #3999) lays itself along it.
    /// </summary>
    internal (PixelPosition From, PixelPosition To)? ShownLine { get; private set; }

    /// <summary>The line's length as it was counted when it took hold.</summary>
    public int Length => _length;

    /// <summary>The numbers of the swing a latched line holds her in.</summary>
    public GrappleSwingRules Swing => _swing ?? throw new InvalidOperationException("The grapple beam's values were not read.");

    /// <summary>
    /// The swing the line holds her in, from the update it takes hold to swing her until it ends or comes to a stop
    /// that holds her in place; none otherwise. In her swinging pose it is her state's to play; in any other, as when a
    /// knockback's end gave her its pose on the update the line took hold, the line plays it on her itself.
    /// </summary>
    public GrappleSwing? Swinging { get; private set; }

    /// <summary>Whether she drops, standing, as the line ends on her next update: she let go of a swing hanging still in another pose than her swinging one.</summary>
    private bool _dropsHerAsItEnds;

    /// <summary>
    /// Her swinging pose, as the line asked it on the update it took hold, until that update has been played: it is
    /// hers only if that update takes it, as the cartridge's swinging pose is asked as a pose of an interruption,
    /// which the next update forgets.
    /// </summary>
    private GrapplingState? _swingAsked;

    /// <summary>Whether <paramref name="samus"/> holds on to the line: it has hold of something, the attack is held, and the grapple beam is still what she has in hand.</summary>
    internal static bool HoldsOn(Samus samus, SamusGrapple grapple) =>
        grapple.IsLatched && samus.Input.IsHeld(GameAction.Attack) && samus.Selected == Equipment.GrappleBeam;

    /// <summary>Ends the line's swing, as a stop that holds her in place does: the line holds her there and swings her no more.</summary>
    internal void EndSwing() => Swinging = null;

    /// <summary>Takes its values from Samus's data.</summary>
    /// <exception cref="InvalidDataException">The values cannot be used.</exception>
    public void ReadValues(SamusGrappleData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ExtendSpeed = data.ExtendSpeed.ToNumber();
        DiagonalExtendSpeed = data.ExtendDiagonalSpeed.ToNumber();
        LengthEachUpdate = data.LengthEachUpdate;
        Substeps = data.Substeps;
        PickupReach = data.PickupReach;
        PickupDelay = data.PickupDelay;
        ShockInvincibleUpdates = data.ShockInvincibleUpdates;
        ShockKnockbackUpdates = data.ShockKnockbackUpdates;
        Reach = data.Reach;
        Damage = data.Damage;
        FiringBeams = data.FiringBeams;
        _swing = GrappleSwingRules.From(data.Swing);
        GrappleLineData line = data.Line;
        _line = new LinePictures(
            line.Spacing, line.PictureUpdates, line.FirstPictureUpdates,
            [.. line.Rope.Select(set => (IReadOnlyList<string>)[.. set])],
            [.. line.RopeOfAngle],
            [.. line.End], line.EndUpdates,
            new Vector2I(line.Offset.X, line.Offset.Y));
    }

    /// <summary>
    /// The line's angle step, clockwise from straight up as her place lies from what holds it, and its length, as
    /// the state that holds her by it has them: its pictures go by these.
    /// </summary>
    public void ShowLineAs(int angleStep, int length) => (_lineAngle, _lineLength) = (Turns.Wrap(angleStep), length);

    /// <summary>
    /// Fires the line the way <paramref name="samus"/> aims, if it is not already out and has no drop of her still
    /// to make (<see cref="Drop"/>). It begins to reach out on the next update.
    /// </summary>
    public void Fire(Samus samus)
    {
        if (!IsOut && !_standsHerAsItEnds)
            Begin(samus);
    }

    /// <summary>
    /// Has the line drop <paramref name="samus"/>, as the cartridge's enemies ask of it whether a line is out or
    /// none (they set its step to <c>$9B:C8C5</c>): a line that is out stays as it is for this update, and on her
    /// next the line ends, heard as any line's end is, and she is stood where she is
    /// (<see cref="StandWhereSheIs"/>).
    /// </summary>
    public void Drop(Samus samus)
    {
        _samus = samus;
        _standsHerAsItEnds = true;
        EndOnNextUpdate();
    }

    /// <summary>Begins a line the way <paramref name="samus"/> aims, from nothing: it reaches out from the next update.</summary>
    private void Begin(Samus samus)
    {
        _samus = samus;
        (_across, _down) = samus.AimDirection;
        _heading = samus.FreeHeading;
        if (_heading is { } heading)
        {
            // Fired at a free angle it goes that way: the sign of each part of the way is kept for what asks only that.
            (int cosine, int sine) = Settings.FreeAim.Along(heading);
            (_across, _down) = (Math.Sign(cosine), Math.Sign(sine));
        }

        _firedFacing = samus.Facing;
        _refireLeft = RefireUpdates;
        _fromHer = samus.GrapplePoint - samus.Position;
        _tip = samus.GrapplePoint;
        _reached = PixelOffset.Zero;
        _length = 0;
        _standsHerAsItEnds = false;
        _phase = Phase.Firing;
        _spentOn = samus.Room.Session.UpdateNumber;

        // A line fired out of the flight off a swing let go of in her own pose ends that flight at once: her pose's
        // own movement moves her on this update, as the cartridge's firing gives her movement back to her pose.
        if (samus.MovedInsteadBy is GrappleReleaseBeneathAPose)
            samus.MovedInsteadBy = null;

        // Its pictures start over: the pattern's first holds an update longer than the rest, as the first drawing
        // of a line only takes the pattern up. Its angle is that of her place from where it is headed.
        if (_line is { } line)
            (_ropePicture, _ropeLeft, _endPicture, _endLeft) = (0, line.FirstPictureUpdates, 0, line.EndUpdates);
        (int lineAcross, int lineDown) = _heading is { } along ? Settings.FreeAim.Along(along) : (_across, _down);
        ShowLineAs(CartridgeAngles.AngleClockwiseFromUp(-lineAcross, -lineDown), 0);
        samus.Room.Session.Sounds.Request(Sounds.GrappleFire, channel: "weapons", priority: SoundPriority.WhenIdle);

        // Its firing, like a beam shot's, takes back the asking again of a charge's sound.
        samus.ForgetChargingSoundResume();
        samus.Colours.ShowBeams(samus.Colours.BeamsOf(FiringBeams));
    }

    /// <summary>
    /// Fires the line from a pose that aims nowhere, as a turn holding a shot handed out of a moonwalk is: as the
    /// cartridge's does, it is given up as it is begun, reaches out nowhere, and ends on the next update, heard as any
    /// line's end.
    /// </summary>
    public void FireAimingNowhere(Samus samus)
    {
        if (IsOut)
            return;
        _samus = samus;
        (_phase, _spentOn) = (Phase.CancelPending, samus.Room.Session.UpdateNumber);
    }

    /// <summary>Lets go of whatever the line holds and draws it in. Its end is heard whenever it was out, latched or not.</summary>
    public void Release()
    {
        if (IsOut && _samus is not null)
        {
            _samus.Room.Session.Sounds.Request(Sounds.GrappleRelease, channel: "weapons", priority: SoundPriority.Essential);
            _samus.ShowBeamColours();
        }

        _held?.Unlatched();
        _held = null;
        if (_heldBlock is not null && _samus is not null)
            _samus.Room.Terrain.LetGoOf(_heldBlock);
        _heldBlock = null;
        Swinging = null;
        _phase = Phase.Inactive;
    }

    /// <summary>
    /// Plays what of the line comes once she has moved: its end takes up the pickups in its reach, and the line is
    /// drawn from where she now is. Its own step, the reaching out and the taking hold, is played before the enemies
    /// act (<see cref="StepBeforeEnemies"/>).
    /// </summary>
    public void Step(Samus samus)
    {
        ForgetSwingNotTaken(samus);
        TakePickups(samus);
        ShowLine(samus);
    }

    /// <summary>
    /// Forgets her swinging pose if the update the line took hold on did not take it, as when the end of a knockback
    /// gave her its own pose there, which outranks it: the swing goes on all the same, on the pose she has
    /// (<see cref="SwingHerAsSheIs"/>), as the cartridge's does in the grapple speed keep.
    /// </summary>
    private void ForgetSwingNotTaken(Samus samus)
    {
        if (_swingAsked is not { } asked)
            return;
        _swingAsked = null;
        if (!ReferenceEquals(samus.State, asked))
            samus.WithdrawInterruption(asked);
    }

    /// <summary>
    /// While the line is out its end takes up every pickup that lies within its reach of it, across and down, once
    /// the pickup has lain its delay. A pickup is judged as its own turn of this update will find it: a turn older,
    /// and not at all on the update its time ends.
    /// </summary>
    private void TakePickups(Samus samus)
    {
        if (!IsOut)
            return;
        PixelPosition end = Anchor;
        foreach (Pickup pickup in samus.Room.Pickups.ToList())
        {
            int left = pickup.UpdatesLeft - 1;
            if (left <= 0 || left >= pickup.Type.LastsUpdates - PickupDelay)
                continue;
            if (Math.Abs(pickup.Position.X.Whole - end.X.Whole) < PickupReach && Math.Abs(pickup.Position.Y.Whole - end.Y.Whole) < PickupReach)
                pickup.Collect();
        }
    }

    /// <summary>
    /// Plays the line's own update, once an update, in the first part of hers, before her weapons fire and before the
    /// enemies act, from where her last move left her: as the cartridge plays the grapple's step in her input's part
    /// of the update. Reaching out, it is counted on, looks at its end for what it can latch or hurt, and moves its
    /// end in substeps, asking the block there after each. Letting go of the attack, its reach, or a block that stops
    /// it at the last substep gives it up, and it ends on the update after.
    /// </summary>
    public void StepBeforeEnemies(Samus samus)
    {
        // The update a line is fired on only begins it, and one let go on this update ends on the next.
        long update = samus.Room.Session.UpdateNumber;
        if (_spentOn == update || _steppedOn == update)
            return;
        _steppedOn = update;

        switch (_phase)
        {
            case Phase.Inactive:
                // Asked to drop her with no line out, it drops her all the same, and is heard as a line's end is.
                if (_standsHerAsItEnds)
                {
                    samus.Room.Session.Sounds.Request(Sounds.GrappleRelease, channel: "weapons", priority: SoundPriority.Essential);
                    StandWhereSheIs(samus);
                }

                return;
            case Phase.CancelPending:
                Release();
                if (_standsHerAsItEnds)
                    StandWhereSheIs(samus);
                if (_dropsHerAsItEnds)
                    DropHer(samus);
                return;
            case Phase.Latched:
                // A block that has broken away holds nothing.
                if (_heldBlock is { Broken: true })
                    Release();
                else if (Swinging is { } swing && samus.State is not GrapplingState)
                    SwingHerAsSheIs(samus, swing);
                return;
        }

        // Before its own step the line looks at her. A state it cannot reach out of ends it now; so does another
        // aim than it was fired with, unless it was fired lately enough to be fired afresh that way.
        if (_refireLeft > 0)
            _refireLeft--;
        if (CannotReachOutOf(samus.State))
        {
            Release();
            return;
        }

        bool turned = _heading is { } fired
            ? samus.FreeHeading is { } now && now != fired
            : samus.AimDirection != (_across, _down);
        if (turned || samus.Facing != _firedFacing)
        {
            if (_refireLeft == 0)
            {
                Release();
                return;
            }

            samus.Room.Session.Sounds.Request(Sounds.GrappleRelease, channel: "weapons");
            Begin(samus);
            return;
        }

        if (!samus.Input.IsHeld(GameAction.Attack) || samus.Selected != Equipment.GrappleBeam)
        {
            GiveUp();
            return;
        }

        _length += LengthEachUpdate;
        if (_length >= Reach)
        {
            GiveUp();
            return;
        }

        _lineLength = _length;

        // What can be latched, or is hurt by the line, is looked for at its end as it stands, before the end moves.
        Room room = samus.Room;
        var hit = new Hit(Damage, HitSide.Player, new HitKind(HitKinds.Grapple)) { Source = samus };
        var around = PixelRect.Around(_tip.X.Whole, _tip.Y.Whole, 2, 2);

        // An enemy is met by its own size and so far more each way, whatever its pose gives of it to be hit, as the
        // cartridge measures the line's end against it: the first so reached in the room's order, one no hit can
        // land on for the moment passed over. What is no enemy is met where the line's end lies.
        var reach = PixelRect.Around(_tip.X.Whole, _tip.Y.Whole, EnemyReach, EnemyReach);
        Enemy? reached = room.Enemies.FirstOrDefault(enemy => !enemy.IsDead && !enemy.IsSafeFromHits && enemy.OwnRect is { } own && own.Overlaps(reach));
        ILatchable? latchable = reached is ILatchable { CanBeLatched: true } enemyHeld
            ? enemyHeld
            : room.Collision.Overlapping(around, ColliderRole.Hurtbox, except: samus)
                .Concat(room.Collision.Overlapping(around, ColliderRole.Solid, except: samus))
                .Where(collider => collider.CollisionOwner is not Enemy)
                .Select(collider => collider.CollisionOwner as ILatchable)
                .FirstOrDefault(found => found is { CanBeLatched: true });
        if (latchable is not null)
        {
            Latch(samus, latchable, null);
            return;
        }

        // An enemy the line neither holds nor destroys stops it there: the line is given up before its end moves.
        // One it destroys, and anything that takes no notice of it, lets it go on.
        // The hit lands on the enemy reached, on whatever of it is there to be hit, and on whatever else lies at the
        // line's end that is no enemy.
        // What stands as part of the room, an item's shell or a door's cap, is no part of this: it is met as the end
        // moves into it, below, as the blocks it is on the cartridge. Nor is anything the enemies have launched: the
        // cartridge's line is tried against the enemies and the blocks and nothing else.
        var met = new List<(IHittable Target, Collider Part, HitResult Result)>(room.DeliverHit(
            hit, around, from: samus,
            landsOn: target => target is not (Enemy or Projectile) && !Engine.World.Room.IsStandingThing(target)));
        if (reached?.OwnRect is { } size)
            met.AddRange(room.DeliverHit(hit, size, from: samus, landsOn: target => ReferenceEquals(target, reached)));

        // What shocks the line hurts her through it, safe from her last hurt or not: its damage, which her suit
        // divides; her safety for the line's own count; and a knockback away from the way she faces, whichever side
        // of her it is on. The line is given up.
        if (met.Select(struck => struck.Target).OfType<IShocksGrapple>().FirstOrDefault() is { } shocking)
        {
            StopShort(shocking as Enemy);
            samus.Sap(new Hit(shocking.GrappleShock, HitSide.Enemies, HitKind.Contact));
            samus.BeInvincibleFor(ShockInvincibleUpdates);
            samus.KnockBack(samus.Facing, ShockKnockbackUpdates);
            GiveUp();
            return;
        }

        if (met.Any(struck => struck.Target is Enemy && struck.Result is HitResult.Absorbed or HitResult.Dud or HitResult.Touched or HitResult.TurnedBack))
        {
            StopShort(reached);
            GiveUp();
            return;
        }

        // A solid enemy with nothing of it there for the hit to land on stops the line too: the cartridge's line
        // meets an enemy by its size, whatever it is made of, and none that is solid lets it pass.
        if (reached is not null && !met.Any(struck => ReferenceEquals(struck.Target, reached))
            && EntityNode.CollidersOf(reached).Any(solid => solid.Enabled && solid.Role == ColliderRole.Solid))
        {
            StopShort(reached);
            GiveUp();
            return;
        }

        // The end moves a quarter of the line's speed at a time, the part of a pixel kept from one to the next.
        bool diagonal = _across != 0 && _down != 0;
        Pixels each = Pixels.FromNumber((diagonal ? DiagonalExtendSpeed : ExtendSpeed) / Substeps);
        PixelOffset step = _heading is { } heading
            ? PixelVelocity.AlongHeading(Pixels.FromNumber(ExtendSpeed / Substeps), heading).OverOneUpdate
            : new PixelOffset(each * _across, each * _down);
        bool stopped = false;
        for (int substep = 0; substep < Substeps; substep++)
        {
            _reached += step;
            PixelPosition end = samus.Position + _reached;
            _tip = PixelPosition.FromWhole(end.X.Whole, end.Y.Whole) + _fromHer;
            var point = new PixelRect(_tip.X.Whole, _tip.Y.Whole, 1, 1);
            Block? block = room.Terrain.BlocksIn(point).FirstOrDefault(found => found.Type.Contact is BlockContact.Latch or BlockContact.LatchOnce);
            if (block is not null)
            {
                _tip = PixelPosition.FromWhole(block.Rect.Left + block.Rect.Width / 2, block.Rect.Top + block.Rect.Height / 2);
                Latch(samus, null, block);
                return;
            }

            // A block the line's touch sets off is set off, and stops the line if it was solid as the line met it.
            stopped = room.Terrain.IsSolidIn(point, SlopeTreatment.Wall);
            room.Terrain.TakeHit(hit, point);

            // A thing standing as part of the room is a block to the line too: it is struck in the square the end has
            // moved into, at each of the line's four steps, and it stops the line as a solid block does.
            if (room.HasStandingSolidOver(point, samus))
            {
                int tile = room.Terrain.TileSize;
                var square = new PixelRect(
                    (int)Math.Floor(_tip.X.Whole / (double)tile) * tile, (int)Math.Floor(_tip.Y.Whole / (double)tile) * tile, tile, tile);
                room.DeliverHit(hit, square, from: samus, landsOn: Engine.World.Room.IsStandingThing);
                stopped = true;
            }

            // An item lying in sight is a block to the line on the cartridge, though none to her: one that nothing
            // covers stops the line whose end has moved into it.
            if (room.Objects.OfType<Engine.World.Objects.Item>().Any(item => !room.IsLeaving(item) && !item.IsCovered && item.Area.Overlaps(point)))
                stopped = true;
        }

        // Only the block at the last substep's end gives the line up. An enemy that died of the line's touch gives
        // it up whatever its end then moved into, and has it stand her where she is as it ends.
        bool killed = reached is not null && met.Any(struck => ReferenceEquals(struck.Target, reached) && struck.Result == HitResult.Destroyed);
        if (stopped || killed)
            GiveUp();
        _standsHerAsItEnds = killed;
    }

    /// <summary>
    /// Plays the line's swing on her in a pose other than her swinging one, as the cartridge's swing plays on whatever
    /// pose a knockback's end gave her as the line took hold (the grapple speed keep): it puts her at the line's end,
    /// and her own movement then moves her on from there. Letting go leaves her the pose and gives her the swing's speeds,
    /// with the flight off a swing moving her in its place (<see cref="GrappleReleaseBeneathAPose"/>), or drops her as the
    /// line ends on the next update if the swing hangs still; a stop her hand comes to leaves her in its pose.
    /// </summary>
    private void SwingHerAsSheIs(Samus samus, GrappleSwing swing)
    {
        if (!HoldsOn(samus, this))
        {
            LetGoOfSwing();
            if (swing.HangsStill)
            {
                _dropsHerAsItEnds = true;
                return;
            }

            // She keeps her pose, and the flight off the swing moves her in its place, the way she faces.
            Pixels across = swing.Release().Velocity.X.Abs();
            samus.Velocity = new PixelVelocity(samus.Facing == Facing.Left ? -across : across, swing.Release().Velocity.Y);
            samus.MovedInsteadBy = new GrappleReleaseBeneathAPose();
            return;
        }

        if (swing.Step(samus, this) is { } stop)
            samus.ChangeState(GrapplingState.StopAt(samus, this, swing, stop));
    }

    /// <summary>Drops her as the line ends: her speeds cleared and standing, as a swing let go of hanging still drops her.</summary>
    private void DropHer(Samus samus)
    {
        _dropsHerAsItEnds = false;
        samus.Velocity = PixelVelocity.Zero;
        samus.FallFromRest();
        samus.ChangeState(new StandingState());
    }

    /// <summary>
    /// Stops short an enemy that gives the line up, or shocks her through it: it does nothing of its own on its turn
    /// of this update or of the next, and on the first its timeline stands. The cartridge has the enemy its line's
    /// end reaches play its answer to the line in place of its own turn, and these answers leave it to its frozen
    /// routine, which only lets it go on the turn after (<c>$A0:9E9A</c>, <c>$A0:9FDF</c>).
    /// </summary>
    private static void StopShort(Enemy? enemy) => enemy?.HoldOff(turns: 2, timelineTurns: 1);

    /// <summary>
    /// Whether <paramref name="state"/> is one a line cannot reach out of: the cartridge's kinds of movement that
    /// give the line up (<c>$9B:B861</c>'s table), as far as her states name them.
    /// </summary>
    private static bool CannotReachOutOf(PlayerState state) => state is SpinJumpingState or WallJumpingState or CrawlingState
        or TurningState or AirTurningState or ChangingPostureState or KnockedBackState or DamageBoostState or ShinesparkState;

    /// <summary>
    /// Stands her where she is, in the air too, as the cartridge's line does on the update after an enemy has died
    /// with the line's end on it (<c>EnemyDeathAnimation</c>, <c>$9B:C8C5</c>) or has asked it to drop her
    /// (<see cref="Drop"/>): her speeds across and down are
    /// cleared before she moves on this update, she moves as she was, and then she stands, or crouches if her body
    /// is low, aiming as she aimed; an aim straight down is let go. The body is taken where she is, about its middle,
    /// with no feeling for room, as the cartridge sets the pose: a low body over a floor crouches a pixel into it.
    /// </summary>
    private void StandWhereSheIs(Samus samus)
    {
        _standsHerAsItEnds = false;
        samus.Velocity = PixelVelocity.Zero;
        samus.FallFromRest();
        if (samus.Aim == Aim.Down)
            samus.Aim = Aim.Forward;
        // She is stood so whatever she is already: the cartridge sets the pose though it is hers, and that outranks
        // what her input asks on the update, as a stand already standing does too.
        bool low = samus.HalfHeight < StandsFromHalfHeight;

        // Held by something, she is stood within its hold, as the cartridge's pose is set while a Yapping Maw holds
        // her: held as one standing or crouched, her body taken where she is, and at rest when it lets her go.
        if (samus.State is HeldState)
        {
            samus.TakeFormOutright(low ? Engine.Actors.Player.Crouching : Engine.Actors.Player.Standing);
            samus.ChangeState(new HeldState(low ? new CrouchingState() : new StandingState()));
            return;
        }

        samus.Interrupt(low ? new CrouchingState(takenWhereTheyAre: true) : new StandingState(takenWhereTheyAre: true));
    }

    /// <summary>
    /// Lets go as her swing ends, by her letting go or by a drop: the line stays as it is for this update, still
    /// holding what it held, and ends on the next, when its end is heard and her beams' colours are her own again.
    /// </summary>
    public void EndOnNextUpdate()
    {
        if (!IsOut)
            return;
        _tip = Anchor;
        _phase = Phase.CancelPending;
        if (_samus is { } samus)
            _spentOn = samus.Room.Session.UpdateNumber;
    }

    /// <summary>
    /// Lets go as she lets go of her swing (<see cref="EndOnNextUpdate"/>), and an enemy the line held is held no more
    /// from this update on: the cartridge's swing holds an enemy only on the updates it is played with the attack held,
    /// each finding the enemy at the line's end anew (<c>$9B:C79D</c>), so the enemies' pass of this update finds it free.
    /// </summary>
    public void LetGoOfSwing()
    {
        EndOnNextUpdate();
        _held?.Unlatched();
        _held = null;
    }

    /// <summary>Gives up a line that is reaching out: it stays as it is for this update and ends on the next.</summary>
    private void GiveUp()
    {
        _phase = Phase.CancelPending;
    }

    /// <summary>Takes hold of something and hands Samus to her swing.</summary>
    private void Latch(Samus samus, ILatchable? held, Block? block)
    {
        _held = held;
        _heldBlock = block;
        _phase = Phase.Latched;
        held?.Latched(_tip);
        if (block is not null)
            samus.Room.Terrain.LatchedOnto(block);
        samus.Room.Session.Sounds.Request(Sounds.GrappleLatch, channel: "weapons");
        // Seized, she holds the line but hangs where she is held. Otherwise the way the line was fired and what she
        // was doing say whether she swings from it or is held in place: moving up or down she always swings; else
        // she swings only from a line fired upward, and one fired level or downward holds her as she stands or
        // crouches.
        if (samus.State is GrabbedState)
        {
            return;
        }

        // The line's end is reckoned now, from where she is; she is its own only once she has moved as she was on
        // this update, as the cartridge takes up the swing's pose where its poses change, after her movement: the
        // enemies of this update meet her where she was, and her own move leaves her its part of a pixel.
        bool swings = !samus.Velocity.Y.IsZero || _down < 0;
        if (swings)
        {
            Swinging = new GrappleSwing(Swing, samus, Anchor, HoldsBlock, samus.Position, _length);
            samus.Interrupt(_swingAsked = new GrapplingState());
        }
        else
        {
            samus.Interrupt(new GrappleLockedState(samus.State is CrouchingState, samus.Position));
        }
    }

    /// <summary>
    /// Shows the line as it stands once its update is played. Reaching out or holding, its end's pictures step on;
    /// and with any length the line's pattern steps on and its pictures are laid from where it leaves her toward its
    /// end, a spacing apart along the way from the one to the other, the part of a pixel kept from one to the next.
    /// Given up or let go, nothing of it shows.
    /// </summary>
    private void ShowLine(Samus samus)
    {
        if (_line is not { } line)
            return;
        int links = 0;
        ShownLine = null;
        bool shown = _phase is Phase.Firing or Phase.Latched;
        if (shown)
        {
            if (--_endLeft == 0)
                (_endPicture, _endLeft) = ((_endPicture + 1) % line.End.Count, line.EndUpdates);
            shown = _lineLength > 0;
        }

        if (shown)
        {
            IReadOnlyList<string> pictures = line.Rope[line.RopeOfAngle[_lineAngle]];
            if (--_ropeLeft == 0)
                (_ropePicture, _ropeLeft) = ((_ropePicture + 1) % pictures.Count, line.PictureUpdates);
            // The line is laid from where its flare lies: swinging, the point her body hangs from; held in place and
            // reaching out, the place her data gives the flare at her arm.
            PixelPosition from = samus.GrappleFlarePoint;
            PixelPosition end = IsLatched ? Anchor : _tip;
            int toward = CartridgeAngles.AngleClockwiseFromUp(end.X.Whole - from.X.Whole, end.Y.Whole - from.Y.Whole);
            long across = (long)CartridgeAngles.SignedSine(toward) * line.Spacing * 256;
            long down = (long)CartridgeAngles.SignedSine(toward - Turns.PerTurn / 4) * line.Spacing * 256;
            long x = (long)from.X.Whole * Pixels.FractionsPerPixel, y = (long)from.Y.Whole * Pixels.FractionsPerPixel;
            links = Math.Max(1, _lineLength / line.Spacing);
            for (int link = 0; link < links; link++)
            {
                // Each link beyond the one by her shows the picture before its neighbour's.
                int picture = ((_ropePicture - link) % pictures.Count + pictures.Count) % pictures.Count;
                Place(samus, LinkAt(samus, link, line), pictures[picture], (int)Math.Floor((double)x / Pixels.FractionsPerPixel), (int)Math.Floor((double)y / Pixels.FractionsPerPixel));
                x += across;
                y += down;
            }

            Place(samus, _end ??= NewPicture(samus, "End", line), line.End[_endPicture], end.X.Whole, end.Y.Whole);
            ShownLine = (from, end);
        }
        else
        {
            _end?.Show("");
        }

        for (int link = links; link < _links.Count; link++)
            _links[link].Show("");
    }

    /// <summary>The picture of the line's link of a number, made the first time it is wanted.</summary>
    private ActorVisual LinkAt(Samus samus, int link, LinePictures line)
    {
        while (_links.Count <= link)
            _links.Add(NewPicture(samus, $"Link{_links.Count + 1}", line));
        return _links[link];
    }

    private ActorVisual NewPicture(Samus samus, string name, LinePictures line)
    {
        // The cartridge draws the line and its end in front of every tile of the room, the block it holds too (#3753).
        var picture = new ActorVisual { Name = name, PictureOffset = line.Offset, ZAsRelative = false, ZIndex = RoomDepth.InFrontOfRoom };
        AddChild(picture);
        picture.Bind(samus.Room.Content);
        return picture;
    }

    /// <summary>Shows a picture of the line with its middle at a place in the room, in her colours.</summary>
    private static void Place(Samus samus, ActorVisual picture, string path, int x, int y)
    {
        picture.Show(path);
        picture.GlobalPosition = samus.GlobalPosition + new Vector2(x - samus.Position.X.Whole, y - samus.Position.Y.Whole);
        samus.Colours.ShowOn(picture);
    }
}
