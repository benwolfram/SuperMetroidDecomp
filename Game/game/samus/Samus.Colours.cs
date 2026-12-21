using Engine.Configuration;
using Game.Settings;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// What colours her. Once an update, after she has moved and just before she is shown, each of her glows moves on
/// while what makes it glow holds, and the colouring her suit shows is chosen from what she is doing: the first that
/// holds of her suit's glow as she appears where a saved game is taken up, a drained Samus's glow in the hyper beam's colours, the flash of whatever drains her, a hurt's flash, the shine's glow, the screw attack's glow, the speed
/// booster's, a shot's glow and a full charge's pulse; with none, the colours of the suit she wears. Nothing sets her
/// suit's colouring anywhere else while she is played. A hurt's flash is read from the hurt's own count.
/// </summary>
public partial class Samus
{
    /// <summary>The data file her colourings and glows are read from, within the assets tree.</summary>
    [Export]
    public string ColoursFile { get; set; } = "samus/colours.json";

    private SamusColours? _colours;

    /// <summary>Her colours.</summary>
    public SamusColours Colours => _colours ?? throw new InvalidOperationException("Samus's colours are read as she is made ready.");

    /// <summary>Her energy when it was last looked at for a loss, after she was shown.</summary>
    private int _energyAtLastCheck;

    /// <summary>How many more updates the shinespark's glow lasts.</summary>
    private Countdown _sparkGlow = Countdown.Over;

    /// <summary>
    /// Whether the spark's glow is hers to show and count down: from a windup's beginning until the glow runs out.
    /// A spark that keeps its glow going after that counts nothing, as the cartridge counts the glow only while its
    /// colouring is hers and takes that colouring up only as a windup begins: one launched from a windup left
    /// standing longer than its glow lasts goes on setting the glow's time, and what its crash leaves of it stands.
    /// </summary>
    private bool _sparkGlowCounts;

    /// <summary>
    /// Whether something of a spark's glow stands uncounted. It is not seen, and it reads as a shine held for as
    /// long as it stands (<see cref="ReadsAsHoldingShine"/>): until a windup or a shine stored takes its place.
    /// </summary>
    private bool SparkGlowStands => _sparkGlow.IsRunning && !_sparkGlowCounts;

    /// <summary>Where the shine's glow stands in its colourings; the stored shine's and the shinespark's each start it over.</summary>
    private int _shineGlowPlace;

    /// <summary>
    /// Where the screw attack's glow and the speed booster's stand in their colourings: one place for both, as the
    /// cartridge keeps one ($0ACE). A spin or a wall jump whose glow has not begun starts it over; the speed booster's
    /// goes on from wherever it finds it, and her momentum's beginning starts it over.
    /// </summary>
    private int _cyclePlace;

    /// <summary>The updates the speed booster's glow holds its colouring yet, its first moving on at once ($0ACC).</summary>
    private int _speedGlowLeft = 1;

    /// <summary>
    /// The colouring the screw attack's glow or the speed booster's last put on her, which her body glows with while
    /// her colours stay as they are.
    /// </summary>
    private string? _cycleLoaded;

    /// <summary>Her pose as her colours were last handled, her state and the way she faced; none before the first.</summary>
    private (Type, Facing)? _pose;

    /// <summary>Whether that pose was one of a spin or a wall jump.</summary>
    private bool _poseScrews;

    /// <summary>Whether a glow other than the screw attack's and the speed booster's handled her colours last update, and whether it was the shine's.</summary>
    private bool _handledApart, _handledByShine;

    /// <summary>Where the pulse of a full charge stands in its colourings; it starts over whenever she is not fully charged.</summary>
    private int _chargePulsePlace;

    /// <summary>The glow a charged shot or a hyper shot started, until it has shown its last colouring; none otherwise.</summary>
    private SamusGlowPlay? _shotGlow;

    /// <summary>Whether the shot's glow is the hyper beam's rainbow, which shines and lights what is about her (#4280).</summary>
    private bool _shotGlowIsRainbow;

    /// <summary>The hyper beam's colour cycle, played while she has the hyper beam switched on; none otherwise.</summary>
    private SamusGlowPlay? _hyperBeamCycle;

    /// <summary>The glow of her suit coming to its colours as she appears where a saved game is taken up, until it has shown its last colouring; none otherwise.</summary>
    private SamusGlowPlay? _appearanceGlow;

    /// <summary>Whether something that drains her has hold of her, and whether its flash shows its bright colouring this update.</summary>
    private bool _drainFlashing, _drainFlashBright;

    /// <summary>Whether the charge's sound is to be asked for again at the next look after she is shown.</summary>
    private bool _chargingSoundArmed;

    /// <summary>
    /// The suit she is seen in, whose colours she shows: the gravity suit's before the varia suit's, and the power
    /// suit's with neither on. A suit just collected is not seen until the light that puts it on shows it
    /// (<see cref="ShowSuitPutOn"/>); what it does for her is hers from the item's touch all the same.
    /// </summary>
    public string SuitWorn =>
        Inventory.Can(Abilities.GravityLook) && _suitUnseen != Equipment.GravitySuit ? "gravity"
        : Inventory.Can(Abilities.VariaLook) && _suitUnseen != Equipment.VariaSuit ? "varia"
        : "power";

    /// <summary>
    /// Shows the colouring of the suit she is seen in on <paramref name="picture"/>, a picture of her that is not her, as
    /// the pause screen's wireframe is (#4805): the colours it gives that picture's place, none if it gives none.
    /// </summary>
    public void ShowSuitColoursOn(Engine.Ui.IRecoloured picture) => Colours.ShowColouringOn(Colours.SuitOf(SuitWorn), picture);

    /// <summary>
    /// Whether a scene is showing her, played from a recording, and she is not being played: the opening's flashbacks
    /// do. Her hurt is not heard then. What such a scene looks like is the scene's own affair, not hers.
    /// </summary>
    public bool IsShownByScene { get; set; }

    /// <summary>The beams whose colours her pictures draw on, in the order their colourings are named for them.</summary>
    private static readonly (string Equipment, string Ability, string Name)[] ColouredBeams =
        [
            (Equipment.Spazer, Abilities.SpazerShots, "spazer"), (Equipment.PlasmaBeam, Abilities.PlasmaShots, "plasma"),
            (Equipment.IceBeam, Abilities.IceShots, "ice"), (Equipment.WaveBeam, Abilities.WaveShots, "wave"),
        ];

    /// <summary>How many of those beams she owned when last looked at, to tell one newly hers.</summary>
    private int _beamsOwned;

    /// <summary>How many of those beams she owns.</summary>
    private int BeamsOwned => ColouredBeams.Count(beam => Inventory.Owns(beam.Equipment));

    /// <summary>The glows of a crystal flash, each counting its own colourings, while one colours her.</summary>
    private SamusGlowPlay? _flashBody, _flashBubble;

    /// <summary>
    /// Shows the colours of the beams she has switched on, in place of whatever coloured her beams and of whatever
    /// was laid over them: as she is made ready, as a beam becomes hers, as a pause ends and as a crystal flash's
    /// colouring ends.
    /// </summary>
    public void ShowBeamColours()
    {
        Colours.ShowBeams(Colours.BeamsOf(BeamsSwitchedOn));
    }

    /// <summary>
    /// The name of the beams she has switched on, as her colourings and the folders of her shots' pictures are named
    /// for them: the beams' names in their own order, or "power" with none.
    /// </summary>
    public string BeamsSwitchedOn
    {
        get
        {
            string[] on = [.. ColouredBeams.Where(beam => Inventory.Can(beam.Ability)).Select(beam => beam.Name)];
            return on.Length == 0 ? "power" : string.Join('_', on);
        }
    }

    /// <summary>
    /// A crystal flash's colouring, laid over her beams' colours, which her pictures draw on while it lasts: the
    /// bubble's colourings turn and the body's pulse, each on its own count, the bubble's laid first on an update
    /// that reaches both. On the update the flash is done the colours of the beams she has switched on show again.
    /// </summary>
    private void StepCrystalFlashColouring()
    {
        if (_crystalFlashColouring == CrystalFlashColouring.Showing)
        {
            if (_flashBubble?.Step() is { } bubble)
                Colours.LayOverBeams(bubble);
            if (_flashBody?.Step() is { } body)
                Colours.LayOverBeams(body);
        }
        else if (_crystalFlashColouring == CrystalFlashColouring.EndingNext)
        {
            ShowBeamColours();
            (_flashBody, _flashBubble) = (null, null);
        }
    }

    /// <summary>
    /// The hyper beam's colours, laid over her beams' colours and so over her shots', from the update after she has
    /// it on: each colouring of its cycle in turn, round and round, as the cartridge's colour effect started by the gift
    /// of the hyper beam plays from then on.
    /// </summary>
    private void StepHyperBeamColouring()
    {
        if (!Inventory.Can(Abilities.HyperShots))
        {
            _hyperBeamCycle = null;
            return;
        }

        _hyperBeamCycle ??= new SamusGlowPlay(Colours.Glow("hyper_beam_cycle"));
        if (_hyperBeamCycle.Step() is { } shade)
            Colours.LayOverBeams(shade);
    }

    /// <summary>Reads her colours and shows the suit she wears. Called as she is made ready.</summary>
    private void ReadColours()
    {
        ShowColoursRead();
        _beamsOwned = BeamsOwned;
        _energyAtLastCheck = Inventory.Amount(Amounts.Energy);
    }

    /// <summary>Reads her colours from her room's library and shows the suit she wears and her beams' colours.</summary>
    private void ShowColoursRead()
    {
        _colours = SamusColours.Read(Room.Content, ColoursFile);
        Colours.ShowSuit(Colours.SuitOf(SuitWorn));
        ShowBeamColours();
    }

    /// <summary>
    /// Takes up the sprite laid over the assets as it is chosen (#4757): her colours read again and her pictures loaded
    /// again, from it or, with none, from the assets.
    /// </summary>
    public void TakeUpSprite()
    {
        ShowColoursRead();
        Visual?.Bind(Room.Content);
    }

    /// <summary>A shinespark's windup begins: its glow colours her for the windup's length.</summary>
    public void BeginSparkColouring()
    {
        _shineGlowPlace = 0;
        _sparkGlow = Countdown.Of(Values.SparkWindupGlowUpdates);
        _sparkGlowCounts = true;
    }

    /// <summary>A shinespark flying or crashing keeps its glow going for <paramref name="updates"/> more updates.</summary>
    public void KeepSparkGlow(int updates) => _sparkGlow = Countdown.Of(updates);

    /// <summary>
    /// A shot of hers starts a glow of her suit: a charged shot's flash, or a hyper shot's rainbow
    /// (<paramref name="rainbow"/>). It takes the place of one still playing.
    /// </summary>
    private void BeginShotGlow(string glow, bool rainbow) => (_shotGlow, _shotGlowIsRainbow) = (new SamusGlowPlay(Colours.Glow(glow)), rainbow);

    /// <summary>
    /// Has her appear where a saved game is taken up (<see cref="AppearingState"/>): she faces out of the screen in
    /// no one's hands but the appearance's, and her suit comes to its colours through the glow of the suit she wears,
    /// which plays from her next update.
    /// </summary>
    public void Appear()
    {
        ChangeState(new AppearingState());
        _appearanceGlow = new SamusGlowPlay(Colours.Glow($"loading_{SuitWorn}"));
    }

    /// <summary>
    /// An elevator's ride setting off ends a charged or hyper shot's glow of her suit where it stands, and starts a full
    /// charge's pulse over, as the cartridge's does.
    /// </summary>
    public void EndShotGlow() => (_shotGlow, _chargePulsePlace) = (null, 0);

    /// <summary>The grapple beam's firing, like a beam shot, and the gift of the hyper beam take back the asking again of a charge's sound.</summary>
    public void ForgetChargingSoundResume() => _chargingSoundArmed = false;

    /// <summary>Something that drains her takes hold of her, or lets her go: while it holds her she flashes, bright on one update and in her suit's colours on the next.</summary>
    public void SetDrainFlash(bool held) => (_drainFlashing, _drainFlashBright) = (held, false);

    /// <summary>
    /// Moves her glows on and shows the colouring her suit takes this update, given the count a hurt stood at as it
    /// was counted on (none with no hurt), as the cartridge's handling of her colours does ($91:D6F7). While a suit is
    /// being put on she shows that suit's colours and nothing glows.
    /// </summary>
    /// <remarks>
    /// Its order is the cartridge's: a shot's glow or a full charge's pulse is put on her first; then the glow that
    /// handles her colours, the shine's or the screw attack's and the speed booster's (<see cref="HandledGlowShade"/>),
    /// puts its own over it, puts her suit's over it, or keeps what is there; then a hurt's or a drain's flash goes
    /// over all of it. The update a shot's glow ends puts her suit's on her and holds the glows where they are. With
    /// none of it she shows her suit's, the colours the cartridge's other ways back to it put on her.
    /// </remarks>
    private void StepColours(int hurtCount)
    {
        StepHyperBeamColouring();
        string suit = Colours.SuitOf(SuitWorn);
        // A station's hold, an elevator's ride and a suit's pickup load her suit's colours as they take her ($90:F1AA,
        // $91:E3F6, $90:F310): what quicksand left on her goes.
        if (State is UsingStationState or RidingElevatorState or CollectingSuitState)
            _boostColoursLeft = false;
        if (State is CollectingSuitState)
        {
            Colours.ShowSuit(suit);
            (BodyGlowShade, BodyShines) = (null, false);
            return;
        }

        string? appearing = EndingGlowShade(ref _appearanceGlow);
        string? drained = State is DrainedState { Glows: true } glowing ? DrainedGlowShade(glowing.GlowStep) : null;
        string? hurt = HurtFlashShade(hurtCount, suit);
        string? drain = DrainFlashShade(suit);
        // A change of pose out of a spin or a wall jump with the screw attack on puts her suit's colours back ($91:F433).
        string kept = LeavesScrewPose() ? suit : Colours.Suit;
        string? loaded = null, shot = null, pulse = null, shine = null, screw = null, speed = null;
        bool holds = false;
        // The hyper beam's colours a drained Samus glows with take the place of all of it ($0A48's top bit).
        if (drained is null)
        {
            bool shotGlowing = _shotGlow is not null;
            shot = EndingGlowShade(ref _shotGlow);
            pulse = shotGlowing ? null : ChargePulseShade();
            // The update a shot's glow ends the cartridge loads her suit's and skips the handled glow ($91:D743).
            loaded = shotGlowing && shot is null ? suit : HandledGlowShade(suit, out holds, out shine, out screw, out speed);
        }

        string shown = appearing ?? drained ?? drain ?? hurt ?? loaded ?? shot ?? pulse ?? (holds ? kept : suit);
        Colours.ShowSuit(shown);
        // Anything else that colours her ends what quicksand left on her.
        _boostColoursLeft &= appearing is null && drained is null && drain is null && hurt is null && loaded is null && shot is null && pulse is null && !IsBoosting;
        bool pseudoScrew = pulse is not null && Power(HitKinds.ChargedSpin) is { IsActive: true };
        StepCrystalFlashColouring();
        // The screw attack's energy shines as the shinespark's does, and lights what is about her.
        bool screwing = screw is not null && shown == screw;
        // The hyper beam's rainbow, as the baby's energy fills her and as a hyper shot leaves her (#4280), shines too, each
        // of its colours as it cycles, and lights what is about her.
        bool rainbow = (drained is not null && shown == drained) || (_shotGlowIsRainbow && shot is not null && shown == shot);
        // A stored shine's flash shines on the updates it colours her, lighting nothing (#4271).
        bool storedFlash = shine is not null && shown == shine && State is not ShinesparkState && Colours.Tint(shine) is not null;
        // A full charge's white flash shines and lights what is about her on the updates it colours her (#4397).
        bool chargeFlash = pulse is not null && shown == pulse && !pseudoScrew && Colours.Tint(pulse) is not null;
        BodyShines = State is ShinesparkState or CrystalFlashState || screwing || rainbow || storedFlash || chargeFlash;
        BodyGlowShade = State is CrystalFlashState ? _flashBubble?.Shown ?? _flashBody?.Shown
            : rainbow || (speed is not null && shown == speed) || (holds && shown == kept && kept == _cycleLoaded) || (pulse is not null && shown == pulse) || (shine is not null && shown == shine && State is ShinesparkState) || screwing ? shown
            : null;
    }

    /// <summary>
    /// Whether her pose changed since the last update out of one of a spin or a wall jump, with the screw attack on:
    /// her pose is her state and the way she faces.
    /// </summary>
    private bool LeavesScrewPose()
    {
        (Type, Facing) pose = (State.GetType(), Facing);
        bool leaves = _pose is { } before && before != pose && _poseScrews && Inventory.Can(Abilities.ScrewAttack);
        (_pose, _poseScrews) = (pose, State is SpinJumpingState or WallJumpingState);
        return leaves;
    }

    /// <summary>
    /// Puts her suit's colours on her at once, as the cartridge's loading of them does ($91:DEBA): play resuming after a
    /// pause, and a change of what she has selected that drops her charge. What glowed on her is gone, and a glow that
    /// keeps her colours as they are keeps the suit's.
    /// </summary>
    private void ShowSuitColours()
    {
        Colours.ShowSuit(Colours.SuitOf(SuitWorn));
        _boostColoursLeft = false;
    }

    /// <summary>
    /// Whether quicksand ended her boost and nothing has loaded her suit's colours since: with no boost the cartridge's
    /// handler keeps her colours as they are ($91:D9B2), so she shows the boost's until something puts others on her.
    /// </summary>
    private bool _boostColoursLeft;

    /// <summary>
    /// The colouring a drained Samus shows while she glows: the hyper beam's colourings, one for each step of her
    /// glow, round and round. How long each is held is the drained state's to say.
    /// </summary>
    private string DrainedGlowShade(int step)
    {
        IReadOnlyList<SamusGlowStep> steps = Colours.Glow("hyper_beam_rainbow").Steps;
        return steps[step % steps.Count].Shade;
    }

    /// <summary>
    /// A full charge's pulse: with her grapple beam put away, the next colouring of the pulse on every update, in
    /// the suit she wears, the charged spin's own while her body is that weapon. Short of a full charge, or with the
    /// grapple out, it starts over and shows nothing.
    /// </summary>
    private string? ChargePulseShade()
    {
        if (Grapple is { IsOut: true } || !ChargeReaches(Values.ChargePulseUpdates))
        {
            _chargePulsePlace = 0;
            return null;
        }

        string pulse = Power(HitKinds.ChargedSpin) is { IsActive: true } ? "pseudo_screw_pulse" : "charged_beam_pulse";
        return Colours.Glow($"{pulse}_{SuitWorn}").Next(ref _chargePulsePlace);
    }

    /// <summary>
    /// A glow that plays once through, a shot's or her appearance's: each of its colourings for its updates, and
    /// nothing once it has shown its last, when it is let go.
    /// </summary>
    private static string? EndingGlowShade(ref SamusGlowPlay? played)
    {
        if (played is not { } glow)
            return null;
        glow.Step();
        if (!glow.HasEnded)
            return glow.Shown;
        played = null;
        return null;
    }

    /// <summary>
    /// The glow that handles her colours this update, as the cartridge's does ($91:D6F7): the shine's while it lasts,
    /// and otherwise the screw attack's and the speed booster's ($91:D9B2). Returns what it puts on her, her suit's
    /// colours among them, or none; <paramref name="holds"/> says it keeps her colours as they are, whatever was put on
    /// her this update or what she showed last.
    /// </summary>
    /// <remarks>
    /// The shine's glow, a crystal flash and the X-ray scope handle her colours in its place while they last, and as
    /// each ends it starts the place the screw attack's glow and the speed booster's share over and puts her suit's on
    /// her ($91:DAC7, $91:DB3A, $91:DB93, $91:DCB4); a crystal flash and the scope start the boost's count over too.
    /// </remarks>
    private string? HandledGlowShade(string suit, out bool holds, out string? shine, out string? screw, out string? speed)
    {
        (holds, screw, speed) = (false, null, null);
        shine = ShineGlowShade();
        bool apart = State is CrystalFlashState or XrayState;
        if (shine is not null || apart)
        {
            // A crystal flash and the scope load no colours of her suit's while they last: she keeps those she has.
            (_handledApart, _handledByShine, holds) = (true, shine is not null && !apart, true);
            return shine;
        }

        if (_handledApart)
        {
            _handledApart = false;
            _cyclePlace = 0;
            if (!_handledByShine)
                _speedGlowLeft = 1;
            return suit;
        }

        bool screwOn = Inventory.Can(Abilities.ScrewAttack);
        bool spinScrews = State is SpinJumpingState && screwOn;
        if (!spinScrews && State is not WallJumpingState && !IsBoosting)
        {
            holds = _boostColoursLeft;
            return null;
        }

        // Under a liquid's surface, her top under it and not her feet, without the gravity suit's colours, her colours
        // stay as they are and nothing moves on ($91:D9B5).
        if (SuitWorn != "gravity" && Room.Liquid is { IsMet: true } liquid && IsUnder(liquid, Head))
        {
            holds = true;
            return null;
        }

        if (spinScrews)
        {
            // A spin showing itself ready for a wall loads her suit's, after a charge's, and leaves the place as it is.
            if (((SpinJumpingState)State).CountedPicture is not { } picture)
                return suit;
            if (picture == 0)
            {
                (_cyclePlace, holds) = (0, true);
                return null;
            }

            return screw = ScrewGlowShade();
        }

        if (State is WallJumpingState)
        {
            // A wall jump keeps her colours as they are, the screw attack's glow starting over until its spin begins:
            // the boost's glow does not move on in one.
            if (screwOn && _wallJumpSpin != WallJumpSpin.None)
                return screw = ScrewGlowShade();
            if (screwOn)
                _cyclePlace = 0;
            holds = true;
            return null;
        }

        if (--_speedGlowLeft > 0)
        {
            holds = true;
            return null;
        }

        return speed = SpeedGlowShade();
    }

    /// <summary>The screw attack's glow: its next colouring, the place going back to the first after the last at once, as the cartridge's does.</summary>
    private string? ScrewGlowShade()
    {
        SamusGlow glow = Colours.Glow($"screw_attack_{SuitWorn}");
        string? shade = glow.Next(ref _cyclePlace);
        if (_cyclePlace >= glow.Steps.Count)
            _cyclePlace = glow.LoopsFrom ?? 0;
        return _cycleLoaded = shade;
    }

    /// <summary>
    /// The colouring she shows now that her body glows with (the experiment of #3999): the speed booster's, the screw
    /// attack's, the pseudo screw attack's, a full charge's pulse's (#4397) or a shinespark's, while that is what she shows, and a crystal flash's bubble's through a crystal
    /// flash; null otherwise. Presentation alone: nothing of play reads it.
    /// </summary>
    internal string? BodyGlowShade { get; private set; }

    /// <summary>
    /// Whether her body shines as a lamp does now (the experiment of #3999): through a shinespark, a crystal flash and the
    /// screw attack's spin,
    /// when her colours are the flash's own and are to be seen at their own brightness, not dimmed by the room's dark.
    /// Presentation alone: nothing of play reads it.
    /// </summary>
    internal bool BodyShines { get; private set; }

    /// <summary>
    /// The speed booster's glow moving on at full boost: the colouring at its place, held for its updates.
    /// </summary>
    /// <remarks>
    /// A quirk of the cartridge's kept: it reads its colourings at the place it shares with the screw attack's glow,
    /// which may have left it one or two past its four (<see cref="SamusGlow.PastEnd"/>). Leaving a screw attack's spin
    /// in the air at full boost, she shows the screw attack's last colouring until the boost's moves on, then for four
    /// updates the colours the cartridge's table reads past its end ($91:DA89), a Speed Booster colouring of the next
    /// suit, or with the Gravity Suit black or stray colours, then the boost's brightest. With the rule it goes no
    /// further than its last.
    /// </remarks>
    private string SpeedGlowShade()
    {
        SamusGlow glow = Colours.Glow($"speed_booster_rising_{SuitWorn}");
        if (Decides(Decisions.SpeedGlowKeptToItsColours))
            _cyclePlace = Math.Min(_cyclePlace, glow.Steps.Count - 1);
        SamusGlowStep step = glow.At(_cyclePlace);
        (_cycleLoaded, _speedGlowLeft, _cyclePlace) = (step.Shade, step.Updates, glow.After(_cyclePlace));
        return step.Shade;
    }

    /// <summary>
    /// The shine's glow: the shinespark's from its windup until its glow runs out, and otherwise the stored shine's
    /// for as long as a shine is stored, the next colouring on every update.
    /// </summary>
    private string? ShineGlowShade()
    {
        if (_sparkGlowCounts)
        {
            _sparkGlow = _sparkGlow.Stepped();
            _sparkGlowCounts = _sparkGlow.IsRunning;
        }

        string? glow = _sparkGlowCounts ? "active_shinespark" : HasStoredShine ? "stored_shine" : null;
        if (glow is not null)
            return Colours.Glow($"{glow}_{SuitWorn}").Next(ref _shineGlowPlace);
        _shineGlowPlace = 0;
        return null;
    }

    /// <summary>The flash of something draining her: its bright colouring on one update and her suit's on the next, turn about, for as long as it holds her.</summary>
    private string? DrainFlashShade(string suit)
    {
        if (!_drainFlashing)
            return null;
        _drainFlashBright = !_drainFlashBright;
        return _drainFlashBright ? Colours.DrainFlashOf(SuitWorn) : suit;
    }

    /// <summary>
    /// A hurt's flash, from the count the hurt stood at: through its coloured counts the hurt's colouring and her
    /// suit's show turn about, the hurt's on the odd counts; nothing before or after.
    /// </summary>
    private string? HurtFlashShade(int hurtCount, string suit) =>
        hurtCount == 0 || hurtCount > Values.HurtFlashColouredCounts ? null : hurtCount % 2 != 0 ? Colours.Hurt : suit;

    /// <summary>Whether she is drawn on some updates and not on others, as on the cartridge (<see cref="Settings.PlayerSettings.Flashing"/>).</summary>
    internal bool Flashes => Room.Session.Configuration.Get<DisplaySettings>().Flashing;

    /// <summary>
    /// What is looked at once she has been shown: energy found lost since the last look starts a hurt if none is
    /// running (a knockback has started its own by then, <see cref="OnThrown"/>), and the charge's sound, if armed,
    /// is asked for again while the attack is still held, as <paramref name="input"/> holds it: the input of the
    /// update she is shown on.
    /// </summary>
    private void LookAfterShown(GameInput input)
    {
        int energy = Inventory.Amount(Amounts.Energy);
        if (energy < _energyAtLastCheck && _hurt == 0)
            _hurt = 1;
        _energyAtLastCheck = energy;
        if (!_chargingSoundArmed)
            return;
        _chargingSoundArmed = false;
        if (input.IsHeld(GameAction.Attack))
            Room.Session.Sounds.Request(Sounds.ChargingResumed, channel: "weapons", priority: SoundPriority.High);
    }
}
