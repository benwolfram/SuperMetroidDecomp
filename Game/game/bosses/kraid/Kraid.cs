using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Kraid. It rises out of the floor in a hail of rocks, and at first shows only its upper half: it thinks, roars
/// and spits rocks, lunges forward and backs off, and swings its arm. Shots at its body do nothing but make its eye
/// glow and its mouth open; only what goes into the open mouth hurts. With an eighth of its health gone it rises to
/// its full height through the ceiling, and from then on walks to and fro, fires the spikes from its belly, which
/// can be ridden, and flicks its nails across the room. Dead, it sinks back into the floor, the platforms crumbling
/// after it.
/// </summary>
/// <remarks>
/// <para>Its body plays "body". Its visual "Head" plays "head_roar", "head_eye_glow" and "head_death", whose cues
/// "mouth:" and "closed", "opening", "wider" or "open" say how far its mouth is open. "Arm" plays "arm_normal",
/// "arm_slow", "arm_rising_or_sinking" and "arm_dying_or_preparing_to_lunge", with the cues "swing_begins",
/// "reaches_pause" and "slow_check". "Foot" plays "foot_initial", "foot_neutral", "foot_walking_forward",
/// "foot_lunge_forward" and "foot_walking_backward", with the cues "step_left", "step_right", "raise_body",
/// "lower_body", "walk_end", "walk_on" and "place:" with where the foot is drawn from its usual place. Any of them may
/// give "sound:" and a sound.</para>
/// <para>Its hurtbox "Mouth" is the only place it can be hurt; "HeadShell" and "Body1" through "Body6" are the rest of
/// it, which turn shots away; its hitboxes "Arm1" through "Arm10" hurt to touch and knock Samus back, and its hurtboxes "ArmShield1" through
/// "ArmShield10", in the same places, stop shots, which leave their explosion there; its hurtboxes "FootShield1" and
/// "FootShield2" stop shots and leave nothing. Its data gives
/// "head_poses", where "Mouth", "HeadShell" and the body's pieces are for each way its mouth is open, "arm_poses",
/// where the arm's pieces are for each of the arm's pictures, taken on the arm timelines' cue "pose:" and a name
/// (<see cref="ColliderPoses"/>), and "foot_poses", where the foot's pieces are for each of the foot's pictures, taken
/// on the foot timelines' cue "pose:" and moved as the "place:" before it moves the foot; "body_edge", the left edge of its body from its place for each height at or above
/// "from"; "ceiling_rocks" and "sink_crumbles", each with where a rock falls and the "crumble" of the terrain there,
/// a ceiling rock's "also" listing the crumbles of the pieces filled into its ceiling's gap that break with it (#4390),
/// and "death_spikes", the crumbling of the spikes as it dies (<see cref="PatchSequence"/>); "walks", for each place
/// it may stand the places it may walk to next, each with a "weight", a "to" and how many "updates" it then thinks;
/// "spit", where its rocks leave it from, how fast they rise and the eight speeds across that chance picks from;
/// "health_shades", most health first, the changes of the colours of its body and head ("body") and of its parts
/// ("parts") it shows at each least "health" (<see cref="ColourChange"/>), and the colours of its "eyes" there;
/// "scattered_drops", the table of what it scatters when it has sunk (it leaves nothing of its own as it goes, as the
/// cartridge's beaten Kraid draws no drop past those: what it scatters is all, #4626);
/// "mouth_hit_colours", the same two changes for the flash of a hit in the mouth; "death_colours", the change of its body's
/// and head's colours as it dies; "eye_colours", the colours each of those changes but the last shows its eyes in
/// ("pictured"), which its eyes' colours are shown in place of, its eyes' colours in the flash of a hit ("hurt"), and
/// the "steps" a channel of a colour moves through as its eyes glow and dim, darkest first; and "hurt_flash", the
/// "wait" and then the steps, each so many "updates" and "hurt" or not, of the flash a hit in the mouth sets off. Each
/// colour is six hexadecimal digits, red, green and blue. It has one set of pictures, its room's own colours, and its
/// parts' change is shown on its arm, its foot, and the spikes and nails of its room. Its shots are "spit_rock",
/// "rising_rock", "rising_rock_small" and "ceiling_rock". All its places are in the room's own pixels.</para>
/// </remarks>
public partial class Kraid : Enemy
{
    /// <inheritdoc/>
    public override KraidValues Values => (KraidValues)base.Values;

    /// <inheritdoc/>
    protected override KraidValues NewValues() => new();

    /// <summary>The music of the fight, by name.</summary>
    [Export]
    public string FightMusic { get; set; } = "";

    /// <summary>The music once it has sunk, by name.</summary>
    [Export]
    public string VictoryMusic { get; set; } = "";

    /// <summary>The things told when it grows to its full height, so that the view may follow it up.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> ToldWhenGrown { get; set; } = [];

    /// <summary>What they are told.</summary>
    [Export]
    public string GrownMessage { get; set; } = "open";

    /// <summary>Where it waits under the floor, in the room's pixels.</summary>
    [Export]
    public Vector2I RiseStart { get; set; } = new(176, 592);

    /// <summary>How far down the room it has risen to at first.</summary>
    [Export]
    public int RisenY { get; set; } = 457;

    /// <summary>How far down the room it stands at its full height.</summary>
    [Export]
    public int GrownY { get; set; } = 296;

    /// <summary>How far down the room it has sunk away.</summary>
    [Export]
    public int SunkY { get; set; } = 608;

    /// <summary>
    /// Whether it is what is left of it in a room where it has been beaten: sunk already and never seen, it takes
    /// the last steps of its sinking over each time the room is entered: the wait, the steps of the room's last fade
    /// by the count every fade shares, and its victory's music asked for. The fade shows nothing, the room having
    /// those colours already; but a door's fade in, sharing the count, lasts the longer for it.
    /// </summary>
    [Export]
    public bool Sunk { get; set; }

    /// <summary>How far across the room its lunge carries it.</summary>
    [Export]
    public int LungeReachX { get; set; } = 92;

    /// <summary>How far across the room it starts its second walk from.</summary>
    [Export]
    public int SecondPhaseStartX { get; set; } = 288;

    private enum Stage
    {
        Rising,
        Fighting,
        Growing,
        Dying,
        Sunk,
    }

    private enum Rise
    {
        Wait,
        ShowBody,
        StartQuake,
        SlowRocks,
        FastRocks,
        RaiseBody,
    }

    private enum Fight
    {
        FirstThinking,
        SecondThinking,
        MouthOpenAttack,
        MouthOpenReaction,
        WaitBeforeEyeGlow,
        BeginEyeGlow,
        GlowEye,
        UnglowEye,
        HeadBeforeGrowth,
    }

    private enum Growth
    {
        ReleaseCamera,
        BreakCeiling,
        BringInFront,
        SettleParts,
        ShowBackdrop,
        FadeBackdrop,
    }

    private enum Death
    {
        FadeOut,
        ShowBody,
        StartSinking,
        Sink,
    }

    private enum Sinking
    {
        HideBody,
        Wait,
        FadeIn,
        Finished,
    }

    private enum FootDoing
    {
        Resting,
        FirstThinking,
        PrepareLunge,
        Lunge,
        WaitBeforeRetreat,
        Retreat,
        WalkToStart,
        WaitBeforeSecond,
        SecondBegin,
        SecondThinking,
        WalkingRight,
        WalkingLeft,
    }

    /// <summary>How the swing of its arm stands: not a plain swing, a plain swing not yet at its pause, or one past it.</summary>
    private enum Swing
    {
        Away,
        BeforePause,
        PastPause,
    }

    /// <summary>A crumble of its room's terrain: the height it falls at, where its rock falls, the change, and the changes that go with it.</summary>
    private sealed record Crumble(int At, int RockX, PatchSequence Change, IReadOnlyList<PatchSequence> Also);

    private sealed record Walk(int Weight, int To, int Updates);

    /// <summary>The colour of one of its eyes, as the steps of each channel.</summary>
    private readonly record struct EyeColour(int Red, int Green, int Blue);

    /// <summary>The name its eyes' colours are shown under.</summary>
    private const string EyeColours = "KraidEyes";

    /// <summary>The name the colours of its body, head and parts are shown under.</summary>
    private const string OwnColours = "KraidColours";

    private readonly List<(int From, int Left)> _bodyEdge = [];

    /// <summary>Most health first, the colours of its body and head and of its parts at each least health, and of its eyes there.</summary>
    private readonly List<(int Health, ColourChange Body, ColourChange Parts, EyeColour[] Eyes)> _healthShades = [];

    /// <summary>The colours of its body and head, and of its parts, in the flash of a hit; and of its body and head as it dies.</summary>
    private ColourChange _hurtBody = ColourChange.None, _hurtParts = ColourChange.None, _deathColours = ColourChange.None;

    /// <summary>What it scatters when it has sunk.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;

    /// <summary>The colours its body and head, and its parts, show while it lives.</summary>
    private ColourChange _bodyColours = ColourChange.None, _partColours = ColourChange.None;

    /// <summary>The name its room's colours are shown under as its backdrop fades.</summary>
    private const string BackdropColours = "KraidBackdrop";

    /// <summary>
    /// Its room's colours at each step of its backdrop's fades: into its colours as it grows; to black as it dies, from
    /// its colours or, killed before its room has faded into them, from the room's own; and back once it has sunk.
    /// </summary>
    private readonly List<ColourChange> _growingBackdrop = [], _dyingBackdrop = [], _dyingUngrownBackdrop = [], _sunkBackdrop = [];

    /// <summary>How many steps the backdrop's fade under way has taken of its own.</summary>
    private int _backdropStep;

    /// <summary>For each of its visuals, the colours last shown on it.</summary>
    private readonly Dictionary<ActorVisual, ColourChange> _shownColours = [];
    private readonly List<int> _channelSteps = [];
    private EyeColour[] _picturedEyes = [];
    private EyeColour[] _hurtEyes = [];
    private EyeColour[] _eyes = [];
    private readonly List<(bool Hurt, int Updates)> _hurtFlash = [];
    private readonly List<Pixels> _spitSpeeds = [];
    private ColliderPoses? _headPoses;
    private ColliderPoses? _armPoses;
    private ColliderPoses? _footPoses;
    private Vector2I _footPlace;
    private PatchSequence? _deathSpikes;
    private PixelOffset _spitFrom;
    private Pixels _spitRise;
    private int _hurtFlashWait;
    private int _flashStep = -1;
    private int _flashLeft;
    private bool _flashShowsHurt;
    private readonly List<Crumble> _ceilingRocks = [];
    private readonly List<Crumble> _sinkCrumbles = [];
    private readonly Dictionary<int, List<Walk>> _walks = [];
    private readonly Dictionary<string, TimelinePlayer> _parts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _partPlaying = new(StringComparer.Ordinal);
    private Stage _stage;
    private Rise _rise;
    private Fight _fight;
    private Growth _growth;
    private Death _death;
    private Sinking _sinking;
    private FootDoing _foot;
    private Swing _swing;
    private string _mouth = "closed";
    private int _wait;
    private int _thinking;
    private int _rocksWait;
    private int _footWait;
    private int _footThink;
    private int _openLeft;
    /// <summary>The count every gradual fade shares, by which his backdrop's fades are over.</summary>
    private Compatibility.SharedFadeCount FadeCount => Room.Session.Service<Compatibility.SharedFadeCount>();
    private int _nextCeilingRock;
    private int _mouthReopens;
    private bool _mouthReopenMarked;

    /// <summary>Whether the hit being taken did it no harm and left its own sign of that where the shot was.</summary>
    private bool _leftDud;
    private bool _walkEnd;
    private bool _headOver;
    private int _initialHealth;
    private int _walkTarget;
    private int _sinkSound;
    private bool _armHarmless;

    /// <summary>Whether it stands at its full height and its spikes and nails are in play.</summary>
    public bool HasGrown { get; private set; }

    /// <summary>Whether it is dying or gone: its spikes and nails go with it.</summary>
    public bool IsFinished => _stage is Stage.Dying or Stage.Sunk;

    /// <summary>How high Samus can be pushed up out of its body: no higher than this, in the room's pixels.</summary>
    public int EjectionLimitY { get; private set; } = 324;

    /// <summary>The count that moves on each time its spikes are set back at their heights; they follow it.</summary>
    public int LintsPlaced { get; private set; }

    /// <summary>Whether it has begun to rise to its full height: its spikes are out of sight from then until each next comes out.</summary>
    public bool HasBegunGrowing { get; private set; }

    /// <summary>The left edge of its body, in the room's pixels, at a height in the room.</summary>
    public int LeftEdgeAt(int y)
    {
        int relative = y - Position.Y.Whole;
        foreach ((int from, int left) in _bodyEdge)
        {
            if (relative >= from)
                return Position.X.Whole + left;
        }

        return Position.X.Whole + _bodyEdge[^1].Left;
    }

    /// <summary>Where its arm is.</summary>
    public PixelPosition ArmPosition => Position + PixelOffset.FromWhole(0, -44);

    /// <summary>Has the lowest of its spikes fire at once, as a touch of its arm does.</summary>
    public event Action? ArmTouched;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _headPoses = ColliderPoses.From(Values.HeadPoses, this);
        _armPoses = ColliderPoses.From(Values.ArmPoses, this);
        _footPoses = ColliderPoses.From(Values.FootPoses, this);
        KraidEyeColoursData eyeColours = Values.EyeColours;
        _channelSteps.Clear();
        _channelSteps.AddRange(eyeColours.Steps);
        if (_channelSteps.Count < 2)
            throw new InvalidDataException("Kraid's eye colours must give the steps of a channel of colour, at least the darkest and the brightest.");
        _picturedEyes = ReadEyes(eyeColours.Pictured, "pictured");
        _hurtEyes = ReadEyes(eyeColours.Hurt, "hurt");
        _healthShades.Clear();
        _healthShades.AddRange(Values.HealthShades.Select(band =>
            (band.Health, ColourChange.From(band.Body), ColourChange.From(band.Parts), ReadEyes(band.Eyes, "eyes"))));
        if (_healthShades.Count == 0)
            throw new InvalidDataException("Kraid must be given at least one of his health shades.");
        KraidHurtColoursData hurt = Values.MouthHitColours;
        (_hurtBody, _hurtParts) = (ColourChange.From(hurt.Body), ColourChange.From(hurt.Parts));
        _deathColours = ColourChange.From(Values.DeathColours);
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        KraidBackdropFadesData fades = Values.BackdropFades;
        foreach ((List<ColourChange> fade, List<ColourChangeData> given, string name) in new[]
            {
                (_growingBackdrop, fades.Growing, "growing"), (_dyingBackdrop, fades.Dying, "dying"),
                (_dyingUngrownBackdrop, fades.DyingBeforeGrown, "dying_before_grown"), (_sunkBackdrop, fades.Sunk, "sunk"),
            })
        {
            fade.Clear();
            fade.AddRange(given.Select(ColourChange.From));
            if (fade.Count == 0)
                throw new InvalidDataException($"Kraid must be given at least one step of his backdrop's fade \"{name}\".");
        }

        if (_hurtEyes.Length != _picturedEyes.Length || _healthShades.Any(band => band.Eyes.Length != _picturedEyes.Length))
            throw new InvalidDataException("Kraid must be given the colours of each of his eyes, as many as his pictures have, wherever his eyes' colours are given.");
        KraidHurtFlashData flash = Values.HurtFlash;
        _hurtFlashWait = flash.Wait;
        _hurtFlash.Clear();
        _hurtFlash.AddRange(flash.Steps.Select(step => (step.Hurt, step.Updates)));
        KraidSpitData spit = Values.Spit;
        _spitFrom = PixelOffset.FromWhole(spit.X, spit.Y);
        _spitRise = spit.Rise;
        _spitSpeeds.Clear();
        _spitSpeeds.AddRange(spit.Speeds);
        if (_spitSpeeds.Count != 8)
            throw new InvalidDataException("Kraid's spit must give the eight speeds its roll of eight picks from.");
        _deathSpikes = PatchSequence.From(Values.DeathSpikes);
        _bodyEdge.Clear();
        _bodyEdge.AddRange(Values.BodyEdge.Select(row => (row.From, row.Left)));
        if (_bodyEdge.Count == 0)
            throw new InvalidDataException("Kraid must be given at least one row of his body's edge.");
        _ceilingRocks.Clear();
        _ceilingRocks.AddRange(Values.CeilingRocks.Select(rock => new Crumble(0, rock.X, PatchSequence.From(rock.Crumble),
            [.. (rock.Also ?? []).Select(PatchSequence.From)])));
        _sinkCrumbles.Clear();
        _sinkCrumbles.AddRange(Values.SinkCrumbles.Select(step => new Crumble(step.Y, step.X, PatchSequence.From(step.Crumble), [])));
        _walks.Clear();
        foreach (KraidWalksData row in Values.Walks)
            _walks[row.From] = [.. row.To.Select(walk => new Walk(walk.Weight, walk.To, walk.Updates))];
    }

    /// <inheritdoc/>
    /// <remarks>Its body is out of reach of shots while it rises and once it sinks; its arm while it is harmless or finished.</remarks>
    public override bool IsHitBy(HitSide side) =>
        _stage != Stage.Sunk && !(_stage == Stage.Dying && _death == Death.Sink) && base.IsHitBy(side);

    /// <summary>Whether the pieces of its arm stop shots at the moment.</summary>
    private bool ArmTakesShots => !IsFinished && !_armHarmless;

    /// <summary>Whether a part is one of the pieces of its arm that shots meet.</summary>
    private static bool IsArmShield(Collider part) => part.Name.ToString().StartsWith(ArmShield, StringComparison.Ordinal);

    /// <summary>The name of the pieces of its arm that shots meet, before their number.</summary>
    private const string ArmShield = "ArmShield";

    /// <summary>Whether a part is one of the pieces of its foot, which stop shots.</summary>
    private static bool IsFootShield(Collider part) => part.Name.ToString().StartsWith(FootShield, StringComparison.Ordinal);

    /// <summary>The name of the pieces of its foot, before their number.</summary>
    private const string FootShield = "FootShield";

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A power bomb is not met by its arm or its foot.
        if ((IsArmShield(part) || IsFootShield(part)) && hit.Carries(new HitKind(HitKinds.PowerBomb)))
            return HitResult.Ignored;
        // Its foot is only struck by every other shot, which is gone with nothing left of it or of the foot, as the
        // cartridge marks it without an impact; a plasma beam flies on.
        if (IsFootShield(part))
            return HitResult.Touched;
        // A beam that is not charged goes through its open mouth as if the mouth were not there.
        if (part.Name == "Mouth" && !hit.Carries(new HitKind(HitKinds.Charged)) &&
            hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Ice), new HitKind(HitKinds.Wave), new HitKind(HitKinds.Spazer), new HitKind(HitKinds.Plasma)]))
            return HitResult.Ignored;
        _leftDud = false;
        HitResult result = base.TakeHit(hit, part);
        if (part.Name == "Mouth" && result is HitResult.Hurt or HitResult.Destroyed)
            MarkMouthHit();

        // A shot that does it no harm leaves only what it shows for that: nothing of the shot's own.
        return result == HitResult.Absorbed && _leftDud ? HitResult.Dud : result;
    }

    /// <summary>
    /// Whatever its mouth takes ends there, a charged plasma beam's shot too, as the cartridge's mouth spends every shot
    /// that reaches it.
    /// </summary>
    public override bool Stops(Hit hit, Collider part) => part.Name == "Mouth";

    /// <summary>A hit in the mouth, harmful or not, sets its colours flashing and marks an opening yet to come.</summary>
    private void MarkMouthHit()
    {
        (_flashStep, _flashLeft, _flashShowsHurt) = (0, _hurtFlashWait, false);
        if (_mouthReopens > 0)
            _mouthReopenMarked = true;
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        // No hit leaves it unhittable: the cartridge gives its body such a time, but its body heeds Samus only once it
        // has sunk, so the time never runs, and neither its mouth nor its arm waits on it.
        Reaction reaction = base.ReactionTo(hit, part) with { UnhittableUpdates = 0 };
        // Its arm is only struck by what does it no harm, as the cartridge marks a shot there without an impact: a
        // plasma beam flies on.
        return part.Name == "Mouth"
            ? reaction
            : reaction with { DamageTimes = 0, Status = "", StatusWhen = StatusWhen.Never, Touches = IsArmShield(part) };
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        _leftDud = hit.At is not null;
        if (part.Name == "Mouth")
        {
            // A shot in its mouth that does no harm leaves the dud's own effect, not its body's explosion.
            if (Values.MouthDudEffect.Length > 0 && hit.At is { } dudAt)
                LeaveEffect(Values.MouthDudEffect, dudAt);
            Sound(Values.DudSound, SoundPriority.Low);
            MarkMouthHit();
            return;
        }

        // A shot at its arm or its body does no harm and leaves its explosion; one at its body also makes its eye glow
        // and its mouth open, and a charged one, three times over.
        // The explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays,
        // and is not made with none free.
        string dud = hit.CarriesAny([new HitKind(HitKinds.SuperMissile), new HitKind(HitKinds.PowerBomb)]) ? Values.BigDudEffect : Values.DudEffect;
        if (dud.Length > 0 && hit.At is { } shotAt)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, dud), shotAt, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        Sound(Values.DudSound);
        if (IsArmShield(part) || _stage != Stage.Fighting || _fight != Fight.FirstThinking)
            return;
        _fight = Fight.BeginEyeGlow;
        if (hit.Carries(new HitKind(HitKinds.Charged)))
            _mouthReopens = 3;
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        if (_stage is Stage.Fighting or Stage.Growing)
        {
            // Its death is set going by the killing shot itself, on this very update: its arm and head take up
            // their dying, and the spikes of the floor start to crumble. Its hurt then holds it still like any other,
            // and the room starts to fade once that is over.
            _stage = Stage.Dying;
            _death = Death.FadeOut;
            (_mouthReopens, _mouthReopenMarked) = (0, false);
            ShowShields();
            PlayPart("Arm", "arm_dying_or_preparing_to_lunge", restart: true);
            PlayPart("Head", "head_death", restart: true);
            if (_deathSpikes is { } spikes)
                Room.Play(spikes.FromStart());
            _backdropStep = 0;
        }

        return false;
    }

    /// <summary>He shows his hurt by his own colours alone, not by the flash every enemy shares.</summary>
    protected override bool ShowsHurtFlash => false;

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // Only the pieces of its arm touch; its body pushes Samus out of itself by its own rule, and its foot does nothing.
        if (IsFinished || _armHarmless || IsFootShield(part))
            return;

        // Its arm knocks Samus back, and sets off the lowest spike.
        ShiftPlayer(PixelOffset.FromWhole(4, -8));
        ArmTouched?.Invoke();
        base.Touch(part);
    }

    /// <summary>
    /// Has it wait <paramref name="updates"/> updates before it rises, in place of its own wait: the demonstration
    /// that plays in its room shortens it.
    /// </summary>
    /// <exception cref="InvalidOperationException">It is no longer waiting to rise.</exception>
    public void WaitBeforeRising(int updates)
    {
        if (_stage != Stage.Rising || _rise != Rise.Wait)
            throw new InvalidOperationException("Kraid can be told how long to wait before rising only while it waits to rise.");
        _wait = updates;
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        if (Sunk)
        {
            foreach (string part in new[] { "Visual", "Arm", "Foot", "Head" })
                GetNodeOrNull<ActorVisual>(part)?.SetShown(false);
            _armPoses?.TakeNone();
            _footPoses?.TakeNone();
            _headPoses?.TakeNone();
            _stage = Stage.Sunk;
            _sinking = Sinking.HideBody;
            return;
        }

        // Its fight keeps Samus where a boss's does in the view, from its setup until it has sunk.
        Room.KeepPlayerInViewAt(Values.SamusInViewFacingRight, Values.SamusInViewFacingLeft);
        _initialHealth = Health.Current;
        Position = PixelPosition.FromWhole(RiseStart.X, RiseStart.Y);
        _stage = Stage.Rising;
        _rise = Rise.Wait;
        _wait = Values.RiseWaitUpdates;

        // Its setup only gives the room the look of its rise's shake; the rise runs it later, with whatever look the
        // room's shake has by then: a super missile against a wall in between changes how the rise shakes.
        Room.ChangeShake(2, ShakeWay.Both, ShakeReach.Tiles);
        // Its body, and its head with it, are hidden until its body first shows. Small, its body lies behind the room's
        // tiles, the spikes among them, and its head lies with its body until it first shows a pose.
        Visual?.SetShown(false);
        GetNodeOrNull<ActorVisual>("Head")?.SetShown(false);
        SetPartDepth("Visual", RoomDepth.BehindRoom);
        SetPartDepth("Head", RoomDepth.BehindRoom);
        Play("body");
        PlayPart("Arm", "arm_rising_or_sinking");
        PlayPart("Foot", "foot_initial");
        PlayPart("Head", "head_roar");
        _headOver = true;
        _foot = FootDoing.Resting;
        _armPoses?.TakeNone();
        _footPoses?.TakeNone();
        ShowMouth("closed", 0);
        // Its mouth and body let every shot through while it rises.
        _headPoses?.TakeNone();
        // It starts in the colours of its band, its eyes with them.
        _flashShowsHurt = false;
        (_bodyColours, _partColours) = (BandShade().Body, BandShade().Parts);
        _eyes = [.. BandShade().Eyes];
        if (GetNodeOrNull<ActorVisual>("Arm") is { } arm)
            arm.Position = new Vector2(0, -44);
        if (GetNodeOrNull<ActorVisual>("Foot") is { } foot)
            foot.Position = new Vector2(0, 100);
        ShowColours();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Player samus = Room.Player;
        StepColours();
        if (_stage is Stage.Fighting or Stage.Growing)
            PushSamusOut(samus);

        switch (_stage)
        {
            case Stage.Rising:
                StepRise(samus);
                break;
            case Stage.Fighting:
                StepFight();
                break;
            case Stage.Growing:
                StepGrowth();
                break;
            case Stage.Dying:
                StepDeath();
                break;
            case Stage.Sunk:
                StepSunk();
                return;
            default:
                throw new InvalidOperationException($"Kraid has no stage {_stage}.");
        }

        if (IsDead)
            return;
        StepFoot();
        // Its arm holds still while its mouth has openings yet to come.
        if (_mouthReopens == 0)
            StepPart("Arm");
        StepPart("Foot");
    }

    /// <summary>
    /// Its rising out of the floor: Samus is kept to the first screen while rocks fly and it comes up, but not in a
    /// randomizer game, where she may come in by the door of the second and is let go back out by it, as Map Rando has it (#5066).
    /// </summary>
    private void StepRise(Player samus)
    {
        if (samus.Position.X.Whole >= 256 && !Room.Session.Progress.Has(StoryEvents.AllItemsSpawn))
        {
            // Only her whole pixels across are set, and the view takes her to have stood there, so that her next move
            // away from the screen's edge is followed as her own.
            samus.Position = new PixelPosition(samus.Position.X.WithWhole(256), samus.Position.Y);
            Room.Session.Camera.TakePlayerToHaveStoodAtX(256);
        }
        switch (_rise)
        {
            case Rise.Wait:
                if (--_wait <= 0)
                    _rise = Rise.ShowBody;
                break;

            case Rise.ShowBody:
                Visual?.SetShown(true);
                GetNodeOrNull<ActorVisual>("Head")?.SetShown(true);
                _rise = Rise.StartQuake;
                break;

            case Rise.StartQuake:
                _rise = Rise.SlowRocks;
                _rocksWait = 120;
                _wait = 496;
                Room.RunShake(496);
                if (FightMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(FightMusic);
                break;

            case Rise.SlowRocks:
                _wait--;
                if (--_rocksWait <= 0)
                    (_rise, _rocksWait) = (Rise.FastRocks, 96);
                else if (_rocksWait % 16 == 0)
                    ThrowRisingRock();
                break;

            case Rise.FastRocks:
                _wait--;
                if (--_rocksWait <= 0)
                    _rise = Rise.RaiseBody;
                else if (_rocksWait % 8 == 0)
                    ThrowRisingRock();
                break;

            case Rise.RaiseBody:
                // Two rocks fly in every eight updates of the shaking that is left.
                _wait = Math.Max(0, _wait - 1);
                if (_wait % 8 is 0 or 2)
                    ThrowRisingRock();
                Position = new PixelPosition(Position.X + Pixels.FromWhole(Position.Y.Whole % 4 >= 2 ? 1 : -1), Position.Y - Pixels.FromNumber(0.5));
                if (Position.Y.Whole >= RisenY)
                    break;
                Position = new PixelPosition(Pixels.FromWhole(RiseStart.X), Position.Y);
                _stage = Stage.Fighting;
                ShowMouth(_mouth, _openLeft);
                BeginFirstThinking();
                _foot = FootDoing.FirstThinking;
                _footWait = Values.LungeDelayUpdates;
                PlayPart("Arm", "arm_normal");
                break;

            default:
                throw new InvalidOperationException($"Kraid's rise has no step {_rise}.");
        }
    }

    /// <summary>Its fight: thinking, then its mouth opening, by itself to spit rocks or after its eye has glowed.</summary>
    private void StepFight()
    {
        switch (_fight)
        {
            case Fight.FirstThinking:
                if (_thinking > 0)
                    _thinking--;
                if (_thinking == 0)
                {
                    _fight = Fight.MouthOpenAttack;
                    PlayPart("Head", "head_roar", restart: true);
                }

                break;

            case Fight.SecondThinking:
                if (_thinking > 0)
                    _thinking--;
                if (_thinking == 0)
                {
                    _fight = Fight.MouthOpenReaction;
                    PlayPart("Head", "head_roar", restart: true);
                }

                break;

            case Fight.MouthOpenAttack:
                StepHead();
                if (_headOver)
                {
                    BeginFirstThinking();
                    CloseMouth();
                    break;
                }

                // While its mouth is wide open a rock comes out every so many updates, from the update it opens. How
                // fast it flies across is read from the second through fourth digits of the number last drawn. It is heard
                // even when no place is free in the room for the rock, as the cartridge's is.
                if (_mouth == "open" && _openLeft > 0 && _openLeft-- % Values.SpitCadenceUpdates == 0)
                {
                    Fire("spit_rock", Position + _spitFrom, new PixelVelocity(_spitSpeeds[Random.Last.Part(1, 3)], _spitRise));
                    Sound(Values.RockSound);
                }

                break;

            case Fight.MouthOpenReaction:
                StepHead();
                if (!_headOver)
                    break;
                _fight = Fight.FirstThinking;
                CloseMouth();
                break;

            case Fight.WaitBeforeEyeGlow:
                if (--_wait <= 0)
                    _fight = Fight.BeginEyeGlow;
                break;

            case Fight.BeginEyeGlow:
                _fight = Fight.GlowEye;
                PlayPart("Head", "head_eye_glow", restart: true);
                GlowEyes();
                break;

            case Fight.GlowEye:
                GlowEyes();
                break;

            case Fight.UnglowEye:
                // Its eyes dim a step an update toward its band's colours, and it roars on the update it finds them there.
                bool dimmed = DimEyes(BandShade().Eyes);
                ShowColours();
                if (!dimmed)
                    break;
                _fight = Fight.MouthOpenReaction;
                PlayPart("Head", "head_roar", restart: true);
                break;

            case Fight.HeadBeforeGrowth:
                StepHead();
                if (--_wait <= 0)
                    (_stage, _growth) = (Stage.Growing, Growth.ReleaseCamera);
                break;

            default:
                throw new InvalidOperationException($"Kraid's fight has no step {_fight}.");
        }
    }

    /// <summary>Its rising to its full height through the ceiling.</summary>
    private void StepGrowth()
    {
        switch (_growth)
        {
            case Growth.ReleaseCamera:
                foreach (NodePath path in ToldWhenGrown)
                    (GetNode(path) as ITriggerTarget ?? throw new InvalidOperationException($"Kraid is to tell \"{path}\" that it has grown, but that is nothing that can be told.")).Triggered(GrownMessage);
                EjectionLimitY = 164;
                _growth = Growth.BreakCeiling;
                break;

            case Growth.BreakCeiling:
                if (Updates % 8 == 0)
                    ThrowRisingRock();
                Position = PixelPosition.FromWhole(Position.X.Whole + (Position.Y.Whole % 4 >= 2 ? -1 : 1), Position.Y.Whole - 1);
                if (Position.Y.Whole % 4 == 0 && _nextCeilingRock < _ceilingRocks.Count)
                {
                    Crumble rock = _ceilingRocks[_nextCeilingRock++];
                    DropCeilingRock(rock.RockX);
                    Room.Play(rock.Change.FromStart());
                    foreach (PatchSequence also in rock.Also)
                        Room.Play(also.FromStart());
                }

                if (Position.Y.Whole < GrownY)
                    _growth = Growth.BringInFront;
                break;

            case Growth.BringInFront:
                // Its grown body comes in front of Samus and of what is launched, still behind the room's front tiles.
                SetPartDepth("Visual", RoomDepth.OverLaunched);
                _armHarmless = false;
                // Its arm meets shots again where its pose has it.
                if (ArmPoses.Current.Length > 0)
                    ArmPoses.Take(ArmPoses.Current);
                _growth = Growth.SettleParts;
                break;

            case Growth.SettleParts:
                PlayPart("Foot", "foot_neutral");
                _growth = Growth.ShowBackdrop;
                break;

            case Growth.ShowBackdrop:
                // His room is drawn anew before its backdrop fades, which starts the fades' shared count over.
                FadeCount.Restart();
                _backdropStep = 0;
                _growth = Growth.FadeBackdrop;
                break;

            case Growth.FadeBackdrop:
                if (!StepBackdropFade(_growingBackdrop))
                    break;
                _stage = Stage.Fighting;
                _fight = Fight.SecondThinking;
                HasGrown = true;
                LintsPlaced++;
                _thinking = ThinkingUpdates();
                PlayPart("Head", "head_roar", restart: true);
                _headOver = true;
                _walkTarget = SecondPhaseStartX;
                _foot = FootDoing.WalkToStart;
                PlayPart("Foot", "foot_walking_backward", restart: true);
                break;

            default:
                throw new InvalidOperationException($"Kraid's growth has no step {_growth}.");
        }
    }

    /// <summary>Its death: a last cry in the dark, and then it sinks, the platforms crumbling after it.</summary>
    private void StepDeath()
    {
        switch (_death)
        {
            case Death.FadeOut:
                StepHead();
                // The room fades from what it shows: its colours once its growth's fade is done, its own before.
                if (!StepBackdropFade(HasGrown ? _dyingBackdrop : _dyingUngrownBackdrop))
                    break;
                // With the room dark its body is drawn behind the room's tiles again, grown or not.
                _death = Death.ShowBody;
                SetPartDepth("Visual", RoomDepth.BehindRoom);
                break;

            case Death.ShowBody:
                StepHead();
                _death = Death.StartSinking;
                break;

            case Death.StartSinking:
                StepHead();
                _death = Death.Sink;
                _sinkSound = 43;
                Room.Shake(1, 256, ShakeWay.Down, ShakeReach.Tiles);
                PlayPart("Arm", "arm_rising_or_sinking", restart: true);
                PlayPart("Foot", "foot_initial", restart: true);
                _foot = FootDoing.Resting;
                break;

            case Death.Sink:
                StepHead();
                if (--_sinkSound <= 0)
                {
                    Sound(Values.RockSound);
                    _sinkSound = 30;
                }

                if (_sinkCrumbles.FirstOrDefault(step => step.At == Position.Y.Whole) is { } crumble)
                {
                    DropCeilingRock(crumble.RockX);
                    Room.Play(crumble.Change.FromStart());
                }

                Position += PixelOffset.FromWhole(0, 1);
                if (Position.Y.Whole < SunkY)
                    break;
                // Sunk, it gives the room back its own place for Samus in the view, before its drops.
                Room.KeepPlayerInViewAt(Room.PlayerInView.X, Room.PlayerInView.Y);
                for (int drop = 0; drop < Values.DeathDrops; drop++)
                {
                    RandomDraw draw = Random.Draw();
                    Drop(_scatteredDrops, PixelPosition.FromWhole(128 + draw.Part(0, 8), 352 + draw.Part(8, 6)));
                }

                foreach (string part in new[] { "Arm", "Foot", "Head" })
                    GetNodeOrNull<ActorVisual>(part)?.SetShown(false);

                // Its room is drawn anew before its last fade too, and the shared count starts over.
                FadeCount.Restart();
                _backdropStep = 0;
                _stage = Stage.Sunk;
                _sinking = Sinking.HideBody;
                break;

            default:
                throw new InvalidOperationException($"Kraid's death has no step {_death}.");
        }
    }

    /// <summary>Once it has sunk the room comes back out of the dark, and it is gone.</summary>
    private void StepSunk()
    {
        switch (_sinking)
        {
            case Sinking.HideBody:
                Visual?.SetShown(false);
                _wait = 5;
                _sinking = Sinking.Wait;
                break;

            case Sinking.Wait:
                if (--_wait <= 0)
                    _sinking = Sinking.FadeIn;
                break;

            case Sinking.FadeIn:
                // What is left of it in a room it was beaten in takes the count's steps alone: the room has the
                // fade's last colours already.
                if (!(Sunk ? FadeCount.TakeStep(Values.BackdropFadeSteps - 1) : StepBackdropFade(_sunkBackdrop)))
                    break;
                if (VictoryMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(VictoryMusic);
                _sinking = Sinking.Finished;

                // Beaten here and now, it is gone. What was left of it stays as it is, and does nothing more.
                if (!Sunk)
                    Die();
                break;

            case Sinking.Finished:
                break;

            default:
                throw new InvalidOperationException($"Kraid's sinking has no step {_sinking}.");
        }
    }

    /// <summary>
    /// Takes one step of a fade of its room's backdrop by the count every fade shares, showing the room's colours as
    /// far as the fade's own steps have taken it: its first step shows the room unmoved. Once the count has passed the
    /// fade's last step the fade is done and the room keeps the colours it ends on, however few steps it took, as a
    /// door's fade sharing the count makes it. Returns whether it is done.
    /// </summary>
    private bool StepBackdropFade(List<ColourChange> fade)
    {
        if (FadeCount.TakeStep(Values.BackdropFadeSteps - 1))
        {
            Room.Recolour(BackdropColours, fade[^1]);
            _backdropStep = 0;
            return true;
        }

        Room.Recolour(BackdropColours, fade[Math.Min(_backdropStep, fade.Count - 1)]);
        _backdropStep++;
        return false;
    }

    /// <summary>What its legs are doing: lunging and backing off at first, and walking to and fro once it has grown.</summary>
    private void StepFoot()
    {
        int x = Position.X.Whole;
        switch (_foot)
        {
            case FootDoing.Resting:
                break;

            case FootDoing.FirstThinking:
                if (!TryBeginGrowth() && --_footWait <= 0)
                    _foot = FootDoing.PrepareLunge;
                break;

            case FootDoing.PrepareLunge:
                // It lunges only once the swing of its arm has reached its pause.
                if (TryBeginGrowth() || _swing == Swing.BeforePause)
                    break;
                PlayPart("Arm", "arm_dying_or_preparing_to_lunge", restart: true);
                PlayPart("Foot", "foot_lunge_forward", restart: true);
                _foot = FootDoing.Lunge;
                break;

            case FootDoing.Lunge:
                if (TryBeginGrowth())
                    break;
                if (x < LungeReachX)
                    SetX(x = LungeReachX);
                if (!_walkEnd)
                    break;
                if (x == LungeReachX)
                {
                    (_foot, _footWait) = (FootDoing.WaitBeforeRetreat, 1);
                    PlayPart("Foot", "foot_neutral", restart: true);
                }
                else
                {
                    PlayPart("Foot", "foot_lunge_forward", restart: true);
                }

                break;

            case FootDoing.WaitBeforeRetreat:
                if (--_footWait > 0)
                    break;
                _foot = FootDoing.Retreat;
                PlayPart("Foot", "foot_walking_backward", restart: true);
                break;

            case FootDoing.Retreat:
                if (TryBeginGrowth())
                    break;
                if (x >= RiseStart.X)
                    SetX(x = RiseStart.X);
                if (!_walkEnd)
                    break;
                if (x == RiseStart.X)
                {
                    PlayPart("Arm", "arm_normal", restart: true);
                    PlayPart("Foot", "foot_neutral", restart: true);
                    (_foot, _footWait) = (FootDoing.FirstThinking, Values.LungeDelayUpdates);
                }
                else
                {
                    PlayPart("Foot", "foot_walking_backward", restart: true);
                }

                break;

            case FootDoing.WalkToStart:
                if (_walkTarget != x)
                {
                    if (_walkTarget >= x)
                        break;
                    SetX(_walkTarget);
                }

                if (!_walkEnd)
                    break;
                (_foot, _footWait) = (FootDoing.WaitBeforeSecond, 180);
                PlayPart("Foot", "foot_neutral", restart: true);
                break;

            case FootDoing.WaitBeforeSecond:
                if (--_footWait <= 0)
                    _foot = FootDoing.SecondBegin;
                break;

            case FootDoing.SecondBegin:
                WalkTo(352, 180, x);
                break;

            case FootDoing.SecondThinking:
                if (_footThink > 0 && --_footThink > 0)
                    break;
                Walk choice = ChooseWalk(x);
                WalkTo(choice.To, choice.Updates, x);
                break;

            case FootDoing.WalkingRight:
                if (_walkTarget != x)
                {
                    if (_walkTarget >= x)
                        break;
                    SetX(_walkTarget);
                }

                if (_walkEnd)
                {
                    _foot = FootDoing.SecondThinking;
                    PlayPart("Foot", "foot_neutral", restart: true);
                }

                break;

            case FootDoing.WalkingLeft:
                if (_walkTarget < x)
                {
                    if (_walkEnd)
                        PlayPart("Foot", "foot_walking_forward", restart: true);
                    break;
                }

                SetX(_walkTarget);
                if (_walkEnd)
                {
                    _foot = FootDoing.SecondThinking;
                    PlayPart("Foot", "foot_neutral", restart: true);
                }

                break;

            default:
                throw new InvalidOperationException($"Kraid's legs have nothing to do called {_foot}.");
        }
    }

    /// <summary>Sets it walking toward a place, to think for a while once it is there.</summary>
    private void WalkTo(int target, int thinkUpdates, int from)
    {
        _walkTarget = target;
        _footThink = thinkUpdates;
        bool right = target >= from;
        _foot = right ? FootDoing.WalkingRight : FootDoing.WalkingLeft;
        PlayPart("Foot", right ? "foot_walking_backward" : "foot_walking_forward", restart: true);
    }

    /// <summary>Picks where it walks next from where it stands, by chance and by the weights its data gives.</summary>
    private Walk ChooseWalk(int from)
    {
        if (!_walks.TryGetValue(from, out List<Walk>? choices) && !_walks.TryGetValue(352, out choices))
            throw new InvalidOperationException($"Kraid's data gives it nowhere to walk to from {from}.");
        // The roll of eight is the third through fifth digits of the number last drawn.
        int roll = Random.Last.Part(2, 3) % choices.Sum(choice => choice.Weight);
        foreach (Walk choice in choices)
        {
            if (roll < choice.Weight)
                return choice;
            roll -= choice.Weight;
        }

        throw new InvalidOperationException("Kraid's walks have weights that do not add up.");
    }

    /// <summary>With an eighth of its health gone it stops what it is doing and rises to its full height.</summary>
    private bool TryBeginGrowth()
    {
        if (Health.Current >= _initialHealth / 8 * 7 || _stage != Stage.Fighting)
            return false;
        _fight = Fight.HeadBeforeGrowth;
        _wait = 180;
        Room.Shake(2, 340, ShakeWay.Down, ShakeReach.Tiles);
        PlayPart("Foot", "foot_initial", restart: true);
        _foot = FootDoing.Resting;
        PlayPart("Arm", "arm_normal", restart: true);
        _armHarmless = true;
        ShowShields();
        HasBegunGrowing = true;
        Room.Happens(Data.StoryMoments.KraidGrows, Name, DataFile);
        return true;
    }

    /// <summary>Begins a spell of thinking, and sets its spikes back at their heights.</summary>
    private void BeginFirstThinking()
    {
        _fight = Fight.FirstThinking;
        LintsPlaced++;
        _thinking = ThinkingUpdates();
    }

    /// <summary>How long it thinks: a chance number of steps from one to seven, or two when chance gives none.</summary>
    private int ThinkingUpdates()
    {
        int steps = Random.Last.Part(0, 3);
        return (steps == 0 ? 2 : steps) * Values.ThinkingStepUpdates;
    }

    /// <summary>Closes its mouth. If it has openings yet to come and was hit in the mouth, its eye soon glows again.</summary>
    private void CloseMouth()
    {
        if (_mouthReopenMarked && _mouthReopens > 1)
        {
            _mouthReopens--;
            _fight = Fight.WaitBeforeEyeGlow;
            _wait = 64;
            return;
        }

        (_mouthReopens, _mouthReopenMarked) = (0, false);
    }

    /// <summary>Pushes Samus out of its body, up and to the left, and hurts her.</summary>
    private void PushSamusOut(Player samus)
    {
        if (LeftEdgeAt(samus.Position.Y.Whole) >= samus.BodyRect.Right)
            return;
        int x = samus.Position.X.Whole >= 40 ? samus.Position.X.Whole - 8 : samus.Position.X.Whole;
        samus.Position = PixelPosition.FromWhole(x, Math.Max(samus.Position.Y.Whole - 8, EjectionLimitY));
        ShiftPlayer(PixelOffset.FromWhole(4, -8));
        if (!samus.IsInvincible)
            samus.TakeHit(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(-1, 0), Source = this }, samus.Hurtbox);
    }

    /// <summary>Throws a rock up out of the floor near it.</summary>
    private void ThrowRisingRock()
    {
        // Everything about it is read from the number last drawn: how far from Kraid it starts and on which side, how
        // fast it sets off to the right, in sixteenths of a pixel, and which of the two rocks it looks like.
        RandomDraw draw = Random.Last;
        int across = draw.Part(0, 6);
        if (draw.Part(0, 1) == 0)
            across = -(across + 1);
        Pixels side = Pixels.FromNumber(draw.Part(4, 6) / 16.0);
        Projectile rock = Fire(draw.Part(4, 1) == 1 ? "rising_rock_small" : "rising_rock", PixelPosition.FromWhole(Position.X.Whole + across, 432), new PixelVelocity(side, Pixels.FromWhole(-5)));

        // A rock with no place free in the room is not thrown, and not heard.
        if (rock.GetParent() == Room)
            Sound(Values.RockSound);
    }

    /// <summary>Lets a rock fall from the ceiling.</summary>
    private void DropCeilingRock(int x)
    {
        Pixels fall = Pixels.FromNumber(0.25 + Random.Last.Part(0, 6) / 256.0);
        Fire("ceiling_rock", PixelPosition.FromWhole(x, 312), new PixelVelocity(Pixels.Zero, fall));
    }

    /// <summary>Its arm's poses.</summary>
    private ColliderPoses ArmPoses => _armPoses ?? throw new InvalidOperationException("Kraid's data has not been read.");

    /// <summary>Its foot's poses.</summary>
    private ColliderPoses FootPoses => _footPoses ?? throw new InvalidOperationException("Kraid's data has not been read.");

    /// <summary>
    /// Switches off the pieces of its arm that shots meet while its arm lets them through, and the pieces of its foot
    /// once it is dying.
    /// </summary>
    private void ShowShields()
    {
        foreach (Collider shield in EntityNode.CollidersOf(this))
        {
            if ((IsArmShield(shield) && !ArmTakesShots) || (IsFootShield(shield) && IsFinished))
                shield.Enabled = false;
        }
    }

    /// <summary>Moves it to a place across the room.</summary>
    private void SetX(int x) => Position = new PixelPosition(Pixels.FromWhole(x), Position.Y);

    /// <summary>
    /// Its eye's glow: its head plays on and each eye's red and green brighten a step, and once every one is at its
    /// brightest its eyes begin to dim.
    /// </summary>
    private void GlowEyes()
    {
        StepHead();
        int brightest = _channelSteps.Count - 1;
        for (int eye = 0; eye < _eyes.Length; eye++)
            _eyes[eye] = _eyes[eye] with { Red = Math.Min(_eyes[eye].Red + 1, brightest), Green = Math.Min(_eyes[eye].Green + 1, brightest) };
        if (_eyes.All(eye => eye.Red == brightest && eye.Green == brightest))
            _fight = Fight.UnglowEye;
        ShowColours();
    }

    /// <summary>
    /// Dims each eye's red and green a step toward <paramref name="band"/>'s where they differ, one at none going round
    /// to the brightest. Returns whether its eyes' red and green were already the band's.
    /// </summary>
    private bool DimEyes(EyeColour[] band)
    {
        int brightest = _channelSteps.Count - 1;
        int Dimmed(int step, int to) => step == to ? step : step == 0 ? brightest : step - 1;
        bool wereBand = true;
        for (int eye = 0; eye < _eyes.Length; eye++)
        {
            EyeColour shown = _eyes[eye];
            wereBand &= shown.Red == band[eye].Red && shown.Green == band[eye].Green;
            _eyes[eye] = shown with { Red = Dimmed(shown.Red, band[eye].Red), Green = Dimmed(shown.Green, band[eye].Green) };
        }

        return wereBand;
    }

    /// <summary>
    /// Shows the colours it is in on its body, head, arm and foot at once, and its parts' on the spikes and nails of
    /// its room; over its body's and head's, its eyes' colours, save as it dies. A change is worked out for a visual
    /// by the pictures it shows, so one that shows none yet is shown it once it does.
    /// </summary>
    private void ShowColours()
    {
        ColourChange body = IsFinished ? _deathColours : _bodyColours;
        bool eyesShown = !IsFinished;
        foreach (ActorVisual visual in new[] { Visual, GetNodeOrNull<ActorVisual>("Head") }.OfType<ActorVisual>())
        {
            if (visual.Picture.Length == 0)
                continue;
            ShowOn(visual, body);
            // Its eyes' colours are asked for after its body's, and so are shown over them.
            visual.Recolour(EyeColours, eyesShown ? EyeSwaps(body.On(visual)) : []);
        }

        foreach (string part in new[] { "Arm", "Foot" })
        {
            if (GetNodeOrNull<ActorVisual>(part) is { } visual && visual.Picture.Length > 0)
                ShowOn(visual, _partColours);
        }

        foreach (KraidLint lint in Room.Enemies.OfType<KraidLint>())
            lint.ShowColours(_partColours);
        foreach (KraidNail nail in Room.Enemies.OfType<KraidNail>())
            nail.ShowColours(_partColours);
    }

    /// <summary>Shows its parts' colours on a nail of its room made since its turn, so that it never shows its own.</summary>
    public void ShowPartColoursOn(KraidNail nail)
    {
        ArgumentNullException.ThrowIfNull(nail);
        nail.ShowColours(_partColours);
    }

    /// <summary>Shows a change of colours on one of its visuals, in place of the one shown there before.</summary>
    private void ShowOn(ActorVisual visual, ColourChange colours)
    {
        if (_shownColours.TryGetValue(visual, out ColourChange? shown) && ReferenceEquals(shown, colours))
            return;
        colours.ShowOn(visual, OwnColours);
        _shownColours[visual] = colours;
    }

    /// <summary>
    /// Its eyes' colours as swaps over <paramref name="shown"/>, the colours its body's change shows on a visual: every
    /// colour that change shows as one its eyes are pictured in, and that colour itself where the change leaves it, is
    /// shown as that eye is now.
    /// </summary>
    private ColourSwap[] EyeSwaps(IReadOnlyList<ColourSwap> shown)
    {
        static bool Same(Color one, Color other) => one.R8 == other.R8 && one.G8 == other.G8 && one.B8 == other.B8;
        var swaps = new List<ColourSwap>();
        for (int eye = 0; eye < _eyes.Length; eye++)
        {
            Color pictured = ColourOf(_picturedEyes[eye]), now = ColourOf(_eyes[eye]);
            foreach (ColourSwap swap in shown)
            {
                if (Same(swap.To, pictured))
                    swaps.Add(new ColourSwap(swap.From, now, swap.Region));
            }

            if (!shown.Any(swap => Same(swap.From, pictured)))
                swaps.Add(new ColourSwap(pictured, now));
        }

        return [.. swaps];
    }

    /// <summary>
    /// The colour each of its eyes is pictured in and the one it shows now, for the glow of its eyes (the experiment of
    /// #3999, <see cref="KraidEyeGlow"/>); none as it dies, when its eyes take its body's colours. Presentation alone.
    /// </summary>
    internal IReadOnlyList<(Color Pictured, Color Now)> EyesShown =>
        IsFinished ? [] : [.. _picturedEyes.Select((pictured, eye) => (ColourOf(pictured), ColourOf(_eyes[eye])))];

    /// <summary>A colour of its eyes as it is shown.</summary>
    private Color ColourOf(EyeColour eye) =>
        Color.Color8((byte)_channelSteps[eye.Red], (byte)_channelSteps[eye.Green], (byte)_channelSteps[eye.Blue]);

    /// <summary>The colours of his eyes <paramref name="given"/> under <paramref name="name"/>; at least one.</summary>
    private EyeColour[] ReadEyes(List<string> given, string name)
    {
        EyeColour[] eyes = [.. given.Select(ReadEye)];
        return eyes.Length > 0 ? eyes : throw new InvalidDataException($"Kraid must be given the colours of his eyes in \"{name}\".");
    }

    /// <summary>The colour of an eye <paramref name="text"/> names, by the steps of a channel of colour.</summary>
    private EyeColour ReadEye(string text)
    {
        if (text.Length != 6 || !text.All(Uri.IsHexDigit))
            throw new InvalidDataException($"Kraid's data names the eye colour \"{text}\", which is not six hexadecimal digits.");
        int Step(string channel)
        {
            int value = Convert.ToInt32(channel, 16);
            int step = _channelSteps.IndexOf(value);
            return step >= 0 ? step : throw new InvalidDataException($"Kraid's data names the eye colour \"{text}\", one of whose channels, {value}, is none of the steps of a channel.");
        }

        return new EyeColour(Step(text[..2]), Step(text[2..4]), Step(text[4..]));
    }

    /// <summary>
    /// Sets how far its mouth is open: where it can be hurt, and where its head and body turn shots away, go with it.
    /// Wide open, it stays so for <paramref name="updates"/> updates.
    /// </summary>
    private void ShowMouth(string mouth, int updates)
    {
        _mouth = mouth;
        if (mouth == "open")
            _openLeft = updates;
        (_headPoses ?? throw new InvalidOperationException("Kraid's data has not been read.")).Take(mouth);
    }

    /// <summary>The colours of its body and head and of its parts as hurt as it is, and the colours of its eyes there.</summary>
    private (int Health, ColourChange Body, ColourChange Parts, EyeColour[] Eyes) BandShade()
    {
        foreach ((int Health, ColourChange Body, ColourChange Parts, EyeColour[] Eyes) band in _healthShades)
        {
            if (Health.Current >= band.Health)
                return band;
        }

        return _healthShades[^1];
    }

    /// <summary>
    /// Moves the flash of a hit in the mouth on, and shows its hurt colours while the flash says so and the colours of
    /// its band as hurt as it is otherwise. Each time the flash shows other colours its eyes take that set's colours at
    /// once, as they do on every update once its health is gone.
    /// </summary>
    private void StepColours()
    {
        if (Health.IsEmpty)
        {
            // Dying, it flashes no more.
            (_flashStep, _flashShowsHurt) = (-1, false);
            _eyes = [.. BandShade().Eyes];
        }
        else if (_flashStep >= 0 && --_flashLeft <= 0)
        {
            if (_flashStep < _hurtFlash.Count)
                (_flashShowsHurt, _flashLeft) = _hurtFlash[_flashStep++];
            else
                (_flashStep, _flashShowsHurt) = (-1, false);
            _eyes = [.. _flashShowsHurt ? _hurtEyes : BandShade().Eyes];
        }

        (_bodyColours, _partColours) = _flashShowsHurt ? (_hurtBody, _hurtParts) : (BandShade().Body, BandShade().Parts);
        ShowColours();
    }

    /// <summary>Shows one of its parts as its timeline has it.</summary>
    private void ShowPart(string part)
    {
        TimelineStep step = _parts[part].Shown;
        GetNodeOrNull<ActorVisual>(part)?.Show(step);
    }

    /// <summary>
    /// Sets the depth in the room one of its visuals is drawn at, its body ("Visual") or a part, whatever depth it has
    /// as a whole: each takes its own as the fight goes.
    /// </summary>
    private void SetPartDepth(string part, int depth)
    {
        if (GetNodeOrNull<ActorVisual>(part) is { } visual)
        {
            visual.ZAsRelative = false;
            visual.ZIndex = depth;
        }
    }

    /// <summary>Moves its head's timeline on by one update.</summary>
    private void StepHead()
    {
        if (_headOver)
            return;
        StepPart("Head");
        _headOver = _parts["Head"].IsOver;
    }

    /// <summary>Starts one of its parts on a timeline.</summary>
    private void PlayPart(string part, string timeline, bool restart = false)
    {
        if (!restart && _partPlaying.GetValueOrDefault(part) == timeline)
            return;
        _partPlaying[part] = timeline;
        _parts[part] = new TimelinePlayer(Timelines.Get(timeline));
        // Its arm and foot are in front of every tile of the room, but behind the room's front tiles while it rises or
        // sinks. Its head, from the first pose its fight shows on, is in front of Samus and of what is launched and
        // behind the room's front tiles for good, so the ledge hides it as it grows and the floor as it sinks.
        if (part == "Arm")
            SetPartDepth(part, timeline == "arm_rising_or_sinking" ? RoomDepth.Things : RoomDepth.InFrontOfRoom);
        else if (part == "Foot")
            SetPartDepth(part, timeline == "foot_initial" ? RoomDepth.Things : RoomDepth.InFrontOfRoom);
        else if (part == "Head" && _stage != Stage.Rising)
            SetPartDepth(part, RoomDepth.OverLaunched);
        ShowPart(part);
        if (part == "Head")
            _headOver = false;
        if (part == "Foot")
            _walkEnd = false;
        if (part == "Arm")
            _swing = timeline == "arm_normal" ? Swing.BeforePause : Swing.Away;
    }

    /// <summary>Moves one of its parts' timelines on, and acts on its cues.</summary>
    private void StepPart(string part)
    {
        TimelinePlayer player = _parts[part];
        foreach (string cue in player.Step())
        {
            string[] parts = cue.Split(':');
            switch (parts[0])
            {
                case "sound":
                    Sound(parts[1]);
                    break;
                case "mouth":
                    // Held for the length of the step the cue belongs to, which the player may already have passed.
                    ShowMouth(parts[1], player.Shown.Updates);
                    break;
                case "pose":
                    // The pieces of its foot move with where the foot is drawn.
                    if (part == "Foot")
                        FootPoses.Take(parts[1], _footPlace);
                    else
                        ArmPoses.Take(parts[1]);
                    ShowShields();
                    break;
                case "swing_begins":
                    _swing = Swing.BeforePause;
                    break;
                case "reaches_pause":
                    _swing = Swing.PastPause;
                    break;
                case "slow_check":
                    // Below half its health the swing of its arm slows.
                    if (Health.Current < _initialHealth / 8 * 4 && _swing != Swing.Away)
                    {
                        _partPlaying[part] = "arm_slow";
                        _parts[part] = new TimelinePlayer(Timelines.Get("arm_slow"));
                        _swing = Swing.Away;
                        return;
                    }

                    break;
                case "step_left":
                    Position -= PixelOffset.FromWhole(3, 0);
                    break;
                case "step_right":
                    Position += PixelOffset.FromWhole(3, 0);
                    break;
                case "raise_body":
                    Position -= PixelOffset.FromWhole(0, 1);
                    break;
                case "lower_body":
                    Position += PixelOffset.FromWhole(0, 1);
                    Room.Shake(1, 10, ShakeWay.Down, ShakeReach.Tiles);
                    break;
                case "walk_end":
                    _walkEnd = true;
                    break;
                case "walk_on":
                    _walkEnd = false;
                    break;
                case "place":
                    _footPlace = new Vector2I(int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture), int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture));
                    if (GetNodeOrNull<ActorVisual>(part) is { } placed)
                        placed.Position = new Vector2(_footPlace.X, 100 + _footPlace.Y);
                    break;
                default:
                    throw new InvalidOperationException($"Kraid's timeline \"{_partPlaying[part]}\" gives the cue \"{cue}\", which it does not know.");
            }
        }

        ShowPart(part);
    }
}
