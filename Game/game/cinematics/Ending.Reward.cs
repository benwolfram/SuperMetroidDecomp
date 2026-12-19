using Engine.Configuration;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// The last of the ending: Samus as the clear time has earned her being seen, in her armour, with her helmet off,
/// or out of her suit. She makes her gesture, leaps off the top of the screen, falls back, lands and fires at the
/// view. Out of the flash her emblem comes together; the share of items found is typed, and then her sign-off.
/// </summary>
/// <remarks>
/// The data names her timelines ("suitless_idle", "suitless_legs_idle", "suited_idle", "helmet_idle", "head_idle";
/// "hair_release", "hair_release_legs", "gesture_body", "gesture_arm", "gesture_helmet", "gesture_head", of which the
/// ones that lead give the cue "jump"; "suitless_jump", "suited_jump", "helmet_jump", "head_jump", "falling" and
/// "landing", with the cues "ready_head", "launch_head", "launch", "fly", "head_fly" and "shoot"), the picture of her
/// shot ("shot_floor") and its sound ("shot_sound"), the emblem's timelines ("logo_upper_s", "logo_lower_s", "logo_upper_circle", which gives the
/// cue "grey_out", and "logo_lower_circle") and picture ("logo"), and her "last_words": by the name of each
/// ("ending_item_percentage", "ending_final_message") the font it is typed in and how far down the screen its first
/// line is, each line lying in the middle of the screen; under "percentage" the font and place of the figures
/// of the share of items found, which end in a per cent sign three cells along; and under "japanese_subtitle" the
/// words shown, each placed on the screen, under those figures while they are held, in the "languages" that show them.
/// </remarks>
public partial class Ending
{
    private enum RewardKind
    {
        Suitless,
        Helmetless,
        Armoured,
    }

    /// <summary>Where each part of her stands.</summary>
    private static readonly (int X, int Y) SuitlessAt = (120, 136), SuitedBodyAt = (120, 152), HelmetAt = (124, 108), HeadAt = (121, 107);

    /// <summary>How fast she leaves the ground, how much faster she falls each update, how high she goes before she falls back, and where she lands.</summary>
    private const double LaunchSpeed = -16, JumpGravity = 7.0 / 32;
    private const int FallStartY = -80, LandingY = 136;

    /// <summary>How long her words wait before they are typed, how long each letter takes, and how long the share of items is held.</summary>
    private const int TypingDelay = 64, TypingLetterUpdates = 4, PercentageUpdates = 128;

    /// <summary>How many updates the white flash after her shot lasts before her emblem begins.</summary>
    private const int WhiteFlashUpdates = 32;

    /// <summary>How many steps, an update each, her shot and the stars take to fade out, and she after them.</summary>
    private const int ShotFadeSteps = 32;

    private CinematicSprite? _jumpBody;
    private CinematicSprite? _jumpHead;
    private bool _bodyRising, _bodyFalling, _headRising;
    private double _jumpSpeed;
    private double _bodyY, _headY;
    private int _shotSize;
    private int _shotAngle;
    private bool _shotHolding;
    private int _shotAge;
    private int _whiteLeft;
    private readonly List<(CinematicSprite Half, int LandX, int LandY, int Way, int Speed, bool Settled)> _logoHalves = [];
    private readonly List<CinematicSprite> _logoCircles = [];
    private ActorVisual? _logoPicture;

    /// <summary>The colours the emblem's pieces are loaded with, shown on each piece as it plays.</summary>
    private ColourChange? _logoPieceColours;

    /// <summary>The crossfade from the emblem's pieces to its finished picture, begun on the grey-out; null before it.</summary>
    private ColourSteps? _logoCrossfade;

    /// <summary>What the emblem's colours are kept under on its pieces and picture: those they are loaded with, and the crossfade's.</summary>
    private const string LogoColoursSource = "LogoColours", LogoCrossfadeSource = "LogoCrossfade";
    private PixelText? _lastWords;

    /// <summary>How far the share of items found has been moved down the screen, which her sign-off is laid down by too.</summary>
    private int _wordsDrop;
    private PixelText? _percentage;
    private Node2D? _subtitle;
    private bool _percentageShown;

    /// <summary>Which reward the clear time has earned.</summary>
    private RewardKind Reward => ClearTime.TotalHours < 3 ? RewardKind.Suitless : ClearTime.TotalHours < 10 ? RewardKind.Helmetless : RewardKind.Armoured;

    /// <summary>Puts Samus up as she waits.</summary>
    private void SpawnIdleSamus()
    {
        ClearActors();
        switch (Reward)
        {
            case RewardKind.Suitless:
                Spawn("samus", "suitless_idle", SuitlessAt.X, SuitlessAt.Y, Motion.Still);
                Spawn("samus", "suitless_legs_idle", SuitlessAt.X, SuitlessAt.Y, Motion.Still);
                break;
            case RewardKind.Helmetless:
                Spawn("samus", "suited_idle", SuitedBodyAt.X, SuitedBodyAt.Y, Motion.Still);
                Spawn("samus", "head_idle", HeadAt.X, HeadAt.Y, Motion.Still);
                break;
            default:
                Spawn("samus", "suited_idle", SuitedBodyAt.X, SuitedBodyAt.Y, Motion.Still);
                Spawn("samus", "helmet_idle", HelmetAt.X, HelmetAt.Y, Motion.Still);
                break;
        }
    }

    /// <summary>She begins her gesture, with nothing behind her but the stars.</summary>
    private void BeginGesture()
    {
        ClearActors();
        (_waitingBackdrop ?? throw NotEntered()).Visible = false;
        ShowPanel(null, 0);
        switch (Reward)
        {
            case RewardKind.Suitless:
                Spawn("samus", "hair_release", SuitlessAt.X, SuitlessAt.Y, Motion.Still);
                Spawn("samus", "hair_release_legs", SuitlessAt.X, SuitlessAt.Y, Motion.Still);
                break;
            case RewardKind.Helmetless:
                Spawn("samus", "gesture_head", HeadAt.X, HeadAt.Y, Motion.Still);
                Spawn("samus", "gesture_body", SuitedBodyAt.X, SuitedBodyAt.Y, Motion.Still);
                Spawn("samus", "gesture_arm", SuitedBodyAt.X, SuitedBodyAt.Y, Motion.Still);
                break;
            default:
                Spawn("samus", "gesture_helmet", HelmetAt.X, HelmetAt.Y, Motion.Still);
                Spawn("samus", "gesture_body", SuitedBodyAt.X, SuitedBodyAt.Y, Motion.Still);
                Spawn("samus", "gesture_arm", SuitedBodyAt.X, SuitedBodyAt.Y, Motion.Still);
                break;
        }

        _phase = Phase.Gesture;
    }

    /// <summary>Plays one update of Samus's reward and sign-off.</summary>
    private void StepReward()
    {
        switch (_phase)
        {
            case Phase.Gesture:
                bool jumps = false;
                foreach (Actor actor in _actors.ToList())
                {
                    foreach (string cue in actor.Sprite.Step())
                    {
                        if (cue != "jump")
                            throw new InvalidOperationException($"Samus's gesture gives the cue \"{cue}\", which the ending does not know.");
                        jumps = true;
                    }
                }

                if (jumps)
                    BeginJump();
                break;

            case Phase.Jump:
                if (!StepJump())
                    break;
                Session.Sounds.Request(Data().ShotSound, channel: "weapons", priority: SoundPriority.Essential);
                ShowFloorPicture(Data().ShotFloor, new Vector2(104, 112), repeats: false);
                (_floorX, _floorY, _shotSize, _shotAngle, _shotHolding, _shotAge, _wait) = (-4, -8, 2304, 0, false, 0, 180);
                _phase = Phase.Shot;
                break;

            case Phase.Shot:
                StepShot();
                break;

            case Phase.WhiteFlash:
                StepWhiteWash();
                StepJump();
                if (--_whiteLeft <= 0)
                    BeginLogo();
                break;

            case Phase.Logo:
                if (StepLogo())
                    BeginLastWords("ending_item_percentage", Data().LastWords.EndingItemPercentage, Phase.ItemPercentage);
                break;

            case Phase.ItemPercentage:
                if (!StepLastWords())
                    break;
                if (!_percentageShown)
                {
                    // The share of items found is put up beside its words and held.
                    PixelText percentage = _percentage ?? throw NotEntered();
                    percentage.Text = $"{ItemsFound,3}%";
                    percentage.Visible = true;
                    (_subtitle ?? throw NotEntered()).Visible = Data().LastWords.JapaneseSubtitle.Languages.Contains(Game.Settings.TextSettings.CartridgeLanguageOf(Session));
                    (_percentageShown, _wait) = (true, PercentageUpdates);
                    break;
                }

                if (--_wait <= 0)
                {
                    // The line under the share goes as its hold ends.
                    (_subtitle ?? throw NotEntered()).Visible = false;
                    (_phase, _wait) = (Phase.ItemPercentageDrop, 40);
                }

                break;

            case Phase.ItemPercentageDrop:
                // Those words move down the screen, and her sign-off is typed above them, as far down as they moved.
                _wordsDrop += 2;
                (_lastWords ?? throw NotEntered()).Position += new Vector2(0, 2);
                (_percentage ?? throw NotEntered()).Position += new Vector2(0, 2);
                if (--_wait <= 0)
                {
                    // As her sign-off begins the game is recorded as completed, beside the saved games.
                    BeginLastWords("ending_final_message", Data().LastWords.EndingFinalMessage, Phase.FinalMessage);
                    Session.Saves.MarkCompleted();
                }

                break;

            case Phase.FinalMessage:
                StepLastWords();
                break;

            default:
                throw new InvalidOperationException($"The ending's reward has no phase {_phase}.");
        }

        _floorSize = _shotSize;
        _floorAngle = _shotAngle;
    }

    private void BeginJump()
    {
        ClearActors();
        Node2D sprites = _sprites ?? throw NotEntered();
        (_jumpHead, _bodyRising, _bodyFalling, _headRising, _jumpSpeed) = (null, false, false, false, 0);
        if (Reward != RewardKind.Suitless)
        {
            (int x, int y) = Reward == RewardKind.Helmetless ? HeadAt : HelmetAt;
            _jumpHead = CinematicSprite.Of(
                Session.Content, _timelines.Get(Reward == RewardKind.Helmetless ? "head_jump" : "helmet_jump"), PixelPosition.FromWhole(x, y));
            sprites.AddChild(_jumpHead);
            _headY = y;
        }

        (int bodyX, int bodyY) = Reward == RewardKind.Suitless ? SuitlessAt : SuitedBodyAt;
        _jumpBody = CinematicSprite.Of(
            Session.Content, _timelines.Get(Reward == RewardKind.Suitless ? "suitless_jump" : "suited_jump"), PixelPosition.FromWhole(bodyX, bodyY));
        sprites.AddChild(_jumpBody);
        _bodyY = bodyY;
        _phase = Phase.Jump;
    }

    /// <summary>
    /// Plays one update of the leap and returns whether she fired. Her head and body share one speed: while both
    /// are rising it grows twice as fast.
    /// </summary>
    private bool StepJump()
    {
        bool shoots = false;
        CinematicSprite body = _jumpBody ?? throw NotEntered();
        if (_jumpHead is { IsOver: false } head)
        {
            if (_headRising)
            {
                _jumpSpeed += JumpGravity;
                _headY += _jumpSpeed;
                head.Place = PixelPosition.FromWhole(head.Place.X.Whole, (int)Math.Floor(_headY));
            }

            if (_headY < FallStartY)
            {
                // Above the screen her helmet or head is gone, before it plays again.
                head.QueueFree();
                _jumpHead = null;
            }
            else
            {
                foreach (string cue in head.Step())
                    shoots |= OnJumpCue(cue);
            }
        }

        if (_bodyRising || _bodyFalling)
        {
            _jumpSpeed += JumpGravity;
            _bodyY += _jumpSpeed;
            if (_bodyRising && _bodyY < FallStartY)
            {
                (_bodyRising, _bodyFalling) = (false, true);
                body.Play(_timelines.Get("falling"));
            }
            else if (_bodyFalling && _bodyY >= LandingY)
            {
                (_bodyFalling, _bodyY) = (false, LandingY);
                body.Play(_timelines.Get("landing"));
            }

            body.Place = PixelPosition.FromWhole(body.Place.X.Whole, (int)Math.Floor(_bodyY));
        }

        foreach (string cue in body.Step())
            shoots |= OnJumpCue(cue);
        return shoots;
    }

    private bool OnJumpCue(string cue)
    {
        CinematicSprite? head = _jumpHead;
        switch (cue)
        {
            case "ready_head":
                PlaceHead(head, Reward == RewardKind.Helmetless ? (120, 120) : (118, 120));
                return false;
            case "launch_head":
                PlaceHead(head, Reward == RewardKind.Helmetless ? (121, 116) : (120, 114));
                return false;
            case "launch":
                _jumpSpeed = LaunchSpeed;
                return false;
            case "fly":
                _bodyRising = true;
                return false;
            case "head_fly":
                _headRising = true;
                return false;
            case "shoot":
                return true;
            default:
                throw new InvalidOperationException($"Samus's leap gives the cue \"{cue}\", which the ending does not know.");
        }
    }

    private void PlaceHead(CinematicSprite? head, (int X, int Y) at)
    {
        if (head is null)
            return;
        head.Place = PixelPosition.FromWhole(at.X, at.Y);
        head.ShowPlace();
        _headY = at.Y;
    }

    /// <summary>
    /// Her shot comes at the view, spinning and swelling, and fades out with the shooting stars a step an update; she fades
    /// out after it. It is held, and then all is white.
    /// </summary>
    private void StepShot()
    {
        StepJump();
        _shotAge++;
        var shotShown = new Color(1, 1, 1, Math.Max(0, ShotFadeSteps - _shotAge) / (float)ShotFadeSteps);
        (_floor ?? throw NotEntered()).Modulate = shotShown;
        StarField().Modulate = shotShown;
        (_jumpBody ?? throw NotEntered()).Tint(new Color(1, 1, 1, 1 - Math.Clamp((_shotAge - 16) / (float)ShotFadeSteps, 0f, 1f)));
        if (!_shotHolding)
        {
            _shotAngle -= 8;
            _shotSize -= 64;
            if (_shotSize < 24)
                (_shotSize, _shotHolding) = (24, true);
            return;
        }

        if (--_wait > 0)
            return;

        // All is white, and clears a step an update; the emblem begins once the flash has lasted its while. The stars are
        // shown again.
        BeginWhiteWash(1);
        (_floor ?? throw NotEntered()).Visible = false;
        StarField().Modulate = Colors.White;
        (_phase, _whiteLeft) = (Phase.WhiteFlash, WhiteFlashUpdates);
    }

    /// <summary>The two halves of her emblem set out from the corners of the screen.</summary>
    private void BeginLogo()
    {
        _jumpBody?.QueueFree();
        _jumpHead?.QueueFree();
        (_jumpBody, _jumpHead) = (null, null);
        Node2D sprites = _sprites ?? throw NotEntered();
        _logoHalves.Clear();
        _logoCircles.Clear();
        _logoHalves.Add((LogoPart(sprites, "logo_upper_s", 274, -25), 138, 111, -1, 8, false));
        _logoHalves.Add((LogoPart(sprites, "logo_lower_s", -10, 263), 126, 127, 1, 8, false));
        _logoCircles.Add(LogoPart(sprites, "logo_upper_circle", 129, 110));
        _logoCircles.Add(LogoPart(sprites, "logo_lower_circle", 135, 128));
        // The finished picture lies in front of the stars and behind the emblem's pieces, unseen until the crossfade.
        _logoPicture = new ActorVisual { Name = "Logo", Visible = false };
        sprites.AddChild(_logoPicture);
        sprites.MoveChild(_logoPicture, StarField().GetIndex() + 1);
        _logoPicture.Bind(Session.Content);
        _logoPicture.Show(Data().Logo);
        _logoCrossfade = null;
        _logoPieceColours = ContentLibrary.Made(DataFile, () => ColourChange.From(Data().LogoPieceColours));
        _phase = Phase.Logo;
    }

    private CinematicSprite LogoPart(Node2D sprites, string timeline, int x, int y)
    {
        CinematicSprite part = CinematicSprite.Of(Session.Content, _timelines.Get(timeline), PixelPosition.FromWhole(x, y));
        sprites.AddChild(part);
        return part;
    }

    /// <summary>
    /// Plays one update of the emblem and returns whether it is whole: its halves fly in, faster and faster, and
    /// land; its circles appear; and then its pieces give way, a step at a time, to its finished picture.
    /// </summary>
    private bool StepLogo()
    {
        // The crossfade takes a step from the update after the grey-out, before the pieces move and play, which they go
        // on doing until its last step.
        if (_logoCrossfade is { } crossfade)
        {
            crossfade.Step();
            (_logoPicture ?? throw NotEntered()).Visible = true;
            if (crossfade.IsOnLastStep)
            {
                foreach (CinematicSprite piece in _logoHalves.Select(half => half.Half).Concat(_logoCircles))
                    piece.QueueFree();
                _logoHalves.Clear();
                _logoCircles.Clear();
                return true;
            }
        }

        for (int index = 0; index < _logoHalves.Count; index++)
        {
            (CinematicSprite half, int landX, int landY, int way, int speed, bool settled) = _logoHalves[index];
            if (!settled)
            {
                half.Place += PixelOffset.FromWhole(speed * way, -speed * way);
                bool reached = way < 0 ? half.Place.X.Whole <= landX : half.Place.X.Whole >= landX;
                if (reached)
                    half.Place = PixelPosition.FromWhole(landX, landY);
                _logoHalves[index] = (half, landX, landY, way, reached ? speed : speed + 2, reached);
            }

            half.Step();
        }

        foreach (CinematicSprite circle in _logoCircles)
        {
            foreach (string cue in circle.Step())
            {
                if (cue != "grey_out")
                    throw new InvalidOperationException($"The emblem gives the cue \"{cue}\", which the ending does not know.");
                BeginLogoCrossfade();
            }
        }

        // Until the crossfade takes them over, each piece shows the colours it is loaded with on whatever picture it now shows.
        if (_logoCrossfade is null)
        {
            ColourChange pieceColours = _logoPieceColours ?? throw NotEntered();
            foreach (CinematicSprite piece in _logoHalves.Select(half => half.Half).Concat(_logoCircles))
                pieceColours.ShowOn(piece, LogoColoursSource);
        }

        return false;
    }

    /// <summary>
    /// Sets the crossfade from the emblem's pieces to its finished picture going on its pieces and picture, its first step
    /// shown on the next update.
    /// </summary>
    private void BeginLogoCrossfade()
    {
        var crossfade = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().LogoCrossfade, LogoCrossfadeSource));
        crossfade.ShowOn(_logoPicture ?? throw NotEntered());
        foreach (CinematicSprite piece in _logoHalves.Select(half => half.Half).Concat(_logoCircles))
            crossfade.ShowOn(piece);
        _logoCrossfade = crossfade;
    }

    /// <summary>
    /// Starts typing one of her last pieces of text. The share of items found, once typed and moved down, stays shown
    /// beneath her sign-off.
    /// </summary>
    private void BeginLastWords(string words, LastWordsLineData line, Phase phase)
    {
        CanvasLayer picture = _picture ?? throw NotEntered();
        LastWordsData lastWords = Data().LastWords;
        if (phase == Phase.ItemPercentage)
            _wordsDrop = 0;
        _lastWords = new PixelText
        {
            Name = "LastWords", Font = PixelFont.Read(Session.Content, line.Font), Position = new Vector2(0, line.Y + _wordsDrop), Size = new Vector2(256, 0),
            HorizontalAlignment = HorizontalAlignment.Center, Text = Session.Text.Get(words), VisibleCharacters = 0,
        };
        picture.AddChild(_lastWords);
        // The typing begins on the update after this one, which starts its delay.
        (_typed, _typeWait, _percentageShown, _phase) = (0, 1 + TypingDelay, false, phase);
        if (phase != Phase.ItemPercentage)
            return;

        PlacedFontData figures = lastWords.Percentage;
        _percentage = new PixelText
        {
            Name = "Percentage", Font = PixelFont.Read(Session.Content, figures.Font), Position = new Vector2(figures.X, figures.Y), Visible = false,
        };
        picture.AddChild(_percentage);
        EndingSubtitleData subtitle = lastWords.JapaneseSubtitle;
        _subtitle = new Node2D { Name = "Subtitle", Visible = false };
        PlacedWords.Lay(_subtitle, subtitle.Words, Session.Content, Session.Text);
        picture.AddChild(_subtitle);
    }

    /// <summary>
    /// Whether it has shown all it shows: its sign-off typed in full, its last letter having had its while, after which
    /// it shows the same until a button is pressed.
    /// </summary>
    public bool IsAtRest => _phase == Phase.FinalMessage && _lastWords is { } words && _typed >= words.Text.Length && _typeWait == 0;

    /// <summary>
    /// Types the next letter when it is due, and returns whether the text is all there and its last letter has had
    /// its while.
    /// </summary>
    private bool StepLastWords()
    {
        PixelText words = _lastWords ?? throw NotEntered();
        _typeWait = Math.Max(0, _typeWait - 1);
        if (_typeWait > 0)
            return false;
        if (_typed >= words.Text.Length)
            return true;
        _typed++;
        while (_typed < words.Text.Length && char.IsControl(words.Text[_typed]))
            _typed++;
        words.VisibleCharacters = _typed;
        _typeWait = TypingLetterUpdates;
        return false;
    }
}
