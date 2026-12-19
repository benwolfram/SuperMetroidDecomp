using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>
/// The rows a screen of a mod's code adds, and the lines it says beneath them (#4979, #5242), in the look of the game's own
/// menus: a heading, the rows with what each is set to, and BACK, with the cursor and the touch of the game's pages. The
/// page (<see cref="ScriptedPage"/>) and the way to play (<see cref="ScriptedMode"/>) each have them.
/// </summary>
/// <param name="valueX">Where what a row is set to stands, in pixels from the screen's left.</param>
/// <param name="movedTo">Told the row the cursor has come to, by its number from 1.</param>
internal sealed class ScriptedRows(int valueX, Action<int> movedTo)
{
    /// <summary>Where the lines said stand, how far apart, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 160, LineStep = 9, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>What a press on the rows asks.</summary>
    public enum Asked
    {
        /// <summary>Nothing of the screen.</summary>
        Nothing,

        /// <summary>To go back: BACK, or cancel.</summary>
        Back,

        /// <summary>A row was chosen (<see cref="Chosen"/>).</summary>
        Chosen,
    }

    private readonly List<string> _names = [];
    private readonly Dictionary<int, string> _values = [];
    private readonly List<Label> _said = [];
    private readonly TapTake _tapTake = new();
    private string _saying = "";
    private ScreenLayer? _layer;
    private OptionsMenuData? _data;
    private GameSession? _session;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private int _row;

    /// <summary>Whether any row was added.</summary>
    public bool Any => _names.Count > 0;

    /// <summary>The row chosen last, by its number from 1.</summary>
    public int Chosen { get; private set; }

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added before they are shown.</summary>
    public int Add(string name)
    {
        if (_rows is not null)
            throw new InvalidOperationException("The rows are added as the screen is opened.");
        _names.Add(name);
        return _names.Count;
    }

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <exception cref="ArgumentException">There is no such row.</exception>
    public void SetValue(int row, string value)
    {
        if (row < 1 || row > _names.Count)
            throw new ArgumentException($"There is no row {row}.");
        _values[row] = value;
        _rows?.Show(row - 1, value);
    }

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what was said before; shown once the rows are.</summary>
    public void Say(string words)
    {
        _saying = words;
        if (_layer is not { } layer)
            return;
        foreach (Label line in _said)
            line.QueueFree();
        _said.Clear();
        foreach (string line in words.Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, LineLetters)))
        {
            Label shown = OptionsMenuLook.Words($"Said{_said.Count}", line, OptionsMenuLook.Lettering.Small, LinesX, LinesY + _said.Count * LineStep);
            layer.AddChild(shown);
            _said.Add(shown);
        }
    }

    /// <summary>Lays the menus' look on <paramref name="screen"/>, headed <paramref name="heading"/>; the rows are shown by <see cref="Show"/>.</summary>
    public void Open(GameMode screen, GameSession session, string heading)
    {
        OptionsMenuData data = _data = new OptionsMenuData();
        _session = session;
        session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(screen, session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(OptionsMenuLook.Heading(session, data, heading, 0, OptionsMenuLook.ScreenWidth));
    }

    /// <summary>Shows the rows added, and BACK beneath them, the cursor on the first.</summary>
    public void Show()
    {
        GameSession session = _session ?? throw NotOpen();
        _rows = new MenuRows([.. _names.Select(name => new MenuRows.Row(name)), new MenuRows.Row(session.Text.Get("menu_back"))], OptionsMenuLook.NameX,
            new MenuRows.Column(valueX), bottom: LinesY - 4);
        (_layer ?? throw NotOpen()).AddChild(_rows);
        foreach ((int row, string value) in _values)
            _rows.Show(row - 1, value);
        Say(_saying);
        PlaceCursor();
    }

    /// <summary>One update of the rows, by <paramref name="input"/>: the cursor moved, a row chosen, or back asked.</summary>
    public Asked Step(GameInput input)
    {
        (_cursor ?? throw NotOpen()).Step();
        if (input.AsksBack)
            return Asked.Back;
        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotOpen()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return Asked.Nothing;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => _rows.Flash(_row));
        int rows = _names.Count + 1, move = input.WasAsked(GameAction.MenuUp) ? rows - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % rows);
            return Asked.Nothing;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return Asked.Nothing;
        Sound(menu => menu.SelectSound);
        if (_row == _names.Count)
            return Asked.Back;
        Chosen = _row + 1;
        return Asked.Chosen;
    }

    private void MoveTo(int row)
    {
        _row = row;
        Sound(menu => menu.MoveSound);
        PlaceCursor();
    }

    private void PlaceCursor()
    {
        CinematicSprite cursor = _cursor ?? throw NotOpen();
        cursor.Place = (_rows ?? throw NotOpen()).Choose(_row);
        cursor.ShowPlace();
        if (_row < _names.Count)
            movedTo(_row + 1);
        else
            Say("");
    }

    private void Sound(Func<OptionsMenuData, string> sound) => (_session ?? throw NotOpen()).Sounds.Request(sound(_data ?? throw NotOpen()), channel: "menu");

    private static InvalidOperationException NotOpen() => new("The rows have not been shown.");
}
