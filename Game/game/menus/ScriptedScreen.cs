using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Ui;
using Game.Cinematics;
using Godot;
using Rebirth.Scripting;

namespace Game.Menus;

/// <summary>What the screens that are a mod's code (#4979) have in common: the data that names them.</summary>
public static class ScriptedScreen
{
    /// <summary>The screen the data file at <paramref name="path"/> gives.</summary>
    /// <exception cref="ContentException">The file cannot be read as one, or names nothing.</exception>
    public static ScriptedScreenData Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        ScriptedScreenData data = content.Data<ScriptedScreenData>(path);
        return data.Name.Length > 0 && data.Code.Length > 0 ? data : throw new ContentException(path, "gives no name, or no code.");
    }
}

/// <summary>
/// A way to play that is a mod's code (#4979): chosen as a new game begins (<see cref="WaysToPlayMode"/>), it has the screen
/// until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may
/// write on a black screen, or add rows (#5242) as a mod's page does (<see cref="ScriptedRows"/>), headed by its name, whose
/// BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the
/// game's own thread (<see cref="ModeJob"/>); the game it begins may be laid out anew (<see cref="ModeLayout"/>), which is
/// all play reads of it: play never calls the code.
/// </summary>
/// <param name="path">Its data file, in <see cref="Folder"/>.</param>
/// <param name="newGameFacts">The facts the game it begins records as it begins, what it records of its own after them: the difficulty chosen for it.</param>
[ModKind("mode")]
[ModStandIn]
public partial class ScriptedMode(string path, IReadOnlyList<string> newGameFacts) : GameMode
{
    /// <summary>The folder of the assets tree the ways to play are in, which only mods give.</summary>
    public const string Folder = "modes";

    /// <summary>Where what a row is set to stands: the longest, of seven letters in some languages, a letter short of the screen's edge.</summary>
    private const int ValueX = OptionsMenuLook.ScreenWidth - 8 * OptionsMenuLook.CellWidth;

    private readonly List<string> _facts = [.. newGameFacts];
    private readonly List<(string Equipment, string Amount, int By)> _given = [];
    private readonly Dictionary<string, Label> _words = new(StringComparer.Ordinal);
    private ScriptedRows? _rows;
    private ScreenLayer? _layer;
    private ModPart? _code;
    private ModeWorld? _world;

    /// <summary>The jobs its code has run, stopped as it is left (<see cref="ModeJob.Stop"/>).</summary>
    private readonly List<ModeJob> _jobs = [];
    private GameInput _input = GameInput.None;
    private GameMode? _next;

    private ModPart Code => _code ??= new ModPart(Session.Content, ScriptedScreen.Read(Session.Content, path).Code, this);

    private ScriptedRows Rows => _rows ??= new ScriptedRows(ValueX, MovedTo);

    /// <summary>It has the screen: what it shows is put there, and its rows added.</summary>
    [AsksMods("enter")]
    private partial void Entered();

    /// <summary>One update of it.</summary>
    [AsksMods("step")]
    private partial void Plays();

    /// <summary>The row <paramref name="row"/> was chosen, by the number it was added as.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [AsksMods("on_chosen")]
    private partial void Chosen(int row);

    /// <summary>The cursor has come to the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [AsksMods("on_moved_to")]
    private partial void MovedTo(int row);

    /// <inheritdoc/>
    protected override void Enter()
    {
        _layer = new ScreenLayer { Name = "Screen", Layer = 10 };
        AddChild(_layer);
        _layer.AddChild(new ScreenCover { Name = "Black", Color = Colors.Black });
        Entered();
        if (_rows is not { Any: true } rows)
            return;
        rows.Open(this, Session, ScriptedScreen.Read(Session.Content, path).Name.ToUpperInvariant());
        rows.Show();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        _input = input;
        if (_rows is { Any: true } rows)
        {
            switch (rows.Step(input))
            {
                case ScriptedRows.Asked.Back:
                    return new WaysToPlayMode(newGameFacts);
                case ScriptedRows.Asked.Chosen:
                    Chosen(rows.Chosen);
                    break;
            }
        }

        Plays();
        return _next ?? this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        foreach (ModeJob job in _jobs)
            job.Stop();
        _jobs.Clear();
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

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added as the way to play has the screen, and BACK is put beneath them.</summary>
    /// <param name="name">The words of the row.</param>
    /// <returns>The row's number, the first being 1.</returns>
    [ForMods]
    private int AddRow(string name) => Rows.Add(name);

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="value">What is shown.</param>
    [ForMods]
    private void SetValue(int row, string value) => Rows.SetValue(row, value);

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what it said before.</summary>
    /// <param name="words">What is said; empty for nothing.</param>
    [ForMods]
    private void Say(string words) => Rows.Say(words);

    /// <summary>The game's words named <paramref name="name"/>, in the player's language: the game's own, or a mod's (its <c>languages</c> folder).</summary>
    /// <param name="name">The words' name, as "menu_back".</param>
    /// <returns>The words.</returns>
    [ForMods]
    private string Words(string name) => Session.Text.Get(name);

    /// <summary>Whether <paramref name="action"/> was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest.</summary>
    /// <param name="action">The action, by its name, as "confirm".</param>
    /// <returns>Whether it was pressed on this update and not before.</returns>
    [ForMods]
    private bool Pressed(string action) => _input.WasPressed(new GameAction(action));

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    /// <param name="name">The sound, by its name: its file is <c>sounds/</c>, the name, and <c>.ogg</c>.</param>
    [ForMods]
    private void PlaySound(string name) => Session.Sounds.Request(name, channel: "menu");

    /// <summary>A data file of the content, as the mods switched on lay it, read as a table.</summary>
    /// <param name="path">The file, by its path, as "randomizer/logic.json".</param>
    /// <returns>What it holds: an object as a table by its names, an array as one by 1 to its count.</returns>
    [ForMods]
    private ModValue ReadData(string path) => ModeData.Read(Session.Content, path);

    /// <summary>The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.</summary>
    /// <returns>The world.</returns>
    [ForMods]
    private ModeWorld World() => _world ??= ModeWorld.Of(Session.WorldIndex, Session.Content);

    /// <summary>Chance drawn from <paramref name="seed"/>: the same seed draws the same numbers. With none, from a seed of the game's own, another each time.</summary>
    /// <param name="seed">What the numbers are drawn from.</param>
    /// <returns>What draws them.</returns>
    [ForMods]
    private ModeRandom Random(int? seed = null) => new(seed ?? System.Random.Shared.Next());

    /// <summary>
    /// Runs <paramref name="function"/> off the game's own thread, in a state of the code of its own, given the worker (what
    /// it reaches of the game: data files, the world and chance) and then <paramref name="given"/>. It goes on while this
    /// does, and the game answers meanwhile; leaving this way to play stops it.
    /// </summary>
    /// <param name="function">The function, one its file returns: that state finds it there.</param>
    /// <param name="given">What it is given after the worker: numbers, booleans, text and tables of them.</param>
    /// <returns>The job, which says when it is done and what it gave.</returns>
    [ForMods]
    private ModeJob RunJob(ModValue function, params ModValue[] given)
    {
        var job = new ModeJob(Code.Things, function, given, new ModeWorker(Session.Content, World()));
        _jobs.Add(job);
        return job;
    }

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

    /// <summary>
    /// Begins its game, in <paramref name="room"/> at the entry point <paramref name="entry_point"/>, and saves it there: in
    /// the world as authored, or as <paramref name="layout"/> lays it out, which must say where every exit of the world leads,
    /// what lies at every place an item does and where every room lies.
    /// </summary>
    /// <param name="room">The room's file, by its path, as "rooms/crateria/landing_site.room".</param>
    /// <param name="entry_point">The way in, by its name in that room.</param>
    /// <param name="layout">The world laid out anew; nil for the world as authored.</param>
    [ForMods]
    private void BeginGame(string room, string entry_point, ModeLayout? layout = null)
    {
        (string Equipment, string Amount, int By)[] given = [.. _given];
        Engine.World.WorldLayout? laid = layout?.LaidIn(Session.WorldIndex);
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
        }, laid);
    }

    /// <summary>Begins the game itself, in the world as authored, as a new game of it begins: with its opening, unless its data has it begin elsewhere; with the facts recorded so far.</summary>
    [ForMods]
    private void BeginNewGame() => _next = GameLoad.OfNewGameBegun(Session, _facts);

    /// <summary>Goes to the title, no game begun.</summary>
    [ForMods]
    private void GoToTitle() => _next = new TitleMode(TitleMode.Beginning.Afresh);
}

/// <summary>
/// A page of a mod's own that is its code (#4979), opened from the mod's page among the mods: a heading, rows the code adds,
/// and a few lines it says beneath them, in the look of the game's own menus (<see cref="ScriptedRows"/>). Going back, by
/// cancel or BACK, goes to the mod's page again.
/// </summary>
/// <param name="path">Its data file, in <see cref="Folder"/>.</param>
/// <param name="mod">The mod, by its id, whose page it was opened from.</param>
[ModKind("page")]
[ModStandIn]
public partial class ScriptedPage(string path, string mod) : GameMode
{
    /// <summary>The folder of the assets tree mods' pages are in, which only mods give.</summary>
    public const string Folder = "pages";

    private ScriptedRows? _rows;
    private ModPart? _code;
    private bool _closed;

    private ModPart Code => _code ??= new ModPart(Session.Content, ScriptedScreen.Read(Session.Content, path).Code, this);

    private ScriptedRows Rows => _rows ??= new ScriptedRows(OptionsMenuLook.ScreenWidth - 7 * OptionsMenuLook.CellWidth, MovedTo);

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
    private int AddRow(string name) => Rows.Add(name);

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="value">What is shown.</param>
    [ForMods]
    private void SetValue(int row, string value) => Rows.SetValue(row, value);

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what it said before.</summary>
    /// <param name="words">What is said; empty for nothing.</param>
    [ForMods]
    private void Say(string words) => Rows.Say(words);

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
        Rows.Open(this, Session, ScriptedScreen.Read(Session.Content, path).Name.ToUpperInvariant());
        Entered();
        Rows.Show();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        if (_closed)
            return new ModsMode(mod);
        switch (Rows.Step(input))
        {
            case ScriptedRows.Asked.Back:
                return new ModsMode(mod);
            case ScriptedRows.Asked.Chosen:
                Chosen(Rows.Chosen);
                break;
        }

        return _closed ? new ModsMode(mod) : this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }
}
