using Engine.Configuration;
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
/// <remarks>
/// What the loop does as the program starts, and what it does beside each update, is the build's own: each Godot project
/// that runs the loop gives it in a part of this class of its own (<see cref="Begin"/> and the steps around an update),
/// and one that gives none runs the loop it starts in code alone.
/// </remarks>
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
    /// What the build does as the program starts, with the game the project setting names: has it played, from where its
    /// build takes its input. A build that gives none starts the loop in code alone (<see cref="Start"/>).
    /// </summary>
    partial void Begin(GameDefinition definition);

    /// <summary>What the build does before update <paramref name="update"/> takes its input.</summary>
    partial void Updating(long update);

    /// <summary>What the build does with update <paramref name="update"/>'s input, before the update is played.</summary>
    partial void Sampled(long update, InputSample sampled);

    /// <summary>What the build does once an update is played.</summary>
    partial void Played();

    /// <summary>Whether the build holds the next update back: <paramref name="held"/> is set to hold it.</summary>
    partial void Holds(ref bool held);

    /// <summary>What the build does once a frame's updates took <paramref name="microseconds"/> and the window and renderer are set.</summary>
    partial void Updated(ulong microseconds);

    /// <summary>The screen the build has the picture be, in place of the window's: <paramref name="screen"/> is set to have one.</summary>
    partial void ScreenAsked(ref (Vector2I Size, int Scale)? screen);

    /// <summary>What the build does once the picture is fitted to a screen of <paramref name="size"/>.</summary>
    partial void ScreenFitted(Vector2I size);

    /// <summary>What the build does as the loop leaves the tree.</summary>
    partial void Leaving();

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
        Updating(update);
        InputSample sampled = input.Sample(Session.Schemes);
        Sampled(update, sampled);
        Session.Step(sampled);
        if (Session.Sounds.TakeRumble() is { } rumble && Session.Definition.FeelsRumbles(Session))
            source.Feel(rumble);
        Played();
    }

    /// <summary>
    /// When the loop is the program's main scene, begins the game the project setting names as the build begins it
    /// (<see cref="Begin"/>). A loop created in code is started by <see cref="Start"/> and does nothing here.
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
            Begin(definition);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Settles the renderer the game is drawn with from <paramref name="options"/>: where it is another than Godot started
    /// with, in an exported game, the game starts again with it, before anything of it is shown or heard, as Godot reads its
    /// renderer only as it starts, unless <paramref name="startsAgain"/> is false; one it started with already, or one Godot
    /// fell back from as it started, is not started again. Answers whether it starts again.
    /// </summary>
    private bool SettleRenderer(GameDefinition definition, Options options, bool startsAgain)
    {
        _choosesRenderer = Renderer.AreChosen;
        if (!_choosesRenderer)
            return false;
        _machineRenderer = Renderer.ForMachine();
        if (SetRenderer(definition, definition.ConfigurationOf(options)) && Renderer.StartsAsChosen && startsAgain
            && _rendererSet?.Renderer is { } chosen && chosen != Renderer.Running)
        {
            GD.Print($"Starting again with the renderer chosen, {chosen}, in place of {Renderer.Running}.");
            Renderer.StartAgain();
            return true;
        }

        Renderer.NoteStarted(_rendererSet?.Renderer);
        return false;
    }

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
        GameText.Read(content, $"{definition.LanguagesFolder}/{definition.Language(definition.ConfigurationOf(options))}.json");

    /// <summary>
    /// Begins play of <paramref name="definition"/>'s game: its session, played from <paramref name="source"/>, its world
    /// read, its sound, and its picture in the window. The options have the game's every control by then
    /// (<see cref="Options.AddMissingControls"/>), which the source may read.
    /// </summary>
    private void Play(GameDefinition definition, IInputSource source, ContentLibrary content, InstalledMods mods, SaveFile saves, Options options)
    {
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
    /// the largest whole scale the screen holds it, the rest of the screen padded (#4645, #4717, #4718). A build may have
    /// it be a screen of its own (<see cref="ScreenAsked"/>).
    /// </summary>
    private void FitScreen()
    {
        Window window = GetWindow();
        Vector2I standard = GameSession.StandardScreen;
        (Vector2I Size, int Scale)? asked = null;
        ScreenAsked(ref asked);
        (Vector2I size, int scale) = asked
            ?? (window.Mode == Window.ModeEnum.Fullscreen && _windowSet is { FullScreen: true } set
                ? (ScreenFor(set.Size, standard), ScaleFor(window.Size, ScreenFor(set.Size, standard)))
                : (ScreenFor(window.Size, standard), ScaleFor(window.Size, standard)));
        window.ContentScaleSize = size;
        Session.Shown.Resize(size);
        ScreenFitted(size);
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
            bool held = false;
            Holds(ref held);
            if (held)
                return;
            ulong began = Time.GetTicksUsec();
            Step();
            ulong taken = Time.GetTicksUsec() - began;
            SetWindow();
            if (_choosesRenderer)
                SetRenderer(Session.Definition, Session.Configuration);
            Updated(taken);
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
    private bool SetRenderer(GameDefinition definition, IConfiguration settings)
    {
        var asked = new StartingRenderer(definition.ChosenRenderer(settings) ?? _machineRenderer);
        if (_rendererSet == asked)
            return false;
        _rendererSet = asked;
        return Renderer.StartWith(asked.Renderer);
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        try
        {
            Leaving();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>The session ends with the loop: its player, if in no room, is freed with it.</summary>
    public override void _Notification(int what)
    {
        if (what == NotificationPredelete)
            _session?.LetPlayerGo();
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
