using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Game.Effects;
using Godot;

namespace Game;

/// <summary>
/// Samus's X-ray scope: a cone of sight from her visor that opens as she holds it, swings up and down, and shows the
/// hidden blocks it passes over for what they are, to the pixel: what it sees of the room's tiles within its reach
/// (<see cref="Terrain.DrawSeen"/>) is drawn clipped to the cone, as the cartridge shows its X-ray layer through a
/// window shaped as the beam, so a block half in the beam shows half and one the beam has left shows nothing (#4404);
/// the window lies over all the room's tiles (<see cref="RoomDepth.Sight"/>, #4514). While it looks, a room it sees
/// through shows nothing of its backdrops, only a near-black behind everything, and the room outside its cone is darkened
/// by the scope's grey, an overlay of its own taken from all that is seen of the room, its liquid, overlays and fog
/// too, whatever draws them (<see cref="RoomDepth.OverRoom"/>), so the game darkens while it looks and the cone shows
/// the room as it is. A room whose blocks it does not see keeps its backdrops and is darkened all the same, the beam
/// seen there as on the cartridge (Phantoon's room). In a room its Firefleas darken it sees no blocks, keeps the room's
/// backdrops and does not wash it, as the cartridge's sees none where the room's effect is the Firefleas' ($91:D143):
/// such a room draws its rock behind itself, which the scope hid. Their dark is lifted inside its cone and kept outside
/// it (<see cref="DarkOutsideCone"/>), as the cartridge's blending there ($88:81DB) makes the beam's window the colour
/// window (WOBJSEL $80) and does its colour math, the Firefleas' dark, only outside it (CGWSEL $20). Two decisions have
/// it otherwise. By <see cref="Decisions.ScopeShowsRockBehind"/> it shows in its cone, under the room's tiles, the backdrops
/// that scroll with any room whose blocks it sees, the rock a room draws behind itself (<see cref="ShowsRockAt"/>). By
/// <see cref="Decisions.ScopeSeesThroughDarkenedRooms"/> it sees through a Fireflea room as any other, the Firefleas' dark
/// lifted from the whole room while it looks and the room washed.
/// It is a child of Samus. While it is open it suspends some of the
/// room (<see cref="Suspends"/>), and its beam runs its own course (<see cref="StepBeam"/>) whoever has hold of her:
/// it warms up, is looked along while the run action is held, closes once that is let go, and then finishes, which
/// puts the scope away, unless time runs as it would, when it is stranded open and the room stays suspended: the
/// cartridge's G-Mode.
/// </summary>
public partial class SamusXray : Node2D
{
    /// <summary>How far above her middle the scope looks from while she stands, in pixels.</summary>
    [Export]
    public int StandingEyeHeight { get; set; } = 16;

    /// <summary>How far above her middle the scope looks from while she crouches, in pixels.</summary>
    [Export]
    public int CrouchingEyeHeight { get; set; } = 12;

    /// <summary>How far ahead of her middle, the way she faces, the scope looks from, in pixels.</summary>
    [Export]
    public int EyeAhead { get; set; } = 3;

    private Pixels _widening;
    private Pixels _opened;
    private bool _lookedThrough;
    private bool _fullyOpen;
    private int _swing;

    /// <summary>How far the cone's middle has swung from level, in 256ths of a turn: up when negative.</summary>
    public int Swing => _swing;
    private int _halfWidth;

    /// <summary>How far the cone opens to each side of its middle, in 256ths of a turn.</summary>
    public int HalfWidth => _halfWidth;
    private Vector2 _eye;
    private bool _facingLeft;

    /// <summary>The terrain it looks over and the tiles (rows and columns) within its reach; none where it sees nothing of the room's tiles.</summary>
    private (Terrain Terrain, Rect2I Tiles)? _sight;

    /// <summary>
    /// Its window, the cone, drawn not itself but as what it shows is clipped to, at sight's own depth over the room's
    /// tiles, the rock drawn in front of her too (#4514); and what it sees of the tiles, laid where they are, inside it.
    /// </summary>
    private readonly Node2D _window = new() { Name = "Window", LightMask = 0, ClipChildren = ClipChildrenMode.Only, ZAsRelative = false, ZIndex = RoomDepth.Sight },
        _seen = new() { Name = "Seen", LightMask = 0 };

    /// <summary>
    /// Its window again, at the depth of what lies behind the room, and inside it the rock a room it sees through draws
    /// behind itself, where it lies, where the scope shows it.
    /// </summary>
    private readonly Node2D _windowBehind = new() { Name = "WindowBehind", LightMask = 0, ClipChildren = ClipChildrenMode.Only, ZAsRelative = false, ZIndex = RoomDepth.Backdrop },
        _seenBehind = new() { Name = "SeenBehind", LightMask = Backdrop.FarLightMask };

    /// <summary>The scope's grey taken from the room outside its cone, and the near-black behind a room whose backdrops it hides.</summary>
    private readonly Node2D _wash = new() { Name = "Wash", LightMask = 0, ZAsRelative = false, ZIndex = RoomDepth.OverRoom },
        _behind = new() { Name = "Behind", LightMask = 0, ZAsRelative = false, ZIndex = RoomDepth.BackdropColour };

    /// <summary>The scope's grey, as a part of each colour: seven of the cartridge's thirty-one levels.</summary>
    private const float WashLevel = 7f / 31f;

    /// <summary>
    /// What shows behind everything while it looks through a room it sees through: black. The scope darkens and lights
    /// nothing; the cartridge's 24 of 255 here showed lighter than the room's own background under the world's dark, and
    /// the beam seemed to glow.
    /// </summary>
    private static readonly Color BehindColour = Colors.Black;

    /// <summary>The Firefleas' dark laid again outside its cone, a share taken from every colour, while it has lifted it.</summary>
    private readonly Node2D _dark = new() { Name = "Dark", LightMask = 0, ZAsRelative = false, ZIndex = RoomDepth.OverRoom };

    /// <summary>The room it looks through, whose backdrops it has hidden; none while none are.</summary>
    private Room? _hidingBackdrops;

    /// <summary>Whether the room it was opened in sees its blocks through it, and whether it is washed outside its cone.</summary>
    private bool _seesThrough, _washes;

    /// <summary>Whether it shows in its cone the backdrops that scroll with a room it sees through (<see cref="ShowsRockAt"/>).</summary>
    private bool _showsRock;

    /// <summary>The dark the Firefleas of the room it was opened in lay over it, if they do, and the world's light it is laid in.</summary>
    private FirefleaDarkness? _firefleaDark;
    private WorldLight? _light;

    /// <summary>The Firefleas' dark it has lifted from the room while it looks, laying it again outside its cone; none while it has not.</summary>
    private FirefleaDarkness? _liftedDark;

    /// <summary>Whether it sees the room's blocks as it now looks: what of the room's tiles lie within its reach.</summary>
    public bool SeesBlocks => _sight is not null;

    /// <summary>Whether it washes the room outside its cone as it now looks.</summary>
    public bool Washes => IsOpen && _lookedThrough && _washes;

    /// <summary>
    /// How dark it leaves the room outside its cone as it now looks, out of one: the Firefleas' dark it has lifted from
    /// the room, laid again there where it does not wash the room; none otherwise, and none inside the cone.
    /// </summary>
    public float DarkOutsideCone =>
        IsOpen && _lookedThrough && !_washes && _liftedDark is { } dark && IsInstanceValid(dark) ? dark.Dark : 0;

    /// <inheritdoc/>
    public override void _Ready()
    {
        _window.Draw += () => DrawCone(_window, Colors.White);
        _seen.Draw += DrawSeen;
        _wash.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Sub };
        _wash.Draw += DrawWash;
        _behind.Draw += DrawBehind;
        _dark.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Mul };
        _dark.Draw += DrawDark;
        _windowBehind.Draw += () => DrawCone(_windowBehind, Colors.White);
        _seenBehind.Draw += DrawSeenBehind;
        _window.AddChild(_seen);
        _windowBehind.AddChild(_seenBehind);
        AddChild(_window);
        AddChild(_windowBehind);
        AddChild(_wash);
        AddChild(_behind);
        AddChild(_dark);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // What it sees lies where the room's tiles are shown, thrown with them as the room shakes.
        if (_sight is { } sight)
        {
            _seen.GlobalPosition = sight.Terrain.GlobalPosition;
            _seen.QueueRedraw();
            if (_showsRock && _hidingBackdrops is { } room && IsInstanceValid(room))
            {
                _seenBehind.GlobalPosition = room.GlobalPosition;
                _seenBehind.QueueRedraw();
            }
        }
        // The dark it lays again pulses with the Firefleas' own.
        if (_liftedDark is not null)
            _dark.QueueRedraw();
    }

    /// <summary>Whether the scope is being looked through.</summary>
    public bool IsOpen { get; private set; }

    /// <summary>
    /// What the scope suspends of the room: the room's objects, its moving tiles, its colours and what the enemies
    /// launch and leave (<see cref="Stopped"/>), as the cartridge's X-ray disables them apart from holding time
    /// still. They stay suspended until the scope is put away (<see cref="Finish"/>), through a stranded beam and
    /// through doors once its beam is gone.
    /// </summary>
    public const Stopped SuspendedGroups = Stopped.Objects | Stopped.Animations | Stopped.Colours | Stopped.Launched;

    /// <summary>
    /// What the scope suspends of the room now: <see cref="SuspendedGroups"/> from its opening until it is put away,
    /// and <see cref="TimeGroups"/> with them while it holds time still about her own control; nothing otherwise.
    /// </summary>
    public Stopped Suspends { get; private set; }

    /// <summary>What time held still stops besides <see cref="SuspendedGroups"/>: the enemies, her shots and the rest of the room.</summary>
    public const Stopped TimeGroups = Stopped.Enemies | Stopped.PlayerShots | Stopped.Room;

    /// <summary>
    /// Whether the scope holds time still itself, about her own control and not its state's: the cartridge's X-Mode,
    /// in which the scope was taken up on the update a knockback ended, and the knockback's end outranked the scope's
    /// pose. While it does, she answers her input in what she does, but does not move (<see cref="Samus.HoldsOwnMovement"/>).
    /// </summary>
    public bool HoldsTime { get; private set; }

    /// <summary>The updates the beam has still to warm up through, in which the run action is not looked at.</summary>
    private Countdown _warming = Countdown.Over;

    /// <summary>Once the run action has been found let go, how many more updates the beam closes through; none while it is not closing.</summary>
    private int? _closing;

    /// <summary>Whether the beam was looked along on this update: warm, and the run action still held.</summary>
    public bool IsLooking { get; private set; }

    /// <summary>Whether the beam has closed: it finishes on its next step, or as the update begins for the scope that holds her.</summary>
    public bool HasClosed => _closing == 0;

    /// <summary>
    /// Whether the beam finished with time running as it would and so stays open, the room suspended: the
    /// cartridge's direct G-Mode, whose beam cannot end itself until time is held again.
    /// </summary>
    public bool IsStranded { get; private set; }

    /// <summary>
    /// Opens the scope, level, with its cone closed, its beam to warm up, and the room suspended; holding time still
    /// itself where <paramref name="holdsTime"/> (<see cref="HoldsTime"/>).
    /// </summary>
    public void Open(Samus samus, bool holdsTime = false)
    {
        IsOpen = true;
        HoldsTime = holdsTime;
        Suspends = holdsTime ? SuspendedGroups | TimeGroups : SuspendedGroups;
        _warming = Countdown.Of(samus.Values.XrayWarmUpUpdates);
        (_closing, IsStranded, IsLooking) = (null, false, false);
        _widening = Pixels.Zero;
        _opened = Pixels.Zero;
        _lookedThrough = false;
        _fullyOpen = false;
        _swing = 0;
        _halfWidth = 0;

        Room room = samus.Room;
        _firefleaDark = room.GetChildren().OfType<FirefleaDarkness>().FirstOrDefault();
        _light = room.Session.Light;
        _showsRock = samus.Decides(Decisions.ScopeShowsRockBehind);
        bool seesFireflea = _firefleaDark is null || samus.Decides(Decisions.ScopeSeesThroughDarkenedRooms);
        _seesThrough = room.ShowsBlocksToSight && seesFireflea;
        _washes = seesFireflea;
        Redraw();
    }

    /// <summary>
    /// Plays the beam's own step of an update, as her update begins, whoever has hold of her: it warms up, or closes
    /// a little more, or finds the run action let go and begins to close; a beam that has closed finishes, which puts
    /// the scope away if time is held still (<see cref="Finish"/>), and otherwise leaves it stranded open.
    /// </summary>
    public void StepBeam(Samus samus)
    {
        IsLooking = false;
        if (!IsOpen)
            return;
        if (HasClosed)
        {
            // Its last step ends the scope only while time is held still; with time running it stays as it is. Ended
            // so with time held by a refill from her reserves, the scope stands her up beneath it, as the cartridge's
            // end of the scope stands her up in whatever she is doing (the stand-up glitch); and so with time held by
            // the scope itself, about her own control, it stands her up as she is.
            if (!samus.Stops.HasFlag(Stopped.Enemies))
            {
                IsStranded = true;
                return;
            }

            bool heldTime = HoldsTime;
            Finish(samus);
            if (samus.State is RefillingFromReservesState refill)
                refill.StandHerUpBeneath();
            else if (heldTime)
                samus.StandUpAsTheScopeEnds();
            return;
        }

        if (_warming.IsRunning)
        {
            _warming = _warming.Stepped();
            return;
        }

        if (_closing is { } left)
        {
            _closing = left - 1;
            return;
        }

        if (!samus.Input.IsHeld(Actions.Run))
        {
            _closing = samus.Values.XrayClosingUpdates;
            return;
        }

        IsLooking = true;
    }

    /// <summary>Puts the scope away: its beam ends, the room is no longer suspended, and its end is heard.</summary>
    public void Finish(Samus samus)
    {
        if (!IsOpen)
            return;
        (IsOpen, Suspends, IsStranded, _closing, IsLooking, HoldsTime) = (false, Stopped.Nothing, false, null, false, false);
        _warming = Countdown.Over;
        _sight = null;
        ShowBackdropsAgain();
        samus.Room.Session.Sounds.Request(Sounds.XrayEnd, channel: "samus");
        Redraw();
    }

    /// <summary>
    /// Leaves the room: a stranded beam is gone, its cone with it, and what it suspended stays suspended, as the
    /// cartridge's door turns direct G-Mode into indirect.
    /// </summary>
    public void LeaveRoom()
    {
        if (!IsOpen)
            return;
        (IsOpen, IsStranded, _closing, IsLooking) = (false, false, null, false);
        _warming = Countdown.Over;
        _sight = null;
        ShowBackdropsAgain();
        Redraw();
    }

    /// <summary>
    /// Plays one update of looking: the cone opens a little more or, once fully open, swings her swing step
    /// (<c>XraySwingStep</c>) the way of <paramref name="swing"/> (up when negative), and what of the room's tiles
    /// within its reach sight sees otherwise is shown inside it. The first update it is looked through it is a ray no
    /// wider than a pixel, and it opens from the next.
    /// </summary>
    public void Look(Samus samus, int swing)
    {
        if (!_lookedThrough)
        {
            _lookedThrough = true;
            if (_seesThrough)
            {
                _hidingBackdrops = samus.Room;
                _hidingBackdrops.ShowBackdrops(false);
            }
            // The Firefleas' dark is lifted inside the cone: the scope lifts it from the room and lays it outside, or
            // where it sees through the room, lifts it from the whole room, as the colour math laid for the Firefleas'
            // dark gives way to the scope's.
            if (_firefleaDark is { } dark && IsInstanceValid(dark))
            {
                _liftedDark = dark;
                dark.Lift(true);
            }
        }
        else if (_fullyOpen)
        {
            // It swings no further than puts its edge straight up or straight down.
            int furthest = Turns.PerTurn / 4 - _halfWidth;
            _swing = Math.Clamp(_swing + swing * samus.Values.XraySwingStep, -furthest, furthest);
        }
        else
        {
            // The cone opens faster each update; the update it passes its widest it is held there, and it swings
            // from the next.
            _widening += Pixels.FromNumber(samus.Values.XrayWideningStep);
            _opened += _widening;
            _fullyOpen = _opened.Whole > samus.Values.XrayWidestHalfWidth;
            _halfWidth = Math.Min(samus.Values.XrayWidestHalfWidth, _opened.Whole);
        }
        _facingLeft = samus.Facing == Facing.Left;
        int ahead = _facingLeft ? -EyeAhead : EyeAhead;
        int height = samus.Form == Player.Crouching ? CrouchingEyeHeight : StandingEyeHeight;
        var eye = new PixelPosition(samus.Position.X + Pixels.FromWhole(ahead), samus.Position.Y - Pixels.FromWhole(height));
        _eye = new Vector2(ahead, -height);

        int reach = samus.Values.XrayReach;
        var sweep = new PixelRect(_facingLeft ? eye.X.Whole - reach : eye.X.Whole, eye.Y.Whole - reach, reach, reach * 2);
        // In some rooms the scope shows nothing of the room's blocks: the cone still opens, and that is all.
        if (!_seesThrough)
        {
            _sight = null;
            Redraw();
            return;
        }

        Terrain terrain = samus.Room.Terrain;
        int size = terrain.TileSize;
        int left = Math.Max(0, sweep.Left) / size, top = Math.Max(0, sweep.Top) / size;
        _sight = (terrain, new Rect2I(left, top, (sweep.Right + size - 1) / size - left, (sweep.Bottom + size - 1) / size - top));
        Redraw();
    }

    /// <summary>The room it looked through shows its backdrops and its Firefleas' dark again, if it took them away.</summary>
    private void ShowBackdropsAgain()
    {
        if (_hidingBackdrops is { } room && IsInstanceValid(room))
            room.ShowBackdrops(true);
        _hidingBackdrops = null;
        if (_liftedDark is { } dark && IsInstanceValid(dark))
            dark.Lift(false);
        _liftedDark = null;
    }

    /// <summary>Draws it again: its cone, what it sees, its wash and what lies behind.</summary>
    private void Redraw()
    {
        _window.QueueRedraw();
        _seen.QueueRedraw();
        _windowBehind.QueueRedraw();
        _seenBehind.QueueRedraw();
        _wash.QueueRedraw();
        _behind.QueueRedraw();
        _dark.QueueRedraw();
    }

    /// <summary>Draws what it sees of the room's tiles, laid where they are, on its part that shows them.</summary>
    private void DrawSeen()
    {
        if (IsOpen && _lookedThrough && _sight is { } sight)
            sight.Terrain.DrawSeen(_seen, sight.Tiles);
    }

    /// <summary>
    /// The parts of the backdrops that scroll with the room it sees through that it shows in its cone, where they lie in
    /// the room, within its reach: none where it does not show them, or while it sees no blocks.
    /// </summary>
    private IEnumerable<(Texture2D Picture, Rect2 To, Rect2 From)> RockParts()
    {
        if (!_showsRock || !IsOpen || !_lookedThrough || _sight is not { } sight || _hidingBackdrops is not { } room || !IsInstanceValid(room))
            return [];
        int size = sight.Terrain.TileSize;
        return room.BackdropPartsScrollingWithRoom(new Rect2(sight.Tiles.Position * size, sight.Tiles.Size * size));
    }

    /// <summary>Draws, where it lies, the rock the room draws behind itself, within its reach: its tiles and what it sees of them lie over it.</summary>
    private void DrawSeenBehind()
    {
        foreach ((Texture2D picture, Rect2 to, Rect2 from) in RockParts())
            _seenBehind.DrawTextureRectRegion(picture, to, from);
    }

    /// <summary>
    /// Whether it shows at <paramref name="at"/>, a point in the game's space, the rock the room it sees through draws
    /// behind itself: a part of a backdrop that scrolls with the room lies there (<see cref="RockParts"/>), and inside
    /// its cone, which its window clips the rock to.
    /// </summary>
    public bool ShowsRockAt(Vector2 at)
    {
        if (_hidingBackdrops is not { } room || Cone() is not { } cone || !Geometry2D.IsPointInPolygon(ToLocal(at), cone))
            return false;
        Vector2 inRoom = at - room.GlobalPosition;
        return RockParts().Any(part => part.To.HasPoint(inRoom));
    }

    /// <summary>The length of a direction in its own numbers: the peak of the cartridge's fine sine.</summary>
    private const int DirectionLength = 32767;

    /// <summary>A direction at <paramref name="angle"/> below level, as distances ahead and below by the cartridge's fine sine.</summary>
    private static (long Ahead, long Below) Direction(int angle) =>
        (CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4), CartridgeAngles.FineSignedSine(angle));

    /// <summary>How far from the eye its wash and what lies behind reach: past every corner of the widest view.</summary>
    private const float Reach = 1200f;

    /// <summary>Draws the near-black behind a room whose backdrops it hides, while it looks.</summary>
    private void DrawBehind()
    {
        if (IsOpen && _lookedThrough && _hidingBackdrops is not null)
            _behind.DrawRect(new Rect2(_eye - new Vector2(Reach, Reach), new Vector2(Reach * 2, Reach * 2)), BehindColour);
    }

    /// <summary>Draws its grey over everything outside its cone (<see cref="OutsideCone"/>).</summary>
    private void DrawWash()
    {
        if (IsOpen && _lookedThrough && _washes)
            _wash.DrawColoredPolygon(OutsideCone(), new Color(WashLevel, WashLevel, WashLevel));
    }

    /// <summary>
    /// Draws the Firefleas' dark it lifted from the room over everything outside its cone (<see cref="OutsideCone"/>),
    /// multiplying each colour by the light it leaves, as the room's own dark would; undone of the world's dark, which
    /// is laid over it too.
    /// </summary>
    private void DrawDark()
    {
        float dark = DarkOutsideCone;
        if (dark <= 0)
            return;
        Color shining = _light?.Shining ?? Colors.White;
        _dark.DrawColoredPolygon(OutsideCone(), new Color(shining.R * (1 - dark), shining.G * (1 - dark), shining.B * (1 - dark)));
    }

    /// <summary>
    /// Everything outside its cone, as a polygon where the scope lies: round the eye from the cone's lower edge, behind
    /// her, to its upper edge. A cone with no width is a ray a pixel wide, and all the view round the eye is outside it.
    /// </summary>
    private Vector2[] OutsideCone()
    {
        float forward = _facingLeft ? -1 : 1;
        Vector2 Around(int angle)
        {
            (long ahead, long below) = Direction(angle);
            return _eye + new Vector2(ahead * forward, below) * (Reach / DirectionLength);
        }

        const int step = Turns.PerTurn / 8;
        int from = _swing + _halfWidth, to = _swing - _halfWidth + Turns.PerTurn;
        var outside = new List<Vector2>();
        if (_halfWidth > 0)
            outside.Add(_eye);
        for (int angle = from; angle < to; angle += step)
            outside.Add(Around(angle));
        if (_halfWidth > 0)
            outside.Add(Around(to));
        return [.. outside];
    }

    /// <summary>Draws the cone on <paramref name="on"/>, which lies where the scope does, in <paramref name="colour"/>.</summary>
    private void DrawCone(CanvasItem on, Color colour)
    {
        // Nothing is seen until the scope is first looked through.
        if (!IsOpen || !_lookedThrough)
            return;
        // A cone with no width is a ray one pixel wide.
        if (Cone() is { } cone)
            on.DrawColoredPolygon(cone, colour);
        else
            on.DrawLine(_eye, _eye + Ahead(_swing), colour, 1);
    }

    /// <summary>The cone, where the scope lies, as it is now opened and swung; none while it has no width.</summary>
    private Vector2[]? Cone() =>
        _halfWidth == 0 ? null : [_eye, _eye + Ahead(_swing - _halfWidth), _eye + Ahead(_swing + _halfWidth)];

    /// <summary>How far and which way the cone's edge at <paramref name="angle"/> below level reaches from the eye.</summary>
    private Vector2 Ahead(int angle)
    {
        (long ahead, long below) = Direction(angle);
        const float length = 400f / DirectionLength;
        return new Vector2(ahead * (_facingLeft ? -1 : 1), below) * length;
    }
}
