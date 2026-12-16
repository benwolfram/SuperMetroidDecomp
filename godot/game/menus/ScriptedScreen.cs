using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>What the screens that are a mod's code (#4979) have in common: the data that names them.</summary>
public static class ScriptedScreen
{
    /// <summary>The screen the data file at <paramref name="path"/> gives.</summary>
    /// <exception cref="ContentException">The file cannot be read as one, or names nothing.</exception>
    public static ScriptedScreenData Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new ScriptedScreenData();
        content.ReadData(path, data.Deserialize);
        return data.Name.Length > 0 && data.Code.Length > 0 ? data : throw new ContentException(path, "gives no name, or no code.");
    }
}

/// <summary>
/// A way to play that is a mod's code (#4979): chosen as a new game begins (<see cref="WaysToPlayMode"/>), it has the screen
/// until it begins a game of its own, with what it has given her and in the room it says, or goes to the title.
/// </summary>
/// <param name="path">Its data file, in <see cref="Folder"/>.</param>
/// <param name="newGameFacts">The facts the game it begins records as it begins, what it records of its own after them: the difficulty chosen for it.</param>
[ModKind("mode")]
[ModStandIn]
public partial class ScriptedMode(string path, IReadOnlyList<string> newGameFacts) : GameMode
{
    /// <summary>The folder of the assets tree the ways to play are in, which only mods give.</summary>
    public const string Folder = "modes";

    private readonly List<string> _facts = [.. newGameFacts];
    private readonly List<(string Equipment, string Amount, int By)> _given = [];
    private readonly Dictionary<string, Label> _words = new(StringComparer.Ordinal);
    private ScreenLayer? _layer;
    private ModPart? _code;
    private GameInput _input = GameInput.None;
    private GameMode? _next;

    private ModPart Code => _code ??= new ModPart(Session.Content, ScriptedScreen.Read(Session.Content, path).Code, this);

    /// <summary>It has the screen: what it shows is put there.</summary>
    [AsksMods("enter")]
    private partial void Entered();

    /// <summary>One update of it.</summary>
    [AsksMods("step")]
    private partial void Plays();

    /// <inheritdoc/>
    protected override void Enter()
    {
        _layer = new ScreenLayer { Name = "Screen", Layer = 10 };
        AddChild(_layer);
        _layer.AddChild(new ScreenCover { Name = "Black", Color = Colors.Black });
        Entered();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        _input = input;
        Plays();
        return _next ?? this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }

    /// <summary>Writes <paramref name="text"/> in the menus' small lettering, each letter 8 pixels wide, on the screen of 256 by 224 pixels, in place of what was last written as <paramref name="name"/>; no text takes it away.</summary>
    /// <param name="name">What this writing is known by, to write over it or take it away later.</param>
    /// <param name="text">What is written; empty to take it away.</param>
    /// <param name="x">Where its left edge is, in pixels from the screen's left.</param>
    /// <param name="y">Where its top edge is, in pixels from the screen's top.</param>
    [ForMods]
    private void Write(string name, string text, int x, int y)
    {
        if (_words.Remove(name, out Label? before))
            before.QueueFree();
        if (text.Length == 0)
            return;
        Label words = _words[name] = OptionsMenuLook.Words(name, text, OptionsMenuLook.Lettering.Small, x, y);
        (_layer ?? throw new InvalidOperationException("The screen is not shown yet.")).AddChild(words);
    }

    /// <summary>Whether <paramref name="action"/> was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest.</summary>
    /// <param name="action">The action, by its name, as "confirm".</param>
    /// <returns>Whether it was pressed on this update and not before.</returns>
    [ForMods]
    private bool Pressed(string action) => _input.WasPressed(new GameAction(action));

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    /// <param name="name">The sound, by its name: its file is <c>sounds/</c>, the name, and <c>.ogg</c>.</param>
    [ForMods]
    private void PlaySound(string name) => Session.Sounds.Request(name, channel: "menu");

    /// <summary>Has the game it begins record <paramref name="fact"/> as it begins.</summary>
    /// <param name="fact">The fact, by its name: the game's own or one of your own.</param>
    [ForMods]
    private void RecordFact(string fact) => _facts.Add(fact);

    /// <summary>Has the game it begins begin with <paramref name="equipment"/> hers, switched on.</summary>
    /// <param name="equipment">The equipment, by its name, as "morph_ball".</param>
    [ForMods]
    private void Grant(string equipment) => _given.Add((equipment, "", 0));

    /// <summary>Has the game it begins begin with <paramref name="by"/> more of <paramref name="what"/>, and room for as much.</summary>
    /// <param name="what">The amount, by its name, as "missiles".</param>
    /// <param name="by">How many more can be held, and are given.</param>
    [ForMods]
    private void Expand(string what, int by) => _given.Add(("", what, by));

    /// <summary>Begins its game, in <paramref name="room"/> at the entry point <paramref name="entry_point"/>, and saves it there.</summary>
    /// <param name="room">The room's file, by its path, as "rooms/crateria/landing_site.room".</param>
    /// <param name="entry_point">The way in, by its name in that room.</param>
    [ForMods]
    private void BeginGame(string room, string entry_point)
    {
        (string Equipment, string Amount, int By)[] given = [.. _given];
        _next = GameLoad.OfNewGameIn(room, entry_point, _facts, inventory =>
        {
            foreach ((string equipment, string amount, int by) in given)
            {
                if (equipment.Length > 0)
                {
                    inventory.Grant(equipment);
                    continue;
                }

                inventory.Expand(amount, by);
                inventory.Add(amount, by);
            }
        });
    }

    /// <summary>Goes to the title, no game begun.</summary>
    [ForMods]
    private void GoToTitle() => _next = new TitleMode(TitleMode.Beginning.Afresh);
}

/// <summary>
/// A page of a mod's own that is its code (#4979), opened from the mod's page among the mods: a heading, rows the code adds,
/// and a few lines it says beneath them, in the look of the game's own menus. Going back, by cancel or BACK, goes to the
/// mod's page again.
/// </summary>
/// <param name="path">Its data file, in <see cref="Folder"/>.</param>
/// <param name="mod">The mod, by its id, whose page it was opened from.</param>
[ModKind("page")]
[ModStandIn]
public partial class ScriptedPage(string path, string mod) : GameMode
{
    /// <summary>The folder of the assets tree mods' pages are in, which only mods give.</summary>
    public const string Folder = "pages";

    /// <summary>Where the lines it says stand, how far apart, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 160, LineStep = 9, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    private readonly List<string> _names = [];
    private readonly Dictionary<int, string> _values = [];
    private readonly List<Label> _said = [];
    private readonly TapTake _tapTake = new();
    private ScreenLayer? _layer;
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private ModPart? _code;
    private int _row;
    private bool _closed;

    private ModPart Code => _code ??= new ModPart(Session.Content, ScriptedScreen.Read(Session.Content, path).Code, this);

    /// <summary>The page is opened: its rows are added here.</summary>
    [AsksMods("enter")]
    private partial void Entered();

    /// <summary>The row <paramref name="row"/> was chosen, by the number it was added as.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [AsksMods("on_chosen")]
    private partial void Chosen(int row);

    /// <summary>The cursor has come to the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [AsksMods("on_moved_to")]
    private partial void MovedTo(int row);

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added as the page is opened.</summary>
    /// <param name="name">The words of the row.</param>
    /// <returns>The row's number, the first being 1.</returns>
    [ForMods]
    private int AddRow(string name)
    {
        if (_rows is not null)
            throw new InvalidOperationException("The rows of a page are added as it is opened.");
        _names.Add(name);
        return _names.Count;
    }

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="value">What is shown.</param>
    [ForMods]
    private void SetValue(int row, string value)
    {
        if (row < 1 || row > _names.Count)
            throw new ArgumentException($"The page has no row {row}.");
        _values[row] = value;
        _rows?.Show(row - 1, value);
    }

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what it said before.</summary>
    /// <param name="words">What is said; empty for nothing.</param>
    [ForMods]
    private void Say(string words)
    {
        foreach (Label line in _said)
            line.QueueFree();
        _said.Clear();
        foreach (string line in words.Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, LineLetters)))
        {
            Label shown = OptionsMenuLook.Words($"Said{_said.Count}", line, OptionsMenuLook.Lettering.Small, LinesX, LinesY + _said.Count * LineStep);
            (_layer ?? throw NotShown()).AddChild(shown);
            _said.Add(shown);
        }
    }

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    /// <param name="name">The sound, by its name: its file is <c>sounds/</c>, the name, and <c>.ogg</c>.</param>
    [ForMods]
    private void PlaySound(string name) => Session.Sounds.Request(name, channel: "menu");

    /// <summary>Closes the page.</summary>
    [ForMods]
    private void Close() => _closed = true;

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, ScriptedScreen.Read(Session.Content, path).Name.ToUpperInvariant(), 0, OptionsMenuLook.ScreenWidth));
        Entered();
        _rows = new MenuRows([.. _names.Select(name => new MenuRows.Row(name)), new MenuRows.Row(Session.Text.Get("menu_back"))], OptionsMenuLook.NameX,
            new MenuRows.Column(OptionsMenuLook.ScreenWidth - 7 * OptionsMenuLook.CellWidth), bottom: LinesY - 4);
        layer.AddChild(_rows);
        foreach ((int row, string value) in _values)
            _rows.Show(row - 1, value);
        PlaceCursor();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        if (input.AsksBack || _closed)
            return new ModsMode(mod);
        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => _rows.Flash(_row));
        int rows = _names.Count + 1, move = input.WasAsked(GameAction.MenuUp) ? rows - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % rows);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        Sound(menu => menu.SelectSound);
        if (_row == _names.Count)
            return new ModsMode(mod);
        Chosen(_row + 1);
        return this;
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
        if (_row < _names.Count)
            MovedTo(_row + 1);
        else
            Say("");
    }

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page has not been shown.");

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }
}
