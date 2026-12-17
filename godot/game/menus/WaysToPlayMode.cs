using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page a new game opens on after NEW GAME's START, with nothing randomized, while a mod gives a way to play (#4979):
/// the game itself, and each way the mods laid give (<see cref="ScriptedMode"/>), what the one the cursor is on is said beneath. Going back, by cancel or
/// BACK, goes to NEW GAME again, as it was left.
/// </summary>
/// <param name="newGameFacts">The facts the game begun records as it begins: its difficulty (<see cref="NewGameMode"/>).</param>
/// <param name="back">NEW GAME as it was left, which going back goes to.</param>
public partial class WaysToPlayMode(IReadOnlyList<string> newGameFacts, Func<GameMode> back) : GameMode
{
    /// <summary>Where the description's first line stands, and how far apart its lines are.</summary>
    private const int DescriptionX = 8, DescriptionY = 168, DescriptionStep = 9,
        DescriptionLetters = (OptionsMenuLook.ScreenWidth - 2 * DescriptionX) / OptionsMenuLook.CellWidth;

    private readonly List<Label> _description = [];
    private readonly TapTake _tapTake = new();
    private (string Path, ScriptedScreenData Data)[] _ways = [];
    private ScreenLayer? _layer;
    private OptionsMenuData? _data;
    private CinematicSprite? _cursor;
    private MenuRows? _rows;
    private int _row;

    /// <summary>Whether <paramref name="content"/> holds a way to play: whether a mod laid over the assets gives one.</summary>
    public static bool AreIn(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.FilesWithin(ScriptedMode.Folder).Count > 0;
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        _ways = [.. Session.Content.FilesWithin(ScriptedMode.Folder).Select(file => $"{ScriptedMode.Folder}/{file}").Select(way => (way, ScriptedScreen.Read(Session.Content, way)))];
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("modes_heading"), 0, OptionsMenuLook.ScreenWidth));
        _rows = new MenuRows([new MenuRows.Row(Session.Text.Get("modes_game")), .. _ways.Select(way => new MenuRows.Row(way.Data.Name.ToUpperInvariant())), new MenuRows.Row(Session.Text.Get("menu_back"))],
            OptionsMenuLook.NameX, values: null, bottom: DescriptionY - 4);
        layer.AddChild(_rows);
        PlaceCursor();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        if (input.AsksBack)
            return back();
        (int? pointed, bool taken) = input.Pointer.Asks((_rows ?? throw NotShown()).RowAt(input.Pointer));
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => _rows.Flash(_row));
        int rows = _ways.Length + 2, move = input.WasAsked(GameAction.MenuUp) ? rows - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % rows);
            return this;
        }

        if (!taken && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause))
            return this;
        Sound(menu => menu.SelectSound);
        return _row == 0 ? GameLoad.OfNewGameBegun(Session, newGameFacts)
            : _row > _ways.Length ? back()
            : new ScriptedMode(_ways[_row - 1].Path, newGameFacts);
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
        foreach (Label line in _description)
            line.QueueFree();
        _description.Clear();
        string words = _row == 0 ? Session.Text.Get("modes_game_description") : _row > _ways.Length ? "" : _ways[_row - 1].Data.Description?.ToUpperInvariant() ?? "";
        foreach (string line in words.Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, DescriptionLetters)))
        {
            Label shown = OptionsMenuLook.Words($"Description{_description.Count}", line, OptionsMenuLook.Lettering.Small, DescriptionX, DescriptionY + _description.Count * DescriptionStep);
            (_layer ?? throw NotShown()).AddChild(shown);
            _description.Add(shown);
        }
    }

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page of ways to play has not been shown.");
}
