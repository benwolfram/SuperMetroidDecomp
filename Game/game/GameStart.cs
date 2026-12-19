using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Godot;

namespace Engine.Core;

/// <summary>
/// The game's own start of its loop: the assets made where there are none, the renderer settled and the shaders drawn,
/// the folder of the player's files chosen, and play from the player's devices, or from a recording the game was started
/// with (<c>--play</c>), and recorded where it was started with <c>--record</c>.
/// </summary>
public partial class GameLoop
{
    /// <summary>The recording of the session the player asked for by starting the game with --record; none otherwise.</summary>
    private InputRecording? _recording;

    /// <summary>The recording played in place of the player's devices, asked for by starting the game with --play; none otherwise.</summary>
    private InputPlayback? _playback;

    /// <summary>What the game has settled by the time it can be played: what <see cref="PlayGame"/> begins it with.</summary>
    private sealed record Started(GameDefinition Definition, Options Options, ContentLibrary Content, SaveFile Saves, InstalledMods Mods);

    partial void Begin(GameDefinition definition)
    {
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
        GameText SetupText() => assets.Maker.Words(definition.ConfigurationOf(OptionsBeforePlay(definition)));
        string[] arguments = OS.GetCmdlineUserArgs();
        if (AssetsPreparation.IsAsked(arguments))
        {
            GetTree().Quit(AssetsPreparation.Run(assets, SetupText(), arguments, Console.Out, Console.Error));
            return;
        }

        // Assets read from a folder the command line names are read as they are: nothing is made into it.
        if (!ContentLibrary.IsFolderAsked && assets.IsNeeded)
        {
            AddChild(AssetsSetup.Of(assets, SetupText(), () => Prepare(definition)));
            return;
        }
#endif

        Prepare(definition);
    }

    /// <summary>
    /// Prepares the game the project names to be played, its assets being there: settles the renderer and has the game's
    /// shaders drawn, and then opens it (<see cref="Open"/>).
    /// </summary>
    private void Prepare(GameDefinition definition)
    {
        try
        {
            // An exported game takes arguments it does not know of among its own; one started from the editor, after "--".
            string[] arguments = [.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()];

            // The renderer is settled before anything is drawn, from the player's options as they can be read before the
            // folder they are kept in is chosen, which is then asked for just before the title (#5169); where the options in
            // the folder chosen name another, the game starts again with it as it opens. A recording's options are its own,
            // read as it opens, which settles the renderer from them.
            Options before = OptionsBeforePlay(definition);
            if (InputPlayback.AskedFile(arguments) is null && SettleRenderer(definition, before, startsAgain: true))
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
                void Draw() => AddChild(ShaderSetup.Of(words, () => Open(definition, arguments, content), Fail));
                if (ShaderCrash.OfDevice.Left() is null)
                    Draw();
                else
                    AddChild(ShaderCrashScreen.Of(words, ShaderCrash.OfDevice, Draw));
                return;
            }

            Open(definition, arguments, content);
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
    private void Open(GameDefinition definition, string[] arguments, ContentLibrary content)
    {
        try
        {
            // On Android the player is asked where to keep the saves, the mods and the options before play opens any
            // (#5091), just before the title (#5169): once, and again as they ask to be or where the folder chosen cannot
            // be reached. A recording has a folder of its own.
            if (InputPlayback.AskedFile(arguments) is null && PlayerFiles.Choice is { } choice && ChosenFolderScreen.IsDue(choice))
            {
                AddChild(ChosenFolderScreen.Of(WordsBeforePlay(definition, OptionsBeforePlay(definition), content), choice,
                    () => Open(definition, arguments, content)));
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
                    PlayerFiles.PathOfPlay(PlayerFiles.SavesFolder), ProjectSettings.GetSetting(NuGetVersion.VersionSetting, "").AsString(), mods.ForRecording());
                GD.Print($"Recording the inputs to {_recording.File}");
            }

            Options options = Options.Load(PlayerFiles.PathOfPlay(PlayerFiles.OptionsFile), definition.StandardBindings);
            if (SettleRenderer(definition, options, startsAgain: true))
                return;

            PlayGame(new Started(definition, options, content, saves, mods));
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>The saved games kept with the game.</summary>
    private static SaveFile SavesOf(GameDefinition definition) => new(PlayerFiles.PathOfPlay(PlayerFiles.SavesFolder), definition.SaveSlots);

    /// <summary>The mods installed with the game, and the one the command line names.</summary>
    private static InstalledMods ModsOf(GameDefinition definition)
    {
        var mods = new InstalledMods(PlayerFiles.PathOfPlay(InstalledMods.Folder), definition.IsLookOrSound);
        if (InstalledMods.AskedFolder([.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()]) is { } folder)
            mods.PlayWith(folder);
        return mods;
    }

    /// <summary>Begins play of the game its start has settled: from the player's devices, or the recording it plays.</summary>
    private void PlayGame(Started started)
    {
        try
        {
            (GameDefinition definition, Options options, ContentLibrary content, SaveFile saves, InstalledMods mods) = started;
            options.AddMissingControls(definition.StandardControls);
            DeviceInputSource? devices = _playback is null ? Devices(options) : null;
            IInputSource source = devices is not null ? new MappedDevices(devices) : _playback!;
            Play(definition, source, content, mods, saves, options);

            // F11 and Alt+Enter switch between filling the screen and a window where the loop sets the window, the keys
            // reaching nothing of play (#4920).
            if (_setsWindow && devices is not null)
                devices.WindowShortcut += () => Session.Definition.SwitchFullScreen(Session);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>The player's devices, read as <paramref name="options"/> have them.</summary>
    private DeviceInputSource Devices(Options options)
    {
        var devices = new DeviceInputSource();
        AddChild(devices);
        devices.Watch(options);
        return devices;
    }

    partial void Updating(long update)
    {
        // A recording played has the picture the size it was as each update was played.
        if (_playback is not null && _playback.ScreenChangesOn(update))
            FitScreen();
        if (_playback is not null && update == _playback.Updates + 1)
            GD.Print($"[update {update}] the recording {_playback.File} is over: nothing is held from now on");
    }

    partial void Sampled(long update, InputSample sampled) => _recording?.Played(update, sampled);

    partial void Played() => _recording?.Arrived(Session.UpdateNumber, Session.LastArrival);

    partial void ScreenAsked(ref (Vector2I Size, int Scale)? screen)
    {
        // A recording played has the picture of the size it was, at the largest whole scale the window holds it.
        if (_playback is null)
            return;
        (int width, int height) = _playback.ScreenFor(Session.UpdateNumber + 1);
        var size = new Vector2I(width, height);
        screen = (size, ScaleFor(GetWindow().Size, size));
    }

    partial void ScreenFitted(Vector2I size) => _recording?.Screen(Session.UpdateNumber + 1, size.X, size.Y);

    /// <summary>Closes the recording, if there is one, once every line asked for is written.</summary>
    partial void Leaving()
    {
        _recording?.Dispose();
        _recording = null;
    }
}
