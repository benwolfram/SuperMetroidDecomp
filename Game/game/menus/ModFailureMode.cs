using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen play stops on at a failure of a mod (#4974), in the look of the Godot game's own menus
/// (<see cref="OptionsMenuLook"/>): which mod, the file and the line where there is one, and what is wrong, over two rows:
/// TITLE, and MODS, which opens the mod's own page, or the mods' where it is not installed. As it opens it asks the
/// repository the mod came from, beside the page, for an update of it (<see cref="ModRepository.UpdateOf"/>); where there is
/// one, UPDATE stands above the two, and installs it and opens the mod's own page. Nothing of the game it stopped
/// goes on: every row leaves it. The whole of the failure is in the log (<see cref="GameSession.Step"/>).
/// </summary>
/// <param name="failure">What went wrong, in which mod.</param>
public partial class ModFailureMode(ModFailure failure) : GameMode
{
    /// <summary>The rows, each by the name of its words.</summary>
    private const string Title = "mod_failure_title", Mods = "mods_heading", Update = "mods_update";

    /// <summary>Where the lines of what is wrong stand, how far apart, how many of them there is room for, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 36, LineStep = 9, LinesMost = 13, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where TITLE stands, beneath the lines, UPDATE's place above it; and where what is said of the update stands, under the rows.</summary>
    private const int TitleY = 176, SaidY = 214;

    /// <summary>Where the bar of the update's download stands, in the place of the rows, and how tall it is.</summary>
    private const int MeasureX = 48, MeasureY = TitleY + MenuRows.RowStep, MeasureHeight = 6;

    /// <summary>The mod that failed may be the one the controls go by.</summary>
    public override bool IsOnGameControls => true;

    private readonly TapTake _tapTake = new();
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private ScreenLayer? _layer;
    private MenuRows? _rows;
    private Label? _said;

    /// <summary>The rows shown, top to bottom, and the one the cursor is on.</summary>
    private string[] _choices = [Title, Mods];
    private int _row;

    /// <summary>The asking for an update of the mod, run beside the page; null once it has ended, or where there is nowhere to ask.</summary>
    private Task<RepositoryMod?>? _asking;

    /// <summary>The update offered; null while none is.</summary>
    private RepositoryMod? _update;

    /// <summary>The installing of the update, which the page waits for; null while none is under way.</summary>
    private Task<InstalledMod>? _installing;

    /// <summary>How far the update's download has come; hidden while there is none.</summary>
    private readonly ProgressBar _measure = new()
    {
        Name = "Measure",
        MinValue = 0,
        MaxValue = 1,
        Step = 0,
        ShowPercentage = false,
        Visible = false,
        Position = new Vector2(MeasureX, MeasureY),
        Size = new Vector2(OptionsMenuLook.ScreenWidth - 2 * MeasureX, MeasureHeight),
    };

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("mod_failure_heading"), 0, OptionsMenuLook.ScreenWidth));
        IReadOnlyList<string> lines = Lines();
        for (int at = 0; at < Math.Min(lines.Count, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words($"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        layer.AddChild(_measure);
        ShowRows(Title);
        if (Session.Mods.Has(failure.Mod) && Session.Mods.Find(failure.Mod) is { Manifest.Source: not null } mod)
            _asking = ModRepository.UpdateOf(mod, NuGetVersion.Running(), GetTree());
    }

    /// <summary>Shows the rows there are now, TITLE and MODS in the same places whether or not UPDATE stands above them, with the cursor on <paramref name="on"/>.</summary>
    private void ShowRows(string on)
    {
        _choices = _update is null ? [Title, Mods] : [Update, Title, Mods];
        _row = Array.IndexOf(_choices, on);
        _rows?.QueueFree();
        _rows = new MenuRows([.. _choices.Select(choice => new MenuRows.Row(Session.Text.Get(choice)))], OptionsMenuLook.NameX, values: null,
            firstRowY: TitleY - Array.IndexOf(_choices, Title) * MenuRows.RowStep);
        (_layer ?? throw NotShown()).AddChild(_rows);
        PlaceCursor();
    }

    /// <summary>Says the words <paramref name="name"/> names under the rows, in place of what was said.</summary>
    private void Say(string name)
    {
        _said?.QueueFree();
        _said = OptionsMenuLook.Words("Said", Session.Text.Get(name), OptionsMenuLook.Lettering.Small, LinesX, SaidY);
        (_layer ?? throw NotShown()).AddChild(_said);
    }

    /// <summary>Offers the update the asking found, if any; one that failed is said, and written to the log in full.</summary>
    private void AskingEnded(Task<RepositoryMod?> asking)
    {
        _asking = null;
        if (asking.Exception is { } failed)
        {
            GD.PushError($"No update of the mod \"{failure.Mod}\" could be asked for: {failed.InnerException ?? failed}");
            Say("mod_failure_unasked");
            return;
        }

        _update = asking.Result;
        if (_update is not null)
            ShowRows(_choices[_row]);
    }

    /// <summary>Begins installing <paramref name="update"/>, the rows put away for the bar of its download until it ends.</summary>
    private void BeginUpdate(RepositoryMod update)
    {
        Sound(menu => menu.SelectSound);
        ShowInstalling(true);
        Say("mods_working");
        _measure.Value = 0;
        _installing = ModRepository.Install(Session.Mods, update, GetTree(), new Progress<double>(done => _measure.Value = done));
    }

    private void ShowInstalling(bool installing)
    {
        _measure.Visible = installing;
        (_rows ?? throw NotShown()).Visible = !installing;
        (_cursor ?? throw NotShown()).Visible = !installing;
    }

    /// <summary>Opens the updated mod's page, the mods laid again with it; an update that failed is said, and written to the log in full.</summary>
    private GameMode InstallingEnded(Task<InstalledMod> installing)
    {
        _installing = null;
        if (installing.Exception is { } failed)
        {
            GD.PushError($"The mod \"{failure.Mod}\" could not be updated: {failed.InnerException ?? failed}");
            ShowInstalling(false);
            Say("mod_failure_not_updated");
            return this;
        }

        GameMode next = Leave(Mods);
        Session.LayModsAgain();
        return next;
    }

    /// <summary>The lines that say what is wrong, each no longer than fits.</summary>
    private IReadOnlyList<string> Lines()
    {
        string said = failure.Words is { } words ? Session.Text.Get(words.Name, [.. words.Given.Select(given => (given.Item1, given.Item2.ToUpperInvariant()))])
            : failure.Problem?.ToUpperInvariant() ?? "";
        string mod = failure.Name.ToUpperInvariant();
        string? place = failure.File is not { } file ? null
            : failure.Line > 0 ? Session.Text.Get("mod_failure_line", ("file", file.ToUpperInvariant()), ("line", $"{failure.Line}"))
            : file.ToUpperInvariant();
        return [.. new[] { mod, place, said }.OfType<string>().SelectMany(line => (string[])[.. line.Split('\n').SelectMany(part => OptionsMenuLook.Wrapped(part, LineLetters)), ""])];
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        if (_installing is { } installing)
            return installing.IsCompleted ? InstallingEnded(installing) : this;
        if (_asking is { IsCompleted: true } asking)
            AskingEnded(asking);
        if (input.AsksBack)
            return Leave(Title);
        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => (_rows ?? throw NotShown()).Flash(_row));
        int move = input.WasAsked(GameAction.MenuUp) ? _choices.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % _choices.Length);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        if (_choices[_row] == Update)
        {
            BeginUpdate(_update ?? throw new InvalidOperationException("UPDATE is shown with no update offered."));
            return this;
        }

        return Leave(_choices[_row]);
    }

    private GameMode Leave(string choice)
    {
        Sound(menu => menu.SelectSound);

        // The game it stopped is left for good: either page is come to with no game.
        Session.BeginAgain();
        Settings.ShownSettings.Apply(Session);
        return choice == Title ? new TitleMode(TitleMode.Beginning.Afresh) : new ModsMode(failure.Mod);
    }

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

    private static InvalidOperationException NotShown() => new("The screen of a mod's failure has not been shown.");
}
