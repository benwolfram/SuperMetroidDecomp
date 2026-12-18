using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// The end of the opening: Samus's gunship flying to the space colony. It is seen from in front, rushing at the
/// view through the stars until it fills it; then, after a flash of white, from behind, shrinking toward the station
/// among drifting asteroids; and then the colony's name is typed out and the screen goes dark.
/// </summary>
/// <remarks>
/// The data names the gunship's pictures ("front_floor", "rear_floor"), the "flight_backdrop" colour, the timeline
/// and place of the "stars" it rushes through, what is seen from behind it ("rear_view": each thing's name, which
/// is the name of its timeline and place, how far it drifts each update, and whether it drifts round a loop), the
/// name of the caption's words ("caption"), the font they are typed in ("caption_font"), and the picture of the
/// caption's second wording ("caption_second_picture"), with the places "caption" and "caption_second".
/// </remarks>
public partial class Intro
{
    private enum Flight
    {
        AskingForMusic,
        WaitingForMusic,
        FlyingIntoCamera,
        FlyingTowardCeres,
        Caption,
        FadingOut,
        Finished,
    }

    /// <summary>
    /// How many updates each of the caption's letters shows before the next, how long its second wording shows before
    /// the hold, and how long the whole caption is then held.
    /// </summary>
    private const int CaptionLetterUpdates = 16, CaptionSecondUpdates = 1, CaptionHoldUpdates = 128;

    /// <summary>How many steps the white flash into the view from behind goes in, one an update: the cartridge's thirty-one levels of added white.</summary>
    private const int FlashLevels = 31;

    /// <summary>The point of the gunship's picture that stays put as it turns.</summary>
    private static readonly Vector2 FlightCentre = new(56, 24);

    /// <summary>How wide the loop is that what drifts round one drifts round.</summary>
    private const int DriftLoopWidth = 512;

    private readonly List<CinematicSprite> _rearView = [];

    /// <summary>The stars seen from behind the gunship, which those beyond the standard screen's sides move with.</summary>
    private const string RearStars = "rear_stars";

    /// <summary>The stars beyond the standard screen's sides through the flight.</summary>
    private SpaceBeyond? _spaceBeyond;

    /// <summary>The stars the ones beyond the standard screen's sides move with, and where those lay when they began to.</summary>
    private CinematicSprite? _spaceStars;

    private Vector2 _spaceStarsFrom;
    private Flight _flight;
    private TurningFloor? _gunship;
    private CinematicSprite? _stars;
    private Node2D? _flightSprites;
    private ScreenFade? _flash;
    private PixelText? _caption;
    private Sprite2D? _captionSecond;
    private double _flightScrollX, _flightScrollY;
    private double _starsSpeed;
    private int _flightSize;
    private int _flightAngle;
    private int _captionShown;
    private int _captionWait;
    private bool _captionHeld;

    /// <summary>Sets up the flight, in the dark; it asks for its music on its first update.</summary>
    private void BeginFlight()
    {
        var layer = new ScreenLayer { Name = "Flight", Layer = 3 };
        AddChild(layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(Data().FlightBackdrop) };
        layer.AddChild(backdrop);
        _flightSprites = new Node2D { Name = "Sprites" };
        layer.AddChild(_flightSprites);
        // Beyond the standard screen's sides space shows stars, behind everything, moving as the stars in it do (#4435).
        _spaceBeyond = new SpaceBeyond { Name = "SpaceBeyond", Picture = Session.Content.LoadTexture(Data().SpaceBeyond) };
        _flightSprites.AddChild(_spaceBeyond);
        _stars = Sprite("stars", "stars");
        _flightSprites.AddChild(_stars);
        FollowInSpace(_stars);
        _gunship = new TurningFloor { Name = "Gunship", Repeats = false, Picture = Data().FrontFloor };
        layer.AddChild(_gunship);
        _gunship.Setup(Session.Content, new Vector2I(256, 224));
        PlaceData captionAt = Place("caption");
        _caption = new PixelText
        {
            Name = "Caption", Font = PixelFont.Read(Session.Content, Data().CaptionFont), Position = new Vector2(captionAt.X, captionAt.Y),
            Text = Session.Text.Get(Data().Caption), VisibleCharacters = 0, Visible = false,
        };
        layer.AddChild(_caption);
        _captionSecond = Picture("CaptionSecond", Data().CaptionSecondPicture, "caption_second");
        PlacedWords.Lay(_captionSecond, Data().CaptionSecondWords, Session.Content, Session.Text);
        _captionSecond.Visible = false;
        layer.AddChild(_captionSecond);
        _flash = new ScreenFade { Name = "Flash", Layer = 4, Colour = Colors.White, Levels = FlashLevels };
        AddChild(_flash);

        (_flightScrollX, _flightScrollY, _flightSize, _flightAngle, _starsSpeed) = (-72, -104, 512, 224, -4);
        _flight = Flight.AskingForMusic;
        ShowGunship();
    }

    /// <summary>The flicker of the gunship's engine, from the update the view from behind is set up; none before.</summary>
    private ColourSteps? _engineFlicker;

    /// <summary>The blinking of the station's navigation lights, from the same update; none before.</summary>
    private ColourSteps? _navigationLights;

    /// <summary>Plays one update of the flight and returns whether it is over.</summary>
    private bool StepFlight()
    {
        ScreenFade fade = _fade ?? throw NotEntered();
        CinematicSprite stars = _stars ?? throw NotEntered();
        switch (_flight)
        {
            case Flight.AskingForMusic:
                // The old flight asks for its music on the update after the opening's fade reaches black, not on that update.
                Compatibility.CartridgeSounds.Of(Session).AskMusicSet("ceres");
                Session.Sounds.RequestMusic(Music.CeresFlight, SceneMusicWait);
                _flight = Flight.WaitingForMusic;
                break;

            case Flight.WaitingForMusic:
                // The flight is shown once the music asked for has all been carried out; the stars play on while it waits.
                if (Session.Sounds.HasQueuedMusic)
                    break;
                fade.FadeIn(1);
                fade.Step();
                _flight = Flight.FlyingIntoCamera;

                // The old flight's rush already runs on the update it finds the music ready, before the gunship draws back.
                Rush(stars);
                break;

            case Flight.FlyingIntoCamera:
                if (_flightSize >= 32)
                {
                    _flightSize -= 16;
                }
                else
                {
                    TurnToRearView();
                    break;
                }

                Rush(stars);
                break;

            case Flight.FlyingTowardCeres:
                (_flash ?? throw NotEntered()).Step();
                _flightScrollX -= 0.125;
                if (_flightSize < 3072)
                    _flightSize += 16;
                else if (_flightSize < 8192)
                    _flightSize += 32;
                else
                    BeginCaption();
                break;

            case Flight.Caption:
                StepCaption(fade);
                break;

            case Flight.FadingOut:
                fade.Step();
                if (fade.IsDone)
                    _flight = Flight.Finished;
                break;

            case Flight.Finished:
                return true;

            default:
                throw new InvalidOperationException($"The flight to the colony has no stage {_flight}.");
        }

        if (_flight is Flight.FlyingTowardCeres or Flight.Caption or Flight.FadingOut)
        {
            foreach (CinematicSprite seen in _rearView)
                seen.Step();

            // The engine's flicker and the station's lights take their turn after what is seen has taken its own,
            // from the update the view from behind is set up.
            _engineFlicker?.Step();
            _navigationLights?.Step();
        }
        else if (_flight != Flight.Finished)
        {
            stars.Step();
        }

        SpaceBeyond beyond = _spaceBeyond ?? throw NotEntered();
        beyond.Scroll = (_spaceStars ?? throw NotEntered()).Position - _spaceStarsFrom;
        ShowGunship();
        return false;
    }

    /// <summary>The stars beyond the standard screen's sides move from now on as <paramref name="stars"/> do, from where they lie now.</summary>
    private void FollowInSpace(CinematicSprite stars)
    {
        (_spaceStars, _spaceStarsFrom) = (stars, stars.Position);
        (_spaceBeyond ?? throw NotEntered()).Scroll = Vector2.Zero;
    }

    /// <summary>The stars rush past, faster and faster, and the gunship with them.</summary>
    private void Rush(CinematicSprite stars)
    {
        _starsSpeed += 0.5;
        stars.Place += new PixelOffset(Pixels.FromNumber(_starsSpeed), Pixels.FromNumber(_starsSpeed));
        _flightScrollX += _starsSpeed;
        _flightScrollY += _starsSpeed;
    }

    /// <summary>The view cuts, in a flash of white, to behind the gunship as it makes for the station.</summary>
    private void TurnToRearView()
    {
        (_flightScrollX, _flightScrollY, _flightAngle) = (-32, -128, 32);
        (_stars ?? throw NotEntered()).Visible = false;
        TurningFloor gunship = _gunship ?? throw NotEntered();
        gunship.Picture = Data().RearFloor;
        gunship.Setup(Session.Content, new Vector2I(256, 224));
        Node2D sprites = _flightSprites ?? throw NotEntered();

        // The gunship's engine flickers on its picture, and the station's lights blink on what the data says is lit.
        _engineFlicker = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().EngineFlicker, "EngineFlicker"));
        _engineFlicker.ShowOn(gunship);
        _navigationLights = ContentLibrary.Made(DataFile, () => new ColourSteps(Data().NavigationLights, "NavigationLights"));

        // The data lists what is seen from the nearest to the farthest; the farthest is laid down first.
        foreach (RearViewData thing in Enumerable.Reverse(Data().RearView))
        {
            string name = thing.Name;
            CinematicSprite seen = Sprite(name, name);
            seen.Velocity = new PixelVelocity(thing.Drift, Pixels.Zero);
            seen.LoopWidth = thing.Loops ? DriftLoopWidth : 0;
            sprites.AddChild(seen);
            if (name == RearStars)
                FollowInSpace(seen);
            _rearView.Add(seen);
            if (!thing.Lit)
                continue;
            foreach (IRecoloured visual in seen.FindChildren("*", owned: false).OfType<IRecoloured>())
                _navigationLights.ShowOn(visual);
        }

        ScreenFade flash = _flash ?? throw NotEntered();
        flash.FadeOut(1);
        flash.Step();
        flash.FadeIn(FlashLevels);
        _flight = Flight.FlyingTowardCeres;
    }

    /// <summary>The gunship is lost in the distance, and the colony's name begins to be typed, its first letter at once.</summary>
    private void BeginCaption()
    {
        (_gunship ?? throw NotEntered()).Visible = false;
        (_caption ?? throw NotEntered()).Visible = true;
        (_flight, _captionShown, _captionHeld) = (Flight.Caption, 0, false);
        TypeCaptionLetter();
    }

    /// <summary>
    /// One update of the caption: each letter shows its while before the next; the last one's while past, the second
    /// wording shows a moment, where the language has one, and the whole caption is held before the screen fades.
    /// </summary>
    private void StepCaption(ScreenFade fade)
    {
        if (--_captionWait > 0)
            return;
        if (_captionShown < (_caption ?? throw NotEntered()).Text.Length)
        {
            TypeCaptionLetter();
            return;
        }

        if (!_captionHeld)
        {
            _captionHeld = true;
            _captionWait = CaptionHoldUpdates;
            if (!IsSubtitled)
                return;
            (_captionSecond ?? throw NotEntered()).Visible = true;
            _captionWait += CaptionSecondUpdates;
            return;
        }

        fade.FadeOut(FadeUpdates);
        _flight = Flight.FadingOut;
    }

    /// <summary>Shows the caption's next letter, a space coming with the letter after it.</summary>
    private void TypeCaptionLetter()
    {
        PixelText caption = _caption ?? throw NotEntered();
        string words = caption.Text;
        _captionShown++;
        while (_captionShown < words.Length && char.IsWhiteSpace(words[_captionShown - 1]))
            _captionShown++;
        caption.VisibleCharacters = _captionShown;
        _captionWait = CaptionLetterUpdates;
    }

    /// <summary>Shows the gunship as the view now has it.</summary>
    private void ShowGunship()
    {
        TurningFloor gunship = _gunship ?? throw NotEntered();
        if (!gunship.Visible)
            return;
        gunship.Turn(
            _flightAngle * Math.Tau / 256, Math.Max(_flightSize, 1) / 256.0, FlightCentre,
            new Vector2((float)Math.Floor(_flightScrollX), (float)Math.Floor(_flightScrollY)));
    }
}
