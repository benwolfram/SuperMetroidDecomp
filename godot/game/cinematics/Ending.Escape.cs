using Engine.Actors.Components;
using Engine.Content;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// The first part of the ending: out through the clouds, the planet blowing apart, the gunship flying clear, and the
/// mission's result typed over it.
/// </summary>
/// <remarks>
/// The data names the floor's pictures ("cloud_floor", "top_and_bottom_cloud_floor", "planet_floor", "gunship_floor"),
/// the cloud floors' loaded colours ("cloud_floor_colours", "top_and_bottom_cloud_floor_colours") and the colour effects
/// over them ("cloud_lava", "cloud_crust", "grey_clouds"),
/// the gunship's colours as it flies out of the blast ("gunship_emergence", steps of colours) and as they are loaded
/// again once it has flown clear ("gunship_colours"), the blast's ("planet_explosion",
/// "burst_glow", "finale_explosion", "finale_glow"), and the timelines "right_side_cloud", "left_side_cloud",
/// "top_cloud_pattern", "top_cloud_edge", "bottom_cloud_edge", "bottom_cloud_pattern", "exploding_planet" (which gives
/// the cue "silhouette"), "explosion_lava", "explosion_glow", "stars", "explosion_silhouette" (cue "burst"),
/// "explosion_stars" (cues "finale" and "end"), "explosion_afterglow" and "animal_escape". The result's lines are its
/// "result_texts": each by the name of its words ("ending_operation_was", "ending_completed_successfully",
/// "ending_clear_time"), with the font it is typed in and where its first character's cell lies; the clear time's
/// figures are "clear_time_figures", their font, a cell a figure, and where the first figure's cell lies; and
/// "clear_time_seconds" whether the seconds of play follow the minutes, each two figures put up together.
/// </remarks>
public partial class Ending
{
    /// <summary>How long a letter of the result takes, and how long the last letter of a word does.</summary>
    private const int LetterUpdates = 8, LastLetterUpdates = 15;

    /// <summary>How long each figure of the clear time takes to follow the one before, and how long the whole is shown.</summary>
    private const int FigureUpdates = 8, ClearTimeUpdates = 128;

    /// <summary>How many updates each step of the white the blast left takes to clear, once it has been held.</summary>
    private const int FlyawayWashPace = 8;

    /// <summary>Where the figures of the clear time go across the screen: hours, a colon, minutes.</summary>
    /// <summary>
    /// The figures of the clear time, one put up after another: the hours and minutes of play, as the cartridge shows
    /// them, or the time shown in their place to the second (<see cref="ShownTime"/>).
    /// </summary>
    private string ClearTimeFigures()
    {
        if (ShownTime is { } shown)
        {
            int hours = (int)Math.Min(99, shown.TotalHours);
            return $"{hours / 10}{hours % 10}:{shown.Minutes / 10}{shown.Minutes % 10}:{shown.Seconds / 10}{shown.Seconds % 10}";
        }

        string figures = $"{ClearHours / 10 % 10}{ClearHours % 10}:{ClearMinutes / 10}{ClearMinutes % 10}";
        return Data().ClearTimeSeconds ? $"{figures}:{ClearSeconds / 10}{ClearSeconds % 10}" : figures;
    }

    /// <summary>
    /// How many of the clear time's <paramref name="figures"/> show once the next is put up, <paramref name="shown"/>
    /// showing: one figure after another, or with its seconds shown a colon alone and each two figures of a number
    /// together, in the cartridge's five steps.
    /// </summary>
    private int FiguresShownNext(string figures, int shown) =>
        Data().ClearTimeSeconds && figures[shown] != ':' ? Math.Min(figures.Length, shown + 2) : shown + 1;

    /// <summary>Plays one update of the escape, the explosion and the flight away.</summary>
    private void StepEscape()
    {
        StepScreenColours();
        ScreenFade fade = Fade();
        switch (_phase)
        {
            case Phase.WaitingForEscapeMusic:
                // The clouds fade in once the music asked for has all been carried out.
                if (Session.Sounds.HasQueuedMusic)
                    break;
                // The lava and the crust play over the side clouds' floor from their fade-in (#4296).
                StartScreenColours(Data().CloudLava, _floor ?? throw NotEntered());
                StartScreenColours(Data().CloudCrust, _floor ?? throw NotEntered());
                fade.FadeIn(FadeUpdates);
                _phase = Phase.FadingInSideClouds;
                break;

            case Phase.FadingInSideClouds:
                StepAtmosphere(2);
                StepActors();
                fade.Step();
                if (fade.IsDone)
                    _phase = Phase.SideClouds;
                break;

            case Phase.SideClouds:
            case Phase.TopAndBottomClouds:
                StepAtmosphere(_phase == Phase.SideClouds ? 2 : 3);
                StepActors();
                if (_floorSize < 384)
                    break;
                fade.FadeOut(FadeUpdates);
                _phase++;
                break;

            case Phase.FadingOutSideClouds:
                StepAtmosphere(2);
                StepActors();
                fade.Step();
                if (!fade.IsDone)
                    break;
                SetUpTopAndBottomClouds();
                fade.FadeIn(FadeUpdates);
                _phase = Phase.FadingInTopAndBottomClouds;
                break;

            case Phase.FadingInTopAndBottomClouds:
                StepAtmosphere(3);
                StepActors();
                fade.Step();
                if (fade.IsDone)
                    _phase = Phase.TopAndBottomClouds;
                break;

            case Phase.FadingOutTopAndBottomClouds:
                StepAtmosphere(3);
                StepActors();
                fade.Step();
                if (!fade.IsDone)
                    break;
                SetUpExplosion();
                fade.FadeIn(FadeUpdates);
                _phase = Phase.FadingInExplosion;
                break;

            case Phase.FadingInExplosion:
            case Phase.ExplosionCrossfade:
                StepExplosionCrossfade();
                StepActors();
                if (_phase == Phase.FadingInExplosion)
                {
                    fade.Step();
                    if (fade.IsDone)
                        _phase = Phase.ExplosionCrossfade;
                }

                break;

            case Phase.ExplosionHold:
                StepActors();
                if (--_wait <= 0)
                    _phase = Phase.ExplosionAnimation;
                break;

            case Phase.ExplosionAnimation:
                StepActors();
                break;

            case Phase.WaitingForCreditsMusic:
                StepActors();
                if (--_wait > 0)
                    break;
                RequestCreditsMusic();
                break;

            case Phase.WaitingForCreditsMusicToCome:
                // The gunship is seen flying away once the music asked for has all been carried out, or the credits
                // begin where the ending starts at them.
                StepActors();
                if (Session.Sounds.HasQueuedMusic)
                    break;
                if (StartsAtCredits)
                {
                    SetUpCredits();
                    break;
                }

                SetUpPlanetEscape();
                _phase = Phase.PlanetEscapeFast;
                break;

            case Phase.PlanetEscapeFast:
                StepActors();
                StepWhiteOut();
                StepGunshipEmergence();
                _floorAngle -= 4;
                ShakeGunship();
                _floorSize -= 8;
                if (_floorSize >= 1456)
                    break;
                (_slowShake, _shake) = (true, 0);
                _phase = Phase.PlanetEscapeSlow;
                break;

            case Phase.PlanetEscapeSlow:
                StepActors();
                StepWhiteOut();
                StepGunshipEmergence();
                if (Wrapped(_floorAngle) != 224)
                    _floorAngle--;
                ShakeGunship();
                _floorSize -= 2;
                if (_floorSize >= 1184)
                    break;
                _planetSpeed = 0.5;
                _phase = Phase.PlanetEscapeAccelerating;
                if (AnimalsEscaped)
                {
                    // The animals' pod is seen leaving too.
                    Actor pod = Spawn("animal_escape", "animal_escape", 128, 128, Motion.AnimalPod);
                    Move(pod);
                    pod.Sprite.Step();
                }

                break;

            case Phase.PlanetEscapeAccelerating:
                StepActors();
                StepWhiteOut();
                StepGunshipEmergence();
                _planetSpeed -= 1.0 / 256;
                _floorX += _planetSpeed;
                if (_floorSize < 384 && _frame % 4 == 0 && Wrapped(_floorAngle) != 16)
                    _floorAngle += 2;
                if (_floorSize >= 32)
                {
                    _floorSize -= 4;
                    break;
                }

                // Flown clear, the gunship takes the colours it is loaded with again as the result begins.
                ShowGunshipColours();
                BeginTyping("ending_operation_was");
                _phase = Phase.CompletionText;
                break;

            case Phase.CompletionText:
                StepActors();
                StepCompletionText();
                break;

            case Phase.FadingOutToCredits:
                StepActors();
                fade.Step();
                if (fade.IsDone)
                    SetUpCredits();
                break;

            default:
                throw new InvalidOperationException($"The ending's escape has no phase {_phase}.");
        }
    }

    /// <summary>Asks for the credits' music, which is waited for before anything more is seen.</summary>
    private void RequestCreditsMusic()
    {
        Session.Sounds.RequestMusic("");
        Compatibility.CartridgeSounds.Of(Session).AskMusicSet("credits");
        Session.Sounds.RequestMusic(Music.Credits, MusicWait);
        _phase = Phase.WaitingForCreditsMusicToCome;
    }

    /// <summary>The cues the ending's timelines give.</summary>
    private void OnCue(string cue)
    {
        switch (cue)
        {
            case "silhouette":
                Spawn("explosion_silhouette", "explosion_silhouette", 128, 128, Motion.Still);
                (_backdrop ?? throw NotEntered()).Color = Colors.White;
                break;

            case "burst":
                // The planet goes: its blast fills the screen, and the stars are seen past it.
                (_backdrop ?? throw NotEntered()).Color = Colors.Black;
                (_floor ?? throw NotEntered()).Visible = false;
                ShowExplosion(Data().PlanetExplosion, Data().BurstGlow, glowsOverAll: false);
                Spawn("explosion_stars_right", "explosion_stars", 128, 128, Motion.FlyawayStars);
                Spawn("explosion_stars_left", "stars", -128, 128, Motion.FlyawayStars).Released = true;
                // The old game places its sprites round a loop 512 pixels wide, so the left stars are shown again to the
                // right of the old screen, where the wide screen sees them (#4303).
                Spawn("explosion_stars_left", "stars", -128 + SpriteLoopWidth, 128, Motion.FlyawayStars).Released = true;
                // The burst's colours play over the blast's pictures (#4296): the planet blowing wide and the space
                // behind it whitening out.
                StartScreenColours(Data().BlastSupernova, BlastPictures());
                StartScreenColours(Data().BlastWide, BlastPictures());
                _blastSpace = StartScreenColours(Data().BlastSpace, BlastPictures());
                ShowSpace();
                break;

            case "finale":
                ShowExplosion(Data().FinaleExplosion, Data().FinaleGlow, glowsOverAll: true);
                StartScreenColours(Data().BlastFinale, BlastPictures());
                // From the finale the old game adds its sprites over all beneath them ($8B:F2FA), so the stars whiten
                // with the space behind them, and are lost in it once it is white (#4302).
                foreach (Actor stars in _actors.Where(actor => actor.Motion == Motion.FlyawayStars))
                    stars.Sprite.DrawAdding();

                // The afterglow plays ahead of the starfields, so it first plays on the next update.
                Actor afterglow = Spawn("explosion_afterglow", "explosion_afterglow", 128, 128, Motion.FinaleExit);
                // The finale's sprites glow, added over the blast (#4296).
                afterglow.Sprite.DrawAdding();
                afterglow.LoadedColours = (ContentLibrary.Made(DataFile, () => ColourChange.From(Data().ExplosionAfterglowColours)), AfterglowColoursSource);
                _actors.Remove(afterglow);
                _actors.Insert(_actors.FindIndex(actor => actor.Motion == Motion.FlyawayStars), afterglow);
                // Played ahead of them, it is drawn in front of them, glowing over the stars behind it.
                afterglow.Sprite.GetParent().MoveChild(afterglow.Sprite,
                    _actors.Where(actor => actor.Motion == Motion.FlyawayStars).Max(actor => actor.Sprite.GetIndex()));
                break;

            case "end":
                // The screen goes white, and stays so until the gunship is seen flying out of it.
                BeginWhiteWash(FlyawayWashPace);
                EndScreenColours();
                (_explosionPicture ?? throw NotEntered()).Visible = false;
                (_explosionGlow ?? throw NotEntered()).Visible = false;
                foreach (Actor stars in _actors.Where(actor => actor.Motion == Motion.FlyawayStars))
                    stars.Released = true;
                (_phase, _wait) = (Phase.WaitingForCreditsMusic, 120);
                break;

            default:
                throw new InvalidOperationException($"A timeline of the ending gives the cue \"{cue}\", which it does not know.");
        }
    }

    private void SetUpSideClouds()
    {
        ClearActors();
        // Each side's clouds reach on beyond the old screen's edge into the wide screen, mirrored; never back over the
        // middle (#4296).
        Spawn("side_cloud", "right_side_cloud", 320, 192, Motion.SideCloudFromRight, shownBeyond: SidesBeyond.Right, turnsOverBeyond: true);
        Spawn("side_cloud", "left_side_cloud", -64, 64, Motion.SideCloudFromLeft, shownBeyond: SidesBeyond.Left, turnsOverBeyond: true);
        Spawn("side_cloud", "right_side_cloud", 320, 448, Motion.SideCloudFromRight, shownBeyond: SidesBeyond.Right, turnsOverBeyond: true);
        Spawn("side_cloud", "left_side_cloud", -64, -192, Motion.SideCloudFromLeft, shownBeyond: SidesBeyond.Left, turnsOverBeyond: true);
        // From the clouds until the planet has gone, the floor repeats beyond its edges.
        // Over the clouds the floor adds its own colour over itself and the clouds (#4296).
        ShowFloorPicture(Data().CloudFloor, AtmosphereCentre, repeats: true, addsOverFront: true);
        ShowFloorColours(Data().CloudFloorColours);
        SetFloor(0, 0, 64, 32);
    }

    private void SetUpTopAndBottomClouds()
    {
        // The side clouds' effects end, and the grey clouds play over the top and bottom clouds' floor (#4296).
        EndScreenColours();
        ClearActors();
        // The clouds above and below reach on across the wide screen, mirrored either side (#4296).
        const SidesBeyond Across = SidesBeyond.Left | SidesBeyond.Right;
        Spawn("cloud", "top_cloud_pattern", 128, -96, Motion.CloudDown, shownBeyond: Across, turnsOverBeyond: true);
        Spawn("cloud", "top_cloud_edge", 128, -32, Motion.CloudDown, shownBeyond: Across, turnsOverBeyond: true);
        Spawn("cloud", "bottom_cloud_edge", 128, 288, Motion.CloudUp, shownBeyond: Across, turnsOverBeyond: true);
        Spawn("cloud", "bottom_cloud_pattern", 128, 352, Motion.CloudUp, shownBeyond: Across, turnsOverBeyond: true);
        ShowFloorPicture(Data().TopAndBottomCloudFloor, AtmosphereCentre, repeats: true, addsOverFront: true);
        ShowFloorColours(Data().TopAndBottomCloudFloorColours);
        StartScreenColours(Data().GreyClouds, _floor ?? throw NotEntered());
        SetFloor(0, 0, 64, 32);
    }

    private void SetUpExplosion()
    {
        // The clouds' effects end before the planet comes in over them.
        EndScreenColours();
        ClearActors();
        Spawn("exploding_planet", "exploding_planet", 128, 128, Motion.Still);
        Spawn("explosion_lava", "explosion_lava", 128, 128, Motion.ExplosionLayer);
        Spawn("explosion_glow", "explosion_glow", 128, 128, Motion.ExplosionLayer);
        // The stars about the planet reach on across the wide screen, mirrored either side, as the clouds do (#4342).
        Spawn("explosion_stars", "stars", 128, 128, Motion.ExplosionLayer, shownBeyond: SidesBeyond.Left | SidesBeyond.Right);
        ShowFloorPicture(Data().PlanetFloor, AtmosphereCentre, repeats: true);
        SetFloor(0, 0, 64, 0);
        _crossfade = 0;
        ShowPlanetFade();
    }

    /// <summary>The planet and its lava come in over what lay behind them, a step every other update, as the view draws back.</summary>
    private void StepExplosionCrossfade()
    {
        _floorSize += 4;
        _crossfade++;
        ShowPlanetFade();
        if (_crossfade >= 64)
            (_phase, _wait) = (Phase.ExplosionHold, 16);
    }

    private void ShowPlanetFade()
    {
        float shown = Math.Min(1f, _crossfade / 2 / 32f);
        foreach (Actor actor in _actors.Where(actor => actor.Role is "exploding_planet" or "explosion_lava"))
            actor.Sprite.Tint(new Color(1, 1, 1, shown));
        (_floor ?? throw NotEntered()).Modulate = new Color(1, 1, 1, 1 - shown);
    }

    /// <summary>
    /// Shows the blast's picture <paramref name="picture"/> with its glow <paramref name="glow"/> added: over the picture
    /// alone for the burst, the glow lighting the planet and never the space about it, or over everything beneath it,
    /// space too, for the finale (#4296).
    /// </summary>
    private void ShowExplosion(string picture, string glow, bool glowsOverAll)
    {
        ActorVisual shown = _explosionPicture ?? throw NotEntered(), glowing = _explosionGlow ?? throw NotEntered();
        shown.Show(picture);
        glowing.Show(glow);
        shown.ClipChildren = glowsOverAll ? CanvasItem.ClipChildrenMode.Disabled : CanvasItem.ClipChildrenMode.AndDraw;
        (shown.Visible, glowing.Visible) = (true, true);
    }

    /// <summary>The blast's pictures, which its colour effects play over.</summary>
    private IRecoloured[] BlastPictures() => [_explosionPicture ?? throw NotEntered(), _explosionGlow ?? throw NotEntered()];

    /// <summary>What the colours the old game's colour effects change are kept under, each effect's own after it.</summary>
    private const string ScreenColoursSource = "ScreenColours";

    /// <summary>The colour effects playing over the escape's floors and the blast's pictures, in the order they began, each its own source of changes.</summary>
    private readonly List<ColourSteps> _screenColours = [];

    /// <summary>How many colour effects have begun, which names the next one's source.</summary>
    private int _screenColoursBegun;

    /// <summary>The space behind the planet whitening out, among <see cref="_screenColours"/>, while it plays; null otherwise.</summary>
    private ColourSteps? _blastSpace;

    /// <summary>
    /// Begins the colour effect <paramref name="effect"/> of the ending's data over <paramref name="on"/>, showing its
    /// first step now; a later step of any goes before what was shown earlier where both change a colour, as the later
    /// writes of the old game's colours do.
    /// </summary>
    private ColourSteps StartScreenColours(ColourStepsData effect, params IRecoloured[] on)
    {
        string source = $"{ScreenColoursSource}{_screenColoursBegun++}";
        ColourSteps steps = ContentLibrary.Made(DataFile, () => new ColourSteps(effect, source));
        foreach (IRecoloured target in on)
            steps.ShowOn(target);
        steps.Step();
        _screenColours.Add(steps);
        return steps;
    }

    /// <summary>Plays one update of every colour effect that began before this update, and the space's colour with them.</summary>
    private void StepScreenColours()
    {
        foreach (ColourSteps steps in _screenColours)
            steps.Step();
        if (_blastSpace is not null)
            ShowSpace();
    }

    /// <summary>What the colours a floor's picture is loaded with are kept under on the floor.</summary>
    private const string FloorColoursSource = "FloorColours";

    /// <summary>Shows on the floor the colours of the ending's data <paramref name="colours"/> its picture is loaded with.</summary>
    private void ShowFloorColours(ColourChangeData colours) =>
        ContentLibrary.Made(DataFile, () => ColourChange.From(colours)).ShowOn(_floor ?? throw NotEntered(), FloorColoursSource);

    /// <summary>Shows behind everything the colour of space at the step its whitening out has reached.</summary>
    private void ShowSpace()
    {
        ColourSteps space = _blastSpace ?? throw NotEntered();
        (_backdrop ?? throw NotEntered()).Color = Color.FromHtml(Data().BlastSpaceBackdrops[space.At]);
    }

    /// <summary>
    /// The colour effects playing end, as the old game's are reset between scenes, and what they showed is taken back
    /// from what they played over.
    /// </summary>
    private void EndScreenColours()
    {
        foreach (ColourSteps steps in _screenColours)
            steps.Stop();
        _screenColours.Clear();
        _blastSpace = null;
    }

    /// <summary>Among the clouds the view turns a step every other update and draws back all the while.</summary>
    private void StepAtmosphere(int widening)
    {
        if (_frame % 2 == 0)
            _floorAngle--;
        _floorSize += widening;
    }

    private void SetUpPlanetEscape()
    {
        (_backdrop ?? throw NotEntered()).Color = Colors.Black;
        // From the gunship's flight away on, nothing is shown beyond the floor's edges.
        // The afterglow and the stars pass behind the gunship.
        ShowFloorPicture(Data().GunshipFloor, GunshipCentre, repeats: false, inFrontOfThings: true);
        TurningFloor gunship = _floor ?? throw NotEntered();
        gunship.Modulate = Colors.White;

        // It takes the colours of its flight out of the blast, step for step, from now on (#4281).
        _gunshipEmergence = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().GunshipEmergence, GunshipEmergenceSource));
        _gunshipEmergence.ShowOn(gunship);
        _gunshipEmergence.Step();
        // The afterglow pulses from now on (#4304), its first step shown now.
        Actor afterglow = _actors.Single(actor => actor.Role == "explosion_afterglow");
        afterglow.Colours = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().ExplosionAfterglowPulse, AfterglowPulseSource));
        afterglow.Colours.ShowOn(afterglow.Sprite);
        afterglow.Colours.Step();
        SetFloor(-72, -104, 3072, -112);
        (_slowShake, _shake, _whiteHold) = (false, 0, 192);
    }

    /// <summary>The names the colours the afterglow is loaded with, and its pulsing, are kept under on it.</summary>
    private const string AfterglowColoursSource = "AfterglowColours", AfterglowPulseSource = "AfterglowPulse";

    /// <summary>The width of the loop the old game places its sprites round, in pixels.</summary>
    private const int SpriteLoopWidth = 512;

    /// <summary>The name the gunship's colours as it flies out of the blast are kept under on the floor.</summary>
    private const string GunshipEmergenceSource = "GunshipEmergence";

    /// <summary>The name the colours the gunship is loaded with are kept under on the floor.</summary>
    private const string GunshipColoursSource = "GunshipColours";

    /// <summary>The gunship's colours as it flies out of the blast, from the planet escape's setup until it has flown clear.</summary>
    private ColourSteps? _gunshipEmergence;

    /// <summary>Plays the gunship's colours as it flies out of the blast on for an update.</summary>
    private void StepGunshipEmergence() => (_gunshipEmergence ?? throw NotEntered()).Step();

    /// <summary>The gunship's flight out of the blast is over: it shows the colours it is loaded with.</summary>
    private void ShowGunshipColours()
    {
        (_gunshipEmergence ?? throw NotEntered()).Stop();
        _gunshipEmergence = null;
        ContentLibrary.Made(DataFile, () => ColourChange.From(Data().GunshipColours)).ShowOn(_floor ?? throw NotEntered(), GunshipColoursSource);
    }

    /// <summary>Takes back from the floor the colours shown on its picture, for another picture shown on it after.</summary>
    private void TakeBackFloorColours()
    {
        TurningFloor floor = _floor ?? throw NotEntered();
        floor.Recolour(GunshipEmergenceSource, []);
        floor.Recolour(GunshipColoursSource, []);
        floor.Recolour(FloorColoursSource, []);
    }

    /// <summary>
    /// The white the blast left is held a while and then clears, a step on the first update after the hold and every
    /// eighth update after that.
    /// </summary>
    private void StepWhiteOut()
    {
        if (_whiteHold > 0)
        {
            _whiteHold--;
            return;
        }

        StepWhiteWash();
    }

    private void ShakeGunship()
    {
        double[] shake = _slowShake ? SlowShake : FastShake;
        _floorX += shake[_shake];
        _shake = (_shake + 1) % shake.Length;
    }

    private static int Wrapped(int angle) => ((angle % 256) + 256) % 256;

    /// <summary>Starts typing one of the result's lines, its first letter on the next update.</summary>
    private void BeginTyping(string words)
    {
        // Each line of the result is typed in its own place, the ones before it staying.
        PixelText label = _resultTexts[words];
        label.VisibleCharacters = 0;
        label.Visible = true;
        (_typing, _typed, _typeWait, _digitsShown) = (words, 0, 1, 0);
    }

    /// <summary>Shows the next letter of the line being typed, a space coming with it, and how long it shows before the next.</summary>
    private void TypeResultLetter()
    {
        PixelText label = _resultTexts[_typing];
        string words = label.Text;
        _typed++;
        while (_typed < words.Length && char.IsWhiteSpace(words[_typed - 1]))
            _typed++;
        label.VisibleCharacters = _typed;
        bool endsWord = _typed == words.Length || char.IsWhiteSpace(words[_typed]);
        _typeWait = endsWord ? LastLetterUpdates : LetterUpdates;
    }

    /// <summary>
    /// Types the result: "the operation was", then "completed successfully" in its place, then the clear time and its
    /// figures one after another; and when that has been shown a while, the screen fades to the credits.
    /// </summary>
    private void StepCompletionText()
    {
        if (--_typeWait > 0)
            return;
        if (_typed < _resultTexts[_typing].Text.Length)
        {
            TypeResultLetter();
            return;
        }

        // A line's last letter has had its while: the next line shows its first letter on this same update.
        switch (_typing)
        {
            case "ending_operation_was":
                BeginTyping("ending_completed_successfully");
                TypeResultLetter();
                break;

            case "ending_completed_successfully":
                BeginTyping("ending_clear_time");
                TypeResultLetter();
                break;

            default:
                string figures = ClearTimeFigures();
                if (_digitsShown < figures.Length)
                {
                    // A figure shows on the update it is put up, a cell after the one before.
                    PixelText clearTime = _clearTime ?? throw NotEntered();
                    (clearTime.Text, clearTime.Visible) = (figures, true);
                    clearTime.VisibleCharacters = _digitsShown = FiguresShownNext(figures, _digitsShown);
                    _typeWait = _digitsShown < figures.Length ? FigureUpdates : ClearTimeUpdates;
                    break;
                }

                Fade().FadeOut(FadeUpdates);
                _phase = Phase.FadingOutToCredits;
                break;
        }
    }
}
