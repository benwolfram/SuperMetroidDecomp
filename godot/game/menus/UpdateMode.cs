using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Cinematics;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page of the update (#4586), UPDATE on the title: headed with the newer release's version, its notes beneath as
/// points, scrolled a line at a time with up and down (held, they go on), and at its foot two buttons side by side, left
/// and right choosing between them: BACK, and on the right, chosen as the page opens, what the running game can do with
/// the release (<see cref="ReleaseCheck.Kind"/>): DOWNLOAD, then on Android INSTALL, which opens the system's installer
/// (and opens of itself as the download is done), or on Windows and Linux RESTART TO UPDATE; elsewhere, OPEN RELEASE
/// PAGE. While the download comes, a line above the buttons says how far it has come and the right button is CANCEL.
/// Cancel, or BACK, goes back to the title; while the
/// download comes, cancel cancels it instead; while RESTART TO UPDATE puts the update in place, nothing is taken. The
/// page and the title each fade quickly into the other (<see cref="UpdateRules.QuickFadeUpdates"/>), not as play begins.
/// The pointer marks the button it moves onto and chooses the one it presses (#4627), and a tap flashes what it takes (#4838).
/// </summary>
public partial class UpdateMode : GameMode
{
    /// <summary>The buttons, left to right.</summary>
    private enum Act
    {
        Back,
        Update,
    }

    /// <summary>Where the notes stand, how far apart their lines are, and how many characters a line holds.</summary>
    private const int NotesX = 8, NotesY = MenuRows.PageFirstRowY, LineStep = 10,
        NotesLetters = (OptionsMenuLook.ScreenWidth - 2 * NotesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where the status line, and the buttons stand; how many lines of notes show at once.</summary>
    private const int StatusY = 176, ButtonsY = 190, ButtonHeight = 16,
        NotesLines = (StatusY - 4 - NotesY) / LineStep;

    /// <summary>How wide and high the download's bar is: the width of the notes, less room for its percent.</summary>
    private const int BarWidth = OptionsMenuLook.ScreenWidth - 2 * NotesX - 5 * OptionsMenuLook.CellWidth, BarHeight = 6;

    /// <summary>The middles of the two buttons, each in its half of the screen.</summary>
    private static readonly int[] ButtonMiddles = [OptionsMenuLook.ScreenWidth / 4, OptionsMenuLook.ScreenWidth * 3 / 4];

    /// <summary>How far left of a button the cursor stands.</summary>
    private const int CursorLeft = 8;

    /// <summary>How long up or down is held before it scrolls on, and how often it then scrolls, in updates.</summary>
    private const int HoldBefore = 16, HoldEvery = 3;

    private readonly List<Label> _notes = [];
    private readonly Label?[] _buttons = new Label?[2];
    private readonly string[] _names = ["", ""];
    private ScreenLayer? _layer;
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private Label? _status;
    private ColorRect? _bar, _barFill;
    private Label? _percent;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private Act _chosen = Act.Update;
    private int _held;
    private readonly TapTake _tapTake = new();

    /// <summary>The notes, wrapped to the page's width, and the first of them shown.</summary>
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
        string heading = $"{Session.Text.Get("title_menu_update")}: {Releases.NewerVersion}".ToUpperInvariant();
        layer.AddChild(OptionsMenuLook.Heading(Session, data, heading, 0, OptionsMenuLook.ScreenWidth));
        IReadOnlyList<string> notes = Releases.NewerNotes;
        _lines = notes.Count == 0
            ? [Session.Text.Get("update_no_notes")]
            : [.. notes.SelectMany(line => UpdateRules.NoteLines(line.ToUpperInvariant(), NotesLetters))];
        _status = OptionsMenuLook.Words("Status", "", OptionsMenuLook.Lettering.Small, NotesX, StatusY);
        layer.AddChild(_status);
        // The download's bar: a dim track, filled in the lettering's colour, its percent at its right.
        Color letters = _status.LabelSettings.FontColor;
        _bar = new ColorRect
        {
            Name = "Bar", Position = new Vector2(NotesX, StatusY + 1), Size = new Vector2(BarWidth, BarHeight),
            Color = letters with { A = 0.25f }, MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        _barFill = new ColorRect { Name = "Fill", Size = new Vector2(0, BarHeight), Color = letters, MouseFilter = Control.MouseFilterEnum.Ignore };
        _bar.AddChild(_barFill);
        layer.AddChild(_bar);
        _percent = OptionsMenuLook.Words("Percent", "", OptionsMenuLook.Lettering.Small, NotesX + BarWidth + 8, StatusY);
        layer.AddChild(_percent);
        ShowNotes();
        Refresh();
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(UpdateRules.QuickFadeUpdates);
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

        // Up and down scroll the notes a line, and on while held.
        int scroll = Scrolled(input);
        if (scroll != 0)
        {
            ScrollBy(scroll);
            return this;
        }

        // The pointer marks the button it is on as it moves onto it, and a press there chooses it too.
        (int? pointed, bool taken) = input.Pointer.Asks(ButtonAt(input.Pointer));
        if (pointed is { } over && (Act)over != _chosen)
        {
            Choose((Act)over);
            if (!taken)
                return this;
        }

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => TapFlash.Over(_layer ?? throw NotShown(), ButtonArea(_chosen)));

        if (!taken && input.WasAsked(GameAction.MenuLeft) && _chosen != Act.Back)
        {
            Choose(Act.Back);
            return this;
        }

        if (!taken && input.WasAsked(GameAction.MenuRight) && _chosen != Act.Update)
        {
            Choose(Act.Update);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        if (_chosen == Act.Back)
            return GoBack();
        Sound(menu => menu.SelectSound);
        if (releases.Progress is null)
            releases.Take();
        else
            releases.Cancel();
        Refresh();
        return this;
    }

    /// <summary>How many lines up or down to scroll this update: one as up or down is pressed, then one every few updates while held.</summary>
    private int Scrolled(GameInput input)
    {
        int way = input.WasAsked(GameAction.MenuUp) ? -1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (way != 0)
        {
            _held = 0;
            return way;
        }

        int held = input.IsHeld(GameAction.MenuUp) ? -1 : input.IsHeld(GameAction.MenuDown) ? 1 : 0;
        if (held == 0)
        {
            _held = 0;
            return 0;
        }

        _held++;
        return _held >= HoldBefore && (_held - HoldBefore) % HoldEvery == 0 ? held : 0;
    }

    /// <summary>Scrolls the notes <paramref name="by"/> lines, no further than their first or last line shown.</summary>
    private void ScrollBy(int by)
    {
        int at = Math.Clamp(_notesAt + by, 0, Math.Max(0, _lines.Count - NotesLines));
        if (at == _notesAt)
            return;
        _notesAt = at;
        Sound(menu => menu.MoveSound);
        ShowNotes();
    }

    /// <summary>Shows the notes from <see cref="_notesAt"/>.</summary>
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
    /// Shows the buttons and the line above them as the update now stands: the right button's words, and how far the
    /// download has come, or what came of it.
    /// </summary>
    private void Refresh()
    {
        ReleaseCheck releases = Releases;
        ShowButton(Act.Back, Session.Text.Get("menu_back"));
        ShowButton(Act.Update, Session.Text.Get(UpdateRules.UpdateRow(ReleaseCheck.Kind, releases.Progress is not null, releases.Ready)));
        (_buttons[(int)Act.Update] ?? throw NotShown()).Modulate = releases.Installing ? new Color(0.5f, 0.5f, 0.5f) : Colors.White;
        OptionsMenuLook.Rewrite(_status ?? throw NotShown(), UpdateRules.UpdateStatus(releases.Progress, releases.Installing, releases.Failed, releases.InstallFailed) is { } status
            ? Session.Text.Get(status)
            : "");
        int? percent = releases.Progress is < 1 and { } progress ? UpdateRules.Percent(progress) : null;
        (_bar ?? throw NotShown()).Visible = percent is not null;
        (_barFill ?? throw NotShown()).Size = new Vector2(BarWidth * (percent ?? 0) / 100, BarHeight);
        OptionsMenuLook.Rewrite(_percent ?? throw NotShown(), percent is { } shown ? $"{shown}%" : "");
    }

    /// <summary>Shows <paramref name="act"/>'s button as <paramref name="words"/>, in the middle of its half of the screen; the cursor follows where it moved.</summary>
    private void ShowButton(Act act, string words)
    {
        int index = (int)act;
        if (_buttons[index] is not null && _names[index] == words)
            return;
        _buttons[index]?.QueueFree();
        _names[index] = words;
        int width = words.Length * OptionsMenuLook.CellWidth;
        Label button = OptionsMenuLook.Words($"Button{index}", words, OptionsMenuLook.Lettering.Large, ButtonMiddles[index] - width / 2 + CursorLeft / 2, ButtonsY);
        _buttons[index] = button;
        (_layer ?? throw NotShown()).AddChild(button);
        PlaceCursor();
    }

    /// <summary>Where <paramref name="act"/>'s button takes a press: its words and the cursor's place before them.</summary>
    private Rect2 ButtonArea(Act act)
    {
        Label button = _buttons[(int)act] ?? throw NotShown();
        float left = button.Position.X - CursorLeft - OptionsMenuLook.CellWidth;
        float right = button.Position.X + button.GetMinimumSize().X + OptionsMenuLook.CellWidth / 2f;
        return new Rect2(left, ButtonsY - 2, right - left, ButtonHeight + 4);
    }

    /// <summary>The button the pointer is over, if any.</summary>
    private int? ButtonAt(Pointer pointer)
    {
        foreach (Act act in (Act[])[Act.Back, Act.Update])
        {
            if (_buttons[(int)act] is { } button && pointer.On(button) is { } at && ButtonArea(act).HasPoint(at + button.Position))
                return (int)act;
        }

        return null;
    }

    /// <summary>Goes back to the title, at its rest, quickly.</summary>
    private UpdateMode GoBack()
    {
        Sound(menu => menu.SelectSound);
        ScreenFade fade = _fade ?? throw NotShown();
        fade.FadeOut(UpdateRules.QuickFadeUpdates);
        _afterFade = static () => new TitleMode(TitleMode.Beginning.AtRest) { QuickReturn = true };
        return this;
    }

    /// <summary>Moves the cursor onto <paramref name="act"/>'s button, with the sound of it moving.</summary>
    private void Choose(Act act)
    {
        _chosen = act;
        Sound(menu => menu.MoveSound);
        PlaceCursor();
    }

    private void PlaceCursor()
    {
        if (_buttons[(int)_chosen] is not { } button)
            return;
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = PixelPosition.FromWhole((int)button.Position.X - CursorLeft, ButtonsY + ButtonHeight / 2);
        cursor.ShowPlace();
    }

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page of the update has not been shown.");
}
