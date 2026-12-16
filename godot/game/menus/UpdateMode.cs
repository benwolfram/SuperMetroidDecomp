using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page of the update (#4586), UPDATE on the title: the newer release's version as its heading, then its notes, a
/// page of them at a time (MORE, or left and right), in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>). Its first row does what the running game can do with the release
/// (<see cref="ReleaseCheck.Kind"/>): DOWNLOAD, then on Android INSTALL, which opens the system's installer (and opens of
/// itself as the download is done), or on Windows and Linux RESTART TO UPDATE; elsewhere, OPEN RELEASE PAGE. While the
/// download comes, a line above the rows says how far it has come and the row is CANCEL. Cancel, or BACK, goes back to
/// the title; while the download comes, cancel cancels it instead; while RESTART TO UPDATE puts the update in place,
/// nothing is taken. The pointer marks the row it moves onto and chooses
/// the one it presses (#4627), and a tap flashes what it takes (#4838).
/// </summary>
public partial class UpdateMode : GameMode
{
    /// <summary>What a row does.</summary>
    private enum Act
    {
        Update,
        More,
        Back,
    }

    /// <summary>Where the notes stand, how far apart their lines are, how many a page holds, and how many characters a line.</summary>
    private const int NotesX = 8, NotesY = MenuRows.PageFirstRowY, LineStep = 10, StatusY = 140,
        NotesLines = (StatusY - 6 - NotesY) / LineStep,
        NotesLetters = (OptionsMenuLook.ScreenWidth - 2 * NotesX) / OptionsMenuLook.CellWidth;

    private readonly List<Label> _notes = [];
    private ScreenLayer? _layer;
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private Act[] _acts = [];
    private string[] _names = [];
    private Label? _status;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private int _row;
    private readonly TapTake _tapTake = new();

    /// <summary>The notes, wrapped to the page's width, and the first of them the page shows.</summary>
    private IReadOnlyList<string> _lines = [];
    private int _notesAt;

    private ReleaseCheck Releases => Session.Service<ReleaseCheck>();

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _cursor = cursor;
        _layer = layer;
        string heading = Session.Text.Get("title_menu_update").ToUpperInvariant();
        layer.AddChild(OptionsMenuLook.Heading(Session, data, heading, 0, OptionsMenuLook.ScreenWidth));
        // The versions lead the notes: the title's UPDATE names none, its lettering having no digits.
        string versions = Session.Text.Get("update_versions", ("newer", Releases.NewerVersion ?? ""), ("running", Releases.Running ?? ""));
        IReadOnlyList<string> notes = Releases.NewerNotes;
        _lines =
        [
            .. OptionsMenuLook.Wrapped(versions.ToUpperInvariant(), NotesLetters),
            "",
            .. notes.Count == 0
                ? [Session.Text.Get("update_no_notes")]
                : notes.SelectMany(line => line.Length == 0 ? [""] : OptionsMenuLook.Wrapped(line.ToUpperInvariant(), NotesLetters)),
        ];
        _status = OptionsMenuLook.Words("Status", "", OptionsMenuLook.Lettering.Small, NotesX, StatusY);
        layer.AddChild(_status);
        ShowNotes();
        Refresh();
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(_fade.Levels);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        ScreenFade fade = _fade ?? throw NotShown();
        if (!fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then();
        }

        // Kept told that the update is shown, so that a download done opens the installer over this page, and never over play.
        ReleaseCheck releases = Releases;
        releases.Want(PlayerSettings.TestReleases.In(Session.Settings));
        if (releases.NewerRelease is null)
            return GoBack();
        Refresh();

        // While the update is put in place, the page stays: the game starts again from it.
        if (releases.Installing)
            return this;

        if (input.AsksBack)
        {
            if (releases.Progress is null)
                return GoBack();
            releases.Cancel();
            Sound(menu => menu.SelectSound);
            return this;
        }

        int pages = Pages;
        int turn = input.WasAsked(GameAction.MenuRight) ? 1 : input.WasAsked(GameAction.MenuLeft) ? pages - 1 : 0;
        if (turn != 0 && pages > 1)
        {
            Turn(turn);
            return this;
        }

        // The pointer marks the row it is on as it moves onto it, and a press there chooses it too.
        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => (_rows ?? throw NotShown()).Flash(_row));

        // Up wins when both are pressed, as in the options.
        int move = input.WasAsked(GameAction.MenuUp) ? _acts.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % _acts.Length);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        switch (_acts[_row])
        {
            case Act.Back:
                return GoBack();
            case Act.More:
                Turn(1);
                return this;
            default:
                Sound(menu => menu.SelectSound);
                if (releases.Progress is null)
                    releases.Take();
                else
                    releases.Cancel();
                Refresh();
                return this;
        }
    }

    /// <summary>How many pages the notes take.</summary>
    private int Pages => Math.Max(1, (_lines.Count + NotesLines - 1) / NotesLines);

    /// <summary>Turns the notes <paramref name="by"/> pages on, round to the first after the last.</summary>
    private void Turn(int by)
    {
        _notesAt = (_notesAt / NotesLines + by) % Pages * NotesLines;
        Sound(menu => menu.MoveSound);
        ShowNotes();
    }

    /// <summary>Shows the page of the notes from <see cref="_notesAt"/>.</summary>
    private void ShowNotes()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Label line in _notes)
            line.QueueFree();
        _notes.Clear();
        foreach ((string words, int at) in _lines.Skip(_notesAt).Take(NotesLines).Select((words, at) => (words, at)))
        {
            Label line = OptionsMenuLook.Words($"Note{at}", words, OptionsMenuLook.Lettering.Small, NotesX, NotesY + at * LineStep);
            layer.AddChild(line);
            _notes.Add(line);
        }
    }

    /// <summary>
    /// Shows the rows and the line above them as the update now stands: the first row's words, MORE where the notes take
    /// more than a page, and how far the download has come, or what came of it.
    /// </summary>
    private void Refresh()
    {
        ReleaseCheck releases = Releases;
        string first = Session.Text.Get(UpdateRules.UpdateRow(ReleaseCheck.Kind, releases.Progress is not null, releases.Ready));
        Act[] acts = Pages > 1 ? [Act.Update, Act.More, Act.Back] : [Act.Update, Act.Back];
        string[] names = [.. acts.Select(act => act switch
        {
            Act.Update => first,
            Act.More => Session.Text.Get("mods_more"),
            _ => Session.Text.Get("menu_back"),
        })];
        if (!names.SequenceEqual(_names))
        {
            _rows?.QueueFree();
            (_acts, _names) = (acts, names);
            _rows = new MenuRows([.. names.Select(name => new MenuRows.Row(name, AtFoot: true))], OptionsMenuLook.NameX, values: null);
            (_layer ?? throw NotShown()).AddChild(_rows);
            _row = Math.Min(_row, _acts.Length - 1);
            PlaceCursor();
        }

        _rows!.Grey(0, releases.Installing);
        OptionsMenuLook.Rewrite(_status ?? throw NotShown(), UpdateRules.UpdateStatus(releases.Progress, releases.Installing, releases.Failed, releases.InstallFailed) is { } status
            ? Session.Text.Get(status, ("percent", ((int)((releases.Progress ?? 0) * 100)).ToString(System.Globalization.CultureInfo.InvariantCulture)))
            : "");
    }

    /// <summary>Goes back to the title, at its rest.</summary>
    private UpdateMode GoBack()
    {
        Sound(menu => menu.SelectSound);
        ScreenFade fade = _fade ?? throw NotShown();
        fade.FadeOut(fade.Levels);
        _afterFade = static () => new TitleMode(TitleMode.Beginning.AtRest);
        return this;
    }

    /// <summary>Moves the cursor onto <paramref name="row"/>, with the sound of it moving.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        Sound(menu => menu.MoveSound);
        PlaceCursor();
    }

    private void PlaceCursor()
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = (_rows ?? throw NotShown()).Choose(_row);
        cursor.ShowPlace();
    }

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page of the update has not been shown.");
}
