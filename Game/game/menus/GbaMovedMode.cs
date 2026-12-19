using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Schemes;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// What a player whose STYLE was GBA is told once, as the game starts, now that GBA is a mod (#5088): that they play
/// by CLASSIC, and where GBA went. In the look of the Godot game's own menus (<see cref="OptionsMenuLook"/>), over two rows:
/// OK, which goes on to the title, and MODS, which opens the page of mods.
/// </summary>
public partial class GbaMovedMode : GameMode
{
    /// <summary>The style as the settings had it, up to v2.0.x.</summary>
    private const string Before = "GBA";

    /// <summary>The rows, top to bottom, each by the name of its words.</summary>
    private static readonly string[] Choices = ["menu_ok", "mods_heading"];

    /// <summary>Where the lines stand, how far apart, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 40, LineStep = 9, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where the rows begin, beneath the lines.</summary>
    private const int RowsY = 160;

    private readonly TapTake _tapTake = new();
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private int _row;

    /// <summary>Whether the player of <paramref name="session"/> has GBA set as it was before it was a mod.</summary>
    public static bool IsDue(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Configuration.Get<ControlSettings>().ControlStyle == Before;
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        // They are put on CLASSIC as they are told of it.
        Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = ClassicScheme.Called });
        Session.Options.Save();
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _cursor = cursor;
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("menu_controls"), 0, OptionsMenuLook.ScreenWidth));
        string[] lines = [.. Session.Text.Get("gba_moved").Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, LineLetters))];
        for (int at = 0; at < lines.Length; at++)
            layer.AddChild(OptionsMenuLook.Words($"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        _rows = new MenuRows([.. Choices.Select(choice => new MenuRows.Row(Session.Text.Get(choice)))], OptionsMenuLook.NameX, values: null, firstRowY: RowsY);
        layer.AddChild(_rows);
        PlaceCursor();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        if (input.AsksBack)
            return Leave(0);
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
        return row == 0 ? new TitleMode(TitleMode.Beginning.Afresh) : new ModsMode();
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

    private static InvalidOperationException NotShown() => new("The screen has not been shown.");
}
