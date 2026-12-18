using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Godot;

namespace Engine.Core;

/// <summary>
/// The one owner of advancing the game. Godot calls it sixty times a second; each call it takes the update's input and
/// plays one update of the session. Nothing else in gameplay advances itself from Godot's own callbacks, and Godot's
/// node order never decides the order of play. It is also the one place a failure is caught: the error is printed in
/// full and the program ends with a failing exit code.
/// </summary>
public partial class GameLoop : Node
{
    /// <summary>The project setting naming the game definition to run.</summary>
    public const string GameDefinitionSetting = "engine/game_definition";

    /// <summary>The running game, once started.</summary>
    private GameSession? _session;

    /// <summary>Makes each update's input, once started.</summary>
    private InputSampler? _input;

    /// <summary>Where the player's actions come from, once started: what each rumble the game starts is felt on.</summary>
    private IInputSource? _source;

    /// <summary>The recording of the session the player asked for by starting the game with --record; none otherwise.</summary>
    private InputRecording? _recording;

    /// <summary>The recording played in place of the player's devices, asked for by starting the game with --play; none otherwise.</summary>
    private InputPlayback? _playback;

    /// <summary>The timing of the diagnostic run the player asked for by starting the game with --diagnose; none otherwise, or once it is written.</summary>
    private FrameTimes? _frameTimes;

    /// <summary>
    /// Whether the loop sets its window as the game asks (<see cref="GameDefinition.DisplayWindow"/>): the game's own
    /// start on a computer alone; and the window it last set, none until it first does.
    /// </summary>
    private bool _setsWindow;
    private (Vector2I Size, bool FullScreen)? _windowSet;

    /// <summary>
    /// Whether the loop has Godot start with the renderer the game chooses (<see cref="GameDefinition.ChosenRenderer"/>):
    /// the game's own start, where it is chosen in the game (<see cref="Renderer.AreChosen"/>); the computer's own
    /// renderer, for none chosen; and the renderer it last had Godot start with, none until it first has.
    /// </summary>
    private bool _choosesRenderer;
    private Renderer? _machineRenderer;
    private StartingRenderer? _rendererSet;

    /// <summary>A renderer Godot is had start with, or its own choice for none.</summary>
    private sealed record StartingRenderer(Renderer? Renderer);

    /// <summary>
    /// The rendering server's signal that the rendering context was lost with everything in it, which the Android game's
    /// engine, our own build of Godot's, has (docs/releases.md, #4934).
    /// </summary>
    private static readonly StringName ContextLostSignal = "context_lost";

    /// <summary>Whether the game's window is the player's to set: on a computer, where a handheld's screen is the device's own.</summary>
    public static bool WindowIsSettable => OS.HasFeature("pc");

    /// <summary>
    /// An exception no code catches, on any thread, is written whole to Godot's log as the process ends, with the thread
    /// it was thrown on (#4813): Godot writes one thrown in its own calls into the game, but .NET writes one on any other
    /// thread only to standard error, which Android drops. It only reports; the process ends as .NET ends it. Once a
    /// process, however many loops are made in it.
    /// </summary>
    static GameLoop() => AppDomain.CurrentDomain.UnhandledException += (_, unhandled) =>
        GD.PrintErr($"An exception no code caught, on thread {System.Environment.CurrentManagedThreadId} ({System.Threading.Thread.CurrentThread.Name ?? "unnamed"}), ends the process: {unhandled.ExceptionObject}");

    /// <summary>A loop, its game drawn into a picture of its own (<see cref="Picture"/>).</summary>
    public GameLoop() => AddChild(Picture);

    /// <summary>The picture the game is drawn into, which the window shows once the loop is fitted to it.</summary>
    public GamePicture Picture { get; } = new();

    /// <summary>
    /// Starts a session of <paramref name="definition"/>'s game, taking its input from <paramref name="source"/> and
    /// its assets from <paramref name="content"/>, with <paramref name="mods"/> laid over them.
    /// </summary>
    public void Start(GameDefinition definition, IInputSource source, ContentLibrary content, InstalledMods mods, SaveFile saves, Options options)
    {
        if (_session is not null)
            throw new InvalidOperationException("The game loop has already been started.");
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(content);
        GodotValuesLetGo.KeepUntilShutdown();
        _input = new InputSampler(source);
        _source = source;
        _session = new GameSession(definition, Picture, content, mods, saves, options);
        if (OS.HasFeature("android"))
            RenderingServer.Singleton.Connect(ContextLostSignal, Callable.From(ContextLost));
    }

    /// <summary>
    /// The driver lost Godot's rendering context, with everything in it, drawing the picture (#4934): nothing more can be
    /// drawn, and Godot cannot make its context again. The game is told, and the program starts again.
    /// </summary>
    private void ContextLost()
    {
        try
        {
            GD.PrintErr("Godot's rendering context was lost with everything in it: the game starts again.");
            Session.Definition.ContextLost(Session);
            Renderer.StartAgain();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>The running game.</summary>
    /// <exception cref="InvalidOperationException">The loop has not been started.</exception>
    public GameSession Session => _session ?? throw new InvalidOperationException("The game loop has not been started.");

    /// <summary>
    /// Plays one update: takes the update's input and steps the session, then has the player feel on the source of
    /// their actions the rumble the update started, if it started one and the game has rumbles felt
    /// (<see cref="GameDefinition.FeelsRumbles"/>).
    /// </summary>
    public void Step()
    {
        InputSampler input = _input ?? throw new InvalidOperationException("The game loop has not been started.");
        IInputSource source = _source ?? throw new InvalidOperationException("The game loop has not been started.");
        long update = Session.UpdateNumber + 1;
        // A recording played has the picture the size it was as each update was played.
        if (_playback is not null && _playback.ScreenChangesOn(update))
            FitScreen();
        if (_playback is not null && update == _playback.Updates + 1)
            GD.Print($"[update {update}] the recording {_playback.File} is over: nothing is held from now on");
        InputSample sampled = input.Sample(Session.Schemes);
        _recording?.Played(update, sampled);
        Session.Step(sampled);
        if (Session.Sounds.TakeRumble() is { } rumble && Session.Definition.FeelsRumbles(Session))
            source.Feel(rumble);
        _recording?.Arrived(Session.UpdateNumber, Session.LastArrival);
    }

    /// <summary>
    /// When the loop is the program's main scene, starts the game the project setting names, played from the player's
    /// devices. A loop created in code is started by <see cref="Start"/> and does nothing here.
    /// </summary>
    public override void _Ready()
    {
        if (_session is not null)
            return;
        try
        {
            string path = ProjectSettings.GetSetting(GameDefinitionSetting, "").AsString();
            if (path.Length == 0)
                throw new InvalidOperationException($"The project setting \"{GameDefinitionSetting}\" names no game definition.");
            GameDefinition definition = ResourceLoader.Load<GameDefinition>(path)
                ?? throw new InvalidOperationException($"\"{path}\" is not a game definition.");

            // How the last run ended is in this one's log, before anything that could end this one too.
            LastExit.Log();

            // What earlier versions kept on the device is taken in before anything of it is read. A recording played
            // writes nothing of the player's.
            if (InputPlayback.AskedFile([.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()]) is null)
                PlayerFiles.TakeIntoGame();

#if !TOOLS
            // An exported game with no assets installed has nothing of the game to show: it has them made first, when
            // there are none or they are another version's, and begins after. Started as a launcher's setup step, it
            // makes them without a window and ends (#4672).
            // Either says what it does in the setup's words, in the language of the player's settings, as kept from an
            // earlier time (#4834).
            var assets = new InstalledAssets(definition.AssetsMaker, ContentLibrary.InstalledFolder);
            GameText SetupText() => assets.Maker.Words(new SettingValues(OptionsBeforePlay(definition).Settings));
            string[] arguments = OS.GetCmdlineUserArgs();
            if (AssetsPreparation.IsAsked(arguments))
            {
                GetTree().Quit(AssetsPreparation.Run(assets, SetupText(), arguments, Console.Out, Console.Error));
                return;
            }

            // Assets read from a folder the command line names are read as they are: nothing is made into it.
            if (!ContentLibrary.IsFolderAsked && assets.IsNeeded)
            {
                AddChild(AssetsSetup.Of(assets, SetupText(), () => Begin(definition)));
                return;
            }
#endif

            Begin(definition);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Begins the game the project names, played from the player's devices, its assets being there: settles the renderer
    /// and has the game's shaders drawn, and then opens it (<see cref="Open"/>).
    /// </summary>
    private void Begin(GameDefinition definition)
    {
        try
        {
            // An exported game takes arguments it does not know of among its own; one started from the editor, after "--".
            string[] arguments = [.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()];

            // Started with --diagnose, or by Android's diagnostic app, the game plays its diagnostic run, from the
            // player's files as ever, unattended, every frame timed (#4907, #4942).
            AndroidDiagnostic? app = AndroidDiagnostic.Asking();
            bool diagnosing = FrameTimes.IsAsked(arguments) || app is not null;
            if (diagnosing)
                definition = definition.CreateDiagnosticGame();

            // The renderer is settled before anything is drawn, from the player's options as they can be read before the
            // folder they are kept in is chosen, which is then asked for just before the title (#5169); where the options in
            // the folder chosen name another, the game starts again with it as it opens. A recording's options are its own,
            // read as it opens, which settles the renderer from them.
            Options before = OptionsBeforePlay(definition);
            if (InputPlayback.AskedFile(arguments) is null && SettleRenderer(definition, before, diagnosing))
                return;

            // The game's shaders are drawn once before play where what this computer has compiled of them is not what is
            // used now, so that none is compiled in play: once the renderer is settled, before anything of the game
            // runs, and outside its updates, so that a recording plays the same whether or not they are drawn.
            ContentLibrary content = ContentLibrary.ForProject();
            if (Renderer.Draws)
                ShaderSetup.KeepMaterials();
            if (ShaderSetup.IsNeeded)
            {
                // A start that ended drawing one says so first, and draws them again as the player goes on (#4970).
                GameText words = WordsBeforePlay(definition, before, content);
                void Draw() => AddChild(ShaderSetup.Of(words, () => Open(definition, arguments, app, diagnosing, content), Fail));
                if (ShaderCrash.OfDevice.Left() is null)
                    Draw();
                else
                    AddChild(ShaderCrashScreen.Of(words, ShaderCrash.OfDevice, Draw));
                return;
            }

            Open(definition, arguments, app, diagnosing, content);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Opens the game once its renderer is settled and its shaders drawn: asks where the player's files are kept, where it
    /// has to, reads them, and plays.
    /// </summary>
    private void Open(GameDefinition definition, string[] arguments, AndroidDiagnostic? app, bool diagnosing, ContentLibrary content)
    {
        try
        {
            // On Android the player is asked where to keep the saves, the mods and the options before play opens any
            // (#5091), just before the title (#5169): once, and again as they ask to be or where the folder chosen cannot
            // be reached. A diagnostic run is unattended, and a recording has a folder of its own.
            if (!diagnosing && InputPlayback.AskedFile(arguments) is null && PlayerFiles.Choice is { } choice && ChosenFolderScreen.IsDue(choice))
            {
                AddChild(ChosenFolderScreen.Of(WordsBeforePlay(definition, OptionsBeforePlay(definition), content), choice,
                    () => Open(definition, arguments, app, diagnosing, content)));
                return;
            }

            string recordings = PlayerFiles.PathOf("recordings");

            // Started with --play, a recording is played: from the player's files it started from, put in a folder of
            // their own, which the game then keeps its files in.
            if (InputPlayback.AskedFile(arguments) is { } played)
            {
                _playback = InputPlayback.Read(played);
                PlayerFiles.PlayFrom(_playback.Unpack(PlayerFiles.PathOf("playback"), ModsOf(definition)));
                GD.Print($"Playing the recording {_playback.File}, {_playback.Updates} updates, from the player's files in {PlayerFiles.Folder}");
            }

            SaveFile saves = SavesOf(definition);
            InstalledMods mods = ModsOf(definition);

            // Started with --record, the session is recorded from the player's files it starts with, as they stand
            // before anything of the game reads or writes them.
            if (InputRecording.AskedFile(arguments, recordings) is { } file)
            {
                _recording = InputRecording.Begin(file, PlayerFiles.Folder, PlayerFiles.PathOfPlay(PlayerFiles.OptionsFile),
                    PlayerFiles.PathOfPlay(InputRecording.SavesFolder), ProjectSettings.GetSetting(NuGetVersion.VersionSetting, "").AsString(), mods.ForRecording());
                GD.Print($"Recording the inputs to {_recording.File}");
            }

            Options options = Options.Load(PlayerFiles.PathOfPlay(PlayerFiles.OptionsFile), definition.StandardBindings);
            if (SettleRenderer(definition, options, diagnosing))
                return;

            Play(new Started(definition, options, content, saves, mods, diagnosing, DiagnosticHost.IsAsked(arguments), app));
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Settles the renderer the game is drawn with from <paramref name="options"/>: where it is another than Godot started
    /// with, in an exported game, the game starts again with it, before anything of it is shown or heard, as Godot reads its
    /// renderer only as it starts; one it started with already, or one Godot fell back from as it started, is not started
    /// again, and neither is a diagnostic run, whose host would lose the game it started (#4907). Answers whether it starts
    /// again.
    /// </summary>
    private bool SettleRenderer(GameDefinition definition, Options options, bool diagnosing)
    {
        _choosesRenderer = Renderer.AreChosen;
        if (!_choosesRenderer)
            return false;
        _machineRenderer = Renderer.ForMachine();
        if (SetRenderer(definition, new SettingValues(options.Settings)) && Renderer.StartsAsChosen && !diagnosing
            && _rendererSet?.Renderer is { } chosen && chosen != Renderer.Running)
        {
            GD.Print($"Starting again with the renderer chosen, {chosen}, in place of {Renderer.Running}.");
            Renderer.StartAgain();
            return true;
        }

        Renderer.NoteStarted(_rendererSet?.Renderer);
        return false;
    }

    /// <summary>The saved games kept with the game.</summary>
    private static SaveFile SavesOf(GameDefinition definition) => new(PlayerFiles.PathOfPlay(InputRecording.SavesFolder), definition.SaveSlots);

    /// <summary>The mods installed with the game, and the one the command line names.</summary>
    private static InstalledMods ModsOf(GameDefinition definition)
    {
        var mods = new InstalledMods(PlayerFiles.PathOfPlay(InstalledMods.Folder), definition.IsLookOrSound);
        if (InstalledMods.AskedFolder([.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()]) is { } folder)
            mods.PlayWith(folder);
        return mods;
    }

    /// <summary>What the game's start has settled by the time it can be played: what <see cref="Play"/> begins it with.</summary>
    private sealed record Started(
        GameDefinition Definition, Options Options, ContentLibrary Content, SaveFile Saves,
        InstalledMods Mods, bool Diagnosing, bool DiagnosticHostAsked, AndroidDiagnostic? DiagnosticApp);

    /// <summary>
    /// The player's options for the screens before play, which may be shown while the folder they are kept in cannot be
    /// reached (#5091): new ones then, as the screen that says so to the player has to be shown without them.
    /// </summary>
    private static Options OptionsBeforePlay(GameDefinition definition) =>
        PlayerFiles.Choice?.Folder is { } folder && !SharedStorage.CanKeepIn(folder)
            ? new Options()
            : Options.Load(PlayerFiles.PathOfPlay(PlayerFiles.OptionsFile), definition.StandardBindings);

    /// <summary>The game's words the screens before play show, in the language of the player's options.</summary>
    private static GameText WordsBeforePlay(GameDefinition definition, Options options, ContentLibrary content) =>
        GameText.Read(content, $"{definition.LanguagesFolder}/{definition.Language(new SettingValues(options.Settings))}.json");

    /// <summary>Begins play of the game its start has settled: its session, played from its input, in the window.</summary>
    private void Play(Started started)
    {
        try
        {
            (GameDefinition definition, Options options, ContentLibrary content, SaveFile saves,
                InstalledMods mods, bool diagnosing, bool diagnosticHostAsked, AndroidDiagnostic? diagnosticApp) = started;
            options.AddMissingControls(definition.StandardControls);
            DeviceInputSource? devices = _playback is null && !diagnosing ? Devices(options) : null;
            IInputSource source = devices is not null ? new MappedDevices(devices) : _playback is not null ? _playback : new NothingPressed();
            Start(definition, source, content, mods, saves, options);
            Session.ReadWorld();
            AddChild(new Engine.Audio.AudioDirector(Session));

            // The picture changes once an update, so it is drawn at most once an update: a screen refreshed faster would
            // only have the same picture drawn again, five times over at 300 Hz, where a player found the game lagging
            // (#4883).
            Godot.Engine.MaxFps = Godot.Engine.PhysicsTicksPerSecond;
            FitToWindow();
            _setsWindow = WindowIsSettable;
            SetWindow();

            // F11 and Alt+Enter switch between filling the screen and a window where the loop sets the window, the keys
            // reaching nothing of play (#4920).
            if (_setsWindow && devices is not null)
                devices.WindowShortcut += () => Session.Definition.SwitchFullScreen(Session);
            if (diagnosing)
            {
                // Nothing the player presses reaches a diagnostic run: no devices are watched (its input is
                // NothingPressed), the picture passes no key or button on to what it holds, and the window's own
                // controls take none.
                Picture.Shown.SetProcessInput(false);
                GetWindow().GuiDisableInput = true;
                _frameTimes = new FrameTimes(Session, diagnosticHostAsked ? new DiagnosticHost() : null, diagnosticApp);
                AddChild(_frameTimes);
            }
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Shows the started game's picture in the window, fitted to it now and each time the window changes size
    /// (<see cref="FitScreen"/>): for a loop that shows the game, as the game's own start does and a renderer of it.
    /// </summary>
    public void FitToWindow()
    {
        AddChild(Picture.Shown);
        GetWindow().SizeChanged += FitScreen;
        FitScreen();
    }

    /// <summary>
    /// Fits the game's picture to the window: the standard screen whole, scaled up by whole multiples, with as much
    /// more shown either way as the window has room for at that scale. Every screen is laid out on the standard
    /// screen, which stands in the middle of the display; the room in play shows more of itself about the camera's view.
    /// Filling the screen at the game's asking, it shows the picture a window of the size the game asks would show, at
    /// the largest whole scale the screen holds it, the rest of the screen padded (#4645, #4717, #4718).
    /// </summary>
    private void FitScreen()
    {
        Window window = GetWindow();
        Vector2I standard = GameSession.StandardScreen;
        (Vector2I size, int scale) = _playback is not null ? Played(_playback.ScreenFor(Session.UpdateNumber + 1))
            : window.Mode == Window.ModeEnum.Fullscreen && _windowSet is { FullScreen: true } set
            ? (ScreenFor(set.Size, standard), ScaleFor(window.Size, ScreenFor(set.Size, standard)))
            : (ScreenFor(window.Size, standard), ScaleFor(window.Size, standard));

        // A recording played has the picture of the size it was, at the largest whole scale the window holds it.
        (Vector2I, int) Played((int Width, int Height) played)
        {
            var size = new Vector2I(played.Width, played.Height);
            return (size, ScaleFor(window.Size, size));
        }
        window.ContentScaleSize = size;
        Session.Shown.Resize(size);
        _recording?.Screen(Session.UpdateNumber + 1, size.X, size.Y);
        Picture.Fit(size, scale, Session.Shown.Margin);
    }

    /// <summary>
    /// The size of the picture, in the game's pixels, for a window <paramref name="window"/> pixels in size: scaled by
    /// the largest whole multiple at which the standard screen fits whole, so the window's short side shows all of it,
    /// and each side as long as the window has room for at that scale, so the rows or columns left over on the short
    /// side show more as well. Never smaller than the standard screen either way.
    /// </summary>
    public static Vector2I ScreenFor(Vector2I window, Vector2I standard)
    {
        int scale = ScaleFor(window, standard);
        return new Vector2I(Math.Max(standard.X, window.X / scale), Math.Max(standard.Y, window.Y / scale));
    }

    /// <summary>How many of a window's pixels <paramref name="window"/> in size show each of the game's: the largest whole multiple at which a picture <paramref name="standard"/> in size fits whole.</summary>
    public static int ScaleFor(Vector2I window, Vector2I standard) => Math.Max(1, Math.Min(window.X / standard.X, window.Y / standard.Y));

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_session is null)
            return;
        try
        {
            // A host's diagnostic run plays nothing until the host has begun it.
            if (_frameTimes is { Waits: true })
                return;
            ulong began = Time.GetTicksUsec();
            Step();
            _frameTimes?.Updated(Time.GetTicksUsec() - began);
            SetWindow();
            if (_choosesRenderer)
                SetRenderer(Session.Definition, Session.Settings);

            // A diagnostic run that has played all it plays is written, and nothing more of it is played.
            if (_frameTimes is { } times && Session.Definition.HasDiagnosed(Session))
            {
                _frameTimes = null;
                SetPhysicsProcess(false);
                times.Finish();
            }
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Sets the window as the game asks, when it asks for other than was last set: filling the screen, or of its size
    /// in the middle of the screen. The window the player sizes by hand stays so until the game asks for another.
    /// </summary>
    private void SetWindow()
    {
        if (!_setsWindow)
            return;
        (Vector2I Size, bool FullScreen) asked = Session.Definition.DisplayWindow(Session);
        if (_windowSet == asked)
            return;
        _windowSet = asked;
        Window window = GetWindow();
        if (asked.FullScreen)
        {
            window.Mode = Window.ModeEnum.Fullscreen;
        }
        else
        {
            window.Mode = Window.ModeEnum.Windowed;
            window.Size = asked.Size;
            window.MoveToCenter();
        }

        // Fitted at once to what was asked: a shape asked for in full screen changes no size of the window, and so
        // brings no word that the window changed.
        FitScreen();
    }

    /// <summary>
    /// Has Godot start with the renderer the game chooses in <paramref name="settings"/>, or the computer's own, when it
    /// is other than it last had: answers whether that changed the renderer Godot starts with.
    /// </summary>
    private bool SetRenderer(GameDefinition definition, SettingValues settings)
    {
        var asked = new StartingRenderer(definition.ChosenRenderer(settings) ?? _machineRenderer);
        if (_rendererSet == asked)
            return false;
        _rendererSet = asked;
        return Renderer.StartWith(asked.Renderer);
    }

    /// <summary>The player's devices, read as <paramref name="options"/> have them.</summary>
    private DeviceInputSource Devices(Options options)
    {
        var devices = new DeviceInputSource();
        AddChild(devices);
        devices.Watch(options);
        return devices;
    }

    /// <summary>Closes the recording, if there is one, once every line asked for is written.</summary>
    public override void _ExitTree()
    {
        try
        {
            _recording?.Dispose();
            _recording = null;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// The process boundary. Godot would log an escaping exception and carry on with half an update done, so the error
    /// is printed in full and the program ends with a failing exit code.
    /// </summary>
    private void Fail(Exception exception)
    {
        // Through Godot's own printing, so that it reaches the log file as well as standard error: an exported game has
        // no console, and the log is all that is left of it.
        GD.PrintErr(exception.ToString());
        SetPhysicsProcess(false);
        GetTree().Quit(1);
    }
}
