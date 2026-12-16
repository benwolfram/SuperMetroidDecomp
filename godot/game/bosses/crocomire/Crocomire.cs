using System.Globalization;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Crocomire: a great beast that cannot be hurt, only driven back. It lumbers toward Samus, spitting fire, and she
/// can never get past it. A shot in its open mouth knocks it back a step or more; driven far enough it steps onto a
/// bridge that gives way and drops it into acid, where it thrashes and melts. Its skeleton then comes down the
/// river, bursts through the spike wall behind Samus, and falls apart.
/// </summary>
/// <remarks>
/// <para>Its body's timelines are "idle_sway", "awaiting_hit", "step_forward", "step_forward_after_delay",
/// "step_back", "stepping_back", "projectile_attack", "near_spike_wall_charge", "back_off_from_spike_wall",
/// "power_bomb_reaction_mouth_fully_open", "power_bomb_reaction_mouth_partially_open",
/// "power_bomb_reaction_mouth_not_open", "bridge_collapsed", the melting ones its data's "melt_looks" name,
/// "skeleton_flowing_down_river", "skeleton_falling", "skeleton_falls_apart" and "dead". Their cues are
/// "step:&lt;pixels&gt;:&lt;always|unless_hit|on_screen&gt;" with ":dust" added for a step that raises dust;
/// "dust:&lt;across&gt;"; "fight", at which it decides what to do next; "maybe_projectile"; "shake";
/// "toward_spike_wall"; "skeleton_collapsed"; and "pose:" and a name, which puts its parts where its data's "poses"
/// have them (<see cref="ColliderPoses"/>). The visual "Tongue" plays "tongue" and, once it has begun to melt,
/// "tongue_melting". Its shots are "fire", "bridge_fragment" and "spike_piece". All its places are in the room's own
/// pixels.</para>
/// <para>Its pieces are "Part1" through "Part10", each a hurtbox of that name for a shot and a hitbox named for it with
/// "Touch" after for Samus, a pixel apart at their edges as the cartridge meets the two; a shot or Samus meets the
/// first of them, in that order, that it reaches. A pose says what each does: under "shots", "mouth" for the one a shot moves it by, "dust" for one a shot
/// bursts on, and "absorbed" or "plain" for one that swallows a shot; under "touches", "claw" for one that hurts and
/// knocks back, "plain" for one that only hurts, and "none"; and under "mouth" how far its mouth is open,
/// "fully_open", "partially_open" or "not_open", which picks how it answers a power bomb.</para>
/// <para>Its data also gives "volley", how far down each ball of fire of a volley is aimed over the "reach" to the
/// left; "spit", where its fire leaves it and the "first_step" it moves straight across before it takes its aim; "rumbles", the shakes of the hidden wall, each between a "return" and an
/// "extreme" height so many "repeats" times at a "speed"; "acid_script", what it does in the acid in order: "sink",
/// "pause", "rise", "wait:&lt;updates&gt;", "melt:&lt;shake&gt;:&lt;half period&gt;" with the "melt_updates" a melt
/// lasts, "sound:&lt;name&gt;" and "body:&lt;whole or a name in melt_looks&gt;"; "melt_looks", for each melting body
/// the timeline it shows at or below each height, lowest first; "bridge_fragments", where the pieces of the bridge
/// fall from, one an update; "spike_pieces", the pieces the spike wall breaks into; and "screens", the screens of its
/// room it shuts and opens: "behind_wall" and "arena", lists of them, "hidden_wall", "bridge_left" and "bridge", each
/// a column "x" and a row "y", and "bridge_left_shut_from_x", how far across Samus shuts the screen left of the bridge
/// while it fights.</para>
/// </remarks>
public partial class Crocomire : Enemy, ILatchable
{
    /// <inheritdoc/>
    public override CrocomireValues Values => (CrocomireValues)base.Values;

    /// <inheritdoc/>
    protected override CrocomireValues NewValues() => new();

    /// <summary>Whether this is the skeleton a room where it has been beaten shows: dead and still.</summary>
    [Export]
    public bool Corpse { get; set; }

    /// <summary>The terrain patches that crumble the first blocks of the bridge as it steps onto it, in order.</summary>
    [Export]
    public Godot.Collections.Array<string> BridgeCrumblePatches { get; set; } = [];

    /// <summary>The terrain patch that takes the bridge away.</summary>
    [Export]
    public string BridgeCollapsePatch { get; set; } = "";

    /// <summary>The terrain patch the room is left with once its skeleton has broken through the spike wall.</summary>
    [Export]
    public string SpikeWallPatch { get; set; } = "";

    /// <summary>The music of the fight, by name, which starts as Samus nears the wall its skeleton breaks through.</summary>
    [Export]
    public string FightMusic { get; set; } = "";

    /// <summary>The music while its skeleton comes down the river, and once it is over, by name.</summary>
    [Export]
    public string TensionMusic { get; set; } = "";

    /// <summary>Its solid body as its data sizes it, before the bridge gives way.</summary>
    private PixelRect _solidWhole;

    /// <summary>
    /// Whether it stands in Samus's way: solid to her, and something her grapple's line takes hold of. It does from
    /// its room's setup until she has come back to the wall its skeleton waits behind; never as a corpse.
    /// </summary>
    private bool StandsInHerWay => _dying is Dying.Fighting or Dying.InAcid or Dying.FlowingDownRiver or Dying.WaitingBehindWall;

    /// <inheritdoc/>
    public bool CanBeLatched => StandsInHerWay && !IsDead;

    /// <inheritdoc/>
    public PixelPosition LatchPoint => Position;

    /// <summary>Her grapple's line taking hold of it makes it flash, as a hit that hurt it does, and no more.</summary>
    public void Latched(PixelPosition at) => FlashFor(Values.LatchedFlashUpdates);

    /// <inheritdoc/>
    public void Unlatched()
    {
    }

    /// <summary>
    /// Puts its solid body as the fight has it: its whole size while it fights, as high as the acid leaves of it once
    /// the bridge has given way, and nothing once it no longer stands in her way.
    /// </summary>
    private void ShapeSolid()
    {
        Collider solid = Solid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" has no solid collider.");
        solid.Enabled = StandsInHerWay;
        solid.Rect = _dying == Dying.Fighting
            ? _solidWhole
            : new PixelRect(_solidWhole.Left, -Values.SinkingHalfHeight, _solidWhole.Width, Values.SinkingHalfHeight * 2);
    }

    private enum Phase
    {
        Dormant,
        WaitingForFirstDamage,
        WaitingForSecondDamage,
        SteppingForward,
        SteppingBack,
        ProjectileAttack,
        NearSpikeWallCharge,
        BackingOffSpikeWall,
        PowerBombCharge,
    }

    private enum Dying
    {
        Fighting,
        InAcid,
        FlowingDownRiver,
        WaitingBehindWall,
        Rumbling,
        BaringSkeleton,
        WaitingToFall,
        Arcing,
        Collapsing,
        Settling,
        Corpse,
    }

    // What it does in the acid, a step at a time.
    private enum Acid
    {
        Sink,
        Pause,
        Rise,
        Wait,
        Melt,
        Sound,
        Body,
    }

    private sealed record AcidStep(Acid Does, int Count, int Shake, int ShakeHalfPeriod, string Name);

    private sealed record PiecePart(string Shot, string Touch);

    private sealed record SpikePiece(int Depth, Pixels Growth, Pixels Most, int Fastest, string Sound);

    private readonly Dictionary<string, Dictionary<string, PiecePart>> _partsIn = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _mouthIn = new(StringComparer.Ordinal);
    private readonly List<int> _volley = [];
    private readonly List<(int Return, int Extreme, int Repeats, int Speed)> _rumbles = [];
    private readonly List<AcidStep> _acidScript = [];
    private readonly Dictionary<string, List<(int FromY, string Timeline)>> _meltLooks = new(StringComparer.Ordinal);
    private readonly List<int> _fragmentXs = [];
    private readonly List<SpikePiece> _spikePieces = [];
    private readonly List<Vector2I> _behindWallScreens = [];
    private readonly List<Vector2I> _arenaScreens = [];
    private Vector2I _hiddenWallScreen;
    private Vector2I _bridgeLeftScreen;
    private Vector2I _bridgeScreen;
    private int _bridgeLeftShutFromX;
    private ColliderPoses? _poses;
    private int _volleyReach = 64;
    private PixelOffset _spitFrom;
    private int _spitFirstStep;

    /// <summary>The fire spat in the last update, with the speed each is aimed at from its second update on.</summary>
    private readonly List<(CrocomireFire Fire, PixelVelocity Aimed)> _justSpat = [];
    private int _fragmentY;
    private Pixels _fragmentSlowestFall;
    private PixelPosition _spikeWallTop;
    private Pixels _pieceLaunchSpeed;
    private Pixels _pieceGravity;
    private int _pieceLandingY;

    private Phase _phase;
    private Dying _dying;
    private int _steps;
    private bool _hitPending;

    private int _shotsSpat;
    private int _approachStages;
    private int _acidStep;
    private int _wait;
    private int _hold;
    private Pixels _downSpeed;
    private Pixels _downQuickening;
    private int _acidSoundIn = 1;
    private int _acidSmokeIn = 1;
    private int _rumble;
    private int _rumbleRepeats;
    private int _rumbleOffset;
    private bool _rumbleToExtreme;
    private bool _skeletonCollapsed;
    private string _mouth = "not_open";
    private string _acidBody = "whole";
    private int _meltBaseX;

    /// <summary>How many updates it has spent melting, all its melts together: its shake goes on from one to the next.</summary>
    private int _meltedFor;
    private int _fragmentsFallen;
    private TimelinePlayer? _tongue;

    /// <summary>How far the wall it hides behind is rattled up or down this update, in pixels; zero when it is not.</summary>
    public int WallRumble => _dying == Dying.Rumbling ? _rumbleOffset : 0;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _poses = ColliderPoses.From(Values.Poses, this);
        _partsIn.Clear();
        _mouthIn.Clear();
        foreach ((string name, CrocomirePoseData pose) in Values.Poses)
        {
            var parts = new Dictionary<string, PiecePart>(StringComparer.Ordinal);
            foreach ((string part, string shot) in pose.Shots)
            {
                parts[part] = new PiecePart(shot, pose.Touches.TryGetValue(part, out string? touch)
                    ? touch : throw new InvalidDataException($"Crocomire's pose \"{name}\" says nothing of how its part \"{part}\" answers a touch."));
            }

            _partsIn[name] = parts;
            _mouthIn[name] = pose.Mouth;
        }

        _volleyReach = Values.Volley.Reach;
        _volley.Clear();
        _volley.AddRange(Values.Volley.Gradients);
        _spitFrom = PixelOffset.FromWhole(Values.Spit.X, Values.Spit.Y);
        _spitFirstStep = Values.Spit.FirstStep;
        _rumbles.Clear();
        _rumbles.AddRange(Values.Rumbles.Select(rumble => (rumble.Return, rumble.Extreme, rumble.Repeats, rumble.Speed)));
        _acidScript.Clear();
        foreach (string step in Values.AcidScript)
        {
            string[] parts = step.Split(':');
            int Number(int index) => int.Parse(parts[index], CultureInfo.InvariantCulture);
            _acidScript.Add(parts[0] switch
            {
                "sink" => new AcidStep(Acid.Sink, 0, 0, 0, ""),
                "pause" => new AcidStep(Acid.Pause, 0, 0, 0, ""),
                "rise" => new AcidStep(Acid.Rise, 0, 0, 0, ""),
                "wait" => new AcidStep(Acid.Wait, Number(1), 0, 0, ""),
                "melt" => new AcidStep(Acid.Melt, Values.MeltUpdates, Number(1), Number(2), ""),
                "sound" => new AcidStep(Acid.Sound, 0, 0, 0, parts[1]),
                "body" => new AcidStep(Acid.Body, 0, 0, 0, parts[1]),
                _ => throw new InvalidDataException($"\"{step}\" is nothing Crocomire does in the acid."),
            });
        }

        if (_acidScript.Count == 0 || _acidScript[0].Does != Acid.Sink)
            throw new InvalidDataException("What Crocomire does in the acid must begin with a sink.");
        _meltLooks.Clear();
        foreach ((string body, List<CrocomireMeltLookData> looks) in Values.MeltLooks)
            _meltLooks[body] = [.. looks.Select(look => (look.FromY, look.Timeline))];
        CrocomireFragmentsData fragments = Values.BridgeFragments;
        _fragmentY = fragments.Y;
        _fragmentSlowestFall = fragments.SlowestFall;
        _fragmentXs.Clear();
        _fragmentXs.AddRange(fragments.Xs);
        CrocomireSpikePiecesData pieces = Values.SpikePieces;
        _spikeWallTop = PixelPosition.FromWhole(pieces.X, pieces.Y);
        _pieceLaunchSpeed = pieces.LaunchSpeed;
        _pieceGravity = pieces.Gravity;
        _pieceLandingY = pieces.LandingY;
        _spikePieces.Clear();
        _spikePieces.AddRange(pieces.Pieces.Select(piece => new SpikePiece(piece.Depth, piece.Growth, piece.Most, piece.Fastest, piece.Sound)));
        CrocomireScreensData screens = Values.Screens;
        static Vector2I Screen(Point at) => new(at.X, at.Y);
        _behindWallScreens.Clear();
        _behindWallScreens.AddRange(screens.BehindWall.Select(Screen));
        _arenaScreens.Clear();
        _arenaScreens.AddRange(screens.Arena.Select(Screen));
        _hiddenWallScreen = Screen(screens.HiddenWall);
        _bridgeLeftScreen = Screen(screens.BridgeLeft);
        _bridgeScreen = Screen(screens.Bridge);
        _bridgeLeftShutFromX = screens.BridgeLeftShutFromX;
    }

    /// <summary>Sets how one screen of its room lets the view in.</summary>
    private void WriteScreen(Vector2I screen, ScreenScroll state) => Room.Session.ScrollCells.Write(screen.X, screen.Y, state);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        _poses?.TakeNone();
        _solidWhole = (Solid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" has no solid collider.")).Rect;
        if (Corpse)
        {
            _dying = Dying.Corpse;
            ShapeSolid();
            Play("dead");
            // Beaten, its room is open from the left to the screen before the bridge.
            foreach (Vector2I screen in _arenaScreens)
                WriteScreen(screen, ScreenScroll.OpenAlignedToTop);
            return;
        }

        // Its fight keeps Samus where a boss's does in the view, from its setup until its skeleton is carried off.
        Room.KeepPlayerInViewAt(Values.SamusInViewFacingRight, Values.SamusInViewFacingLeft);
        Play("idle_sway");
        _tongue = new TimelinePlayer(Timelines.Get("tongue"));
        // The screens behind its wall are shut while it lives.
        foreach (Vector2I screen in _behindWallScreens)
            WriteScreen(screen, ScreenScroll.Closed);
        ShapeSolid();
    }

    /// <summary>Gives the room back its own place for Samus in the view.</summary>
    private void ReleaseSamusInView() => Room.KeepPlayerInViewAt(Room.PlayerInView.X, Room.PlayerInView.Y);

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        // Nothing harms it. A part that takes a shot as its own (its mouth, its dust, or one a shot is lost in) is
        // only struck by it, as the cartridge marks such a shot without an impact: only what the part leaves shows,
        // and a plasma beam flies on.
        Reaction reaction = base.ReactionTo(hit, part) with { DamageTimes = 0, Status = "", StatusWhen = StatusWhen.Never };
        return reaction.Passes || reaction.Swallows || hit.Carries(new HitKind(HitKinds.PowerBomb))
            ? reaction
            : reaction with { Touches = PartMet(part).Shot != "plain" };
    }

    /// <summary>What the piece of it a shot or Samus has met does, in the pose it is in.</summary>
    private PiecePart PartMet(Collider part)
    {
        // A piece is a hurtbox, which a shot meets, and a hitbox named for it with "Touch" after, which Samus meets.
        string pose = _poses?.Current ?? "", piece = part.Name.ToString();
        if (piece.EndsWith("Touch", StringComparison.Ordinal))
            piece = piece[..^"Touch".Length];
        return _partsIn.TryGetValue(pose, out Dictionary<string, PiecePart>? parts) && parts.TryGetValue(piece, out PiecePart? met)
            ? met
            : throw new InvalidOperationException($"Crocomire's pose \"{pose}\" does not say what its part \"{part.Name}\" does.");
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (hit.Carries(new HitKind(HitKinds.PowerBomb)))
        {
            if (_dying != Dying.Fighting)
                return;
            // A power bomb sets it charging so many steps wherever it lands.
            _steps = Values.PowerBombSteps;
            if (_phase == Phase.PowerBombCharge)
                return;
            FlashFor(Values.PowerBombFlash);
            _phase = Phase.PowerBombCharge;
            Play("power_bomb_reaction_mouth_" + _mouth, restart: true);
            return;
        }

        PixelPosition at = hit.At ?? Position;
        string shot = PartMet(part).Shot;
        switch (shot)
        {
            case "absorbed" or "plain":
                return;
            case "dust":
                BurstShot(hit, at);
                return;
            case "mouth":
                break;
            default:
                throw new InvalidOperationException($"Crocomire's part \"{part.Name}\" meets a shot in a way it does not know.");
        }

        if (_dying != Dying.Fighting)
            return;
        // A shot in the mouth counts for what it is only while its near edge is far enough into view; out of view it
        // is a hit all the same, and drives it back no steps.
        int steps = 0;
        if (NearEdgeIsWithin(Values.MouthShotScreenReach))
        {
            bool beam = hit.Carries(new HitKind(HitKinds.Beam));
            if (beam && !hit.Carries(new HitKind(HitKinds.Charged)))
            {
                // A beam that is not charged only holds it a moment and bursts: what it shows is given the hold's
                // length in place of whatever time it had left, this turn the first of it, and its timeline goes on
                // from what follows, as the cartridge sets the time left of its picture where a harder hit adds to it.
                EndTimelineStep();
                _hold = Values.MouthShotHold - 1;
                BurstShot(hit, at);
                return;
            }

            steps = hit.Carries(new HitKind(HitKinds.SuperMissile)) ? Values.SuperMissileSteps
                : hit.Carries(new HitKind(HitKinds.Missile)) ? Values.MissileSteps
                : beam ? Values.ChargedBeamSteps
                : -1;
        }

        if (steps >= 0)
        {
            _steps += steps;
            if (!_hitPending)
                _hold += Values.MouthShotHold;
            _hitPending = true;
        }

        FlashFor(Values.MouthShotFlash);
    }

    /// <summary>Leaves the burst of a shot that does it no harm: the big one for a super missile.</summary>
    private void BurstShot(Hit hit, PixelPosition at)
    {
        string burst = hit.Carries(new HitKind(HitKinds.SuperMissile)) ? Values.BigDudEffect : Values.DudEffect;
        if (burst.Length > 0)
            LeaveHoldingPlace(burst, at);
    }

    /// <summary>
    /// Leaves dust or a burst: on the cartridge each is one of the enemies' shots, which holds one of the room's places
    /// while it plays and is not made with none free, and is gone on an update of its own that finds it outside the
    /// view its enemies count.
    /// </summary>
    private void LeaveHoldingPlace(string effect, PixelPosition at) =>
        Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));

    /// <summary>Whether its near edge lies less than <paramref name="reach"/> pixels right of the view's left edge.</summary>
    private bool NearEdgeIsWithin(int reach) =>
        Position.X.Whole - (Body?.Size.X ?? 0) / 2 - reach < Room.Session.Camera.Left;

    /// <summary>Whether the number last drawn lies in the half of all numbers that begins at <paramref name="from"/>.</summary>
    private bool DrawnInHalfFrom(int from)
    {
        long above = (long)Random.Last.Number - from;
        return above is >= 0 and < 32768;
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        string[] parts = cue.Split(':');
        switch (parts[0])
        {
            case "pose":
                (_poses ?? throw new InvalidOperationException("Crocomire's data has not been read.")).Take(parts[1]);
                _mouth = _mouthIn[parts[1]];
                break;
            case "step":
                // Its foot raises dust up to 31 pixels to one side of it or the other, by the number last drawn.
                if (parts.Length > 3)
                    RaiseDust((DrawnInHalfFrom(4096) ? -1 : 1) * Random.Last.Part(0, 5));
                bool moves = parts[2] switch
                {
                    "always" => true,
                    "unless_hit" => !_hitPending,
                    "on_screen" => NearEdgeIsWithin(Values.StepBackScreenReach),
                    _ => throw new InvalidOperationException($"Crocomire takes a step \"{parts[2]}\", which it does not know."),
                };
                if (moves)
                    Stride(int.Parse(parts[1], CultureInfo.InvariantCulture));
                break;
            case "dust":
                RaiseDust(int.Parse(parts[1], CultureInfo.InvariantCulture));
                break;
            case "fight":
                if (Decide() is { } next)
                    Play(next, restart: true);
                break;
            case "maybe_projectile":
                // One time in four it stops to spit.
                if (Random.Last.Part(0, 12) < 1024)
                {
                    _phase = Phase.ProjectileAttack;
                    _shotsSpat = 0;
                    Play("projectile_attack", restart: true);
                }

                break;
            case "shake":
                Room.Shake(2, 5, ShakeWay.Down, ShakeReach.Tiles);
                Sound(Values.ShakeSound);
                break;
            case "toward_spike_wall":
                if (Stride(-4))
                {
                    _phase = Phase.BackingOffSpikeWall;
                    Play("back_off_from_spike_wall", restart: true);
                }
                else
                {
                    RaiseDust((DrawnInHalfFrom(2048) ? -32 : 32) + Random.Last.Part(0, 4));
                }

                break;
            case "skeleton_collapsed":
                _skeletonCollapsed = true;
                break;
            default:
                throw new InvalidOperationException($"Crocomire's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (_dying is not Dying.Fighting)
            return;
        string touch = PartMet(part).Touch;
        if (touch == "none")
            return;
        base.Touch(part);
        // A claw knocks her back as well.
        if (touch == "claw")
            ShiftPlayer(PixelOffset.FromWhole(Values.ClawPush, 0));
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        ShapeSolid();
        AimJustSpat();
        // A shot in the mouth holds its timeline where it is for a moment: through so many of its turns, this one,
        // the turn the shot landed on, the first of them.
        HoldsTimeline = _hold > 0;
        if (_hold > 0)
            _hold--;

        if (_dying == Dying.Fighting)
        {
            WatchBridge();
            // While it fights, and on the update the bridge gives way too, the screen left of the bridge is shut once
            // Samus is far enough across and open to its top before, and the bridge's screen is open to its top.
            WriteScreen(_bridgeLeftScreen, Room.Player.Position.X.Whole >= _bridgeLeftShutFromX ? ScreenScroll.Closed : ScreenScroll.OpenAlignedToTop);
            WriteScreen(_bridgeScreen, ScreenScroll.OpenAlignedToTop);
        }
        else
        {
            StepDeath();
        }

        // It keeps Samus from getting past only while it still fights, after the bridge has been watched.
        if (_dying == Dying.Fighting)
            BlockSamus();

        if (_tongue is not null && GetNodeOrNull<ActorVisual>("Tongue") is { } tongue)
        {
            _tongue.Step();
            tongue.Position = new Vector2(Values.TongueAcross, 0);
            // Its tongue shows while it fights, and again in the acid once it has begun to melt.
            tongue.SetShown(_dying == Dying.Fighting || (_dying == Dying.InAcid && _acidBody != "whole"));
            tongue.Show(_tongue.Shown);

            // Its tongue lies behind its body, as the cartridge draws it behind the tiles' front part and its body in
            // front of them; the arm it shows alone as it melts lies in front of its body, as the cartridge draws it in
            // front of every tile (#3749).
            Node body = GetNode("Visual");
            if (_dying == Dying.Fighting ? tongue.GetIndex() > body.GetIndex() : tongue.GetIndex() < body.GetIndex())
                MoveChild(tongue, body.GetIndex());
        }
    }

    /// <summary>Decides, at a pause in its timeline, what it does next; returns the timeline to change to, if any.</summary>
    private string? Decide()
    {
        switch (_phase)
        {
            case Phase.Dormant:
                if (Math.Abs(Position.X.Whole - Target.X.Whole) >= Values.WakeDistance)
                    return null;
                // It wakes with no change of music: the old game asks for none here.
                _phase = Phase.WaitingForFirstDamage;
                return "awaiting_hit";

            case Phase.WaitingForFirstDamage:
                return StepBackIfHit(Phase.WaitingForSecondDamage);

            case Phase.WaitingForSecondDamage or Phase.NearSpikeWallCharge:
                return StepBackIfHit(Phase.SteppingBack);

            case Phase.SteppingForward:
                if (TakePendingHit() && _steps != 0)
                {
                    _phase = Phase.SteppingBack;
                    return "step_back";
                }

                if (Position.X.Whole >= Values.SpikeWallChargeX)
                    return null;
                _phase = Phase.NearSpikeWallCharge;
                return "near_spike_wall_charge";

            case Phase.ProjectileAttack:
                if (StepBackIfHit(Phase.SteppingBack) is { } back)
                    return back;
                if (_shotsSpat < _volley.Count)
                {
                    Spit(_volley[_shotsSpat++]);
                    return null;
                }

                _phase = Phase.SteppingForward;
                return "step_forward_after_delay";

            case Phase.SteppingBack:
                if (_steps != 0)
                    _steps--;
                if (_steps != 0)
                    return "stepping_back";
                _phase = Phase.SteppingForward;
                return "step_forward";

            case Phase.BackingOffSpikeWall:
                if (Position.X.Whole < Values.SpikeWallChargeX)
                    return null;
                _phase = Phase.SteppingForward;
                return "step_forward";

            case Phase.PowerBombCharge:
                if (_steps - 1 >= 2)
                {
                    _steps--;
                    return null;
                }

                _steps = 0;
                _phase = Phase.SteppingForward;
                return "step_forward";

            default:
                throw new InvalidOperationException($"Undefined Crocomire phase {_phase}.");
        }
    }

    /// <summary>Takes note of a waiting hit, and returns whether there was one.</summary>
    private bool TakePendingHit()
    {
        bool pending = _hitPending;
        _hitPending = false;
        return pending;
    }

    /// <summary>Steps back if a hit is waiting, going on to the given phase.</summary>
    private string? StepBackIfHit(Phase then)
    {
        if (!TakePendingHit())
            return null;
        _phase = then;
        return "step_back";
    }

    /// <summary>Spits one ball of fire, aimed on a slant.</summary>
    private void Spit(int gradient)
    {
        // As the cartridge counts an angle: none right, a quarter turn up.
        int bearing = CartridgeAngles.AimAngle(-_volleyReach, gradient);
        Pixels speed = Shot("fire").Speed;
        int speedIn256ths = speed.Whole * 256 + speed.Fraction / 256;
        // The old fire first moves straight across once, and takes its aimed speed only from its next update.
        CrocomireFire fire = Fire("fire", Position + _spitFrom, new PixelVelocity(Pixels.FromWhole(_spitFirstStep), Pixels.Zero)) as CrocomireFire
            ?? throw new InvalidOperationException("Crocomire's shot \"fire\" is not a ball of its fire.");
        _justSpat.Add((fire, new PixelVelocity(
            From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, bearing + Turns.PerTurn / 4)),
            From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, bearing + Turns.PerTurn / 2)))));
        Sound(Values.SpitSound);
    }

    /// <summary>A quickening as a speed takes it: its whole 256ths of a pixel, with what is finer left out.</summary>
    private static Pixels Whole256ths(Pixels quickening) => Pixels.FromParts(quickening.Whole, quickening.Fraction / 256 * 256);

    /// <summary>A distance counted in 256ths of a pixel.</summary>
    private static Pixels From256ths(int twoFiftySixths) => Pixels.FromParts(twoFiftySixths >> 8, (twoFiftySixths & 255) * 256);

    /// <summary>Gives the fire spat in the last update the speed it is aimed at.</summary>
    private void AimJustSpat()
    {
        foreach ((CrocomireFire fire, PixelVelocity aimed) in _justSpat)
        {
            if (!fire.HasEnded)
                fire.Aim(aimed);
        }

        _justSpat.Clear();
    }

    /// <summary>Raises a puff of dust at its feet, a way across from its middle and up to 7 pixels further right by the number last drawn.</summary>
    private void RaiseDust(int across)
    {
        if (Values.DustEffect.Length == 0)
            return;
        int below = (Body?.Size.Y ?? 0) / 2 - 16;
        LeaveHoldingPlace(Values.DustEffect, PixelPosition.FromWhole(Position.X.Whole + across + Random.Last.Part(0, 3), Position.Y.Whole + below));
    }

    /// <summary>
    /// Keeps Samus from ever getting past it: at its near edge she is hurt and thrown back, whether or not a hit a
    /// moment ago has made her safe, as the cartridge hurts her here without asking.
    /// </summary>
    private void BlockSamus()
    {
        Player samus = Room.Player;
        int halfWidth = (Body?.Size.X ?? 0) / 2;
        int edge = Position.X.Whole - halfWidth - samus.BodyRect.Width / 2;
        if (edge >= samus.Position.X.Whole)
            return;
        ((ITakesHitsRegardless)samus).TakeHitRegardless(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(-1, 0), Source = this });
        samus.Position = new PixelPosition(samus.Position.X.WithWhole(edge), samus.Position.Y);
        ShiftPlayer(PixelOffset.FromWhole(-4, -1));
    }

    /// <summary>Crumbles the bridge as it steps onto it, and drops it into the acid once it is far enough out.</summary>
    private void WatchBridge()
    {
        int x = Position.X.Whole;
        if (x < Values.BridgeApproachX)
        {
            _approachStages = 0;
        }
        else
        {
            int stage = (x - Values.BridgeApproachX) / 16;
            if (stage >= _approachStages && stage <= BridgeCrumblePatches.Count)
            {
                _approachStages = stage + 1;
                if (stage > 0)
                    Room.Terrain.ApplyPatch(BridgeCrumblePatches[stage - 1]);
                if (Values.DustEffect.Length > 0)
                    LeaveHoldingPlace(Values.DustEffect, PixelPosition.FromWhole(Values.BridgeApproachX + 16 * (stage + (stage > 0 ? 1 : 0)), 176));
            }
        }

        if (x < Values.BridgeCollapseX)
            return;
        _dying = Dying.InAcid;
        _acidStep = 0;
        _acidBody = "whole";
        _fragmentsFallen = 0;
        // The acid smokes and burns on its first update in the acid.
        (_acidSmokeIn, _acidSoundIn) = (1, 1);
        _hold = 0;
        Play("bridge_collapsed", restart: true);
        _downSpeed = Pixels.Zero;
        _downQuickening = Pixels.FromNumber(1.0 / 32);
        Sound(Values.BridgeSound);
        if (BridgeCollapsePatch.Length > 0)
            Room.Terrain.ApplyPatch(BridgeCollapsePatch);
        // Samus is walled in on the bridge's side until its skeleton is carried off.
        if (Values.BridgeWallPatch.Length > 0)
            Room.Terrain.ApplyPatch(Values.BridgeWallPatch);
        for (int puff = 0; puff < 7 && Values.DustEffect.Length > 0; puff++)
            LeaveHoldingPlace(Values.DustEffect, PixelPosition.FromWhole(Values.BridgeApproachX + 16 * puff, puff is 0 or 2 ? 176 : 192));
    }

    /// <summary>Moves its long death on by one update.</summary>
    private void StepDeath()
    {
        switch (_dying)
        {
            case Dying.InAcid:
                StepInAcid();
                break;

            case Dying.FlowingDownRiver:
                // Its skeleton drifts back along the river to behind the wall where the fight began.
                Position = PixelPosition.FromWhole(Position.X.Whole - 2, 220);
                if (Position.X.Whole >= 480)
                    break;
                Position = PixelPosition.FromWhole(480, 54);
                _dying = Dying.WaitingBehindWall;
                break;

            case Dying.WaitingBehindWall:
                if (Target.X.Whole >= Values.WallApproachX)
                    break;
                if (FightMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(FightMusic);
                WriteScreen(_hiddenWallScreen, ScreenScroll.Closed);
                WriteScreen(_bridgeLeftScreen, ScreenScroll.OpenAlignedToTop);
                if (Values.SkeletonWallPatch.Length > 0)
                    Room.Terrain.ApplyPatch(Values.SkeletonWallPatch);
                // Until the fight is won Samus is kept toward the view's right edge, whichever way she faces.
                Room.KeepPlayerInViewAt(Values.SamusInViewAtBreakOut, Values.SamusInViewAtBreakOut);
                (_rumble, _rumbleOffset, _rumbleToExtreme, _rumbleRepeats) = (0, 0, false, _rumbles.Count > 0 ? _rumbles[0].Repeats : 0);
                _hitPending = false;
                _dying = Dying.Rumbling;
                break;

            case Dying.Rumbling:
                Rumble();
                break;

            case Dying.BaringSkeleton:
                if (--_wait > 0)
                    break;
                Position = PixelPosition.FromWhole(480, 54);
                _wait = Values.FallDelay;
                Velocity = PixelVelocity.Zero;
                if (Values.SpikeWallBreakingPatch.Length > 0)
                    Room.Terrain.ApplyPatch(Values.SpikeWallBreakingPatch);
                if (Values.BreakThroughPatch.Length > 0)
                    Room.Terrain.ApplyPatch(Values.BreakThroughPatch);
                Sound(Values.CrumbleSound);
                Play("skeleton_falls_apart", restart: true);
                // Everything that holds one of the room's places goes first, the enemies' shots and what is dropped or
                // left alike, as the cartridge clears all its enemy projectiles: so every piece of the wall is made.
                foreach (IRoomEntity held in Room.PlaceHolders.ToList())
                    Room.Remove(held);
                // The spike wall flies apart, its lowest piece first.
                foreach (SpikePiece piece in _spikePieces.AsEnumerable().Reverse())
                {
                    Projectile fired = Fire("spike_piece", _spikeWallTop + PixelOffset.FromWhole(0, piece.Depth), PixelVelocity.Zero);
                    (fired as CrocomireSpikePiece ?? throw new InvalidOperationException("Crocomire's shot \"spike_piece\" is not a piece of its spike wall."))
                        .Begin(piece.Growth, piece.Most, piece.Fastest, _pieceLaunchSpeed, _pieceGravity, _pieceLandingY, Values.DustEffect, piece.Sound, Values.ExplosionSound);
                }

                Sound(Values.WallBreakSound);
                _dying = Dying.WaitingToFall;
                break;

            case Dying.WaitingToFall:
                if (--_wait > 0)
                    break;
                Velocity = Velocity.WithX(Pixels.FromWhole(Velocity.X.Whole));
                Play("skeleton_falling", restart: true);
                _dying = Dying.Arcing;
                break;

            case Dying.Arcing:
                Pixels faster = Velocity.X + Pixels.FromNumber(1.0 / 32);
                Velocity = Velocity.WithX(faster.Whole > 5 ? faster.WithWhole(5) : faster);
                Position += new PixelOffset(Velocity.X, Pixels.FromNumber(0.875));
                if (Position.X.Whole < 576)
                    break;
                Sound(Values.ExplosionSound);
                Play("skeleton_falls_apart", restart: true);
                _dying = Dying.Collapsing;
                break;

            case Dying.Collapsing:
                if (!_skeletonCollapsed)
                    break;
                Play("dead", restart: true);
                Position += PixelOffset.FromWhole(64, 21);
                if (Values.SkeletonWallPatch.Length > 0)
                    Room.Terrain.RevertPatch(Values.SkeletonWallPatch);
                for (int drop = 0; drop < Values.DeathDrops; drop++)
                {
                    RandomDraw draw = Random.Draw();
                    Drop(Drops, PixelPosition.FromWhole(576 + draw.Part(0, 7), 96 + draw.Part(8, 6)));
                }

                // The way on opens on the next update, and its defeat is settled three updates after that.
                (_dying, _wait) = (Dying.Settling, 4);
                break;

            case Dying.Settling:
                if (_wait == 4)
                {
                    // The screens from the left to the one before the bridge open with the way on.
                    foreach (Vector2I screen in _arenaScreens)
                        WriteScreen(screen, ScreenScroll.OpenAlignedToTop);
                    if (SpikeWallPatch.Length > 0)
                        Room.Terrain.ApplyPatch(SpikeWallPatch);
                }

                if (--_wait > 0)
                    break;
                if (TensionMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(TensionMusic);
                ReleaseSamusInView();
                RaiseDust(-16);
                RaiseDust(16);
                // The fight is won; what is left of it lies where it fell.
                Room.MarkGone(Name);
                _dying = Dying.Corpse;
                break;
        }
    }

    /// <summary>Moves one update of what it does in the acid.</summary>
    private void StepInAcid()
    {
        // The pieces of the bridge fall after it, one an update, each a little faster or slower by the number last drawn.
        if (_fragmentsFallen < _fragmentXs.Count)
        {
            Fire("bridge_fragment", PixelPosition.FromWhole(_fragmentXs[_fragmentsFallen++], _fragmentY),
                new PixelVelocity(Pixels.Zero, _fragmentSlowestFall + Pixels.FromNumber(Random.Last.Part(0, 6) / 256.0)));
        }

        // A sound, or a change of the body it shows, takes no update of its own.
        while (_acidScript[_acidStep].Does is Acid.Sound or Acid.Body)
        {
            AcidStep told = _acidScript[_acidStep];
            if (told.Does == Acid.Sound)
            {
                Sound(told.Name);
            }
            else
            {
                if (_acidBody == "whole" && told.Name != "whole" && _tongue is not null)
                    _tongue = new TimelinePlayer(Timelines.Get("tongue_melting"));
                _acidBody = told.Name;
            }

            if (!NextAcidStep())
                return;
        }

        AcidStep step = _acidScript[_acidStep];
        // While it is whole the acid is heard burning it as it sinks, rests under it and rises, and not as it waits.
        if (_acidBody == "whole" && step.Does is Acid.Sink or Acid.Pause or Acid.Rise && --_acidSoundIn <= 0)
        {
            _acidSoundIn = Values.AcidSoundUpdates;
            Sound(Values.AcidSound);
        }

        // The acid smokes about it as it sinks, rises and melts, by where it is before it moves.
        if (step.Does is Acid.Sink or Acid.Rise or Acid.Melt)
            SmokeAcid();
        switch (step.Does)
        {
            case Acid.Sink:
                _hitPending = false;
                if (Position.Y.Whole >= Values.SunkenY)
                {
                    NextAcidStep();
                    _downQuickening = Pixels.Zero;
                    break;
                }

                Pixels quicker = _downQuickening + Pixels.FromNumber(7.0 / 512), most = Pixels.FromNumber(3.0 / 16);
                _downQuickening = quicker < most ? quicker : most;
                // Its speed takes only the whole 256ths of what quickens it, and past its fastest keeps the fastest's
                // whole pixels with its own part of a pixel, so at its fastest it climbs through that pixel and starts over.
                Pixels speed = _downSpeed + Whole256ths(_downQuickening);
                _downSpeed = speed.Whole > 3 ? speed.WithWhole(3) : speed;
                Position += new PixelOffset(Pixels.Zero, _downSpeed);
                break;

            case Acid.Pause:
                if (--_wait > 0)
                    break;
                NextAcidStep();
                _downSpeed = Pixels.FromWhole(3);
                break;

            case Acid.Rise:
                // Risen, it goes on to what it does next with the speed and the quickening the rise left it: it sinks
                // again as fast as it was rising.
                if (Position.Y.Whole < Values.RisenY)
                {
                    NextAcidStep();
                    break;
                }

                Pixels slower = _downQuickening + Pixels.FromNumber(1.0 / 256), least = Pixels.FromNumber(31.0 / 256);
                _downQuickening = slower < least ? slower : least;
                Pixels rise = _downSpeed - Whole256ths(_downQuickening);
                _downSpeed = rise.IsNegative ? Pixels.FromNumber(255.0 / 256) : rise;
                Position -= new PixelOffset(Pixels.Zero, _downSpeed);
                break;

            case Acid.Wait:
                if (--_wait <= 0)
                    NextAcidStep();
                break;

            case Acid.Melt:
                // It shakes as it melts: a little to the right of where the melt began through every other run of
                // updates, the first run of its first melt among them. The runs are counted on from one melt to the
                // next, and it is left where the melt's last update puts it: its first melt leaves it shifted, and
                // its second, begun from there, back where the second began.
                bool shifted = _meltedFor++ / Math.Max(1, step.ShakeHalfPeriod) % 2 == 0;
                Position = new PixelPosition(Pixels.FromWhole(_meltBaseX + (shifted ? step.Shake : 0)), Position.Y);
                if (--_wait > 0)
                    break;

                // Melted, it is at rest, whatever speed its rise left it: it sinks again from nothing, slowly at first.
                (_downSpeed, _downQuickening) = (Pixels.Zero, Pixels.FromNumber(1.0 / 32));
                Position = new PixelPosition(Position.X, Pixels.FromWhole(Position.Y.Whole));
                NextAcidStep();
                break;
        }

        ShowMelting();
    }

    /// <summary>
    /// Each time its wait runs out the acid raises a cloud of smoke about it, by the number last drawn: up to 63 pixels
    /// to one side of it, and up to 31 above a line a little under the acid's surface.
    /// </summary>
    private void SmokeAcid()
    {
        if (--_acidSmokeIn > 0)
            return;
        _acidSmokeIn = Values.AcidSmokeUpdates;
        if (Values.AcidSmokeEffect.Length == 0)
            return;
        Liquid acid = Room.Liquid ?? throw new InvalidOperationException($"Crocomire \"{Name}\" is in the acid of a room with no liquid.");
        RandomDraw last = Random.Last;
        int across = last.Part(0, 6);
        // Smoke on the left rises a pixel further from it than its mirror on the right.
        if (last.Part(1, 1) == 0)
            across = -(across + 1);
        LeaveEffect(Values.AcidSmokeEffect, PixelPosition.FromWhole(Position.X.Whole + across, acid.Surface.Whole + Values.AcidSmokeDepth - last.Part(8, 5)));
    }

    /// <summary>Shows as much of its melting body as stands above the acid at the height it is at.</summary>
    private void ShowMelting()
    {
        if (_dying != Dying.InAcid || !_meltLooks.TryGetValue(_acidBody, out List<(int FromY, string Timeline)>? looks))
            return;
        foreach ((int fromY, string timeline) in looks)
        {
            if (Position.Y.Whole >= fromY)
            {
                Play(timeline);
                return;
            }
        }
    }

    /// <summary>
    /// Goes on to the next thing it does in the acid, and returns whether there is one; after the last, its skeleton
    /// is carried off down the river.
    /// </summary>
    private bool NextAcidStep()
    {
        if (++_acidStep < _acidScript.Count)
        {
            AcidStep next = _acidScript[_acidStep];
            // A rest under the acid, a wait and a melt each last their own time.
            if (next.Does == Acid.Pause)
                _wait = Values.SubmergedPause;
            else if (next.Does is Acid.Wait or Acid.Melt)
                _wait = next.Count;
            if (next.Does == Acid.Melt)
                _meltBaseX = Position.X.Whole;
            return true;
        }

        _dying = Dying.FlowingDownRiver;
        if (TensionMusic.Length > 0)
            Room.Session.Sounds.RequestMusic(TensionMusic);
        WriteScreen(_bridgeLeftScreen, ScreenScroll.OpenAlignedToTop);
        WriteScreen(_bridgeScreen, ScreenScroll.OpenAlignedToTop);
        if (Values.BridgeWallPatch.Length > 0)
            Room.Terrain.RevertPatch(Values.BridgeWallPatch);
        ReleaseSamusInView();
        Play("skeleton_flowing_down_river", restart: true);
        return false;
    }

    /// <summary>Shakes the hidden wall up and down, harder and then easing, until its skeleton is ready to break out.</summary>
    private void Rumble()
    {
        if (_rumble >= _rumbles.Count)
        {
            _wait = Values.SpikedWallUpdates;
            _dying = Dying.BaringSkeleton;
            return;
        }

        (int back, int extreme, _, int speed) = _rumbles[_rumble];
        int target = _rumbleToExtreme ? extreme : back;
        if (_rumbleOffset != target)
        {
            _rumbleOffset += _rumbleOffset >= target ? -speed : speed;
            return;
        }

        if (!_rumbleToExtreme)
        {
            _rumbleToExtreme = true;
            return;
        }

        _rumbleToExtreme = false;
        if (_rumbleRepeats > 0)
        {
            _rumbleRepeats--;
            Sound(Values.RumbleSound);
            return;
        }

        if (++_rumble < _rumbles.Count)
            _rumbleRepeats = _rumbles[_rumble].Repeats;
    }

    /// <summary>
    /// How a step across is tried, as the cartridge moves an enemy across: only where it would end, and sloped ground
    /// that holds things up by their middle no part of it.
    /// </summary>
    private static readonly MoveOptions StridesAcross =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>Steps him <paramref name="pixels"/> whole pixels across, rightward when more than nothing; returns whether a wall stopped him.</summary>
    private bool Stride(int pixels) =>
        Room.Mover.MoveAcross(
            Body ?? throw new InvalidOperationException("Crocomire has no body collider."), Pixels.FromWhole(pixels), StridesAcross).Blocked;
}
