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
/// Mother Brain. At first she is a brain in a glass tank, behind the Zebetites, with her turrets and Rinkas firing;
/// only missiles hurt her, and they must break the tank too. Beaten there, she seems to die: the room goes grey, her
/// tank's pipes fall away, and she drops to the floor, where a body rises under her. Then she walks, and attacks
/// with rings from her mouth, bombs, a beam from her eye and a beam from her hand, until what happens next is told
/// in the rest of her fight.
/// </summary>
/// <remarks>
/// <para>Her body is the enemy itself and plays the timelines named after its poses and walks: "crouched",
/// "crouch_slow", "crouch_fast", "stand_after_crouch_slow", "stand_after_crouch_fast", "stand_after_leaning",
/// "lean_down", "hand_beam", and "walk_forward_" and "walk_backward_" with "really_fast", "fast", "medium", "slow"
/// and "really_slow". Their cues are "pose:" and "standing", "walking", "crouching", "crouched", "death_beam" or
/// "leaning"; "move:" with pixels across and down; "step:" the same, with a footfall; "hand_dust:" with a place from
/// her body and the data file of the effect left there; "fire_hand_beam"; "hand_beam_done"; and "shape:" with the
/// name of one of her data's "shapes", which puts the parts of her body that stop shots where one picture of it has
/// them (<see cref="ColliderPoses"/>).</para>
/// <para>Her visual "Head" is her brain, which plays the timelines her fight names as each update ends
/// (<see cref="IClosingStep"/>), after everything in the room has had its turn; their cues are "shake", "drool",
/// "big_breath", "neck:on", "neck:off", "aim_rings", "ring", "laser", "bomb:" with how many flames it leaves,
/// "charge", "charge_particle", "maybe_hold:" with a timeline and "maybe_drool:" with a timeline, and those the rest
/// of her fight adds. Her visuals "Neck0" to "Neck4" are the joints of her neck, each showing her timeline "neck".
/// Her hurtbox "Brain" follows her head. Her data gives "contacts": the rectangles of her "body", her "brain" and a joint of her "neck" that push
/// Samus away, each with "left", "top", "right" and "bottom" from that part's place; the places of the dust and
/// blasts of her fall and rise; "tube_drops", the pipes that fall in turn; the names of her terrain patches; and
/// "hurt_colours", the colours her brain shows on the updates her hurt flash shows it, which the rest of her does
/// not show (<see cref="Engine.Ui.ColourChange"/>); and "colours", her colours as her fight changes them
/// (<see cref="MotherBrainColours"/>). All her places are in the room's own pixels.</para>
/// </remarks>
public partial class MotherBrain : Enemy, IClosingStep, Engine.Actors.Components.IDarkened
{
    /// <inheritdoc/>
    public override MotherBrainValues Values => (MotherBrainValues)base.Values;

    /// <inheritdoc/>
    protected override MotherBrainValues NewValues() => new();

    /// <summary>A plasma beam stops on it, as the cartridge's does: it is one of the few a beam does not pass through.</summary>
    public override bool Stops(Hit hit, Collider part) => hit.Carries(new HitKind(Game.Data.HitKinds.Beam));

    /// <inheritdoc/>
    /// <remarks>She is named on the visor once she has risen on her feet, not while she is only a brain in her tank.</remarks>
    public override bool HasRisenToFight => CurrentStage is Stage.SecondPhase or Stage.LateFight;

    /// <summary>The music of her fight, by name.</summary>
    /// <summary>How many updates a push of hers leaves Samus unhittable, as the cartridge's push does whether or not she already was.</summary>
    [Export]
    public int PushUnhittableUpdates { get; set; } = 96;

    /// <summary>How many updates a push of hers knocks Samus back for.</summary>
    [Export]
    public int PushKnockbackUpdates { get; set; } = 5;

    /// <summary>The music of the fight, by name.</summary>
    [Export]
    public string FightMusic { get; set; } = "";

    /// <summary>Where her body stands once it has risen, in the room's pixels, before it rises.</summary>
    [Export]
    public Vector2I StandingPlace { get; set; } = new(59, 279);

    /// <summary>How far down the room her body has risen to.</summary>
    [Export]
    public int RisenY { get; set; } = 188;

    /// <summary>The forms she takes in turn.</summary>
    internal enum Form
    {
        Glass,
        FakeDeath,
        SecondPhase,
        Drained,
        ThirdPhase,
    }

    /// <summary>The stages of her fight up to its last part.</summary>
    internal enum Stage
    {
        Glass,
        Descent,
        Ascent,
        SecondPhase,
        LateFight,
    }

    /// <summary>How her body stands.</summary>
    internal enum Pose
    {
        Standing,
        Walking,
        Crouching,
        Crouched,
        DeathBeam,
        Leaning,
    }

    /// <summary>What a joint of her neck is doing.</summary>
    internal enum NeckMove
    {
        None,
        BobDown,
        BobUp,
        Lower,
        Raise,
    }

    private sealed record Contact(int Left, int Top, int Right, int Bottom);

    private static readonly int[] NeckLowerLengths = [2, 10, 20];
    private static readonly int[] NeckUpperLengths = [10, 20];
    private static readonly PixelOffset[] ShakeOffsets = [PixelOffset.FromWhole(0, 0), PixelOffset.FromWhole(-1, 1), PixelOffset.FromWhole(0, -1), PixelOffset.FromWhole(1, 1)];

    /// <summary>How fast her neck turns, in 256ths of a step of angle an update.</summary>
    private const int NeckSlow = 64, NeckRising = 80, NeckSteady = 256, NeckQuick = 512, NeckFast = 1280, NeckTakenAback = 1792, NeckRecoil = 2304, NeckDyingDrool = 128;

    private readonly Dictionary<string, List<Contact>> _contacts = new(StringComparer.Ordinal);
    private readonly PixelPosition[] _neck = new PixelPosition[5];
    private ColliderPoses? _shapes;
    private PixelRect _brainRect;
    /// <summary>The form she is in.</summary>
    internal Form CurrentForm { get; set; }
    /// <summary>The stage of her fight up to its last part.</summary>
    internal Stage CurrentStage { get; set; }
    /// <summary>How her body stands.</summary>
    internal Pose CurrentPose { get; set; }
    /// <summary>What is left of her brain's health.</summary>
    internal int HeadHealth { get; set; }
    private TimelinePlayer? _headTimeline;
    private string _headPlaying = "";

    /// <summary>Whether her brain is playing its part of the update's end, where a timeline it starts goes straight on.</summary>
    private bool _brainPlaying;
    private bool _headShown = true;
    /// <summary>Whether her brain is shown on her neck.</summary>
    internal bool BrainOnNeck { get; set; }
    /// <summary>Whether her body pushes Samus away.</summary>
    internal bool BodyTouches { get; set; }
    /// <summary>Whether her brain pushes Samus away.</summary>
    internal bool BrainTouches { get; set; } = true;
    /// <summary>Whether her neck pushes Samus away.</summary>
    internal bool NeckTouches { get; set; }
    /// <summary>The count of the phase she is in.</summary>
    internal int PhaseTimer { get; set; }
    /// <summary>For how many more updates her brain shakes.</summary>
    internal int BrainShake { get; set; }

    /// <summary>For how many more updates her head is safe from hits, counted down as each ends, the one it was hit on among them.</summary>
    private int _headSafeUpdates;

    /// <summary>
    /// Held still with the other enemies, her head's time of being safe counts on all the same, as the cartridge's
    /// head, an enemy of its own there, counts its time while time stands still.
    /// </summary>
    protected override void WhileHeldStill()
    {
        if (_headSafeUpdates > 0)
            _headSafeUpdates--;
    }
    /// <summary>The angle of the lower part of her neck, in 256ths of a step of angle.</summary>
    internal int LowerNeck { get; set; }
    /// <summary>The angle of the upper part of her neck, in 256ths of a step of angle.</summary>
    internal int UpperNeck { get; set; }
    /// <summary>How fast her neck turns, in 256ths of a step of angle an update.</summary>
    internal int NeckTurn { get; set; } = NeckSteady;
    /// <summary>Whether her neck moves.</summary>
    internal bool NeckMoves { get; set; }
    /// <summary>What the lower part of her neck is doing.</summary>
    internal NeckMove LowerNeckMove { get; set; }
    /// <summary>What the upper part of her neck is doing.</summary>
    internal NeckMove UpperNeckMove { get; set; }
    /// <summary>What her walking has counted toward her next step.</summary>
    internal int WalkCredit { get; set; }
    /// <summary>Whether she drools.</summary>
    internal bool Drools { get; set; }
    /// <summary>Whether she breathes out her small purple breath.</summary>
    internal bool Breathes { get; set; }
    private MotherBrainColours? _colours;

    /// <summary>Her colours as her fight changes them, read with her data.</summary>
    private MotherBrainColours Colours =>
        _colours ?? throw new InvalidOperationException("Mother Brain's colours are asked for before her data is read.");

    /// <summary>The colours her brain shows in her hurt flash.</summary>
    private Engine.Ui.ColourChange _headFlash = Engine.Ui.ColourChange.None;

    /// <summary>The name her brain's flash colours are shown under.</summary>
    private const string HeadFlashColours = "HurtFlash";

    /// <summary>She shows her hurt on her brain alone, by her own cadence, not by the flash every enemy shares.</summary>
    protected override bool ShowsHurtFlash => false;

    /// <summary>Where her head is.</summary>
    public PixelPosition HeadPosition { get; internal set; }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _contacts.Clear();
        foreach ((string part, List<EdgesData> rects) in Values.Contacts)
            _contacts[part] = [.. rects.Select(rect => new Contact(rect.Left, rect.Top, rect.Right, rect.Bottom))];
        _shapes = ColliderPoses.From(Values.Shapes, this);
        _headFlash = Engine.Ui.ColourChange.From(Values.HurtColours ?? throw new InvalidDataException("Mother Brain must be given her hurt colours."));
        _colours = new MotherBrainColours(Values.Colours);
        // Her brain's hurtbox goes where her head goes, keeping where it lies from it.
        _brainRect = GetNode<Collider>("Brain").Rect;
        ReadFakeDeathValues();
        MotherBrainLightsData lights = Values.RoomLights;
        _lightsOut = Engine.Ui.ColourChange.From(lights.Out);
        _lightsBack.Clear();
        _lightsBack.AddRange(lights.Back.Select(Engine.Ui.ColourChange.From));
        static (int, double, int) Motion(LiquidMotionData motion) => (motion.Height, motion.Speed.ToNumber(), motion.Delay);
        (_liquidRise, _liquidDrain) = (Motion(Values.Liquid.Rise), Motion(Values.Liquid.Drain));
    }

    /// <summary>
    /// Where her room's liquid heads as she is set up, and as her false death starts the room's flash ("liquid":
    /// "rise" and "drain"): the height, in pixels down from the room's top, how far it moves an update, and how many
    /// updates it waits first.
    /// </summary>
    private (int Height, double Speed, int Delay) _liquidRise, _liquidDrain;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        CurrentForm = Form.Glass;
        CurrentStage = Stage.Glass;
        HeadHealth = Values.FirstPhaseHealth;
        HeadPosition = Position;
        Visual?.SetShown(false);
        // Until her body rises nothing of it is there to stop a shot.
        Shapes.TakeNone();
        TimelineStep joint = Timelines.Get("neck").Steps[0];
        for (int each = 0; each < _neck.Length; each++)
            GetNode<ActorVisual>($"Neck{each}").Show(joint);
        PlayHead("whole_head_mouth_closed");
        Room.Liquid?.HeadFor(_liquidRise.Height, _liquidRise.Speed, _liquidRise.Delay);
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // Her brain meets shots only once her body's turn is over, as the cartridge's head, an enemy of its own after it,
        // and her body only in its own turn.
        if ((part.Name == "Brain") != _brainMeetsShots)
            return HitResult.Ignored;

        if (part.Name != "Brain")
        {
            // Her body shrugs everything off, with the flash and the sound of a shot that does no harm.
            return LeaveDud(hit);
        }

        // While her head is safe from hits nothing is tried against it: a shot goes on as if it were not there.
        if (_headSafeUpdates > 0)
            return HitResult.Ignored;

        bool missile = hit.CarriesAny([new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]);
        if (CurrentForm == Form.Glass)
        {
            // In the tank only missiles tell, and each one that reaches her counts against the glass too.
            if (!missile)
                return LeaveDud(hit);
            Room.Enemies.OfType<MotherBrainGlass>().FirstOrDefault(glass => !glass.IsDead)?.CountHeadShot();
        }
        else
        {
            OnLaterHeadHit(hit, missile);
            if (CurrentForm == Form.FakeDeath)
                return LeaveDud(hit);
        }

        Reaction reaction = ReactionTo(hit, part);
        int damage = DamageOf(reaction, hit);
        if (damage == 0)
            return LeaveDud(hit);
        // Only in the tank does a hit cry out, with the sound of an enemy hurt; out of it her head has no cry, as the
        // cartridge's has none.
        if (CurrentForm == Form.Glass)
            Sound(Values.HurtSound ?? "");
        // A hit that hurts her flashes her head as long as it flashes any enemy hurt, whatever her own reaction began.
        FlashFor(HurtFlashUpdates);
        HeadHealth = Math.Max(0, HeadHealth - damage);

        // A hit whose reaction says so (the plasma beam's) leaves her head alone safe from hits for that many of her
        // turns after this one, as the cartridge's head, an enemy of its own there, is; her body still meets shots.
        if (reaction.UnhittableUpdates > 0)
            _headSafeUpdates = reaction.UnhittableUpdates + 1;
        return HitResult.Hurt;
    }

    /// <summary>What a hit on her head does to her walking, once she is out of the tank.</summary>
    private void OnLaterHeadHit(Hit hit, bool missile)
    {
        if (CurrentStage == Stage.LateFight)
        {
            OnLateFightHeadHit(hit, missile);
            return;
        }

        // A missile stops her advance dead; anything else takes a step's worth off it.
        WalkCredit = missile ? 0 : Math.Max(0, WalkCredit - 256);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // She pushes Samus away by her own rule.
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        string[] parts = cue.Split(':');
        switch (parts[0])
        {
            case "pose":
                CurrentPose = parts[1] switch
                {
                    "standing" => Pose.Standing,
                    "walking" => Pose.Walking,
                    "crouching" => Pose.Crouching,
                    "crouched" => Pose.Crouched,
                    "death_beam" => Pose.DeathBeam,
                    "leaning" => Pose.Leaning,
                    _ => throw new InvalidOperationException($"Mother Brain's body has no pose \"{parts[1]}\"."),
                };
                break;

            case "step":
                Room.Shake(1, 4, ShakeWay.Down, ShakeReach.Tiles);
                if (CurrentForm == Form.Drained)
                    Sound(Values.FootstepSound);
                Position += PixelOffset.FromWhole(Number(parts[1]), Number(parts[2]));
                break;

            case "move":
                Position += PixelOffset.FromWhole(Number(parts[1]), Number(parts[2]));
                break;

            case "hand_dust":
                Leave(parts[3], Position + PixelOffset.FromWhole(Number(parts[1]), Number(parts[2])));
                break;

            case "shape":
                // Once she is dying nothing of her stops a shot any more.
                if (CurrentStage != Stage.LateFight || LateStage != Late.Dying)
                    Shapes.Take(parts[1]);
                break;

            case "fire_hand_beam":
                Sound(Values.HandBeamSound);
                BeginHandBeam();
                break;

            case "hand_beam_done":
                _handBeam = HandBeam.Finish;
                break;

            default:
                throw new InvalidOperationException($"Mother Brain's body timeline \"{Playing}\" gives the cue \"{cue}\", which she does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        Player samus = Room.Player;
        switch (CurrentStage)
        {
            case Stage.Glass:
                StepGlass(samus);
                break;
            case Stage.Descent:
                StepDescent(samus);
                break;
            case Stage.Ascent:
                StepAscent();
                break;
            case Stage.SecondPhase:
                StepSecondPhase(samus);
                break;
            case Stage.LateFight:
                StepLateFight(samus);
                break;
            default:
                throw new InvalidOperationException($"Mother Brain has no stage {CurrentStage}.");
        }

        if (IsDead)
            return;
        PushSamusAway(samus);
        StepFallingTubes();
        _headToPlace = true;
    }

    /// <summary>Whether her head is to be placed once her body's timeline has moved her on this turn.</summary>
    private bool _headToPlace;

    /// <inheritdoc/>
    /// <remarks>
    /// The cartridge's head is an enemy of its own after her body: once her body's turn is over, Samus's shots are tried
    /// against it where it stood, as she now is, a shot her body has shown its dud to among them, and then it is placed
    /// from where her body stands. So her brain meets shots here and at no other moment of the update, and her head is
    /// placed after, on a turn she behaved.
    /// </remarks>
    protected override void AfterTimeline()
    {
        // Her brain's shape is a part of her body's and went with it as her body moved: it is put back where her head
        // stands, as the cartridge's head is an enemy of its own that her body's move does not carry.
        PlaceBrainShape();
        _brainMeetsShots = true;
        TryPlayerShotsNow();
        _brainMeetsShots = false;
        if (!_headToPlace)
            return;
        _headToPlace = false;
        PlaceHead(Room.Player);
    }

    /// <summary>Whether Samus's shots are being tried against her brain, once her body's turn is over (<see cref="AfterTimeline"/>).</summary>
    private bool _brainMeetsShots;

    /// <summary>In her tank. Once the glass is gone and her health with it, and Samus has come close, she seems to die.</summary>
    private void StepGlass(Player samus)
    {
        bool glassGone = !Room.Enemies.OfType<MotherBrainGlass>().Any(glass => !glass.IsDead);
        if (!glassGone)
            return;
        if (Room.ShakeStrength > 0 && BrainShake == 0)
            BrainShake = 1;
        if (samus.Position.X.Whole >= 236 || HeadHealth != 0)
            return;

        // In a randomizer game she does not fall before its objectives are done, however Samus came to her (#5068).
        if (!Randomizer.GameObjectives.AllDone(Room.Session))
            return;
        SeemToDie();
    }

    /// <summary>She seems to die: her turrets are put out, her Rinkas' sources stop, the music falls silent and she sinks.</summary>
    private void SeemToDie()
    {
        foreach (MotherBrainTurret turret in Room.Enemies.OfType<MotherBrainTurret>().ToList())
            turret.PutOut();
        foreach (RinkaSpawner source in Room.GetChildren().OfType<RinkaSpawner>())
            source.Triggered("stop");
        CurrentForm = Form.FakeDeath;
        Room.Session.Sounds.RequestMusic(Music.SilentSong);
        BeginDescent();
    }

    /// <summary>
    /// Moves her head with her neck, when she has one, and puts her brain's shape where her head is. What shakes her
    /// brain moves only its picture.
    /// </summary>
    private void PlaceHead(Player samus)
    {
        if (BrainOnNeck)
        {
            if (NeckMoves)
                StepNeckAngles(samus);
            PlaceNeck();
            HeadPosition = _neck[4] + PixelOffset.FromWhole(0, -21);
        }

        PlaceBrainShape();
    }

    /// <summary>Puts her brain's shape where her head is.</summary>
    private void PlaceBrainShape()
    {
        if (GetNodeOrNull<Collider>("Brain") is { } brain)
        {
            PixelOffset fromBody = HeadPosition - Position;
            brain.Rect = new PixelRect(fromBody.X.Whole + _brainRect.Left, fromBody.Y.Whole + _brainRect.Top, _brainRect.Width, _brainRect.Height);
        }
    }

    /// <summary>
    /// Her brain's part of the update's end: it breathes, plays its timeline and is shown, once everything in the room
    /// has had its turn. So what a cue of her brain's fires first takes a turn on the next update, and a cue that
    /// reads the random number reads the update's last.
    /// </summary>
    public void StepClosing(Room room)
    {
        if (IsDead)
            return;
        Player samus = room.Player;
        if (_headSafeUpdates > 0)
            _headSafeUpdates--;

        // She breathes out a little, as often as not, whenever her last breath has gone; a breath the room has no
        // place for is not breathed, and she tries again.
        bool breathOut = _smallBreath is { } last && IsInstanceValid(last) && !Room.IsLeaving(last);
        if (Breathes && !breathOut && Values.SmallBreathEffect.Length > 0 && Random.Last.Part(15, 1) == 0)
            _smallBreath = LeaveHoldingPlace(Values.SmallBreathEffect, HeadPosition + PixelOffset.FromWhole(6, 16));

        TimelineStep? shown = PlayBrain(samus);

        // Her brain shakes when she is hurt, and for a while when her fight says so. A hurt's shake, of her brain and
        // of her neck, goes by what is left of her flash, two updates to a place; and her brain shows the flash's
        // colours alone on the odd counts of what is left.
        int flashLeft = HurtFlashLeft;
        PixelOffset hurtShake = IsFlashing ? ShakeOffsets[flashLeft / 2 % 4] : PixelOffset.FromWhole(0, 0);
        PixelOffset shake = PixelOffset.FromWhole(0, 0);
        if (BrainShake > 0)
            shake = ShakeOffsets[BrainShake-- / 2 % 4];
        else if (IsFlashing)
            shake = hurtShake;
        PixelOffset fromBody = HeadPosition + shake - Position;
        if (GetNodeOrNull<ActorVisual>("Head") is { } head)
        {
            head.Position = new Vector2(fromBody.X.Whole, fromBody.Y.Whole);
            head.SetShown(_headShown);
            bool flashes = IsFlashing && flashLeft % 2 == 1;
            if (shown is not null)
                head.Show(shown);
            // Shown once the picture is, since the colours are worked out by the pictures it shows: her flash over
            // her colours.
            Colours.ShowOnBrain(head);
            (flashes ? _headFlash : Engine.Ui.ColourChange.None).ShowOn(head, HeadFlashColours);
        }

        for (int joint = 0; joint < _neck.Length; joint++)
        {
            if (GetNodeOrNull<ActorVisual>($"Neck{joint}") is not { } visual)
                continue;
            PixelOffset from = _neck[joint] + hurtShake - Position;
            visual.Position = new Vector2(from.X.Whole, from.Y.Whole);
            visual.SetShown(BrainOnNeck && Visual is { Visible: true });
            Colours.ShowOn(visual);
        }

        if (Visual is { } body)
            Colours.ShowOn(body);
    }

    /// <summary>
    /// Starts her brain on a timeline. Started in her own turn, one that opens with a picture counts the start as that
    /// picture's first update, and one that opens with a cue waits for her brain's part of the update's end. Started
    /// by a cue of her brain's, it is gone straight on into there.
    /// </summary>
    private void PlayHead(string timeline)
    {
        _headPlaying = timeline;
        _headTimeline = new TimelinePlayer(Timelines.Get(timeline));
        if (!_brainPlaying && _headTimeline.Current.Cues.Count == 0)
            _headTimeline.Step();
    }

    /// <summary>How many times in one update her brain's timelines may start one another before that is taken for a mistake in them.</summary>
    private const int MostBrainSwitches = 16;

    /// <summary>
    /// Plays one update of her brain's timeline and acts on the cues it reaches, going on into a timeline a cue
    /// starts. Gives the step that update belongs to, which is the picture her brain shows; null with no timeline.
    /// </summary>
    private TimelineStep? PlayBrain(Player samus)
    {
        TimelineStep? shown = null;
        _brainPlaying = true;
        for (int switches = 0; _headTimeline is { } playing; switches++)
        {
            if (switches > MostBrainSwitches)
                throw new InvalidOperationException($"Mother Brain's brain timelines start one another without end, the last of them \"{_headPlaying}\".");
            IReadOnlyList<string> cues = playing.Step();
            shown = playing.Shown;
            foreach (string cue in cues)
            {
                OnHeadCue(cue, samus);
                if (_headTimeline != playing)
                    break;
            }

            if (_headTimeline == playing)
                break;
        }

        _brainPlaying = false;
        return shown;
    }

    /// <summary>Turns the two parts of her neck, each as it has been told.</summary>
    private void StepNeckAngles(Player samus)
    {
        const int Step = 256;
        int turn = NeckTurn;
        switch (LowerNeckMove)
        {
            case NeckMove.BobDown:
                LowerNeck -= turn;
                if (LowerNeck < 40 * Step)
                    (LowerNeck, LowerNeckMove) = (40 * Step, NeckMove.BobUp);
                break;
            case NeckMove.BobUp:
                if (HeadPosition.Y.Whole < 60)
                {
                    LowerNeckMove = NeckMove.BobDown;
                    break;
                }

                LowerNeck += turn;
                if (LowerNeck >= 144 * Step)
                    (LowerNeck, LowerNeckMove) = (144 * Step, NeckMove.BobDown);
                break;
            case NeckMove.Lower:
                LowerNeck -= turn;
                if (LowerNeck < 48 * Step)
                    (LowerNeck, LowerNeckMove) = (48 * Step, NeckMove.None);
                break;
            case NeckMove.Raise:
                LowerNeck += turn;
                if (LowerNeck >= 144 * Step)
                    (LowerNeck, LowerNeckMove) = (144 * Step, NeckMove.None);
                break;
            case NeckMove.None:
                break;
            default:
                throw new InvalidOperationException($"Mother Brain's neck has no movement {LowerNeckMove}.");
        }

        // The upper part never turns past a little beyond the lower.
        int lead = LowerNeck + 8 * Step;
        switch (UpperNeckMove)
        {
            case NeckMove.BobDown:
                if (HeadPosition.Y.Whole + 4 >= samus.Position.Y.Whole)
                {
                    (LowerNeckMove, UpperNeckMove) = (NeckMove.BobUp, NeckMove.BobUp);
                    break;
                }

                UpperNeck -= turn;
                if (UpperNeck < 32 * Step)
                    (UpperNeck, UpperNeckMove) = (32 * Step, NeckMove.BobUp);
                break;
            case NeckMove.BobUp:
                UpperNeck += turn;
                if (UpperNeck >= lead)
                    (UpperNeck, UpperNeckMove) = (lead, NeckMove.BobDown);
                break;
            case NeckMove.Lower:
                UpperNeck -= turn;
                if (UpperNeck < 32 * Step)
                    (UpperNeck, UpperNeckMove) = (32 * Step, NeckMove.None);
                break;
            case NeckMove.Raise:
                UpperNeck += turn;
                if (UpperNeck >= lead)
                    (UpperNeck, UpperNeckMove) = (lead, NeckMove.None);
                break;
            case NeckMove.None:
                break;
            default:
                throw new InvalidOperationException($"Mother Brain's neck has no movement {UpperNeckMove}.");
        }
    }

    /// <summary>Lays the joints of her neck out from her shoulder; angles are from straight down toward the right.</summary>
    private void PlaceNeck()
    {
        PixelPosition root = Position + PixelOffset.FromWhole(32, -50);
        int lower = Turns.Wrap(LowerNeck >> 8), upper = Turns.Wrap(UpperNeck >> 8);
        for (int joint = 0; joint < 3; joint++)
            _neck[joint] = root + Along(lower, NeckLowerLengths[joint]);
        for (int joint = 0; joint < 2; joint++)
            _neck[3 + joint] = _neck[2] + Along(upper, NeckUpperLengths[joint]);

        // Each axis is the length along the coarse sine, rounded down, as the cartridge lays the joints.
        static PixelOffset Along(int angle, int length) => PixelOffset.FromWhole(
            CartridgeAngles.ReachRoundedDown(angle, length), CartridgeAngles.ReachRoundedDown(angle + Turns.PerTurn / 4, length));
    }

    /// <summary>Pushes Samus away from whichever part of her she has walked into, and hurts her if she is past the body's front.</summary>
    private void PushSamusAway(Player samus)
    {
        if (BodyTouches && Pushes(samus, "body", Position))
            return;
        if (BrainTouches && Pushes(samus, "brain", HeadPosition))
            return;
        if (!NeckTouches)
            return;
        foreach (int joint in new[] { 1, 2, 3 })
        {
            if (Pushes(samus, "neck", _neck[joint]))
                return;
        }
    }

    private bool Pushes(Player samus, string part, PixelPosition origin)
    {
        if (!_contacts.TryGetValue(part, out List<Contact>? rects))
            throw new InvalidOperationException($"Mother Brain's data gives no contact for her {part}.");
        PixelOffset from = samus.Position - origin;
        PixelRect body = samus.BodyRect;
        foreach (Contact rect in rects)
        {
            int downOverlap = body.Height / 2 + Math.Abs(from.Y.Whole >= 0 ? rect.Bottom : rect.Top) - Math.Abs(from.Y.Whole);
            int acrossOverlap = body.Width / 2 + Math.Abs(from.X.Whole >= 0 ? rect.Right : rect.Left) - Math.Abs(from.X.Whole);
            if (downOverlap < 0 || acrossOverlap < 0)
                continue;
            ShiftPlayer(PixelOffset.FromWhole(Math.Max(acrossOverlap, 4), 4));
            if (samus.Position.Y.Whole < 192 && samus.Velocity.Y.IsNegative)
                samus.Velocity = samus.Velocity.WithY(-samus.Velocity.Y);
            // Past the front of her body the push hurts as well, whether or not a hit a moment ago has made her safe:
            // the cartridge tests for her here itself and takes the energy without asking.
            bool hurts = Position.X.Whole + 24 < samus.Position.X.Whole;
            var hit = new Hit(hurts ? Values.ContactDamage : 0, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(1, 0), Source = this };
            HitResult landed = hurts ? ((ITakesHitsRegardless)samus).TakeHitRegardless(hit) : samus.TakeHit(hit, samus.Hurtbox);

            // A push she is unhittable against still knocks her back afresh and makes her unhittable again, as the
            // cartridge's push asks for its knockback outright on every touch.
            if (landed == HitResult.Ignored)
            {
                samus.BeInvincibleFor(PushUnhittableUpdates);
                samus.KnockBack(Facing.Left, PushKnockbackUpdates);
            }

            return true;
        }

        return false;
    }

    /// <summary>The parts of her body that stop shots, as her data places them for each picture of it.</summary>
    private ColliderPoses Shapes => _shapes ?? throw new InvalidOperationException("Mother Brain's data has not been read.");

    /// <summary>
    /// Leaves dust, smoke or a blast, if it is named: each is one of the enemies' shots on the cartridge, which holds
    /// one of the room's places while it plays and is not made with none free. It is gone on an update of its own that
    /// finds it outside the view, as the cartridge's dust and blasts are.
    /// </summary>
    private void Leave(string effect, PixelPosition at)
    {
        if (effect.Length > 0)
            LeaveHoldingPlace(effect, at, staysWithin: Compatibility.EnemyView.Extent);
    }

    /// <summary>
    /// Leaves an effect that is one of the enemies' shots on the cartridge: it holds one of the room's places while it
    /// plays, and with none free it is not made. Returns it, or null when it was not made.
    /// </summary>
    /// <param name="effect">Its file.</param>
    /// <param name="at">Where it is left.</param>
    /// <param name="standing">Where it stands against the player; null for where what is launched and left lies.</param>
    /// <param name="staysWithin">The side of the square of the view it must lie in to go on (<see cref="Effect.StaysWithin"/>); null for none.</param>
    private Effect? LeaveHoldingPlace(string effect, PixelPosition at, Standing? standing = null, int? staysWithin = null)
    {
        Effect made = Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace: true, standing: standing, staysWithin: staysWithin);
        return Room.Spawn(made) ? made : null;
    }

    /// <summary>
    /// The speed a blast that follows something leaves in the place it holds among the room's: how far from that
    /// thing it lies, each pixel of it a 256th of a pixel an update. The blast never moves by it; whatever next takes
    /// the place and sets no speed of its own starts with it, as on the cartridge.
    /// </summary>
    private static PixelVelocity SpeedLeftByFollowing(PixelOffset from) =>
        new(Pixels.FromNumber(from.X.Whole / 256.0), Pixels.FromNumber(from.Y.Whole / 256.0));

    private static int Number(string text) => int.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
}
