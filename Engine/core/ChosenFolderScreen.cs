using System.Threading.Tasks;
using Engine.Shared;
using Godot;

namespace Engine.Core;

/// <summary>
/// The screen that asks where the saves, the mods and the options are to be kept (#5091, <see cref="ChosenFolder"/>), before anything
/// of them is opened: as the game first starts on Android, as the player asked from the options, and where the folder
/// chosen cannot be reached. It says why to choose one, over its choices: to pick a folder with the system's own chooser,
/// or to go on without. It asks for access to the device's storage where the game has none yet (<see cref="SharedStorage"/>), and
/// what it has is moved into the folder picked; where that holds some of the game's too, it asks which to go
/// on with. What cannot be done is said, and written to the log, and the player may pick again.
/// </summary>
public partial class ChosenFolderScreen : Control
{
    /// <summary>The names of what it says: the asking, as the game first does and as the player asked for it, that a folder cannot be reached, and what may be wrong with one picked.</summary>
    public const string AskWords = "folder_ask", AgainWords = "folder_again", LostWords = "folder_lost", RefusedWords = "folder_refused",
        ElsewhereWords = "folder_elsewhere", NotAllowedWords = "folder_not_allowed", FailedWords = "folder_failed", BothWords = "folder_both", MovingWords = "folder_moving";

    /// <summary>The names of its choices' words.</summary>
    public const string ChooseWords = "folder_choose", SkipWords = "folder_skip", KeepWords = "folder_keep", TheirsWords = "folder_theirs", MineWords = "folder_mine", BackWords = "menu_back";

    private const int FontSize = 8;

    /// <summary>The choices' ground: of the one the cursor is on, and of the others.</summary>
    private static readonly Color On = new(1, 1, 1, 0.45f), Off = new(1, 1, 1, 0.15f);

    private GameText? _words;
    private ChosenFolder? _choice;
    private Action? _answered;

    private readonly Label _said = LabelOfWords();

    /// <summary>Where the screen's words stand: above its choices.</summary>
    internal static Label LabelOfWords()
    {
        var words = new Label
        {
            Name = "Words", AutowrapMode = TextServer.AutowrapMode.WordSmart, VerticalAlignment = VerticalAlignment.Center,
            AnchorLeft = 0.03f, AnchorRight = 0.97f, AnchorTop = 0.01f, AnchorBottom = 0.68f,
        };
        words.AddThemeFontSizeOverride("font_size", FontSize);
        words.AddThemeConstantOverride("line_spacing", -2);
        return words;
    }

    private readonly List<(ColorRect Ground, Action Does)> _rows = [];
    private int _row;

    /// <summary>Whether the folder chosen before is there to be gone on with.</summary>
    private bool _reached;

    /// <summary>The folder picked, while the player is asked for access to the storage; whether the game was left for that, and come back to.</summary>
    private string? _awaiting;
    private bool _left, _back;

    /// <summary>Whether the system's chooser is open.</summary>
    private bool _choosing;

    /// <summary>The move under way; null while there is none.</summary>
    private Task? _moving;

    /// <summary>Whether the player is to be asked as the game starts: never answered, asked to be, or the folder chosen cannot be reached.</summary>
    public static bool IsDue(ChosenFolder choice)
    {
        ArgumentNullException.ThrowIfNull(choice);
        return !choice.IsAnswered || choice.IsAskedAgain || (choice.Folder is { } folder && !SharedStorage.CanKeepIn(folder));
    }

    /// <summary>The screen asking for <paramref name="choice"/> in <paramref name="words"/>, going on to <paramref name="answered"/> once it has taken itself away.</summary>
    public static ChosenFolderScreen Of(GameText words, ChosenFolder choice, Action answered)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(answered);
        return new ChosenFolderScreen { Name = "ChosenFolderScreen", _words = words, _choice = choice, _answered = answered };
    }

    private GameText Words => _words ?? throw new InvalidOperationException("The screen was given no words.");

    private ChosenFolder Choice => _choice ?? throw new InvalidOperationException("The screen was given no choice.");

    /// <summary>Where the saves, the mods and the options now are: the folder chosen before, or the game's own.</summary>
    private string Now => _reached && Choice.Folder is { } folder ? folder : Choice.Game;

    /// <inheritdoc/>
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_said);
        _reached = Choice.Folder is { } before && SharedStorage.CanKeepIn(before);
        Ask();
    }

    /// <summary>Asks for a folder: why to choose one, or where the one chosen is, or that it cannot be reached.</summary>
    private void Ask()
    {
        string? before = Choice.Folder;
        Ask(before is null ? Words.Get(AskWords) : Words.Get(_reached ? AgainWords : LostWords, ("folder", SharedStorage.NameOf(before))));
    }

    /// <summary>Asks for a folder, saying <paramref name="said"/>.</summary>
    private void Ask(string said) => Show(said, (ChooseWords, Choose), (Choice.IsAnswered && (Choice.Folder is null || _reached) ? KeepWords : SkipWords, GoOn));

    /// <summary>Shows <paramref name="said"/> over <paramref name="rows"/>, each by the name of its words, with the cursor on the first.</summary>
    private void Show(string said, params (string Words, Action Does)[] rows)
    {
        const float first = 0.69f, step = 0.1f, height = 0.085f;
        foreach ((ColorRect ground, _) in _rows)
        {
            RemoveChild(ground);
            ground.QueueFree();
        }

        _rows.Clear();
        _said.Text = said;
        for (int at = 0; at < rows.Length; at++)
        {
            float top = first + at * step;
            var ground = new ColorRect { Name = $"Row{at}", AnchorLeft = 0.2f, AnchorRight = 0.8f, AnchorTop = top, AnchorBottom = top + height };
            var words = new Label { Name = "Words", Text = Words.Get(rows[at].Words), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            words.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            words.AddThemeFontSizeOverride("font_size", FontSize);
            ground.AddChild(words);
            AddChild(ground);
            _rows.Add((ground, rows[at].Does));
        }

        MoveTo(0);
    }

    private void MoveTo(int row)
    {
        _row = row;
        for (int at = 0; at < _rows.Count; at++)
            _rows[at].Ground.Color = at == row ? On : Off;
    }

    /// <summary>Up and down move the cursor; Enter, Space, a face button or Start takes the row it is on, and a click or a touch the one it is on.</summary>
    public override void _Input(InputEvent @event)
    {
        if (_choosing || _awaiting is not null || _rows.Count == 0)
            return;
        switch (@event)
        {
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Up } or InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.DpadUp }:
                MoveTo((_row + _rows.Count - 1) % _rows.Count);
                break;
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Down } or InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.DpadDown }:
                MoveTo((_row + 1) % _rows.Count);
                break;
            case InputEventKey { Pressed: true, Echo: false, Keycode: Key.Enter or Key.KpEnter or Key.Space }:
            case InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A or JoyButton.B or JoyButton.X or JoyButton.Y or JoyButton.Start }:
                Take(_row);
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click:
                TakeAt(click.Position);
                break;
            case InputEventScreenTouch { Pressed: true } touch:
                TakeAt(touch.Position);
                break;
        }
    }

    private void TakeAt(Vector2 place)
    {
        int row = _rows.FindIndex(each => each.Ground.GetGlobalRect().HasPoint(place));
        if (row >= 0)
            Take(row);
    }

    /// <summary>Does what the choice <paramref name="row"/> does.</summary>
    internal void Take(int row)
    {
        MoveTo(row);
        _rows[row].Does();
    }

    /// <summary>Goes on with no folder picked: with the one chosen before where it is there, and with the game's own where none is.</summary>
    private void GoOn()
    {
        if (_reached)
            Choice.KeepAsItIs();
        else
            Choice.GoWithout();
        Leave();
    }

    /// <summary>Opens the system's chooser of folders, in the device's documents: it does not let the storage's own top be chosen.</summary>
    private void Choose()
    {
        _choosing = true;
        Error shown = DisplayServer.FileDialogShow(Words.Get(ChooseWords), OS.GetSystemDir(OS.SystemDir.Documents, sharedStorage: true), "", false, DisplayServer.FileDialogMode.OpenDir, [], Callable.From<bool, string[], int>(Chosen));
        if (shown == Error.Ok)
            return;
        _choosing = false;
        Fail($"{shown}");
    }

    /// <summary>Takes the folder the player picked, or their leaving the chooser without one.</summary>
    private void Chosen(bool chose, string[] folders, int filter)
    {
        _choosing = false;
        if (!chose || folders.Length == 0)
            return;
        GD.Print($"The folder picked for the saves, the mods and the options: {folders[0]}");
        if (SharedStorage.PathOf(folders[0]) is not { } folder)
        {
            Ask(Words.Get(ElsewhereWords));
            return;
        }

        if (SharedStorage.IsAllowed)
        {
            Picked(folder);
            return;
        }

        (_awaiting, _left, _back) = (folder, false, false);
        SharedStorage.Ask();
    }

    /// <summary>
    /// The system leaves the game to ask the player for access to the storage, and comes back to it with the answer, which
    /// the next frame takes: nothing can be added to the screen during a notification.
    /// </summary>
    public override void _Notification(int what)
    {
        if (what == NotificationApplicationPaused)
            _left = true;
        else if (what == NotificationApplicationResumed)
            _back = _left;
    }

    /// <summary>
    /// Goes on with <paramref name="folder"/>, now that the game has access, or says why it cannot: what it holds is looked
    /// at before anything is written there.
    /// </summary>
    internal void Picked(string folder)
    {
        if (!SharedStorage.CanKeepIn(folder))
        {
            Ask(Words.Get(FailedWords, ("error", SharedStorage.NameOf(folder))));
            return;
        }

        Settle(folder);
    }

    /// <summary>Moves what the game has into <paramref name="folder"/>, which can be written to, asking first which to go on with where both have some.</summary>
    internal void Settle(string folder)
    {
        string from = Now;
        if (Path.GetFullPath(folder) == Path.GetFullPath(from))
        {
            GoOn();
            return;
        }

        switch (ChosenFolder.Holds(folder, from))
        {
            case FolderHolds.Others:
                Ask(Words.Get(RefusedWords));
                return;
            case FolderHolds.Ours when ChosenFolder.HoldsAny(from):
                Show(Words.Get(BothWords), (TheirsWords, () => Move(folder, from, withTheirs: true)), (MineWords, () => Move(folder, from, withTheirs: false)), (BackWords, Ask));
                return;
            default:
                Move(folder, from, withTheirs: true);
                return;
        }
    }

    /// <summary>Moves what is in <paramref name="from"/> off the main thread, as mods may be large.</summary>
    private void Move(string folder, string from, bool withTheirs)
    {
        ChosenFolder choice = Choice;
        // With nothing of the game's there, what is moved takes its place there under its own name.
        bool theirs = withTheirs && ChosenFolder.Holds(folder, from) == FolderHolds.Ours;
        Show(Words.Get(MovingWords));
        _moving = Task.Run(() => choice.MoveInto(folder, from, theirs));
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_awaiting is { } folder && _back)
        {
            _awaiting = null;
            if (SharedStorage.IsAllowed)
                Picked(folder);
            else
                Ask(Words.Get(NotAllowedWords));
            return;
        }

        if (_moving is not { IsCompleted: true } moved)
            return;
        _moving = null;
        if (moved.Exception is { } failed)
        {
            GD.PrintErr($"The saves, the mods and the options could not be moved: {failed}");
            Fail((failed.InnerException ?? failed).Message);
            return;
        }

        GD.Print($"The saves, the mods and the options are kept in {Choice.Folder}.");
        Leave();
    }

    /// <summary>Says what could not be done, and asks again.</summary>
    private void Fail(string why)
    {
        GD.PrintErr($"The folder for the saves, the mods and the options could not be used: {why}");
        Ask(Words.Get(FailedWords, ("error", why)));
    }

    private void Leave()
    {
        Action answered = _answered ?? throw new InvalidOperationException("The screen was given nothing to go on to.");
        GetParent().RemoveChild(this);
        QueueFree();
        answered();
    }
}
