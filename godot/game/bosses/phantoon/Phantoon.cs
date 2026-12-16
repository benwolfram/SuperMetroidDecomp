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
/// Phantoon: the ghost that haunts the Wrecked Ship. It fades in among a ring of flames, then drifts in a figure of
/// eight dropping flames, unseen to shots, until it opens its eye; only then can it be hurt. Hurt, it turns solid and
/// swoops at Samus; left alone, it shuts its eye and comes back with a rain of flames. A Super Missile in the eye
/// enrages it into throwing rings of flame from the top of the room. Dead, it bursts and fades, and the ship's power
/// comes back.
/// </summary>
/// <remarks>
/// Its body plays "body". The visual "Eye" plays "eye_open", whose cue "begin_tracking" opens it to harm;
/// "eye_close"; "eye_close_and_pick", whose cue "pick_pattern" chooses what it does next; "eyeball_centred"; and
/// "eye_looking_" with one of the eight ways. The visual "Mouth" plays "mouth_idle" and "mouth_spawn_flame", whose
/// cue "flame" drops a flame; "Tentacles" plays "tentacles". The cue "appear_sound" asks for the next of its
/// "appear_sounds" in turn. Its colliders whose names begin "Eye" are its eye; "Centre" is the one pixel at its
/// middle, which alone takes shots on the update between the cue "begin_tracking" and its eye opening to harm, and
/// spends them; the rest are its body and its three
/// tentacles, each a hurtbox for shots and a hitbox for its touch. Its data gives its figure of eight under "path",
/// a digit a step as on a number pad; the places its rains fall from under "rain_patterns"; under "health_bands" the
/// least health of each band of its health, highest first: the names of its pictures may hold "{health}", which
/// stands for "_health_" and which band its health is in, from nothing up, its pictures being kept once for each;
/// "scattered_drops", the table of what it scatters when it is gone, and "drop_scatter", where: a corner of the room
/// ("x", "y") and, across and down, how many binary digits of a number drawn are added and from which digit up. Its
/// shots are "flame" and "starting_flame". All its places are in the room's own pixels: its room is a single
/// screen.
/// </remarks>
public partial class Phantoon : Enemy
{
    /// <inheritdoc/>
    public override PhantoonValues Values => (PhantoonValues)base.Values;

    /// <inheritdoc/>
    protected override PhantoonValues NewValues() => new();

    /// <summary>The music of the fight, by name.</summary>
    [Export]
    public string FightMusic { get; set; } = "";

    /// <summary>The music that plays once it is dead, by name.</summary>
    [Export]
    public string VictoryMusic { get; set; } = "";

    /// <summary>
    /// What is put out of sight for as long as the fight lasts: the cap of the room's door, over which the room's
    /// patch "fight_door" draws the door shut from the time its first flames are all lit until it is dead. The cap
    /// still stands there, sealed, and is what stops Samus and her shots.
    /// </summary>
    [Export]
    public Godot.Collections.Array<NodePath> HiddenInFight { get; set; } = [];

    /// <summary>The patch of the room's terrain that is the door as it is drawn while the fight lasts.</summary>
    private const string FightDoorPatch = "fight_door";

    /// <summary>The patch that holds the top block of the door's column solid, from his turn until the door changes.</summary>
    private string _doorHeldPatch = "";

    /// <summary>The door's changes, each played by the room as its objects take their turn: drawn for the fight, and as it was again.</summary>
    private PatchSequence? _doorCloses, _doorOpens;

    private const int Screen = 256;
    /// <summary>How many steps it takes to come back into view over its rain of flames.</summary>
    private const int RainFadeSteps = 1;

    /// <summary>
    /// How long it wavers as it first appears, in updates, and how long the wavering then takes to die away: twelve
    /// pixels of it, a quarter of a pixel an update, and the update that finds it gone.
    /// </summary>
    private const int WaverUpdates = 120, WaverSettlingUpdates = 12 * 4 + 1;

    /// <summary>
    /// Its body's wave, as the cartridge moves the lines of the layer its body is drawn on: a sine down the screen
    /// whose angle turns so many 256ths of a turn an update, one whole wave every so many lines as it appears and
    /// every so many as it dies, as wide at its widest as it appears (in quarters of a pixel) and growing by so many
    /// quarters an update to so many as it dies; a line moved off the screen is gone from it.
    /// </summary>
    private const int WaveTurn = 8, AppearingWaveLines = 64, DyingWaveLines = 128, AppearingWaveQuarters = 12 * 4,
        DyingWaveGrowth = 4, DyingWaveQuarters = 240 * 4;

    /// <summary>The wave asked for, which the next update only sets up: the lines one whole wave takes. Null when none waits.</summary>
    private int? _waveAsked;

    /// <summary>Whether a wave has been set up and not ended, the lines one whole wave of it takes, and its angle.</summary>
    private bool _waving;
    private int _waveLines = AppearingWaveLines, _waveAngle;

    /// <summary>How wide the wave is to be, in quarters of a pixel: what the next update's wave is made with.</summary>
    private int _waveQuarters;

    /// <summary>The wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel.</summary>
    private (int Angle, int Quarters) _waveShown;

    /// <summary>
    /// One update of the wave, before anything else of his update, as the cartridge runs it with the room's effects:
    /// a wave asked for is only set up, its angle a step short of nought; one set up turns its angle and is made
    /// anew with the width his last update left it. His body is then shown by it.
    /// </summary>
    private void StepWave()
    {
        if (_waveAsked is { } lines)
        {
            (_waveAsked, _waving, _waveLines, _waveAngle) = (null, true, lines, -1);
        }
        else if (_waving)
        {
            _waveAngle += WaveTurn;
            _waveShown = (_waveAngle, _waveQuarters);
        }

        // A wave of no width is him as he lies. The wave is of the whole picture his parts make together, as the
        // cartridge moves the lines of the layer he is drawn on, whatever of him lies on them; a row it carries off
        // the screen is gone from it.
        Whole.ShiftRows(_waving && _waveShown.Quarters > 0 ? WaveShiftAt : null);
    }

    /// <summary>The group his visuals are drawn in as one picture, which is faded, drawn out and broken up as a whole.</summary>
    private VisualGroup Whole => GetNode<VisualGroup>(PartsGroup);

    /// <summary>
    /// How far the wave moves the row of his body on a line of the screen: the cartridge's sine at the wave's angle
    /// turned on by the line's share of a whole wave, times the wave's width, what is less than a pixel dropped. The
    /// cartridge moves the layer's view, so the row moves the other way.
    /// </summary>
    private int WaveShiftAt(int line)
    {
        int angle = _waveShown.Angle + (int)Math.Floor(line * (double)Turns.PerTurn / _waveLines);
        return -(Game.Compatibility.CartridgeAngles.SignedSine(angle) * _waveShown.Quarters / (256 * 4));
    }

    /// <summary>
    /// Dead, its body breaks up into ever larger blocks before it fades: so many sizes of block, the next on every so
    /// manieth update of the clock.
    /// </summary>
    private const int DissolveSizes = 16, DissolveEvery = 16;

    /// <summary>How long after its body is gone the ship's power begins to come back, in updates, and on every how manieth update of the clock it takes a step.</summary>
    private const int PowerWaitUpdates = 61, PowerStepEvery = 4;

    /// <summary>The name the room's colours are changed under as the ship's power comes back.</summary>
    private const string PowerSource = "PhantoonPower";

    private static readonly int[] VulnerableWindows = [60, 30, 15, 30, 60, 30, 15, 60];
    private static readonly int[] EyeClosedWaits = [720, 60, 360, 720, 360, 60, 360, 720];
    private static readonly int[] RainHidingWaits = [60, 120, 30, 60, 30, 60, 30, 30];
    private static readonly int[][] FlameBursts = [[32, 32, 32, 32, 32], [16, 16, 16], [48, 48, 48, 48, 48, 48, 48], [32, 16, 32, 64, 32, 64, 16]];

    // The explosions of its death: where from its middle, whether big, and the wait after; the first five come once.
    private static readonly (int X, int Y, bool Big, int Wait)[] DeathExplosions =
    [
        (0, 0, true, 16), (32, -32, true, 16), (-32, 32, true, 16), (-32, -32, true, 16), (32, 32, true, 32),
        (-32, -8, true, 8), (0, 0, false, 8), (32, -8, true, 8), (0, 0, false, 8), (0, 24, false, 8), (0, 48, true, 8), (-24, 24, false, 8), (24, 24, false, 8),
    ];

    private enum Phase
    {
        WaitingOnEye,
        SpawnStartingFlames,
        WaitBeforeStartingFlames,
        StartingFlamesOrbit,
        FadeInAtStart,
        PickFirstPattern,
        FigureEight,
        EyeTracks,
        BecomeSolidAndSwoop,
        Swooping,
        FadeOutWhileSwooping,
        HiddenWait,
        PickNextAppearance,
        FadeInBeforeFigureEight,
        BecomeSolidAfterRain,
        FadeInDuringRain,
        TrackDuringRain,
        FadeOutDuringRain,
        SpawnRain,
        FadeOutBeforeFirstRain,
        FadeOutBeforeRage,
        HiddenBeforeRage,
        FadeInForRage,
        Enraged,
        FadeOutAfterRage,
        FatalSwoop,
        DyingFades,
        DyingExplosions,
        BeginDissolve,
        Dissolving,
        DyingFadeOut,
        AlmostDead,
        Dead,
    }

    private readonly List<(int X, int Y)> _path = [];
    private readonly List<(int Place, int X, int Y)> _rainPatterns = [];
    private readonly Dictionary<string, TimelinePlayer> _parts = new(StringComparer.Ordinal);
    private readonly List<string> _appearSounds = [];
    private readonly List<int> _healthBands = [];
    private DropTable _scatteredDrops = DropTable.Nothing;
    private Vector2I _dropCorner;
    private (int From, int Digits) _dropAcross, _dropDown;
    private int _appearances;
    private Phase _phase = Phase.SpawnStartingFlames;
    private int _wait;
    private int _eyeClosedWait;
    private int _roundDamage;
    private bool _swoopAfterWindow;
    private bool _nextIsRain;
    private bool _dying;
    private bool _turningSolid;

    private int _pathPlace;
    private bool _pathBackward;
    private Pixels _pathSpeed;
    private int _pathStage;

    private int[] _burst = [];
    private int _burstAt = -1;
    private int _burstWait;

    /// <summary>The count his fades share, and whether the last fade has finished and waits to be let run again.</summary>
    private int _fade;
    private bool _fadeDone;

    /// <summary>
    /// The fade he shows: toward being seen or not, how solid he was as it began, the step of the count it began at,
    /// and its length. Null once a fade has finished or he has been shown at a set strength.
    /// </summary>
    private (bool Appearing, float From, int StartedAt, int Steps)? _shownFade;
    private float _alpha;
    private int _startingFlame;
    private int _rageWaves;
    private int _swoopTargetX;
    private bool _swoopTargetReturning;
    private int _fadeCycles;
    private int _explosion;
    private int _explosionPasses;

    /// <summary>The size of the blocks its dead body has broken up into, from one.</summary>
    private int _dissolve;

    /// <summary>The room's own colours at each step of the ship's power coming back, the last of which stays, and how many steps have been taken.</summary>
    private readonly List<Engine.Ui.ColourChange> _powerOn = [];
    private int _powerStep;

    /// <summary>Where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place").</summary>
    private Vector2I _clearedPlace;

    /// <summary>Whether its opening ring of flames has been told to close in on it.</summary>
    public bool StartingFlamesClose => _phase == Phase.StartingFlamesOrbit;

    /// <summary>The middle of the circles its flames turn in.</summary>
    public PixelPosition FlameCentre => PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + 16);

    /// <summary>
    /// He can be reached only from when he begins to track Samus, or has come into view over his rain, until his eye
    /// shuts or he is killed: a swoop between keeps him there. Otherwise nothing can hit him, and the time a hit left
    /// him unhittable for stands still.
    /// </summary>
    public override bool IsHitBy(HitSide side) =>
        _phase is (Phase.EyeTracks or Phase.BecomeSolidAndSwoop or Phase.Swooping or Phase.TrackDuringRain) && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _path.Clear();
        foreach (char step in Values.Path)
        {
            _path.Add(step switch
            {
                '1' => (-1, 1), '2' => (0, 1), '3' => (1, 1), '4' => (-1, 0), '6' => (1, 0), '7' => (-1, -1), '8' => (0, -1), '9' => (1, -1),
                _ => throw new InvalidDataException($"Phantoon's path has a step '{step}' that no way on a number pad stands for."),
            });
        }

        _clearedPlace = new Vector2I(Values.ClearedPlace.X, Values.ClearedPlace.Y);
        PhantoonDoorData door = Values.FightDoor;
        _doorHeldPatch = door.Held;
        (_doorCloses, _doorOpens) = (PatchSequence.From(door.Closes), PatchSequence.From(door.Opens));
        _rainPatterns.Clear();
        _rainPatterns.AddRange(Values.RainPatterns.Select(pattern => (pattern.PathPlace, pattern.X, pattern.Y)));
        if (_path.Count == 0 || _rainPatterns.Count != 8)
            throw new InvalidDataException("Phantoon must be given a path and eight rain patterns.");
        static (int From, int Digits) Field(DigitFieldData field) => (field.From, field.Digits);
        _appearSounds.Clear();
        _appearSounds.AddRange(Values.AppearSounds);
        _healthBands.Clear();
        _healthBands.AddRange(Values.HealthBands);
        if (_appearSounds.Count == 0 || _healthBands.Count == 0)
            throw new InvalidDataException("Phantoon must be given at least one sound of its appearing and one band of its health.");
        _scatteredDrops = DropTable.From(Values.ScatteredDrops);
        ScatterData scatter = Values.DropScatter;
        _dropCorner = new Vector2I(scatter.X, scatter.Y);
        _dropAcross = Field(scatter.Across);
        _dropDown = Field(scatter.Down);
        _powerOn.Clear();
        _powerOn.AddRange(Values.PowerOn.Select(Engine.Ui.ColourChange.From));
        if (_powerOn.Count == 0)
            throw new InvalidDataException("Phantoon must be given at least one step of the ship's power coming back.");
    }

    /// <summary>Which band of its health it is in, from nothing up: it changes colour as it is worn down.</summary>
    private int HealthBand
    {
        get
        {
            for (int band = 0; band < _healthBands.Count; band++)
            {
                if (Health.Current >= _healthBands[band])
                    return band;
            }

            return _healthBands.Count - 1;
        }
    }

    /// <summary>One of its pictures, in the colours of the health it has left.</summary>
    private string Coloured(string picture) =>
        picture.Replace("{health}", "_health_" + HealthBand.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step) => Coloured(step.Picture);

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        _wait = 120;
        Play("body");
        PlayPart("Eye", "eye_close");
        PlayPart("Mouth", "mouth_idle");
        PlayPart("Tentacles", "tentacles");
        ShowWhole(0);
        SetHurtAreas(eye: false, body: false, touch: false);
        (Centre.Enabled, _turningSolid) = (false, false);
    }

    /// <summary>The one pixel at its middle.</summary>
    private Collider Centre => GetNode<Collider>("Centre");

    /// <inheritdoc/>
    public override Engine.World.HitResult TakeHit(Hit hit, Collider part)
    {
        if (part != Centre)
            return base.TakeHit(hit, part);

        // A shot that meets the pixel at its middle is spent, leaving nothing, and nothing of it is hit; a super
        // missile shakes the room there as on any enemy. The Plasma Beam goes on through it unspent, and bombs and
        // their blasts never reach any of it.
        bool fliesOn = hit.Carries(new HitKind(HitKinds.Plasma)) || hit.Carries(new HitKind(HitKinds.Bomb))
            || hit.Carries(new HitKind(HitKinds.PowerBomb));
        return fliesOn ? Engine.World.HitResult.Ignored : Engine.World.HitResult.Dud;
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        Reaction reaction = base.ReactionTo(hit, part);
        // Bombs and their blasts never reach it.
        bool bomb = hit.Carries(new HitKind(HitKinds.Bomb)) || hit.Carries(new HitKind(HitKinds.PowerBomb));
        return bomb ? reaction with { DamageTimes = 0 } : reaction;
    }

    /// <summary>
    /// His hurt flash is the whole of him shown white, parts and all, for two updates of every four, and not his
    /// body brightened: the cartridge writes one set of colours for all of him.
    /// </summary>
    protected override bool ShowsHurtFlash => false;

    /// <summary>A hurt holds his behaviour off; how he is shown goes on.</summary>
    protected override void WhileHurt() => ShowWhole();

    /// <summary>
    /// Shows the whole of him as he now is. While his hurt flash shows he is white. His parts take the colours of
    /// the health he has left as his body does, on the update it changes. And he is seen through, his colours added
    /// to the room's, but for the two windows in which he is solid: his swoop, and his turn in a flame rain.
    /// </summary>
    private void ShowWhole()
    {
        Whole.ShowInOneColour(base.ShowsHurtFlash ? Colors.White : null);
        Whole.ShowAdded(_phase is not (Phase.Swooping or Phase.FadeInDuringRain or Phase.TrackDuringRain));
        foreach ((string part, TimelinePlayer player) in _parts)
            PartVisual(part)?.Show(player.Shown with { Picture = Coloured(player.Shown.Picture) });
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => AnswerShot(hit, DamageOf(base.ReactionTo(hit, part), hit));

    /// <summary>
    /// A shot that harms him not at all, as a shinespark's echo does, is answered as one that hurts is while he is
    /// hurt already, with no damage: the cartridge's answer to a shot runs whenever he is hurt as the shot meets him.
    /// </summary>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (IsHurt && hit.At is not null)
            AnswerShot(hit, 0);
    }

    /// <summary>His answer to a shot that meets him hurt, with the damage it did.</summary>
    private void AnswerShot(Hit hit, int damage)
    {
        Sound(Values.ShotCry);
        bool window = _phase is Phase.EyeTracks or Phase.TrackDuringRain;
        bool swooping = _phase == Phase.Swooping;
        if (!window && !swooping)
            return;
        if (damage >= Values.RoundDamage && hit.Carries(new HitKind(HitKinds.SuperMissile)))
        {
            CloseAfterDamage(Phase.FadeOutBeforeRage);
            return;
        }

        _roundDamage += damage;
        if (_roundDamage >= Values.RoundDamage)
        {
            if (swooping)
                _wait = 1;
            else
                CloseAfterDamage(Phase.FadeOutWhileSwooping);
            return;
        }

        if (!window)
            return;
        Random.Draw();
        if (!_swoopAfterWindow)
        {
            _swoopAfterWindow = true;
            _wait = Math.Min(_wait, 16);
        }
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        Sound(Values.ShotCry);
        _dying = true;
        _phase = _phase is Phase.Swooping or Phase.FadeOutWhileSwooping ? Phase.FatalSwoop : Phase.DyingFades;
        _pathBackward = false;
        ResumeFade();
        SetHurtAreas(eye: false, body: false, touch: false);
        return false;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        long clock = Room.Session.Clock.Updates;
        StepWave();
        ShowWhole();
        if (_turningSolid)
        {
            // Its eye opens to harm one update after it began to track Samus: until then only its middle is there.
            (Centre.Enabled, _turningSolid) = (false, false);
            SetHurtAreas(eye: true, body: false, touch: true);
        }

        switch (_phase)
        {
            case Phase.SpawnStartingFlames:
                if (!Ends())
                    break;
                // Eight flames, one every half second, an eighth of a turn apart.
                var first = (PhantoonFlame)Fire("starting_flame", FlameCentre, PixelVelocity.Zero);
                first.OrbitAtStart(this, _startingFlame * (Turns.PerTurn / 8));
                Sound(Values.FlameSound);
                _wait = 30;
                if (++_startingFlame < 8)
                    break;
                _roundDamage = 0;
                _phase = Phase.WaitBeforeStartingFlames;
                SetFightDoor(true);
                break;

            case Phase.WaitBeforeStartingFlames:
                if (Ends())
                {
                    _wait = 240;
                    _phase = Phase.StartingFlamesOrbit;
                }

                break;

            case Phase.StartingFlamesOrbit:
                if (!Ends())
                    break;
                _phase = Phase.FadeInAtStart;
                _wait = WaverUpdates + WaverSettlingUpdates;

                // Its body wavers as it comes: a wave at its widest from the first, set up on the next update.
                (_waveQuarters, _waveAsked) = (AppearingWaveQuarters, AppearingWaveLines);
                ResumeFade();
                if (FightMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(FightMusic);
                break;

            case Phase.FadeInAtStart:
                FadeIn(clock, Values.FadeSteps);

                // The wave keeps its width while it wavers, and then loses a quarter of a pixel an update: the update
                // that ends the wavering leaves it whole, and the last but one of the settling leaves none.
                _waveQuarters = Math.Clamp(_wait - 2, 0, AppearingWaveQuarters);
                if (Ends())
                {
                    _phase = Phase.PickFirstPattern;
                    _wait = 30;
                }

                break;

            case Phase.PickFirstPattern:
                if (!Ends())
                    break;
                _eyeClosedWait = EyeClosedWaits[(int)(clock / 2 % 4)];
                _phase = Phase.FigureEight;
                _pathStage = 0;
                if (Random.Draw().Part(0, 1) == 1)
                {
                    _pathSpeed = Pixels.Zero;
                    _pathBackward = true;
                    _pathPlace = _path.Count - 1;
                }
                else
                {
                    _pathSpeed = Pixels.FromWhole(1);
                    _pathBackward = false;
                    _pathPlace = 0;
                }

                break;

            case Phase.FigureEight:
                StepFigureEight();
                StepFlameBursts();
                if (--_eyeClosedWait > 0)
                    break;
                _phase = Phase.WaitingOnEye;
                PlayPart("Eye", "eye_open");
                _nextIsRain = false;
                for (int flame = 0; flame < 8; flame++)
                    ((PhantoonFlame)Fire("flame", FlameCentre, PixelVelocity.Zero)).Spiral(this, 224 - flame * (Turns.PerTurn / 8));
                Sound(Values.SpiralSound);
                break;

            case Phase.EyeTracks:
                if (Ends())
                {
                    _roundDamage = 0;
                    if (!_swoopAfterWindow)
                    {
                        _phase = Phase.WaitingOnEye;
                        SetHurtAreas(eye: false, body: false, touch: false);
                        PlayPart("Eye", "eye_close_and_pick");
                        _nextIsRain = true;
                        break;
                    }

                    _swoopAfterWindow = false;
                    _wait = 60;
                    _phase = Phase.BecomeSolidAndSwoop;
                }

                LookAtSamus();
                break;

            case Phase.BecomeSolidAndSwoop:
                LookAtSamus();
                BeginSwoop();
                ShowWhole(1);
                SetHurtAreas(eye: true, body: true, touch: true);
                break;

            case Phase.Swooping:
                LookAtSamus();
                Swoop(Target.Y.Whole - 48);
                if (!Ends())
                    break;
                _phase = Phase.FadeOutWhileSwooping;
                SetHurtAreas(eye: false, body: false, touch: false);
                PlayPart("Eye", "eye_close");
                ResumeFade();
                _roundDamage = 0;
                break;

            case Phase.FadeOutWhileSwooping:
                Swoop(Target.Y.Whole - 48);
                if (FadeOut(clock))
                {
                    _phase = Phase.HiddenWait;
                    _wait = 120;
                }

                break;

            case Phase.HiddenWait:
                if (Ends())
                    _phase = Phase.PickNextAppearance;
                break;

            case Phase.PickNextAppearance:
                bool right = Random.Draw().Part(0, 1) == 1;
                _pathPlace = right ? 136 : 399;
                // Only his whole pixels are set: the part of a pixel he had each way stays his.
                Position = new PixelPosition(Position.X.WithWhole(right ? 208 : 48), Position.Y.WithWhole(96));
                _pathBackward = false;
                _pathSpeed = Pixels.FromWhole(1);
                _nextIsRain = false;
                SecondRoundSettings(clock);
                _phase = Phase.FadeInBeforeFigureEight;
                ResumeFade();
                break;

            case Phase.FadeInBeforeFigureEight:
                if (FadeIn(clock, Values.FadeSteps))
                    _phase = Phase.FigureEight;
                break;

            case Phase.BecomeSolidAfterRain:
                ResumeFade();
                SetHurtAreas(eye: true, body: true, touch: false);
                PlayPart("Eye", "eyeball_centred");
                _phase = Phase.FadeInDuringRain;
                break;

            case Phase.FadeInDuringRain:
                if (!FadeIn(clock, RainFadeSteps))
                    break;
                SetHurtAreas(eye: true, body: true, touch: true);
                _phase = Phase.TrackDuringRain;
                _wait = 90;
                break;

            case Phase.TrackDuringRain:
                if (!Ends())
                    break;
                _roundDamage = 0;
                if (_swoopAfterWindow)
                {
                    _swoopAfterWindow = false;
                    _nextIsRain = true;
                    BeginSwoop();
                    break;
                }

                _phase = Phase.FadeOutDuringRain;
                ResumeFade();
                SetHurtAreas(eye: false, body: false, touch: false);
                PlayPart("Eye", "eye_close");
                break;

            case Phase.FadeOutDuringRain:
                if (FadeOut(clock))
                {
                    _phase = Phase.SpawnRain;
                    _wait = RainHidingWaits[Random.Draw().Part(0, 3)];
                }

                break;

            case Phase.SpawnRain:
                if (!Ends())
                    break;
                (int place, int x, int y) = _rainPatterns[Random.Draw().Part(0, 3)];
                _pathPlace = place;
                // Only his whole pixels are set, as where he next appears is: the part of a pixel he had stays his.
                Position = new PixelPosition(Position.X.WithWhole(x), Position.Y.WithWhole(y));
                _pathBackward = false;
                _phase = Phase.BecomeSolidAfterRain;
                Rain(x);
                break;

            case Phase.FadeOutBeforeFirstRain:
                FadeOut(clock);
                StepFigureEight();
                StepFlameBursts();
                if (--_eyeClosedWait > 0)
                    break;
                _swoopAfterWindow = false;
                _phase = Phase.BecomeSolidAfterRain;
                // The first rain hangs as if it were in the middle when it is in the left half of the room, and as if at
                // the right otherwise; it stays where its drifting has brought it.
                (_, int rainX, _) = _rainPatterns[Position.X.Whole < Screen / 2 ? 0 : 2];
                Rain(rainX);
                break;

            case Phase.FadeOutBeforeRage:
                if (FadeOut(clock))
                {
                    _phase = Phase.HiddenBeforeRage;
                    _wait = 120;
                }

                break;

            case Phase.HiddenBeforeRage:
                if (!Ends())
                    break;
                _phase = Phase.FadeInForRage;
                // Only his whole pixels are set: the part of a pixel he had stays his.
                Position = new PixelPosition(Position.X.WithWhole(Screen / 2), Position.Y.WithWhole(32));
                ResumeFade();
                break;

            case Phase.FadeInForRage:
                if (FadeIn(clock, Values.FadeSteps))
                {
                    _phase = Phase.Enraged;
                    _wait = 4;
                    ResumeFade();
                }

                break;

            case Phase.Enraged:
                if (!Ends())
                    break;
                // Waves of flame fan out from it, turning one way and then the other.
                bool odd = _rageWaves % 2 == 1;
                for (int flame = 0; flame < (odd ? 8 : 7); flame++)
                {
                    int angle = odd ? Turns.PerTurn / 2 + flame * 16 : 112 - flame * 16;
                    ((PhantoonFlame)Fire("flame", PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + 32), PixelVelocity.Zero)).Rage(this, angle, odd ? -2 : 2);
                }

                Sound(Values.RageSound);
                if (++_rageWaves < 8)
                {
                    _wait = 128;
                    break;
                }

                PlayPart("Eye", "eye_close");
                _rageWaves = 0;
                _phase = Phase.FadeOutAfterRage;
                break;

            case Phase.FadeOutAfterRage:
                if (FadeOut(clock))
                {
                    _phase = Phase.HiddenWait;
                    _wait = 120;
                }

                break;

            case Phase.FatalSwoop:
                LookAtSamus();
                Swoop(112);
                if (Position.X.Whole is >= 96 and < 160)
                    _phase = Phase.DyingFades;
                break;

            case Phase.DyingFades:
                bool done = _fadeCycles % 2 == 1 ? FadeIn(clock, Values.FadeSteps) : FadeOut(clock);
                if (!done)
                    break;
                ResumeFade();
                if (++_fadeCycles < 10)
                    break;
                ShowWhole(1);
                _phase = Phase.DyingExplosions;
                _wait = 15;
                break;

            case Phase.DyingExplosions:
                if (!Ends())
                    break;
                (int offsetX, int offsetY, bool big, int next) = DeathExplosions[_explosion];
                _wait = next;
                // Each explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while
                // it plays, and is not made with none free.
                string effect = big ? Values.BigExplosionEffect : Values.SmallExplosionEffect;
                if (effect.Length > 0)
                    Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), PixelPosition.FromWhole(Position.X.Whole + offsetX, Position.Y.Whole + offsetY), holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
                Sound(big ? Values.BigExplosionSound : Values.SmallExplosionSound);
                if (++_explosion < DeathExplosions.Length)
                    break;
                _explosion = 5;
                if (++_explosionPasses < 3)
                    break;
                _phase = Phase.BeginDissolve;
                break;

            case Phase.BeginDissolve:
                // An update of its own, as on the cartridge: its parts go, it cries out, and its body begins to break up.
                _dissolve = 1;
                _phase = Phase.Dissolving;

                // Its body wavers as it goes: a longer wave that starts flat and grows a pixel an update.
                (_waveQuarters, _waveAsked) = (0, DyingWaveLines);
                Whole.ShowInBlocks(_dissolve);

                // His eye goes; his mouth and tentacles stay, and are drawn out with his body until he is gone, as
                // the cartridge's body layer shows the whole of him.
                PartVisual("Eye")?.SetShown(false);
                Sound(Values.DyingCry);
                break;

            case Phase.Dissolving:
                _waveQuarters = Math.Min(_waveQuarters + DyingWaveGrowth, DyingWaveQuarters);

                // The blocks grow a size on each update the clock gives them, and on the one that finds them at their
                // largest its body begins to fade.
                if (clock % DissolveEvery != 0)
                    break;
                if (_dissolve < DissolveSizes)
                {
                    // Its body is shown in blocks of the size it has reached.
                    _dissolve++;
                    Whole.ShowInBlocks(_dissolve);
                    break;
                }

                _phase = Phase.DyingFadeOut;
                ResumeFade();
                break;

            case Phase.DyingFadeOut:
                _waveQuarters = Math.Min(_waveQuarters + DyingWaveGrowth, DyingWaveQuarters);
                if (FadeOut(clock))
                    _phase = Phase.AlmostDead;
                break;

            case Phase.AlmostDead:
                // An update of its own, on which what is left of it is cleared away and the wait for the power begins.
                // His body is put out of the way as the cartridge puts it, its parts of a pixel kept.
                Position = new PixelPosition(Position.X.WithWhole(_clearedPlace.X), Position.Y.WithWhole(_clearedPlace.Y));
                (_waving, _waveAsked) = (false, null);
                Whole.ShiftRows(null);
                Whole.ShowInBlocks(1);
                _phase = Phase.Dead;
                _wait = PowerWaitUpdates;
                _powerStep = 0;
                break;

            case Phase.Dead:
                // The wait runs out on its last update, which is the first the power may take a step on. The power
                // comes back over the room a step on each update the clock gives it: the first moves nothing, each
                // of the next an equal part of the way, the last is shown once more, and on the step after that the
                // room keeps its powered colours and everything else of its going is done.
                if (_wait > 0 && --_wait > 0)
                    break;
                if (clock % PowerStepEvery != 0)
                    break;
                if (_powerStep <= _powerOn.Count + 1)
                {
                    int part = Math.Min(_powerStep, _powerOn.Count);
                    if (part > 0)
                        Room.Recolour(PowerSource, _powerOn[part - 1]);
                    _powerStep++;
                    break;
                }

                for (int drop = 0; drop < Values.DeathDrops; drop++)
                {
                    RandomDraw draw = Random.Draw();
                    Drop(_scatteredDrops, PixelPosition.FromWhole(
                        _dropCorner.X + draw.Part(_dropAcross.From, _dropAcross.Digits), _dropCorner.Y + draw.Part(_dropDown.From, _dropDown.Digits)));
                }

                if (VictoryMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(VictoryMusic);
                SetFightDoor(false);
                Die();
                return;
        }

        StepParts();
    }

    /// <summary>Counts its wait down by one update, and returns whether that ended it.</summary>
    private bool Ends()
    {
        if (_wait <= 0)
            return false;
        return --_wait == 0;
    }

    /// <summary>
    /// Draws the room's door for the fight and puts its cap out of sight, or draws the door as it was and shows the
    /// cap again. The door changes as the room's objects take their turn on this update, not in his own: until then,
    /// through Samus's move and the enemies' shots, the top block of its column is solid and the rest is as it was.
    /// </summary>
    private void SetFightDoor(bool walled)
    {
        bool stands = Room.Terrain.IsPatchApplied(FightDoorPatch);
        if (walled && !stands && !Room.Terrain.IsPatchApplied(_doorHeldPatch))
        {
            Room.Terrain.ApplyPatch(_doorHeldPatch);
            Room.Play(_doorCloses!.FromStart());
        }
        else if (!walled && stands)
        {
            Room.Play(_doorOpens!.FromStart());
        }

        foreach (NodePath path in HiddenInFight)
        {
            (GetNode(path) as CanvasItem
                ?? throw new InvalidOperationException($"Phantoon \"{Name}\" is to hide \"{path}\" while it fights, which is nothing that is drawn."))
                .Visible = !walled;
        }
    }

    /// <summary>Shuts its eye after it has taken enough, and sends it off by the given way out.</summary>
    private void CloseAfterDamage(Phase wayOut)
    {
        _phase = wayOut;
        _swoopAfterWindow = false;
        _roundDamage = 0;
        SetHurtAreas(eye: false, body: false, touch: false);
        PlayPart("Eye", "eye_close");
        ResumeFade();
    }

    /// <summary>
    /// Begins to track Samus, for a time picked by chance. Its eye opens to harm on its next turn; on the update
    /// between, as on the cartridge, the one pixel at its middle is all of it a shot can meet.
    /// </summary>
    private void BeginTracking()
    {
        _swoopAfterWindow = false;
        (Centre.Enabled, _turningSolid) = (true, true);
        _wait = VulnerableWindows[Random.Draw().Part(0, 3)];
        _phase = Phase.EyeTracks;
        PlayPart("Eye", "eyeball_centred");
    }

    /// <summary>Sets up its next round: how long its eye stays shut, and which way round its figure of eight goes.</summary>
    private void SecondRoundSettings(long clock)
    {
        _wait = 60;
        _eyeClosedWait = EyeClosedWaits[Random.Draw().Part(0, 3)];
        _pathStage = 0;
        if (clock % 2 == 1)
        {
            if (!_pathBackward)
                _pathPlace = (_pathPlace + _path.Count - 1) % _path.Count;
            _pathSpeed = Pixels.Zero;
            _pathBackward = true;
        }
        else
        {
            if (_pathBackward)
                _pathPlace = (_pathPlace + 1) % _path.Count;
            _pathSpeed = Pixels.FromWhole(1);
            _pathBackward = false;
        }
    }

    /// <summary>Moves it one update along its figure of eight: easing in, surging, and settling, over and over.</summary>
    private void StepFigureEight()
    {
        Pixels slow = Pixels.FromWhole(3).Share(1, 128), fast = Pixels.FromWhole(1).Share(1, 16);
        int sign = _pathBackward ? -1 : 1;
        if (_pathStage == 0)
        {
            _pathSpeed += slow * sign;
            if (_pathSpeed.Whole * sign >= 2)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? 0 : 1);
                _pathStage = 1;
            }
        }
        else if (_pathStage == 1)
        {
            _pathSpeed += fast * sign;
            if (_pathSpeed.Whole * sign >= 7)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? -6 : 7);
                _pathStage = 2;
            }
        }
        else
        {
            _pathSpeed -= fast * sign;
            if (_pathBackward ? _pathSpeed.Whole >= 0 : _pathSpeed.Whole <= 0)
            {
                _pathSpeed = Pixels.FromWhole(_pathBackward ? 0 : 1);
                _pathStage = 0;
            }
        }

        // Only whole places are taken, and only along the way it is going.
        for (int step = _pathBackward ? -_pathSpeed.Whole : _pathSpeed.Whole; step > 0; step--)
        {
            (int x, int y) = _path[_pathPlace];
            if (_pathBackward)
            {
                Position -= PixelOffset.FromWhole(x, y);
                _pathPlace = (_pathPlace + _path.Count - 1) % _path.Count;
            }
            else
            {
                Position += PixelOffset.FromWhole(x, y);
                _pathPlace = (_pathPlace + 1) % _path.Count;
            }
        }
    }

    /// <summary>Moves on the bursts of flames it drops as it drifts: a burst picked by chance, then a long pause.</summary>
    private void StepFlameBursts()
    {
        if (--_burstWait > 0)
            return;
        if (_burstAt >= 0 && _burstAt < _burst.Length)
        {
            _burstAt++;
            _burstWait = _burstAt < _burst.Length ? _burst[_burstAt] : 180;

            // Its mouth opens afresh for each flame of the burst: the cartridge starts the mouth's list over each
            // time, and it is the list's end that lets the flame fall.
            PlayPart("Mouth", "mouth_spawn_flame", anew: true);
            return;
        }

        _burst = FlameBursts[Random.Draw().Part(0, 2)];
        _burstAt = 0;
        _burstWait = _burst[0];
    }

    /// <summary>Lets eight flames hang in a row across the room, to fall one after another, for it at <paramref name="across"/>.</summary>
    private void Rain(int across)
    {
        // The row starts one column on from the column it is over, and wraps round.
        int column = (across - 48) / 20 + 1;
        for (int flame = 0; flame < 8; flame++)
        {
            int x = 48 + 20 * ((column + flame) % 9);
            ((PhantoonFlame)Fire("flame", PixelPosition.FromWhole(x, 40), PixelVelocity.Zero)).Rain(8 * (flame + 1));
        }
    }

    /// <summary>Starts a swoop.</summary>
    private void BeginSwoop()
    {
        Velocity = new PixelVelocity(Pixels.FromWhole(4), Pixels.FromWhole(4));
        _swoopTargetX = 0;
        _swoopTargetReturning = false;
        _phase = Phase.Swooping;
        _wait = 360;
    }

    /// <summary>Moves it one update of a swoop: pulled back and forth across the room after a spot that sweeps it, and toward a height.</summary>
    private void Swoop(int targetY)
    {
        if (_swoopTargetReturning)
        {
            _swoopTargetX -= 2;
            if (_swoopTargetX == 0)
                _swoopTargetReturning = false;
        }
        else
        {
            _swoopTargetX += 2;
            if (_swoopTargetX >= 256)
                _swoopTargetReturning = true;
        }

        Pixels across = Velocity.X, down = Velocity.Y;
        if (_swoopTargetX < Position.X.Whole)
        {
            if (across >= Pixels.FromNumber(-2047.0 / 256))
                across -= Pixels.FromNumber(0.125);
        }
        else if (across < Pixels.FromWhole(8))
        {
            across += Pixels.FromNumber(0.125);
        }

        if (targetY < Position.Y.Whole)
        {
            if (down >= Pixels.FromNumber(-1535.0 / 256))
                down -= Pixels.FromNumber(0.25);
        }
        else if (down < Pixels.FromWhole(6))
        {
            down += Pixels.FromNumber(0.25);
        }

        Velocity = new PixelVelocity(across, down);
        Position += new PixelOffset(across, down);
        Position = new PixelPosition(
            Position.X.Whole < -64 ? Position.X.WithWhole(-64) : Position.X.Whole >= 448 ? Position.X.WithWhole(448) : Position.X,
            Position.Y.Whole < 64 ? Position.Y.WithWhole(64) : Position.Y.Whole >= 216 ? Position.Y.WithWhole(216) : Position.Y);
    }

    /// <summary>Turns its eye to Samus: straight across or up and down when she is nearly level or nearly above, and slantwise otherwise.</summary>
    private void LookAtSamus()
    {
        PixelOffset to = Target - Position;
        int across = to.X.Whole, down = to.Y.Whole;
        string way = Math.Abs(down) < 32 ? (across < 0 ? "left" : "right")
            : Math.Abs(across) < 32 ? (down < 0 ? "up" : "down")
            : $"{(down < 0 ? "up" : "down")}_{(across < 0 ? "left" : "right")}";
        PlayPart("Eye", $"eye_looking_{way}");
    }

    /// <summary>
    /// Lets the fade run again. Its count is not started over: as on the cartridge, his fades share one count that
    /// only a fade running to its end starts over, so a fade broken off leaves the next to go on from where it stopped.
    /// </summary>
    private void ResumeFade() => _fadeDone = false;

    /// <summary>Takes a step of fading in over <paramref name="steps"/> on the updates it fades on, and returns whether the fade is over.</summary>
    private bool FadeIn(long clock, int steps) => Fade(clock, steps, appearing: true);

    /// <summary>Takes a step of fading out on the updates it fades on, and returns whether the fade is over.</summary>
    private bool FadeOut(long clock) => Fade(clock, Values.FadeSteps, appearing: false);

    /// <summary>
    /// Takes a step of a fade. A fade's count runs from nothing to one past its length, the first step moving nothing
    /// and the last reaching its end, and the step after finishes it and starts the count over. A fade that goes on
    /// from a count left by one broken off starts from how solid he is and gets there over the steps it has left.
    /// </summary>
    private bool Fade(long clock, int steps, bool appearing)
    {
        if (_fadeDone)
            return true;
        if (clock % 2 != 0)
            return false;
        if (_fade > steps + 1)
        {
            // He is left as the fade he was showing ran to, which a fade begun past its end never showed.
            if (_shownFade is { } ended)
                SetVisible(ended.Appearing ? 1 : 0);
            (_fade, _fadeDone, _shownFade) = (0, true, null);
            return true;
        }

        // A fade the other way starts from how solid he is; one the same way goes on as it was.
        if (_shownFade is not { } running || running.Appearing != appearing)
            _shownFade = running = (appearing, _alpha, _fade, steps);
        int first = Math.Max(running.StartedAt, 1), parts = running.Steps - first + 1;
        float share = parts < 1 ? (_fade > running.Steps ? 1 : 0) : (float)Math.Clamp(_fade - first + 1, 0, parts) / parts;
        SetVisible(running.From + ((appearing ? 1 : 0) - running.From) * share);
        _fade++;
        return false;
    }

    /// <summary>Shows him as solid as <paramref name="alpha"/> at once; a fade after it starts from there.</summary>
    private void ShowWhole(float alpha)
    {
        _shownFade = null;
        SetVisible(alpha);
    }

    /// <summary>The group its visuals are drawn in as one picture.</summary>
    private const string PartsGroup = "Parts";

    /// <summary>The visual of the part named <paramref name="part"/>, if its scene has one.</summary>
    private ActorVisual? PartVisual(string part) => GetNodeOrNull<ActorVisual>($"{PartsGroup}/{part}");

    /// <summary>
    /// Shows it as solid as <paramref name="alpha"/>, parts and all: the opacity is of the whole picture its parts
    /// make together, so its eye covers its body where it lies over it, as on the cartridge.
    /// </summary>
    private void SetVisible(float alpha)
    {
        _alpha = Math.Clamp(alpha, 0f, 1f);
        Whole.SelfModulate = new Color(1, 1, 1, _alpha);
    }

    /// <summary>Says which of it shots can land on, and whether its touch hurts.</summary>
    private void SetHurtAreas(bool eye, bool body, bool touch)
    {
        foreach (Collider collider in Engine.World.EntityNode.CollidersOf(this))
        {
            if (collider == Centre)
                continue;

            // Each part of it is there to be shot when that part is, and hurts by touch only when its touch does.
            bool there = collider.Name.ToString().StartsWith("Eye", StringComparison.Ordinal) ? eye : body;
            collider.Enabled = there && !_dying && (collider.Role != ColliderRole.Hitbox || touch);
        }
    }

    /// <summary>Starts one of its parts on a timeline, unless it is already playing it and is not to start it <paramref name="anew"/>.</summary>
    private void PlayPart(string part, string timeline, bool anew = false)
    {
        FrameTimeline wanted = Timelines.Get(timeline);
        if (anew || !_parts.TryGetValue(part, out TimelinePlayer? player) || player.Timeline != wanted)
            _parts[part] = new TimelinePlayer(wanted);
    }

    /// <summary>Moves its parts' timelines on, and acts on their cues.</summary>
    private void StepParts()
    {
        foreach ((string part, TimelinePlayer player) in _parts.ToList())
        {
            foreach (string cue in player.Step())
            {
                switch (cue)
                {
                    case "begin_tracking":
                        BeginTracking();
                        break;
                    case "pick_pattern":
                        SecondRoundSettings(Room.Session.Clock.Updates);
                        _phase = _nextIsRain ? Phase.FadeOutBeforeFirstRain : Phase.FigureEight;
                        if (_nextIsRain)
                            ResumeFade();
                        break;
                    case "flame":
                        // A flame with no place free in the room is not made, and does not fall; it is heard all the same.
                        var falling = (PhantoonFlame)Fire("flame", PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole + 32), PixelVelocity.Zero);
                        if (falling.GetParent() == Room)
                            falling.Fall();
                        Sound(Values.FlameSound);
                        break;
                    case "appear_sound":
                        Sound(_appearSounds[_appearances++ % _appearSounds.Count]);
                        break;
                    default:
                        throw new InvalidOperationException($"Phantoon's part \"{part}\" gives the cue \"{cue}\", which it does not know.");
                }
            }

            TimelineStep step = player.Shown;
            PartVisual(part)?.Show(step with { Picture = Coloured(step.Picture) });
        }
    }
}
