using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The title. It opens with cards of words typed a letter at a time, each followed by a move across its backdrop
/// seen from close to, the last by the backdrop drawing back to its own size; then the title fades in over it and the
/// copyright under that, and it rests. A press during the opening cuts it short. At rest it asks for Start, which goes to
/// the choice of saved game, and offers SETTINGS (the settings, which come back to it at rest; the page of mods is
/// among them, #4860) and QUIT (#4461), which asks first, in its corner, with UPDATE once a newer full release is known,
/// which opens its page in the web browser (#4586): see <see cref="TitleRest"/> and <see cref="TitleRestLook"/>. Where
/// play is held to the cartridge's (TAS SYNC) it offers nothing, as the cartridge's does: a press goes to the choice of
/// saved game. Left alone for a while it shows its demos, a set of them at a time, and comes back from
/// its opening once a set has played through, or straight to its rest when a demo is cut short. The larva in its tube
/// on the backdrop pulses throughout. Not the cartridge's: the Wrecked Ship's low haze lies over the lab's floor (#4536)
/// and its green screens give off a flickering light (#4537); REBIRTH stands under the logo, faded in by the logo's own
/// steps once the logo is up; and where the lighting is on, a press that cuts the opening short brings the title in by
/// its lit entrance (<see cref="TitleEntrance"/>), not by the cartridge's plain fade, and it rests lit as the entrance
/// ended, as it does when it comes back to its rest. Where play is held to the cartridge's, none of these show.
/// </summary>
/// <remarks>
/// Its data names its "music" at rest, asked for when the opening is cut short; its "backdrop" colour; its "floor",
/// the picture behind the title, with the point of the floor its top-left corner lies at ("floor_corner": the room the
/// title shows goes on around it, for a display wider than the standard screen), how much of it there is to each pixel
/// of the screen at rest ("floor_per_pixel"), the point of it that stays put
/// ("floor_centre") and how far it is moved at rest ("floor_scroll"); the "baby" on the floor (where, and its
/// "timeline"); how many updates it is left alone before it
/// shows a demo ("demo_after_updates"); its "demo_sets", each a list of the files of its demos, and the
/// "completed_demo_sets" that follow them once the game has been completed; and its "opening":
/// its "music"; how long each letter of a card but the last shows before the next is typed ("letter_updates") and
/// how far the letters typed move as each further one is ("letter_scroll"); its "steps" in turn, each a "card" (the
/// updates before its first letter, "opening_updates"; how long its last shows, "hold_updates"; and its "letters",
/// each a picture and where its corner goes as it is typed, a space having no picture), a "pan" (how much of the
/// floor there is to a pixel, "floor_per_pixel"; where it starts, "x" and "y"; how far it moves each update,
/// "move_x" and "move_y"; and when it "ends": "x_below" or "y_at_least" the number "at") or a "zoom" (the same
/// start, and how much more of the floor there is to a pixel, "grows_by", on every so many updates, "every", until
/// the floor is its own size); the "haze" over the floor (<see cref="Effects.TitleHaze"/>) and the lab's green
/// "screens" (<see cref="TitleScreenLight"/>); the "logo" and the "copyright" as they fade in (each a place, a "picture" and a "fade", steps of colours whose
/// first look shows on the update each first shows) and
/// how long each is given ("logo_hold", "copyright_hold"); and how long the fades take when the opening is cut
/// short ("skip_fade_updates") and when the title is left ("leave_fade_updates"), and the levels of brightness the
/// latter goes through ("leave_fade_levels").
/// </remarks>
public partial class TitleMode : GameMode
{
    private readonly Beginning _beginning;

    /// <summary>The title, from its opening, as the game starts or starts again.</summary>
    public TitleMode()
    {
    }

    /// <summary>The title, begun as <paramref name="beginning"/> says.</summary>
    public TitleMode(Beginning beginning) => _beginning = beginning;

    /// <summary>How the title begins.</summary>
    public enum Beginning
    {
        /// <summary>From its opening, as the game starts or starts again: the random numbers start over.</summary>
        Afresh,

        /// <summary>From its opening, once a set of demos has played through: the random numbers run on.</summary>
        AfterDemos,

        /// <summary>Straight at its rest, as a demo comes back cut short and as the settings are left.</summary>
        AtRest,
    }

    /// <summary>The data file of what the title shows, as the game has it: its demos among it (<see cref="DemoReel"/>).</summary>
    public const string StandardDataFile = "menus/title.json";

    /// <summary>The data file of what it shows.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = StandardDataFile;

    /// <summary>What the title is doing.</summary>
    private enum Doing
    {
        /// <summary>Typing a card.</summary>
        Card,

        /// <summary>Moving across the floor.</summary>
        Pan,

        /// <summary>Drawing back from the floor.</summary>
        Zoom,

        /// <summary>The title is fading in.</summary>
        Logo,

        /// <summary>The copyright is fading in.</summary>
        Copyright,

        /// <summary>The skip has gone dark, and the title is put at its rest.</summary>
        Rebuilding,

        /// <summary>The lit entrance plays, after a skip, where the lighting is on and play is not held to the cartridge's.</summary>
        Entering,

        /// <summary>At rest.</summary>
        Resting,

        /// <summary>Going dark on the way to the choice of saved game.</summary>
        ToSavedGames,

        /// <summary>Going dark on the way to the settings.</summary>
        ToSettings,

        /// <summary>Going dark on the way to the page of mods, from the cartridge's title's menu.</summary>
        ToMods,

        /// <summary>Going dark on the way out of the game.</summary>
        ToQuit,

        /// <summary>Going dark on the way to a demo.</summary>
        ToDemo,
    }

    private TitleData? _data;
    private TurningFloor? _floor;
    private CinematicSprite? _baby;

    /// <summary>
    /// The larva's rim, in the lit title alone: its shape again a pixel to each side behind it, drawn flat in the tank's
    /// cold light, so that while it is unlit its outline catches the light about it.
    /// </summary>
    private CinematicSprite[] _babyRim = [];

    /// <summary>What the larva's rim is drawn with: its shape flat in one colour (<see cref="TintUniform"/>).</summary>
    private ShaderMaterial? _babyRimLook;

    private static readonly StringName TintUniform = "tint";

    /// <summary>The larva's rim drawn flat in one colour: its shape, in the tint.</summary>
    private const string FlatCode = """
        shader_type canvas_item;
        uniform vec4 tint;
        void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }
        """;

    /// <summary>The Wrecked Ship's haze over the floor, with 3D effects on; hidden while the lab shows lit.</summary>
    private CanvasItem? _haze;

    /// <summary>The lights of the lab's green screens, with the lighting on (#4537); none with it off.</summary>
    private TitleScreenLight[] _screenLights = [];
    private Node2D? _card;
    private CinematicSprite? _logo;
    private CinematicSprite? _copyright;

    /// <summary>The steps of colours the title and the copyright come up by, each shown on its one picture.</summary>
    private ColourSteps? _logoFade;
    private ColourSteps? _copyrightFade;

    /// <summary>REBIRTH under the logo, and the logo's steps of colours it fades in by; none where play is held to the cartridge's.</summary>
    private RebirthLettering? _rebirth;

    /// <summary>Where the logo and REBIRTH lie, unknocked (<see cref="Strike"/>).</summary>
    private Vector2 _logoAt, _rebirthAt;
    private ColourSteps? _rebirthFade;
    private ScreenFade? _fade;

    /// <summary>
    /// The lab as the lit entrance lights it, the lighting on and play not held to the cartridge's: brought in by a skip
    /// where the title comes in from its opening, shown lit at once where it comes back to its rest
    /// (<see cref="TitleEntrance.LightingOf"/>); and what holds the logo, opening it from the middle as the entrance
    /// has it. None where the lab shows unlit.
    /// </summary>
    private TitleEntranceLight? _entranceLight;
    private Control? _logoClip;

    /// <summary>How many updates of the lit entrance have played, which goes on counting at rest as its lights do; whether the lab shows lit.</summary>
    private int _entered;
    private bool _lit;

    /// <summary>
    /// The lit entrance's sound without its theme, the project's own, whole from its first update to its last echo: made
    /// from code at extraction (<c>TitleSounds</c>), as the title's other sounds are.
    /// </summary>
    private const string EntranceSound = "menus/title/sounds/title_entrance.ogg", EntranceChannel = "entrance", BuzzChannel = "entrance_buzz", LampsChannel = "entrance_lamps", VentChannel = "entrance_vent", CryChannel = "entrance_cry", LogoChannel = "entrance_logo", StirChannel = "entrance_stir", LeftMonitorChannel = "monitor_left", RevealDarkChannel = "entrance_reveal_dark", RevealSwellChannel = "entrance_reveal_swell";

    /// <summary>
    /// How many updates of the opening have played; and whether the entrance's theme has begun under it, so that the
    /// entrance the opening runs into goes on with it rather than starting it again.
    /// </summary>
    private int _openingAge;
    private bool _themePlaying;

    /// <summary>The lit opening's scene under way (<see cref="TitleCloseUps"/>) and how many updates it lasts.</summary>
    private int _closeUp, _closeUpLasting;

    /// <summary>How far into the theme its music is, in seconds, while it plays (<see cref="TitleEntrance.ThemeAfterUpdate"/>); below none while it doesn't.</summary>
    private double _themeAt = -1;

    /// <summary>How many updates the lab has been powering down since the title was left lit; below none until it is.</summary>
    private int _leaving = -1;

    /// <summary>
    /// The theme left playing under the settings (<see cref="_ExitTree"/>): the session it plays in, how far into it the
    /// music was, and when, in milliseconds. Another session's is not taken up: its theme is not playing.
    /// </summary>
    private static (GameSession Session, double At, ulong LeftAt)? s_themeCarried;

    /// <summary>How far into the theme its music is, while it plays.</summary>
    private double? Music => _themeAt >= 0 ? _themeAt : null;

    /// <summary>The intro's typewriter, heard as a card's letters are typed where the theme is the opening's music, which has none of its own.</summary>
    private string? _typingSound;

    /// <summary>Whether the opening plays to the entrance's theme in place of its own music.</summary>
    private bool OnTheTheme => _entranceLight is not null && EntranceHasMusic;

    /// <summary>
    /// Whether the opening is the title's own, lit (<see cref="TitleCloseUps"/>), the lighting on and REBIRTH INTRO on;
    /// off, the cartridge's opening plays, unlit, and gives way to the lit entrance as it ends.
    /// </summary>
    private bool RebirthOpening => _entranceLight is not null && PlayerSettings.RebirthIntro.In(Session.Settings);

    /// <summary>
    /// Whether the assets have the entrance's theme (<see cref="TitleEntrance.ThemeMusic"/>), the cartridge's music for
    /// the title's opening, played under the lit opening and entrance on the channel of its own, REBIRTH striking in
    /// on its beat. Without it, as where checks run on no assets, the entrance plays its own sound; and where a player's
    /// own track is played in its place, whose bars and loop are not the cartridge's, the title's are not timed to it.
    /// </summary>
    private bool EntranceHasMusic => _entranceHasMusic ??= Session.Content.Has(ThemeFile) && !Session.Content.HasPlayersTrack(ThemeFile);
    private bool? _entranceHasMusic;

    /// <summary>The file of the entrance's theme in the music folder.</summary>
    private string ThemeFile => $"{Session.Definition.MusicFolder}/{TitleEntrance.ThemeMusic}.ogg";

    /// <summary>
    /// Plays the title's own sound at <paramref name="path"/>, made at extraction, on <paramref name="channel"/>: read
    /// once and kept, so that no update of the opening reads a file; or nothing where the assets have not got it, as
    /// where checks run on no assets.
    /// </summary>
    private void PlayOwn(string channel, string path)
    {
        if (!_ownSounds.TryGetValue(path, out AudioStream? sound))
            _ownSounds[path] = sound = Session.Content.Has(path) ? Session.Content.LoadSound(path) : null;
        if (sound is not null)
            Session.Sounds.PlayMade(channel, sound);
    }

    private readonly Dictionary<string, AudioStream?> _ownSounds = new(StringComparer.Ordinal);

    /// <summary>Stops the sounds of the lit opening's scenes, which a press cuts short.</summary>
    private void StopOpeningSounds()
    {
        foreach (string channel in (string[])[StirChannel, VentChannel, BuzzChannel, LeftMonitorChannel])
            Session.Sounds.StopMade(channel);
    }

    /// <summary>Stops the lit entrance's own sounds, but its theme, which a press cuts short.</summary>
    private void StopEntranceSounds()
    {
        foreach (string channel in (string[])[LampsChannel, BuzzChannel, CryChannel, LogoChannel, RevealDarkChannel, RevealSwellChannel])
            Session.Sounds.StopMade(channel);
    }

    /// <summary>
    /// Plays the entrance's theme from <paramref name="from"/> seconds into it, looping on its own loop, as the
    /// music: a player's own recording of it in its place, if they have one.
    /// </summary>
    private void PlayTheme(double from)
    {
        _theme ??= Session.Content.LoadMusic(ThemeFile, loops: true);
        Session.Sounds.PlayMade(EntranceChannel, _theme, music: true, gain: TitleEntrance.ThemeGain, from: from);
        _themeAt = from;
    }

    private AudioStream? _theme;

    /// <summary>Whether it is at rest, offering to begin, come in from its opening or from wherever it was left for.</summary>
    public bool IsAtRest => _doing == Doing.Resting && _fade is { IsDone: true };
    private Doing _doing;
    private bool _skipping;
    private int _step;
    private int _age;

    /// <summary>Updates since the lit opening's first scene began, the cards between going on: how long its capsule's cold has been pouring (<see cref="TitleCloseUps.VentsAt"/>).</summary>
    private int _opened;
    private int _typed;
    private int _hold;
    private double _perPixel;
    private Vector2 _pan;
    private int _idle;
    private bool _starting;

    /// <summary>
    /// What it shows at rest, where play is not held to the cartridge's, and where it stands there; the tap on a button
    /// of it waiting out its flash; and the options' data, whose sounds it makes.
    /// </summary>
    private TitleRestLook? _look;
    private TitleRest _rest;
    private TitleSpot? _tapped;
    private readonly TapTake _tapTake = new();
    private OptionsMenuData? _menuData;

    /// <summary>
    /// Whether the title is the game's own (<see cref="Remade"/>), decided as it is shown: its lit opening and entrance,
    /// REBIRTH, and PRESS START at its rest; otherwise the cartridge's, with the menu beneath the logo.
    /// </summary>
    private bool _remade;

    /// <summary>
    /// The menu beneath the logo at rest where the title is the cartridge's and play is not held to the cartridge's
    /// (REBIRTH INTRO off): PLAY, SETTINGS, MODS, UPDATE once a newer release is known, and QUIT, and its cursor.
    /// </summary>
    private MenuRows? _menu;
    private CinematicSprite? _cursor;
    private ScreenLayer? _menuLayer;
    private List<Choice> _offered = [];
    private Choice _choice;

    /// <summary>The choice of the cartridge's title's menu left for the settings or the mods, which the title comes back to it on.</summary>
    private static Choice s_choiceLeft;

    /// <summary>What the cartridge's title's menu offers, top to bottom.</summary>
    private enum Choice
    {
        /// <summary>The choice of saved game.</summary>
        Play,

        /// <summary>The settings.</summary>
        Settings,

        /// <summary>The page of mods (#4860).</summary>
        Mods,

        /// <summary>The page of a full release newer than the game, offered only once there is one (#4586).</summary>
        Update,

        /// <summary>Out of the game.</summary>
        Quit,
    }

    /// <summary>Where the menu's names stand across, and where its first row stands down: between the title and the copyright.</summary>
    private const int MenuNameX = 100, MenuFirstRowY = 104;

    /// <summary>
    /// Whether the title is the game's own, remade (REBIRTH INTRO, <see cref="PlayerSettings.RebirthIntro"/>): its lit
    /// opening and entrance, REBIRTH under the logo, its own sounds, and PRESS START at its rest with SETTINGS, which
    /// MODS is opened from. Off, or where play is held to the cartridge's, the title is the cartridge's.
    /// </summary>
    public static bool Remade(GameSession session) => CartridgePlay.Allows(session, PlayerSettings.RebirthIntro);

    /// <summary>Stops the entrance's sound or theme as the title is left, which plays on past the entrance's end.</summary>
    public override void _ExitTree()
    {
        if (_lit)
        {
            // Left for the settings, the theme plays on under them and is picked up where it is on coming back.
            s_themeCarried = _doing == Doing.ToSettings && EntranceHasMusic && _themeAt >= 0 ? (Session, _themeAt, Time.GetTicksMsec()) : null;
            if (s_themeCarried is null)
                Session.Sounds.StopMade(EntranceChannel);
            StopOpeningSounds();
            StopEntranceSounds();
        }
        base._ExitTree();
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        // The title begun afresh, as the game starts or starts again after a game is left, is no game's: the last
        // game is forgotten, its layer of settings with it, so that the title and the options laid over it go by the
        // player's own settings.
        if (_beginning == Beginning.Afresh)
            Session.BeginAgain();

        // However it is come to, the title shows the looks as the settings have them and lays the mods switched on, not a
        // game's own (#4974): it is no recording, so a mod that changes play that a demo played before it set aside is laid again, and the
        // game begun from it has it (the randomizer's page, Redux's physics).
        Session.LeaveGameMods();
        Game.Settings.ShownSettings.Apply(Session);

        _data = new TitleData();
        Session.Content.ReadData(DataFile, _data.Deserialize);
        var layer = new ScreenLayer { Name = "Screen" };
        AddChild(layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(_data.Backdrop) };
        layer.AddChild(backdrop);
        _floor = new TurningFloor { Name = "Floor", Repeats = false, Picture = _data.Floor, PictureCorner = (Vector2I)Place(_data.FloorCorner) };
        layer.AddChild(_floor);
        _floor.Setup(Session.Content, new Vector2I(256, 224));
        TitleOpeningData opening = _data.Opening;
        _remade = Remade(Session);
        // Not the cartridge's: the lab lit as the entrance a skip brings in lights it, beneath the larva, which shows
        // itself; where the lighting is on and play is not held to the cartridge's. Its sounds are made as it is. The
        // title come back to at its rest shows the lab lit as the entrance ends, without them.
        TitleLighting lighting = TitleEntrance.LightingOf(_beginning, Session.Light.Shows(Look.Lighting) && _remade, CartridgePlay.Holds(Session));
        if (lighting != TitleLighting.Unlit)
        {
            _entranceLight = TitleEntranceLight.Of(_floor, Session.Content);
            _floor.AddChild(_entranceLight);
        }

        TitleBabyData baby = _data.Baby;
        FrameTimeline babyTimeline = ContentLibrary.Made(DataFile, () => FrameTimeline.From(baby.Timeline));
        if (_entranceLight is not null)
        {
            var flat = _babyRimLook = new ShaderMaterial { Shader = new Shader { Code = FlatCode } };
            flat.SetShaderParameter(TintUniform, Colors.Transparent);
            _babyRim = [.. new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }.Select(side =>
            {
                CinematicSprite rim = CinematicSprite.Of(Session.Content, babyTimeline, PixelPosition.FromWhole(baby.X + side.Item1, baby.Y + side.Item2));
                rim.Name = "BabyRim";
                rim.DrawWith(flat);
                _floor.AddChild(rim);
                return rim;
            })];
        }

        _baby = CinematicSprite.Of(Session.Content, babyTimeline, PixelPosition.FromWhole(baby.X, baby.Y));
        _baby.Name = "Baby";
        _floor.AddChild(_baby);
        // Not the cartridge's: the Wrecked Ship's low haze over the lab's floor, with 3D effects on (#4536), and the
        // light of its green screens, with the lighting on (#4537).
        if (Session.Light.Shows(Look.InDepth))
        {
            _haze = Effects.TitleHaze.Over(Session.Content, _data.Haze);
            _floor.AddChild(_haze);
        }

        if (Session.Light.Shows(Look.Lighting))
            _screenLights = [.. _data.Screens.Select((screen, index) => TitleScreenLight.Of(screen, index, _floor, Session.Content))];
        foreach (TitleScreenLight light in _screenLights)
            _floor.AddChild(light);
        _card = new Node2D { Name = "Card" };
        layer.AddChild(_card);
        (_logo, _logoFade) = Fading("Logo", opening.Logo);
        if (_entranceLight is null)
            layer.AddChild(_logo);
        else
        {
            // The entrance opens the logo from the middle out: it is drawn only within what holds it, which shows the
            // whole of it but as the entrance opens it.
            _logoClip = new Control { Name = "LogoClip", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
            var within = new Node2D { Name = "Within" };
            _logoClip.AddChild(within);
            within.AddChild(_logo);
            _logoAt = _logo.Position;
            layer.AddChild(_logoClip);
            OpenLogo(1);
        }

        // Not the cartridge's: REBIRTH under the logo and over the foot of its depth, in the logo's own colours, faded
        // in by the logo's own steps once the logo is up. Where the title is the cartridge's it has none.
        if (_remade)
        {
            _rebirth = RebirthLettering.Of(opening.Logo.Picture, new Vector2I(opening.Logo.X, opening.Logo.Y));
            _rebirthFade = ContentLibrary.Made(DataFile, () => new ColourSteps(opening.Logo.Fade, FadeName(_rebirth)));
            _rebirthFade.ShowOn(_rebirth);
            layer.AddChild(_rebirth);
            _rebirthAt = _rebirth.Position;
        }

        (_copyright, _copyrightFade) = Fading("Copyright", opening.Copyright);
        if (_remade)
            Outlined(_copyright, Session.Content.LoadTexture(opening.Copyright.Picture));
        layer.AddChild(_copyright);
        _fade = new ScreenFade { Name = "Fade", Layer = 20 };
        AddChild(_fade);
        if (!CartridgePlay.Holds(Session))
        {
            _menuData = new OptionsMenuData();
            Session.Content.ReadData(OptionsMenuLook.DataFile, _menuData.Deserialize);
            if (_remade)
            {
                _look = new TitleRestLook(Session, _menuData);
                layer.AddChild(_look);
            }
            else
            {
                LayMenu(layer);
            }
        }

        PlaceCopyright();
        // A theme carried into the settings plays on only into the lit title at rest.
        if (s_themeCarried is { } left && (left.Session != Session || !(_beginning == Beginning.AtRest && OnTheTheme)))
        {
            if (left.Session == Session)
                Session.Sounds.StopMade(EntranceChannel);
            s_themeCarried = null;
        }

        if (_beginning == Beginning.AtRest)
        {
            // Its music at rest, whichever it rested to before: the lights may have been switched on or off since. The
            // cartridge's title, come back to with its music still playing, keeps it on, as the cartridge's does.
            if (OnTheTheme)
                Session.Sounds.RequestMusic("");
            else if (Session.Sounds.Music.Length == 0)
                Session.Sounds.RequestMusic(_data.Music);
            Rest(rebuilt: true);
            if (_entranceLight is not null)
                RestLit();
            // Come back to its rest, the title plays its theme again from where the entrance's cut of it begins.
            if (OnTheTheme && s_themeCarried is { } carried)
            {
                _themeAt = TitleEntrance.ThemeAfter(carried.At, (Time.GetTicksMsec() - carried.LeftAt) / 1000.0);
            }
            else if (OnTheTheme)
            {
                PlayTheme(TitleEntrance.ThemeEntranceCut);
            }

            s_themeCarried = null;

            _fade.FadeIn(opening.SkipFadeUpdates);
            return;
        }

        // The title begun afresh starts on an update of its own; the one it rebuilds after a set of demos asks for its
        // music as it is rebuilt.
        _starting = _beginning == Beginning.Afresh;
        if (!_starting)
            AskForMusic(opening);
        Begin(0);

        // The opening shows the lab lit as the entrance leaves it, its lights breathing, until the entrance cuts them.
        if (RebirthOpening)
            RestLit();
        // The cartridge's opening plays as the cartridge's does, the lab unlit, until the entrance lights it.
        else if (_entranceLight is not null)
            _entranceLight.Visible = false;
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        PlaceCopyright();
        foreach (TitleScreenLight light in _screenLights)
            light.Step(Session.Light.Given);
        TitleData data = Data();
        TitleOpeningData opening = data.Opening;
        if (_starting)
        {
            // The cartridge's start, as the game starts or starts again, is an update by itself: it starts the random
            // numbers over from its power-on number and draws one, puts its queues of sounds and music back as at
            // power-on, forgets the explored maps it keeps, puts its demos back to the first of the first set and asks
            // for the opening's music. The opening plays from the update after. It is also the one thing that takes
            // from the view the parts of a pixel the last game left it: every game, demo and continued game after it
            // starts from what the one before left.
            _starting = false;
            Session.Camera.Place(0, 0);
            Session.Random.Restart(Compatibility.CartridgeRandom.PowerOn);
            Session.Clock.Restart();
            Session.Random.Next();
            Compatibility.CartridgeSounds.Of(Session).Reset();
            Compatibility.KeptExploredMaps.Of(Session).ClearAll();
            Session.Service<DemoSchedule>().StartOver(Session.Saves);
            AskForMusic(opening);
            return this;
        }

        // Every update of the old title draws a random number before anything else of it.
        Session.OpenUpdate();
        // The world is read a few rooms an update while the title plays, so that nothing after it waits to read it all;
        // not while the opening's scenes and the entrance play to their music, which a slow room would make stutter.
        if (_doing is not (Doing.Card or Doing.Pan or Doing.Zoom or Doing.Entering))
            Session.ReadWorldAhead(GameSession.ReadAheadEachUpdate);
        ScreenFade fade = _fade ?? throw NotShown();
        (_baby ?? throw NotShown()).Step();
        _cursor?.Step();
        foreach (CinematicSprite rim in _babyRim)
            rim.Step();
        // Once the lit entrance has played, the lab rests lit as it ended, its lights breathing on.
        if (_lit && _leaving < 0 && _doing is not (Doing.Entering or Doing.Card or Doing.Pan or Doing.Zoom))
            ShowLit(TitleEntrance.At(++_entered, EntranceHasMusic, Music, Still), whole: false);
        // The pointer pressed anywhere, or asking to go back, cuts the opening short as the buttons do (#4627).
        bool pressed = input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || input.AsksBack || input.Pointer.Pressed;
        if (_themeAt >= 0)
            _themeAt = TitleEntrance.ThemeAfterUpdate(_themeAt);
        if (_doing is Doing.Card or Doing.Pan or Doing.Zoom && ++_openingAge == TitleEntrance.OpeningThemeStart
            && OnTheTheme && RebirthOpening && !_skipping)
        {
            PlayTheme(0);
            _themePlaying = true;
        }

        switch (_doing)
        {
            case Doing.Card:
                StepCard(opening);
                break;
            case Doing.Pan:
                StepPan();
                break;
            case Doing.Zoom:
                StepZoom(opening);
                break;
            case Doing.Logo:
                (_logoFade ?? throw NotShown()).Step();
                StepRebirth();
                if (--_hold <= 0)
                {
                    // The copyright shows its first look on the update its hold begins.
                    _doing = Doing.Copyright;
                    _hold = opening.CopyrightHold;
                    (_copyright ?? throw NotShown()).Visible = true;
                    (_copyrightFade ?? throw NotShown()).Step();
                }

                break;
            case Doing.Copyright:
                (_logoFade ?? throw NotShown()).Step();
                StepRebirth();
                (_copyrightFade ?? throw NotShown()).Step();
                if (--_hold <= 0)
                    Rest(rebuilt: false);
                break;
            case Doing.Rebuilding:
                // The old game rebuilds the title at rest on the update after the skip's fade reaches black; the lit
                // entrance brings it in from there where it plays.
                Rest(rebuilt: true);
                if (_entranceLight is not null)
                    BeginEntrance();
                else
                    fade.FadeIn(opening.SkipFadeUpdates);
                return this;
            case Doing.Entering:
                // A press takes the entrance straight to its end, the title at rest as it ends.
                if (pressed)
                {
                    EndEntrance(cut: true);
                    return this;
                }

                _entered++;
                PlayEntranceSounds();
                ShowLit(TitleEntrance.At(_entered, EntranceHasMusic, Music, Still), whole: true);
                if (_entered >= TitleEntrance.Updates)
                    EndEntrance(cut: false);
                return this;
            case Doing.Resting:
                if (!fade.IsDone)
                {
                    fade.Step();
                    return this;
                }

                // At rest, now and then something happens of itself, heard as it starts.
                if (_lit && TitleEntrance.RestEventStartingOn(_entered) is { } happening && (!Still || happening == RestEventKind.Heave))
                {
                    PlayOwn(BuzzChannel, happening == RestEventKind.Heave ? TitleEntrance.HeavePath : TitleEntrance.BuzzPath);
                }

                if (_look is not null)
                    _look.Bars = Music is { } music ? TitleEntrance.BarsAt(music) : null;

                // Being left alone long enough wins over a press on the same update; not while it asks whether to quit.
                if (DemoSets(data).Count > 0 && !_rest.Asking && ++_idle >= data.DemoAfterUpdates)
                    (_doing, pressed) = (Doing.ToDemo, false);
                else if (_look is not null)
                {
                    if (StepRest(input) is not { } doing)
                        return this;
                    _doing = doing;
                }
                else if (_menu is not null)
                {
                    if (StepMenu(input) is not { } doing)
                        return this;
                    _doing = doing;
                }
                else if (pressed)
                    _doing = Doing.ToSavedGames;
                else
                    return this;

                // Leaving lit, the lab powers down first, its screens buzzing as they die, and the screen darkens as it
                // does (PowersDown).
                if (_lit)
                {
                    _leaving = 0;
                    PlayOwn(BuzzChannel, TitleEntrance.BuzzPath);
                    return this;
                }

                // Leaving, the screen darkens a level every so many updates, the first on the last of them.
                fade.Levels = opening.LeaveFadeLevels;
                fade.FadeOut(opening.LeaveFadeUpdates);
                return this;
            case Doing.ToSavedGames:
                if (PowersDown(opening))
                    return this;
                fade.Step();
                return fade.IsDone ? new FileSelectMode() : this;
            case Doing.ToSettings:
                if (PowersDown(opening))
                    return this;
                fade.Step();
                return fade.IsDone ? OptionsMenuMode.AtHome() : this;
            case Doing.ToMods:
                fade.Step();
                return fade.IsDone ? new ModsMode() : this;
            case Doing.ToQuit:
                if (PowersDown(opening))
                    return this;
                fade.Step();
                if (fade.IsDone)
                    GetTree().Quit();
                return this;
            case Doing.ToDemo:
                if (PowersDown(opening))
                    return this;
                fade.Step();
                if (!fade.IsDone)
                    return this;
                string demo = Session.Service<DemoSchedule>().FromTitle(DemoSets(data));
                Session.BeginAgain();
                return AttractDemoMode.Of(Session.Content, demo);
            default:
                throw new InvalidOperationException($"The title has nothing to do called {_doing}.");
        }

        // A press while the cards, the moves or the drawing back are going on cuts the opening short, unless it is
        // already cut short; the step this update ends in decides.
        if (pressed && !_skipping && _doing is Doing.Card or Doing.Pan or Doing.Zoom && _entranceLight is not null)
        {
            // Lit, a press cuts every light at once, as the opening's end does, and the entrance lights the lab again
            // from the dark, its theme jumping to where its own cut begins.
            Session.Sounds.RequestMusic("");
            StopOpeningSounds();
            _themePlaying = false;
            Rest(rebuilt: true);
            BeginEntrance();
            return this;
        }

        if (pressed && !_skipping && _doing is Doing.Card or Doing.Pan or Doing.Zoom)
        {
            _skipping = true;
            fade.FadeOut(opening.SkipFadeUpdates);
        }

        if (!_skipping)
            return this;

        // The opening goes on beneath the skip's fade, which steps after it, the first time on the update of the press.
        fade.Step();
        if (!fade.IsDone)
            return this;

        // Only a skip asks for the music at rest; the opening's own music runs on into it otherwise. The lit entrance
        // plays in silence but for its own sounds, and asks for it as it ends.
        Session.Sounds.RequestMusic(_entranceLight is null ? data.Music : "");
        // A press jumps the theme to where the entrance's own cut of it begins.
        StopOpeningSounds();
        _themePlaying = false;
        _skipping = false;
        _doing = Doing.Rebuilding;
        return this;
    }

    /// <summary>
    /// Plays one update at rest, where play is not held to the cartridge's (<see cref="TitleRest"/>): the game's own X,
    /// Select and Y are read from the buttons bound to them, so that the corner's marks name what is pressed. Says what
    /// the title goes on to do, if it leaves.
    /// </summary>
    private Doing? StepRest(GameInput input)
    {
        TitleRestLook look = _look ?? throw NotShown();
        bool updateOffered = Session.Service<ReleaseCheck>().NewerRelease is not null;
        look.Step(_rest, updateOffered);
        TitleSpot? over = look.SpotOf(input.Pointer);
        (int? marks, bool takes) = input.Pointer.Asks(over is { } spot ? (int)spot : null);
        TitleSpot? taken = takes ? over : null;

        // A tap on a button flashes it, and takes it once the flash has played (#4838); a tap anywhere else begins at once.
        bool button = taken is not null and not TitleSpot.Elsewhere;
        if (button && input.Pointer.Tapped)
            _tapped = taken;
        if (_tapTake.Taken(button, input.Pointer.Tapped, () => look.Flash(taken ?? TitleSpot.Elsewhere)))
            taken = button && !input.Pointer.Tapped ? taken : _tapped;
        else if (button)
            taken = null;

        // A button that confirms or starts as well begins, whatever of the game's own it is bound to too.
        IReadOnlyList<string> starts = [.. Session.Options.ButtonsOf(GameAction.Confirm.Name), .. Session.Options.ButtonsOf(GameAction.Pause.Name)];
        bool Pressed(string control) => Session.Options.Bindings.GetValueOrDefault(control) is { } buttons
            && input.ButtonsPressed.Any(button => buttons.Contains(button) && !starts.Contains(button));
        var press = new TitlePress(
            Start: input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause), Back: input.AsksBack,
            Settings: Pressed(Controls.X), Quit: Pressed(Controls.Select), Update: Pressed(Controls.Y),
            Across: input.WasAsked(GameAction.MenuLeft) || input.WasAsked(GameAction.MenuRight),
            Taken: taken, Marked: marks is null ? null : over);
        (TitleRest next, TitleTake take, TitleSound sound) = _rest.After(press, updateOffered);
        // The pointer moved, as a player choosing with it moves it, is not being left alone.
        if (input.Pointer.Moved)
            _idle = 0;
        if (sound != TitleSound.None)
        {
            _idle = 0;
            MenuSound(sound == TitleSound.Move ? menu => menu.MoveSound : menu => menu.SelectSound);
        }

        if (next != _rest)
        {
            _rest = next;
            look.Show(_rest, updateOffered);
        }

        switch (take)
        {
            case TitleTake.SavedGames:
                return Doing.ToSavedGames;
            case TitleTake.Settings:
                return Doing.ToSettings;
            case TitleTake.Quit:
                return Doing.ToQuit;
            case TitleTake.Update:
                // The release's page opens in the web browser; the title stays as it is.
                OS.ShellOpen(Session.Service<ReleaseCheck>().NewerRelease ?? throw new InvalidOperationException("UPDATE is taken with no newer release."));
                return null;
            default:
                return null;
        }
    }

    /// <summary>
    /// Begins the lit entrance, the title just put at its rest: the skip's black is taken away at once, the entrance
    /// coming up from its own dark; the haze and the screens' own light give way to the lab lit as it lights it, the
    /// screens' lights flickering on beneath it.
    /// </summary>
    private void BeginEntrance()
    {
        ScreenFade fade = _fade ?? throw NotShown();
        fade.FadeIn(1);
        fade.Step();
        _doing = Doing.Entering;
        _entered = 0;
        _lit = true;
        (_entranceLight ?? throw NotShown()).Visible = true;
        if (_haze is { } haze)
            haze.Visible = false;
        foreach (TitleScreenLight light in _screenLights)
            light.Visible = false;
        ShowLit(TitleEntrance.At(0, EntranceHasMusic, Music), whole: true);
    }

    /// <summary>
    /// Shows the lab lit as the lit entrance ends, without playing it, the title come back to at its rest: the haze and
    /// the screens' own light give way to it, as the entrance has them, and its lights breathe on from there.
    /// </summary>
    private void RestLit()
    {
        _lit = true;
        _entered = TitleEntrance.Updates;
        if (_haze is { } haze)
            haze.Visible = false;
        foreach (TitleScreenLight light in _screenLights)
            light.Visible = false;
        ShowLit(TitleEntrance.At(_entered, EntranceHasMusic, Music, Still), whole: false);
    }

    /// <summary>
    /// Ends the lit entrance, at its end or cut short by a press (<paramref name="cut"/>), which stops its sounds: the
    /// title rests as the entrance ends, and asks for its music.
    /// </summary>
    private void EndEntrance(bool cut)
    {
        // The theme plays on into the title at rest, and the music waits until it is left.
        if (cut && !EntranceHasMusic)
            Session.Sounds.StopMade(EntranceChannel);
        if (cut)
            StopEntranceSounds();
        // Cut before its first update, the theme had not begun: it begins here, from where the entrance's cut of it does.
        // Cut as the larva shows, the theme comes back from its dip.
        if (EntranceHasMusic)
            Session.Sounds.ChangeMadeGain(EntranceChannel, TitleEntrance.ThemeGain);
        if (EntranceHasMusic && !_themePlaying && _entered < 1)
        {
            PlayTheme(TitleEntrance.ThemeEntranceCut);
            _themePlaying = true;
        }

        _entered = Math.Max(_entered, TitleEntrance.Updates);
        ShowLit(TitleEntrance.At(_entered, EntranceHasMusic, Music, Still), whole: true);
        (_logo ?? throw NotShown()).Modulate = Colors.White;
        if (_rebirth is { } rebirth)
            rebirth.Modulate = Colors.White;
        (_copyright ?? throw NotShown()).Modulate = Colors.White;
        OpenLogo(1);
        _look?.Entered();
        Session.Sounds.RequestMusic(EntranceHasMusic ? "" : Data().Music);
        _doing = Doing.Resting;
        _idle = 0;
    }

    /// <summary>How dark the larva's unlit shape is drawn, and how much of what lies behind it shows through.</summary>
    private const float ShapeShade = 0.08f, ShapeShown = 0.95f;

    /// <summary>The larva's rim's colour, the tank's cold light, and how much of it shows while the larva is unlit.</summary>
    private static readonly Color RimColour = new(0.35f, 0.55f, 0.9f, 0.05f);

    /// <summary>Whether the player asked for less motion (<see cref="PlayerSettings.ReducedMotion"/>): the lights hold steady and nothing shakes.</summary>
    private bool Still => PlayerSettings.ReducedMotion.In(Session.Settings);

    /// <summary>
    /// Shows the lab lit as <paramref name="look"/> has it, the larva coming up by its own glow, the screens flickering
    /// as their own lights do; and, for the <paramref name="whole"/> entrance, the logo opening and burning, REBIRTH
    /// striking in, and PRESS START, the copyright and the corner coming in.
    /// </summary>
    private void ShowLit(TitleEntranceLook look, bool whole)
    {
        float Flicker(int screen) => !Still && screen < _screenLights.Length ? _screenLights[screen].Flicker : 1;
        (_entranceLight ?? throw NotShown()).Show(look, (Flicker(0), Flicker(1)), Session.Light.Given);
        // Unlit, the larva is only a dark shape in the glass; lit, it comes up by its own glow over it.
        float glow = 0.8f + 0.4f * look.Glow, shown = Math.Max(look.Larva, look.Shape), lit = shown > 0 ? look.Larva / shown : 0;
        var shape = new Color(ShapeShade, ShapeShade, ShapeShade * 1.3f);
        (_baby ?? throw NotShown()).Modulate = shape.Lerp(new Color(glow, glow, glow), lit) with { A = shown * (lit > 0 ? 1 : ShapeShown) };
        // Its rim catches the tank's light while it is a shape alone, and gives way to its own glow as it comes up.
        _babyRimLook?.SetShaderParameter(TintUniform, RimColour with { A = RimColour.A * look.Shape * (1 - lit) });
        if (!whole)
            return;
        OpenLogo(look.LogoOpen);
        (_logo ?? throw NotShown()).Modulate = new Color(look.LogoBright, look.LogoBright, look.LogoBright, look.LogoShown);
        if (_rebirth is { } rebirth)
            rebirth.Modulate = new Color(look.RebirthBright, look.RebirthBright, look.RebirthBright, look.RebirthShown);
        Strike(TitleEntrance.RebirthStrikeAt(look.Time, EntranceHasMusic, Still));
        (_copyright ?? throw NotShown()).Modulate = new Color(1, 1, 1, look.Copyright);
        _look?.Entering(look);
    }

    /// <summary>
    /// Stands REBIRTH <paramref name="strike"/>'s scale about its own middle, and knocks it and the logo as far as it
    /// says, from where each lies.
    /// </summary>
    private void Strike((float Scale, Vector2I Knock) strike)
    {
        (_logo ?? throw NotShown()).Position = _logoAt + strike.Knock;
        if (_rebirth is not { } rebirth || rebirth.Texture is not { } lettering)
            return;
        rebirth.Scale = new Vector2(strike.Scale, strike.Scale);
        rebirth.Position = _rebirthAt + strike.Knock + lettering.GetSize() * (1 - strike.Scale) / 2;
    }

    /// <summary>
    /// Opens the logo from the middle of the standard screen out, <paramref name="open"/> of the way: none of it at
    /// none, the width of a display 320 wide at all, and the whole of it on the widest display beyond.
    /// </summary>
    private void OpenLogo(float open)
    {
        if (_logoClip is not { } clip)
            return;
        const float Middle = 128, HalfWidest = 160, Far = 4096;
        float half = open >= 1 ? Far : HalfWidest * open;
        clip.Position = new Vector2(Middle - half, -Far);
        clip.Size = new Vector2(2 * half, 2 * Far);
        ((Node2D)clip.GetChild(0)).Position = -clip.Position;
    }

    /// <summary>Plays the lit entrance's theme, where the build has one, or else its own sound, as the entrance begins, on its first update; and the larva's cry as it comes up.</summary>
    private void PlayEntranceSounds()
    {
        if (EntranceHasMusic && _entered == TitleEntrance.LampsUpdate)
            PlayOwn(LampsChannel, TitleEntrance.LampsPath);
        if (EntranceHasMusic && _entered == TitleEntrance.RevealDarkUpdate)
            PlayOwn(RevealDarkChannel, TitleEntrance.RevealDarkPath);
        if (EntranceHasMusic && _entered == TitleEntrance.RevealSwellUpdate)
            PlayOwn(RevealSwellChannel, TitleEntrance.RevealSwellPath);
        if (EntranceHasMusic && _themeAt >= 0 && TitleEntrance.ThemeGainAt(_entered) != TitleEntrance.ThemeGainAt(_entered - 1))
            Session.Sounds.ChangeMadeGain(EntranceChannel, TitleEntrance.ThemeGainAt(_entered));
        // The entrance's own sound, played without the theme, has a cry of its own.
        if (EntranceHasMusic && _entered == TitleEntrance.CryUpdate)
            Session.Sounds.PlayMade(CryChannel, Session.Content.LoadSound($"{Session.Definition.SoundFolder}/{TitleEntrance.CrySound}.ogg"), gain: TitleEntrance.CryGain);
        if (EntranceHasMusic && _entered == TitleEntrance.BuzzUpdate)
            PlayOwn(BuzzChannel, TitleEntrance.BuzzPath);
        if (EntranceHasMusic && _entered == TitleEntrance.LogoSoundUpdate)
            PlayOwn(LogoChannel, TitleEntrance.LogoPath);
        if (_entered != 1 || _themePlaying)
            return;
        if (EntranceHasMusic)
            PlayTheme(TitleEntrance.ThemeEntranceCut);
        else
            PlayOwn(EntranceChannel, EntranceSound);
    }

    /// <summary>Lays the menu, hidden until the title rests, its cursor on the choice left for the settings or the mods where the title is come back to at its rest.</summary>
    private void LayMenu(ScreenLayer layer)
    {
        OptionsMenuData data = _menuData ?? throw NotShown();
        _menuLayer = layer;
        _cursor = CinematicSprite.Of(Session.Content, ContentLibrary.Made(OptionsMenuLook.DataFile, () => TimelineSet.From(OptionsMenuLook.DataFile, data.Timelines)).Get("cursor"), PixelPosition.Origin);
        _cursor.Name = "Cursor";
        _cursor.Visible = false;
        _choice = _beginning == Beginning.AtRest ? s_choiceLeft : Choice.Play;
        s_choiceLeft = Choice.Play;
        ShowChoices();
        layer.AddChild(_cursor);
    }

    /// <summary>
    /// Lays the menu's rows for the choices it offers now: UPDATE among them once a newer full release is known
    /// (<see cref="ReleaseCheck"/>), which may be after the menu was first laid. The cursor stays on its choice.
    /// </summary>
    private void ShowChoices()
    {
        ScreenLayer layer = _menuLayer ?? throw NotShown();
        _offered = [Choice.Play, Choice.Settings, Choice.Mods, .. Session.Service<ReleaseCheck>().NewerRelease is null ? Array.Empty<Choice>() : [Choice.Update], Choice.Quit];
        if (!_offered.Contains(_choice))
            _choice = Choice.Play;
        bool visible = _menu?.Visible ?? false;
        int at = _menu?.GetIndex() ?? layer.GetChildCount();
        if (_menu is { } laid)
        {
            layer.RemoveChild(laid);
            laid.QueueFree();
        }

        _menu = new MenuRows([.. _offered.Select(choice => new MenuRows.Row(Session.Text.Get(WordsOf(choice))))], MenuNameX, values: null, MenuFirstRowY) { Visible = visible };
        layer.AddChild(_menu);
        layer.MoveChild(_menu, at);
        PlaceCursor();
    }

    /// <summary>The name of the words a choice is shown by.</summary>
    private static string WordsOf(Choice choice) => choice switch
    {
        Choice.Play => "title_menu_play",
        Choice.Settings => "title_menu_options",
        Choice.Mods => "title_menu_mods",
        Choice.Update => "title_menu_update",
        _ => "title_menu_quit",
    };

    /// <summary>
    /// Plays one update of input on the cartridge's title's menu at rest: up and down move the cursor round it, and the
    /// pointer onto the choice it moves onto (#4627), which counts as not being left alone; confirm or Start takes the
    /// choice, as the pointer pressed on it does, and says what the title goes on to do.
    /// </summary>
    private Doing? StepMenu(GameInput input)
    {
        if (!_offered.Contains(Choice.Update) && Session.Service<ReleaseCheck>().NewerRelease is not null)
            ShowChoices();
        (int? pointed, bool taken) = input.Pointer.Asks((_menu ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && _offered[row] != _choice)
        {
            MoveTo(_offered[row]);
            if (!taken)
                return null;
        }

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => (_menu ?? throw NotShown()).Flash(_offered.IndexOf(_choice)));

        int choices = _offered.Count;
        int move = input.WasAsked(GameAction.MenuUp) ? choices - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo(_offered[(_offered.IndexOf(_choice) + move) % choices]);
            return null;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return null;
        MenuSound(menu => menu.SelectSound);
        switch (_choice)
        {
            case Choice.Update:
                // The release's page opens in the web browser; the title stays as it is.
                OS.ShellOpen(Session.Service<ReleaseCheck>().NewerRelease ?? throw new InvalidOperationException("UPDATE is offered with no newer release."));
                return null;
            case Choice.Play:
                return Doing.ToSavedGames;
            case Choice.Quit:
                return Doing.ToQuit;
            default:
                s_choiceLeft = _choice;
                return _choice == Choice.Mods ? Doing.ToMods : Doing.ToSettings;
        }
    }

    /// <summary>Moves the cursor onto <paramref name="choice"/>, with the sound of it moving, which counts as not being left alone.</summary>
    private void MoveTo(Choice choice)
    {
        _choice = choice;
        _idle = 0;
        MenuSound(menu => menu.MoveSound);
        PlaceCursor();
    }

    private void PlaceCursor()
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = (_menu ?? throw NotShown()).Choose(_offered.IndexOf(_choice));
        cursor.ShowPlace();
    }

    private void MenuSound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_menuData ?? throw NotShown()), channel: "menu");

    /// <summary>Asks for the opening's music, with the set it is in.</summary>
    private void AskForMusic(TitleOpeningData opening)
    {
        Compatibility.CartridgeSounds.Of(Session).AskMusicSet("title_sequence");
        // Where the entrance plays to its theme, the theme is the opening's music too, started as the opening goes on.
        if (!RebirthOpening || !EntranceHasMusic)
            Session.Sounds.RequestMusic(opening.Music);
    }

    /// <summary>Begins a step of the opening; past the last of them the title fades in.</summary>
    private void Begin(int step)
    {
        TitleOpeningData opening = Data().Opening;
        List<TitleStepData> steps = opening.Steps;
        _step = step;
        _age = 0;
        ClearCard();
        TurningFloor floor = _floor ?? throw NotShown();
        if (_entranceLight is not null && (step >= steps.Count || (steps[step].Zoom is not null && RebirthOpening)))
        {
            // Lit, the last card gives way to the entrance, which lights the lab from the dark, to the theme going on
            // beneath, or to its own sound with the opening's music stopped. There is no drawing back.
            if (!_themePlaying)
                Session.Sounds.RequestMusic("");
            Rest(rebuilt: true);
            BeginEntrance();
            return;
        }

        if (step >= steps.Count)
        {
            // The title shows its first look on the update the drawing back ends.
            _doing = Doing.Logo;
            _hold = opening.LogoHold;
            (_logo ?? throw NotShown()).Visible = true;
            (_logoFade ?? throw NotShown()).Step();
            return;
        }

        TitleStepData now = steps[step];
        if (now.Card is not null)
        {
            // A card stands alone on the backdrop's colour.
            _doing = Doing.Card;
            _typed = 0;
            floor.Visible = false;
            return;
        }

        if (now.Pan is not null && RebirthOpening)
        {
            // Lit, each move across the lab gives way to a close look at one part of it, out of the dark.
            _doing = Doing.Pan;
            _closeUp = Math.Min(steps.Take(step).Count(each => each.Pan is not null), TitleCloseUps.Count - 1);
            _closeUpLasting = TitleCloseUps.LastingOf(_closeUp, CardUpdates(opening));
            if (_closeUp == 0)
                _opened = 0;
            floor.Visible = true;
            ShowCloseUp();
            return;
        }

        TitleSceneData scene = (TitleSceneData?)now.Pan ?? now.Zoom
            ?? throw new ContentException(DataFile, $"gives its opening's step {step} no card, pan or zoom.");
        _doing = now.Pan is not null ? Doing.Pan : Doing.Zoom;
        _perPixel = scene.FloorPerPixel.ToDisplay();
        _pan = new Vector2(scene.X, scene.Y);
        floor.Visible = true;
        TurnFloor();
    }

    /// <summary>Plays one update of a card: nothing at first, then its letters one after another, the last staying a while.</summary>
    private void StepCard(TitleOpeningData opening)
    {
        TitleCardData card = opening.Steps[_step].Card ?? throw new InvalidOperationException("The title plays a card on a step that is no card.");
        PlacedWordsData words = card.Words;
        string text = Session.Text.Get(words.Words);
        int each = opening.LetterUpdates;
        _opened++;
        int since = _age++ - OpeningUpdatesOf(card, _step);
        if (since < 0)
            return;
        if (since >= (text.Length - 1) * each + HoldUpdatesOf(card))
        {
            Begin(_step + 1);
            return;
        }

        // Lit, the card's words glow faintly and flicker, as on a screen in the dark lab.
        if (RebirthOpening)
            (_card ?? throw NotShown()).Modulate = new Color(1, 1, 1, Still ? 1 : 0.86f + 0.14f * CardFlicker(_age));
        int typed = Math.Min(text.Length, since / each + 1);
        if (typed == _typed)
            return;
        _typed = typed;
        if (OnTheTheme && text[typed - 1] != ' ')
            Session.Sounds.Request(TypingSound(), channel: "text");
        ClearCard();
        Node2D shown = _card ?? throw NotShown();
        PlaceData scroll = opening.LetterScroll;

        // The letter just typed lies at the card's place, and each typed before it is moved along once more for each
        // typed after it (#4829): the words, as far as they are typed, laid back from there.
        PixelFont font = PixelFont.Read(Session.Content, words.Lettering);
        var at = new Vector2(words.X + scroll.X * (typed - 1), words.Y + scroll.Y * (typed - 1));
        if (RebirthOpening)
        {
            // The glow: the words again behind them, blurred soft and dim, so it lies about the letters as light and
            // leaves them sharp.
            var glow = new CanvasGroup { Name = "Glow", FitMargin = CardGlowReach, Material = CardGlowMaterial };
            glow.AddChild(new PixelText { Font = font, Text = text, VisibleCharacters = typed, Position = at });
            shown.AddChild(glow);
        }

        shown.AddChild(new PixelText { Name = "Words", Font = font, Text = text, VisibleCharacters = typed, Position = at });
    }

    /// <summary>How far the card's glow reaches past its words, in pixels.</summary>
    private const float CardGlowReach = 8;

    /// <summary>The card's glow: its words blurred, three fifths as bright.</summary>
    private static readonly ShaderMaterial CardGlowMaterial = new()
    {
        Shader = new Shader
        {
            Code = """
                shader_type canvas_item;
                uniform sampler2D words : hint_screen_texture, filter_linear;
                void fragment() {
                    // Steps of half a game pixel, the game being 224 pixels high, so it reaches as far at any size.
                    vec2 step = SCREEN_PIXEL_SIZE / (224.0 * SCREEN_PIXEL_SIZE.y) * 0.5;
                    vec4 sum = vec4(0.0);
                    float weights = 0.0;
                    for (int x = -5; x <= 5; x++) {
                        for (int y = -5; y <= 5; y++) {
                            float w = exp(-float(x * x + y * y) / 9.0);
                            sum += texture(words, SCREEN_UV + vec2(float(x), float(y)) * step) * w;
                            weights += w;
                        }
                    }
                    float a = sum.a / weights;
                    COLOR = vec4(sum.rgb / max(sum.a, 0.0001), a * 0.6);
                }
                """,
        },
    };

    /// <summary>How brightly the card's words show on <paramref name="update"/> of it, from none to all: mostly steady, now and then dipping.</summary>
    internal static float CardFlicker(int update)
    {
        uint h = (uint)(update / 3) * 2654435761u;
        h ^= h >> 15;
        double n = (h & 0xffff) / 65535.0;
        return n < 0.12 ? (float)(n / 0.12 * 0.4) : 1;
    }

    /// <summary>
    /// The sound the monitors' scene plays on its update <paramref name="age"/>, with its channel, if any: each monitor's
    /// buzz as it first stutters on and its dying as the scene ends, the left's on a channel of its own so the right's
    /// cuts none of it off.
    /// </summary>
    private static (string Channel, string Sound)? MonitorSoundAt(int age) => age switch
    {
        TitleCloseUps.MonitorsBuzzUpdate => (BuzzChannel, TitleEntrance.BuzzPath),
        TitleCloseUps.LeftMonitorBuzzUpdate => (LeftMonitorChannel, TitleEntrance.LeftBuzzPath),
        TitleCloseUps.LeftMonitorDiesUpdate => (LeftMonitorChannel, TitleEntrance.LeftDiesPath),
        TitleCloseUps.RightMonitorDiesUpdate => (BuzzChannel, TitleEntrance.RightDiesPath),
        _ => null,
    };

    /// <summary>Plays one update of a move across the floor, which ends where its step says.</summary>
    private void StepPan()
    {
        if (RebirthOpening)
        {
            _opened++;
            if (_closeUp == 0 && _opened == 1)
                PlayOwn(StirChannel, TitleEntrance.StirPath);
            if (_closeUp == 0 && _opened == (int)(TitleCloseUps.VentsAt * TitleEntrance.UpdatesPerSecond))
                PlayOwn(VentChannel, TitleEntrance.VentPath);
            if (++_age >= _closeUpLasting)
                Begin(_step + 1);
            else if (_closeUp == 1 && MonitorSoundAt(_age) is (string channel, string sound))
            {
                PlayOwn(channel, sound);
                ShowCloseUp();
            }
            else
                ShowCloseUp();
            return;
        }

        TitlePanData pan = Data().Opening.Steps[_step].Pan ?? throw new InvalidOperationException("The title pans on a step that is no pan.");
        _pan += new Vector2((float)pan.MoveX.ToDisplay(), (float)pan.MoveY.ToDisplay());
        bool ended = pan.Ends switch
        {
            "x_below" => Mathf.FloorToInt(_pan.X) < pan.At,
            "y_at_least" => Mathf.FloorToInt(_pan.Y) >= pan.At,
            string ends => throw new ContentException(DataFile, $"ends a pan \"{ends}\", where it must be \"x_below\" or \"y_at_least\"."),
        };
        if (ended)
            Begin(_step + 1);
        else
            TurnFloor();
    }

    /// <summary>Plays one update of the floor drawing back: a little on every so many updates, and on the first such update that finds it at its own size the title begins to fade in.</summary>
    private void StepZoom(TitleOpeningData opening)
    {
        TitleZoomData zoom = opening.Steps[_step].Zoom ?? throw new InvalidOperationException("The title zooms on a step that is no zoom.");
        if (_age++ % zoom.Every != 0)
            return;
        if (_perPixel >= 1)
        {
            Begin(_step + 1);
            return;
        }

        _perPixel = Math.Min(1, _perPixel + zoom.GrowsBy.ToDisplay());
        TurnFloor();
    }

    /// <summary>
    /// Plays an update of the lab powering down as the title is left lit: it starts the screen's fade partway through,
    /// and says whether the fade is still to start.
    /// </summary>
    private bool PowersDown(TitleOpeningData opening)
    {
        if (_leaving < 0)
            return false;
        _leaving++;
        // PRESS START and the corner die with the screens, leaving the logo alone in the dark.
        if (_leaving == TitleEntrance.PowerDownPromptOut)
            _look?.PutOut();
        // Powered down it stays so, however long the screen's fade still takes.
        ShowLit(TitleEntrance.PoweredDown(TitleEntrance.At(_entered, EntranceHasMusic, Music, Still), Math.Min(_leaving, TitleEntrance.PowerDownUpdates)), whole: false);
        if (_leaving == TitleEntrance.PowerDownFadeFrom)
        {
            ScreenFade fade = _fade ?? throw NotShown();
            fade.Levels = opening.LeaveFadeLevels;
            fade.FadeOut(opening.LeaveFadeUpdates);
        }

        return _leaving < TitleEntrance.PowerDownFadeFrom;
    }

    /// <summary>Shows the lit opening's scene under way as it is now: the floor laid to look at its part, and lit.</summary>
    private void ShowCloseUp()
    {
        TitleCloseUp shot = TitleCloseUps.At(_closeUp, _age, _closeUpLasting, _opened);
        _perPixel = shot.PerPixel;
        // The scene's point of the floor at the middle of the standard screen.
        float size = (float)(1 / shot.PerPixel);
        Vector2 centre = Place(Data().FloorCentre);
        _pan = centre * (1 - size) + shot.Middle * size - new Vector2(128, 112);
        TurnFloor();
        ShowLit(shot.Look, whole: false);
    }

    /// <summary>
    /// How long <paramref name="card"/>, step <paramref name="step"/> of the opening, waits in the dark before typing: lit,
    /// the first types almost at once, so the opening does not begin on a second of black.
    /// </summary>
    private int OpeningUpdatesOf(TitleCardData card, int step) =>
        RebirthOpening && step == 0 ? Math.Min(card.OpeningUpdates, FirstCardWait) : card.OpeningUpdates;

    /// <summary>How long <paramref name="card"/> stays once typed: lit, no card longer than <see cref="LitCardHold"/>, so the last does not leave the screen black.</summary>
    private int HoldUpdatesOf(TitleCardData card) => RebirthOpening ? Math.Min(card.HoldUpdates, LitCardHold) : card.HoldUpdates;

    /// <summary>The longest a card stays once typed in the lit opening, in updates: as long as the cartridge's first three.</summary>
    private const int LitCardHold = 45;

    /// <summary>How long the first card waits lit before typing, in updates.</summary>
    private const int FirstCardWait = 12;

    /// <summary>How many updates the opening's cards last together, each from its first update to its last, in the words they are typed in.</summary>
    private int CardUpdates(TitleOpeningData opening) => opening.Steps.Select((step, at) => step.Card is { } card
        ? OpeningUpdatesOf(card, at) + (Session.Text.Get(card.Words.Words).Length - 1) * opening.LetterUpdates + HoldUpdatesOf(card) + 1
        : 0).Sum();

    /// <summary>The intro's typewriter sound, read from its data the first time.</summary>
    private string TypingSound()
    {
        if (_typingSound is null)
        {
            var intro = new IntroData();
            Session.Content.ReadData("cinematics/intro.json", intro.Deserialize);
            _typingSound = intro.TypingSound;
        }

        return _typingSound;
    }

    /// <summary>Lays the floor as the step under way has it: only whole pixels of a move count.</summary>
    private void TurnFloor()
    {
        (_floor ?? throw NotShown()).Turn(
            0, _perPixel, Place(Data().FloorCentre), new Vector2(Mathf.FloorToInt(_pan.X), Mathf.FloorToInt(_pan.Y)));
    }

    /// <summary>
    /// Puts the title at its rest: the floor at its own size, and the title and the copyright over it. Come to rest
    /// by itself, the copyright keeps the look its fade had reached; rebuilt after a skip, or as a demo comes back, it
    /// shows its fade's last look at once.
    /// </summary>
    private void Rest(bool rebuilt)
    {
        TitleData data = Data();
        _doing = Doing.Resting;
        _idle = 0;
        ClearCard();
        TurningFloor floor = _floor ?? throw NotShown();
        floor.Visible = true;
        floor.Turn(0, data.FloorPerPixel.ToDisplay(), Place(data.FloorCentre), Place(data.FloorScroll));
        // The title rests in the colours its fade ends on.
        CinematicSprite logo = _logo ?? throw NotShown();
        logo.Visible = true;
        ShowFaded(logo, _logoFade, data.Opening.Logo);
        if (_rebirth is { } rebirth)
        {
            rebirth.Visible = true;
            ShowFaded(rebirth, _rebirthFade, data.Opening.Logo);
        }

        CinematicSprite copyright = _copyright ?? throw NotShown();
        copyright.Visible = true;
        if (rebuilt)
            ShowFaded(copyright, _copyrightFade, data.Opening.Copyright);

        // What it offers shows as the title rests.
        if (_menu is { } menu)
            menu.Visible = (_cursor ?? throw NotShown()).Visible = true;
        _look?.Show(_rest = default, Session.Service<ReleaseCheck>().NewerRelease is not null);
    }

    /// <summary>
    /// Stands the copyright in the display's bottom left corner, wherever its edges lie, where the title offers its own
    /// corner of buttons (<see cref="TitleRestLook"/>), leaving the middle of the screen to PRESS START; where play is
    /// held to the cartridge's it stays where the cartridge has it.
    /// </summary>
    private void PlaceCopyright()
    {
        if (_look is not { } look || _copyright is not { } copyright || !copyright.IsInsideTree())
            return;
        copyright.Place = look.BottomLeftOf(ScreenLayer.WholeDisplayAround(copyright), Session.Content.LoadTexture(Data().Opening.Copyright.Picture));
        copyright.ShowPlace();
    }

    /// <summary>Takes the letters of a card away.</summary>
    private void ClearCard()
    {
        Node2D card = _card ?? throw NotShown();
        foreach (Node letter in card.GetChildren())
        {
            card.RemoveChild(letter);
            letter.QueueFree();
        }
    }

    /// <summary>
    /// Shows one of the two in the colours its fade ends on, at once: the fade is stopped and its last step's colours
    /// are shown under the fade's own name, so that they stand in its place.
    /// </summary>
    private static void ShowFaded<T>(T sprite, ColourSteps? fade, TitleFadingData named)
        where T : Node, IRecoloured
    {
        (fade ?? throw NotShown()).Stop();
        ColourChange.From(named.Fade.Steps[^1].Colours).ShowOn(sprite, FadeName(sprite));
    }

    /// <summary>The name a sprite's colours are changed under, by its fade and by the rest.</summary>
    private static string FadeName(Node sprite) => sprite.Name + "Fade";

    /// <summary>
    /// Plays an update of REBIRTH's fade, while the logo fades and holds: it shows its first look on the update the
    /// logo's fade reaches its last, and comes up by the same steps after it.
    /// </summary>
    private void StepRebirth()
    {
        if (_rebirth is not { } rebirth || _rebirthFade is not { } fade)
            return;
        if (!rebirth.Visible)
        {
            if (!(_logoFade ?? throw NotShown()).IsOnLastStep)
                return;
            rebirth.Visible = true;
        }

        fade.Step();
    }

    /// <summary>
    /// A picture that fades in where the data puts it, unseen until its turn, with the steps of colours it comes up
    /// by: one picture, whose colours the steps change.
    /// </summary>
    private (CinematicSprite Sprite, ColourSteps Fade) Fading(string name, TitleFadingData placed)
    {
        var shown = new FrameTimeline([new TimelineStep(placed.Picture, 1, [])], 0);
        CinematicSprite sprite = CinematicSprite.Of(Session.Content, shown, PixelPosition.FromWhole(placed.X, placed.Y));
        sprite.Name = name;
        sprite.Visible = false;
        sprite.Step();
        var fade = ContentLibrary.Made(DataFile, () => new ColourSteps(placed.Fade, FadeName(sprite)));
        fade.ShowOn(sprite);
        return (sprite, fade);
    }

    /// <summary>
    /// Outlines <paramref name="sprite"/>, which shows <paramref name="picture"/>, a pixel all about in black, drawn
    /// behind it, as the title's corner words are outlined, so the copyright stands off the lab as they do.
    /// </summary>
    private static void Outlined(CinematicSprite sprite, Texture2D picture)
    {
        var outline = new Node2D { Name = "Outline" };
        foreach (Vector2 way in Around)
            outline.AddChild(new Sprite2D { Texture = picture, Centered = false, Position = way, Modulate = Colors.Black, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
        sprite.AddChild(outline);
        sprite.MoveChild(outline, 0);
    }

    /// <summary>The eight ways a pixel lies about another.</summary>
    private static readonly Vector2[] Around = [new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1)];

    private static Vector2 Place(PlaceData at) => new(at.X, at.Y);

    private TitleData Data() => _data ?? throw NotShown();

    private static InvalidOperationException NotShown() => new("The title has not been shown.");

    /// <summary>
    /// The sets of demos the title goes through now, each the files of its demos: its own, and after them those of a
    /// completed game where the schedule has them shown.
    /// </summary>
    private IReadOnlyList<IReadOnlyList<string>> DemoSets(TitleData data)
    {
        IEnumerable<List<string>> sets = data.DemoSets;
        if (Session.Service<DemoSchedule>().ShowsCompletionSets)
            sets = sets.Concat(data.CompletedDemoSets);
        return [.. sets];
    }
}
