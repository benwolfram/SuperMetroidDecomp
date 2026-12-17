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
/// TITLE, and MODS, which opens the mod's own page, or the mods' where it is not installed. Nothing of the game it stopped
/// goes on: either row leaves it. The whole of the failure is in the log (<see cref="GameSession.Step"/>).
/// </summary>
/// <param name="failure">What went wrong, in which mod.</param>
public partial class ModFailureMode(ModFailure failure) : GameMode
{
    /// <summary>The rows, top to bottom, each by the name of its words.</summary>
    private static readonly string[] Choices = ["mod_failure_title", "mods_heading"];

    private const int TitleRow = 0;

    /// <summary>Where the lines of what is wrong stand, how far apart, how many of them there is room for, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 36, LineStep = 9, LinesMost = 14, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where the rows begin, beneath the lines.</summary>
    private const int RowsY = 176;

    /// <summary>The mod that failed may be the one the controls go by.</summary>
    public override bool IsOnGameControls => true;

    private readonly TapTake _tapTake = new();
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private int _row;

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _cursor = cursor;
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("mod_failure_heading"), 0, OptionsMenuLook.ScreenWidth));
        IReadOnlyList<string> lines = Lines();
        for (int at = 0; at < Math.Min(lines.Count, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words($"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        _rows = new MenuRows([.. Choices.Select(choice => new MenuRows.Row(Session.Text.Get(choice)))], OptionsMenuLook.NameX, values: null, firstRowY: RowsY);
        layer.AddChild(_rows);
        PlaceCursor();
    }

    /// <summary>The lines that say what is wrong, each no longer than fits.</summary>
    private IReadOnlyList<string> Lines()
    {
        string said = failure.Words is { } words ? Session.Text.Get(words.Name, [.. words.Given.Select(given => (given.Item1, given.Item2.ToUpperInvariant()))])
            : failure.Problem?.ToUpperInvariant() ?? "";
        string mod = $"{failure.Name.ToUpperInvariant()} {failure.Version.ToUpperInvariant()}";
        string? place = failure.File is not { } file ? null
            : failure.Line > 0 ? Session.Text.Get("mod_failure_line", ("file", file.ToUpperInvariant()), ("line", $"{failure.Line}"))
            : file.ToUpperInvariant();
        return [.. new[] { mod, place, said }.OfType<string>().SelectMany(line => (string[])[.. line.Split('\n').SelectMany(part => OptionsMenuLook.Wrapped(part, LineLetters)), ""])];
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        if (input.AsksBack)
            return Leave(TitleRow);
        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => (_rows ?? throw NotShown()).Flash(_row));
        if (!taken && (input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)))
        {
            MoveTo(Choices.Length - 1 - _row);
            return this;
        }

        return taken || input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) ? Leave(_row) : this;
    }

    private GameMode Leave(int row)
    {
        Sound(menu => menu.SelectSound);

        // The game it stopped is left for good, and its mods with it: either page is come to with no game.
        Session.BeginAgain();
        Session.LeaveGameMods();
        Settings.ShownSettings.Apply(Session);
        return row == TitleRow ? new TitleMode(TitleMode.Beginning.Afresh) : new ModsMode(failure.Mod);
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
