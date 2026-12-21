using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Rooms.Ceres;

/// <summary>
/// The elevator shaft of Ceres in its last moments. Once the way to the elevator has been blown open the whole
/// shaft tilts, as the cartridge's does, one way and then the other, slowly near each end of its swing; with 3D
/// EFFECTS the whole room lurches after it instead (<see cref="Show"/>). When Samus stands on the elevator it takes her
/// and her departure begins (<see cref="Cinematics.CeresDeparture"/>), the shaft tilting on beneath it.
/// </summary>
public partial class CeresShaft : RoomSequence
{
    /// <summary>The picture of the shaft, which is what tilts.</summary>
    [Export]
    public NodePath Floor { get; set; } = new();

    /// <summary>The point the shaft tilts about, in the room.</summary>
    [Export]
    public Vector2I Centre { get; set; } = new(128, 1008);

    /// <summary>
    /// The room's vents of steam, which are shown tilted with Samus. The cartridge tilts nothing else that stands in
    /// the shaft: its doors are drawn where they stand. Lurching with 3D EFFECTS, every object of the room turns.
    /// </summary>
    [Export]
    public Godot.Collections.Array<NodePath> Steam { get; set; } = [];

    /// <summary>The room play goes on in once she has left, by its scene.</summary>
    [Export(PropertyHint.File)]
    public string LandingRoom { get; set; } = "";

    /// <summary>The entry point she arrives at there.</summary>
    [Export]
    public string LandingEntry { get; set; } = "";

    /// <summary>How far the shaft tilts either way, in steps of a 256th of a radian.</summary>
    private const int FullTilt = 34;

    /// <summary>How many updates the shaft stays level before it first tilts.</summary>
    private const int LevelUpdates = 60;

    /// <summary>
    /// How many updates the shaft holds each tilt, by how many steps from level it is, the update that turns it there
    /// the first: the old game's table, entry for entry.
    /// </summary>
    private static readonly int[] HoldUpdates =
    [
        2, 2, 2, 2, 2, 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 6, 6, 7, 7, 8, 8,
        9, 10, 11, 12, 13, 15, 17, 19, 21, 23, 25, 27, 61,
    ];

    /// <summary>
    /// How many of the cartridge's steps the shaft gathers before it lurches, where it tilts in lurches: it holds while
    /// the cartridge creeps on, then gives all at once.
    /// </summary>
    private const int LurchSteps = 8;

    /// <summary>
    /// How the shaft's weight swings it, each update pulled by a share of how far it is from where it gives to: fast, a
    /// blast throwing it most of the way over in about a third of a second; middling, in two thirds; and slow, in
    /// a second and a half, the station listing as it gives way.
    /// Each is slowed by as much of its swing as lets it go a little past and settle back.
    /// </summary>
    private const double FastPull = 0.01, MiddlePull = 0.0025, SlowPull = 0.0005;

    /// <summary>The spring where the player asked for less motion: slower, and settling without passing where it gives to.</summary>
    private const double StillPull = 0.004, StillSlowing = 0.13;

    /// <summary>
    /// The jolt each lurch gives the picture, update by update, in whole pixels, across the way it lurches and down: a
    /// blast that knocks the room aside and drops it, rings out, and is answered a moment later by a second, smaller
    /// one somewhere deeper in the station. It is felt in the player's hands, heavy, for each blast.
    /// </summary>
    private static readonly Vector2I[] Jolt =
    [
        new(3, 2), new(-2, 1), new(2, -1), new(-1, 0), new(1, 0), new(0, 0), new(0, 0), new(0, 0), new(0, 0), new(0, 0),
        new(-2, 1), new(1, 0), new(-1, 0), new(0, 0),
    ];

    /// <summary>How much harder than <see cref="Jolt"/> gives each blast knocks the picture.</summary>
    private const double Knock = 1.1;

    /// <summary>The update of the jolt the second blast comes on.</summary>
    private const int SecondBlast = 10;

    /// <summary>
    /// How much harder than the first the station's last lurches knock, as its countdown runs out: the station coming
    /// apart faster. The lurch to the very end of the swing knocks as hard again as that.
    /// </summary>
    private const double MostStrain = 1, EndStrain = 0.5;

    /// <summary>
    /// Where each lurch throws the shaft once it has first swung all the way over, in turn: as a share of the
    /// cartridge's full tilt, how fast its weight swings it there (<see cref="FastPull"/>), and whether a blast throws
    /// it. No longer following the cartridge's steady swing, it is thrown about, now one way, now the other, at most a
    /// little further than the cartridge ever tilts, past which Samus, drawn upright, would be seen standing on a
    /// slope; the slow ones list without a sound. A fixed course, drawn from nothing that plays.
    /// </summary>
    private static readonly (double Share, double Pull, bool Blasts)[] Swings =
    [
        (-0.66, FastPull, true), (0.88, SlowPull, false), (0.44, MiddlePull, true), (-0.935, SlowPull, false),
        (-0.55, FastPull, true), (0.77, MiddlePull, false), (-0.88, SlowPull, false), (0.66, FastPull, true),
        (0.935, SlowPull, false), (-0.77, MiddlePull, true), (0.385, FastPull, true), (-0.935, SlowPull, false),
    ];

    /// <summary>How much of the cartridge's tilt is shown where the player asked for less motion.</summary>
    private const double StillShare = 1 / 3.0;

    private int _hold;
    private int _tilt;
    private bool _backward;
    private bool _taken;

    /// <summary>The cartridge's tilt as last turned to, in radians; none before its first step.</summary>
    private double? _stepped;

    /// <summary>The tilt the shaft last lurched to, in the cartridge's steps.</summary>
    private int _lurchedTo;

    /// <summary>How far through the jolt of the last lurch the picture is, which way it lurched, and how hard.</summary>
    private int _jolted = Jolt.Length, _joltWay;

    private double _joltStrength;

    /// <summary>The lurching tilt shown, in radians, and how fast it swings, per update.</summary>
    private double _shown, _swing;

    /// <summary>Where the shown tilt last lurched to, in radians, and how fast its weight swings it there.</summary>
    private double _thrownTo, _pull = FastPull;

    /// <summary>How many lurches have thrown the shaft about (<see cref="Swings"/>); none until it has first swung all the way over.</summary>
    private int _swings = -1;

    /// <summary>
    /// Leaves the step of the shaft set up level for the hall's falling pieces to count from. The cartridge sets the
    /// shaft's turn up, level, whenever its room is entered, Samus's arrival on the station among the times: the
    /// shaft turns only once the station is coming apart, so the hall's first pieces of all count from the step left
    /// as she arrived.
    /// </summary>
    internal static void LeaveLevelStep(Engine.Core.GameSession session) => session.Service<CeresDebrisCount>().LeftByShaft(FullTilt, swingingBack: false);

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed)
    {
        // The shaft leaves each step of its turn for the hall's falling pieces to count from: its level start as its
        // turn is set up, which is whenever its room is (LeaveLevelStep), and every step after as it is reached.
        CeresDebrisCount count = room.Session.Service<CeresDebrisCount>();
        if (elapsed == 0)
        {
            (_hold, _tilt, _backward, _taken) = (LevelUpdates, 0, false, false);
            (_stepped, _lurchedTo, _shown, _swing, _jolted) = (null, 0, 0, 0, Jolt.Length);
            (_thrownTo, _swings, _pull) = (0, -1, FastPull);
            (_lift, _liftRisen, _levelled, _blasts) = (-1, 0, 0, 0);
            LeaveLevelStep(room.Session);
        }

        if (!room.Session.Progress.Has(StoryEvents.CeresElevatorDoorDestroyed))
            return false;

        // The elevator takes her only on an update that is play's own, as the cartridge's does only while the game is
        // still in its main play: not on the update the countdown runs out, which the time up takes, nor beneath the
        // time up's white-out. Once play is its own again it takes her, the countdown at nothing or not.
        Player samus = room.Player;
        Escape escape = room.Session.Service<Escape>();
        bool playIsItsOwn = !escape.WantsToTakeOver && room.Session.Mode is not TimeUpMode;
        if (!_taken && playIsItsOwn && IsOnElevator(samus))
        {
            // The elevator has her: she stands still, and her departure begins after this update. The shaft goes on
            // tilting beneath it.
            samus.TrySetForm(Player.Standing);
            samus.Hold();
            _taken = true;

            // The countdown stands still while the elevator has her, and still shows.
            escape.ShowsWhileHeld = true;
            escape.Depart(LandingRoom, LandingEntry);
            if (Game.Effects.CeresExplore.Lift)
                _lift = 0;
        }

        if (_hold > 0)
            _hold--;
        else
            Step(count);

        if (_stepped is { } stepped)
            Show(room, stepped);
        // After the turn is shown, so she is put over the platform as this update shows it.
        if (_lift >= 0)
            Lift(room);
        _rubble?.Step();
        return false;
    }

    /// <summary>Turns the shaft one step of the cartridge's swing, and holds it there as long as the old game's table says.</summary>
    private void Step(CeresDebrisCount count)
    {
        _hold = HoldUpdates[Math.Abs(_tilt)] - 1;
        _stepped = _tilt / 256.0;

        // It swings to one end, jumps to the very end, and swings back the other way.
        if (_backward)
        {
            if (_tilt == -FullTilt + 1)
                _backward = false;
            _tilt--;
        }
        else if (_tilt == FullTilt - 1)
        {
            _backward = true;
            _tilt = FullTilt;
        }
        else
        {
            _tilt++;
        }

        count.LeftByShaft(_tilt + FullTilt, _backward);
    }

    /// <summary>
    /// Shows the shaft at the cartridge's stepped tilt, or, with 3D EFFECTS on, lurching after it: it holds while the
    /// cartridge creeps <see cref="LurchSteps"/> steps on, then gives all at once, knocks the picture aside and swings past
    /// before it settles, the whole room with it, its doors and its steam, a heavy rumble in the player's hands. A
    /// second blast follows each, and both knock harder as the countdown runs out. Only how it is shown differs; the steps it takes, and what counts
    /// from them, are the cartridge's either way.
    /// </summary>
    private void Show(Room room, double stepped)
    {
        DisplaySettings display = room.Session.Configuration.Get<DisplaySettings>();
        int steps = (int)Math.Round(stepped * 256);
        bool lurches = room.Session.Light.Shows(Look.InDepth), still = display.ReducedMotion;
        if (steps != _lurchedTo && (Math.Abs(steps - _lurchedTo) >= LurchSteps || Math.Abs(steps) == FullTilt))
        {
            (double share, double pull, bool blasts) = _swings >= 0 ? Swings[_swings++ % Swings.Length] : (steps / (double)FullTilt, FastPull, true);
            double thrownTo = _swings >= 0 ? share * FullTilt / 256.0 : steps / 256.0;
            if (_swings < 0 && Math.Abs(steps) == FullTilt)
                _swings = 0;
            (_joltWay, _jolted, _lurchedTo, _thrownTo, _pull) = (Math.Sign(thrownTo - _thrownTo), blasts ? 0 : Jolt.Length, steps, thrownTo, pull);
            _joltStrength = (1 + Strain(room) * MostStrain + (Math.Abs(steps) == FullTilt ? EndStrain : 0)) * Knock;
        }

        if (lurches && _jolted is 0 or SecondBlast)
        {
            room.Session.Sounds.RequestRumble(new Rumble(RumbleStrength.Heavy, SecondBlast / 2));
            if (Game.Effects.CeresExplore.BlastFlash && !still)
                Blast(room, _jolted == 0 ? 1 : 0.6f);
        }

        if (_flash is { } flashing)
        {
            flashing.Color = flashing.Color with { A = Math.Max(0, flashing.Color.A - 0.06f) };
            Engine.World.Camera seen = room.Session.Camera;
            flashing.Position = new Godot.Vector2(seen.Left - 64, seen.Top - 64);
        }

        // Felt but not seen where the player asked for less motion.
        Vector2I moved = lurches && !still && _jolted < Jolt.Length
            ? new Vector2I((int)Math.Round(Jolt[_jolted].X * _joltWay * _joltStrength), (int)Math.Round(Jolt[_jolted].Y * _joltStrength))
            : Vector2I.Zero;
        _jolted = Math.Min(_jolted + 1, Jolt.Length);
        // Where the player asked for less motion it follows the cartridge's swing, gently, and is never thrown about.
        double target = still ? _lurchedTo / 256.0 * StillShare : _thrownTo;
        // Slowed by as much of its swing as lets it go about a sixth past and settle back.
        _swing += (target - _shown) * (still ? StillPull : _pull) - _swing * (still ? StillSlowing : Math.Sqrt(_pull));
        _shown += _swing;

        double radians = (lurches ? _shown : stepped) * (1 - Levelled(room));

        // Lurching, the room rolls about the middle of the view, as if the station rolled about whoever looks on:
        // thrown far over, what is in view stays in it. The cartridge turns it about the shaft's own centre.
        Engine.World.Camera view = room.Session.Camera;
        Vector2I centre = lurches ? new Vector2I(view.Left + view.Width / 2, view.Top + view.Height / 2) : Centre;
        var about = PixelPosition.FromWhole(centre.X, centre.Y);
        if (room.ShownTurn is { } shown && shown.Radians == radians && shown.AsOne == lurches && shown.Moved == moved && shown.Centre == about)
            return;
        (GetNode(Floor) as TurningFloor
            ?? throw new InvalidOperationException($"The shaft \"{Name}\" is to tilt \"{Floor}\", but that is no turning floor."))
            .Turn(radians, 1, centre, -moved);

        // Samus and the steam are shown at the floor's own turn; lurching, every object of the room is.
        RoomObject[]? steam = lurches ? null : [.. Steam.Select(path => GetNode(path) as RoomObject
            ?? throw new InvalidOperationException($"The shaft \"{Name}\" is to tilt \"{path}\", but that is no object of the room."))];
        room.ShownTurn = new RoomTurn(radians, about, steam, AsOne: lurches, Moved: moved);
    }

    /// <summary>
    /// EXPLORATION: how far the shaft is shown levelled out, from nothing to one, so the elevator stands straight as she
    /// reaches it: it eases level as she climbs near and is level once the elevator has her. Only how it is shown; the
    /// cartridge's steps go on.
    /// </summary>
    private double Levelled(Room room)
    {
        if (!Game.Effects.CeresExplore.Lift)
            return 0;
        int below = room.Player.Position.Y.Whole - ElevatorTop;
        double wanted = _taken ? 1 : Mathf.SmoothStep(0, 1, Math.Clamp((LevelsFrom - below) / (float)(LevelsFrom - LevelBy), 0, 1));
        _levelled += (wanted - _levelled) * 0.08;
        return _levelled;
    }

    /// <summary>EXPLORATION: where she stands on the elevator, and how far below it the shaft starts levelling and is level.</summary>
    private const int ElevatorTop = 75, LevelsFrom = 200, LevelBy = 40;

    private double _levelled;

    /// <summary>EXPLORATION ONLY: the flash over the view and the sparks from the shaft's walls at a blast.</summary>
    private Godot.ColorRect? _flash;

    private Godot.CpuParticles2D[]? _sparks;

    /// <summary>EXPLORATION ONLY: flashes the view and throws sparks from the walls about the middle of the view, as hard as <paramref name="strength"/>.</summary>
    private void Blast(Room room, float strength)
    {
        Engine.World.Camera view = room.Session.Camera;
        if (_flash is null)
        {
            _flash = new Godot.ColorRect { Name = "BlastFlash", Size = new Godot.Vector2(view.Width + 128, view.Height + 128), ZIndex = RoomDepth.InFrontOfRoom - 1, ZAsRelative = false, MouseFilter = Godot.Control.MouseFilterEnum.Ignore, Material = new Godot.CanvasItemMaterial { BlendMode = Godot.CanvasItemMaterial.BlendModeEnum.Add, LightMode = Godot.CanvasItemMaterial.LightModeEnum.Unshaded } };
            room.AddChild(_flash);
            var ramp = new Godot.Gradient();
            ramp.SetColor(0, new Godot.Color(1, 0.95f, 0.7f, 1));
            ramp.SetColor(1, new Godot.Color(0.9f, 0.25f, 0.05f, 0));
            ramp.AddPoint(0.35f, new Godot.Color(1, 0.6f, 0.15f, 1));
            _sparks = new Godot.CpuParticles2D[6];
            for (int each = 0; each < _sparks.Length; each++)
            {
                _sparks[each] = new Godot.CpuParticles2D
                {
                    Name = $"Sparks{each}", Amount = 14, Lifetime = 0.45, OneShot = true, Emitting = false, Explosiveness = 0.95f,
                    LocalCoords = false, Spread = 35, InitialVelocityMin = 140, InitialVelocityMax = 260, Gravity = new Godot.Vector2(0, 600),
                    ScaleAmountMin = 1, ScaleAmountMax = 2, ColorRamp = ramp, ZIndex = RoomDepth.Frontmost, ZAsRelative = false, LightMask = 0,
                    Material = new Godot.CanvasItemMaterial { LightMode = Godot.CanvasItemMaterial.LightModeEnum.Unshaded },
                };
                room.AddChild(_sparks[each]);
            }
        }

        _flash.Color = new Godot.Color(1, 0.7f, 0.4f, 0.45f * strength);
        if (Game.Effects.CeresExplore.Rubble)
        {
            if (_rubble is null)
            {
                TurningFloor floor = (TurningFloor)GetNode(Floor);
                _rubble = new Game.Effects.WallRubble { Name = "WallRubble" };
                floor.AddChild(_rubble);
                _rubble.Setup(room, floor);
            }

            _rubble.Blast(new PixelRect(view.Left, view.Top, view.Width, view.Height), strength);
            return;
        }

        // Sparks burst from seams in the walls either side, a few rows apart, each a step further along the course.
        int[] rows = [-60, -10, 40, 80, -35, 20];
        for (int each = 0; each < _sparks!.Length; each++)
        {
            bool left = (each + _blasts) % 2 == 0;
            if ((each + _blasts) % 3 == 2 && strength < 1)
                continue;
            Godot.CpuParticles2D sparks = _sparks[each];
            sparks.Position = new Godot.Vector2(view.Left + view.Width / 2 + (left ? -84 : 84), view.Top + view.Height / 2 + rows[(each + _blasts * 2) % rows.Length]);
            sparks.Direction = new Godot.Vector2(left ? 1 : -1, -0.25f);
            sparks.Restart();
        }

        _blasts++;
    }

    private int _blasts;

    /// <summary>EXPLORATION ONLY: the pieces blasts tear out of the shaft's walls.</summary>
    private Game.Effects.WallRubble? _rubble;

    /// <summary>EXPLORATION: how long the elevator has been lifting her away, or less than nothing before it has her.</summary>
    private int _lift = -1;


    /// <summary>
    /// EXPLORATION: the elevator lifts her away as the game's other elevators take her (Elevator): on the update it has
    /// her she faces the screen, over its middle, and it carries her straight up at their pace, the dock's own platform
    /// under her.
    /// </summary>
    private void Lift(Room room)
    {
        Player samus = room.Player;
        var platform = GetNode(Floor).GetNode<Node2D>("Platform");
        if (_lift++ == 0)
        {
            (_liftFromY, _platformAt) = (samus.Position.Y.Whole, platform.Position);
            samus.ChangeState(new FacingForwardState());
        }
        else
        {
            bool fast = Game.Settings.CartridgePlay.Allows(room.Session, room.Session.Configuration.Get<Game.Settings.PlaySettings>().FastElevators);
            _liftRisen -= ElevatorPace.Leaving(LiftSpeed, fast, goesDown: false, intoDoor: false);
        }

        // Each update, as an elevator holds her, she is over its middle at a whole pixel's height. The platform is the
        // shaft's, so it turns with it; she is shown upright where the turn puts her, so she is kept over its middle as
        // it is shown, not the room's.
        int up = (int)Math.Ceiling(_liftRisen);
        platform.Position = _platformAt - new Vector2(0, up);
        float shownMiddle = room.ToLocal(platform.GetGlobalTransform() * new Vector2(PlatformHalfWidth, 0)).X;
        double over = shownMiddle;
        int y = _liftFromY - up;
        if (room.ShownTurn is { } turn)
        {
            // The place across the room that the turn shows at the platform's middle, at her height.
            int down = y - turn.Centre.Y.Whole;
            over = turn.Centre.X.Whole + (shownMiddle - turn.Centre.X.Whole - turn.Moved.X + down * Math.Sin(turn.Radians)) / Math.Cos(turn.Radians);
        }

        samus.Position = new PixelPosition(samus.Position.X.WithWhole((int)Math.Round(over)), Pixels.FromWhole(y));
    }

    /// <summary>EXPLORATION: half the width of the elevator's platform picture.</summary>
    private const int PlatformHalfWidth = 16;

    /// <summary>EXPLORATION: how fast the elevator carries her up, in pixels an update: the game's other elevators' own speed.</summary>
    private const double LiftSpeed = 1.5;

    private int _liftFromY;
    private double _liftRisen;
    private Vector2 _platformAt;


    /// <summary>How far the station's countdown has run, from nothing as it begins to one as it runs out; nothing with none running.</summary>
    private static double Strain(Room room)
    {
        Escape escape = room.Session.Service<Escape>();
        return escape.IsRunning ? Math.Clamp(1 - (double)escape.Remaining / Escape.CeresTime, 0, 1) : 0;
    }

    /// <summary>Whether Samus is standing still on the elevator.</summary>
    private static bool IsOnElevator(Player samus)
    {
        int x = samus.Position.X.Whole, y = samus.Position.Y.Whole;
        return x > 112 && x <= 144 && y >= 75 && y < 128 && samus.Velocity.Y.IsZero;
    }
}
