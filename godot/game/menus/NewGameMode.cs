using System.Threading.Tasks;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World.Objects;
using Game.Cinematics;
using Game.Randomizer;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page a new game opens on, before its opening (#3038), drawn with the pause screen's options pieces
/// (<see cref="OptionsPieces"/>) over the options' backdrop: NEW GAME in the large lettering over a short lilac rule;
/// DIFFICULTY, NORMAL or HARD, the game it begins kept on that difficulty with its file for the whole of it
/// (<see cref="HardModeRules"/>), with what it does under it, room kept for two lines so nothing under it moves;
/// RANDOMIZER, OFF or ON, while the Randomizer mod gives the randomizer (<see cref="RandomizerFiles.AreIn"/>), OFF saying
/// it is the game as it is, ON opening its features under it in the small lettering: ITEMS, a toggle, ROOM RANDOMIZE, a
/// choice of NONE, MAP and AREAS (#4930), OBJECTIVES, Map Rando's choice of what must be done before the way to Mother
/// Brain opens, NONE at first (#5068, #5175), and SKILL, a choice of EASY, MEDIUM and HARD (#5011), the others
/// beginning as the settings have them; then, under a rule, START. RANDOMIZER OFF is the game as it is. The row the
/// cursor is on is lit, its choice and its words too; the others' are grey. Left and right, confirm, or a press on
/// ◀▶ CHANGE in the display's bottom right corner (<see cref="CornerButtons"/>) step a row's choice; START, A START in
/// the corner, or Start on any row, begins the game: with nothing randomized, by the choice of ways to play where a mod
/// gives one (<see cref="WaysToPlayMode"/>), or else in the world as its scenes give it, with its opening; with anything
/// randomized, once a world of those features is made (<see cref="WorldRandomizer"/>), on a worker of its own while the
/// page says under START that it is making it, at Samus's gunship, with no opening and no Ceres (#4925). A world that
/// cannot be made is said so there, and the page stays. Cancel, or B BACK in the corner, goes back to the choice of saved
/// game. The pointer marks the row it moves onto and chooses the one it presses (#4627). It fades in and out as the
/// options do. Under TAS SYNC no new game opens on it, as none does on the cartridge
/// (<see cref="SuperMetroid.CreateModeForNewGame"/>).
/// </summary>
public partial class NewGameMode : GameMode
{
    /// <summary>What a row is.</summary>
    private enum Kind
    {
        Difficulty,
        Randomizer,
        Items,
        Rooms,
        Objectives,
        Skill,
        Start,
    }

    /// <summary>ROOM RANDOMIZE's choices in the order it steps through them, each by the words that name it.</summary>
    private static readonly (RoomRandomizing Rooms, string Words)[] RoomChoices =
    [
        (RoomRandomizing.None, "menu_none"),
        (RoomRandomizing.Map, "randomizer_map"),
        (RoomRandomizing.Areas, "randomizer_areas"),
    ];

    /// <summary>OBJECTIVES' choices (#5068), as <see cref="RoomChoices"/> are ROOM RANDOMIZE's.</summary>
    private static readonly (ObjectiveChoice Objectives, string Words)[] ObjectiveChoices =
    [
        (ObjectiveChoice.None, "menu_none"),
        (ObjectiveChoice.Bosses, "randomizer_bosses"),
        (ObjectiveChoice.Minibosses, "randomizer_minibosses"),
        (ObjectiveChoice.Metroids, "randomizer_metroids"),
        (ObjectiveChoice.Chozos, "randomizer_chozos"),
        (ObjectiveChoice.Pirates, "randomizer_pirates"),
        (ObjectiveChoice.Random, "randomizer_random"),
    ];

    /// <summary>SKILL's choices, as <see cref="RoomChoices"/> are ROOM RANDOMIZE's.</summary>
    private static readonly (RandomizerDifficulty Difficulty, string Words)[] SkillChoices =
    [
        (RandomizerDifficulty.Easy, "randomizer_easy"),
        (RandomizerDifficulty.Medium, "randomizer_medium"),
        (RandomizerDifficulty.Hard, "randomizer_hard"),
    ];

    /// <summary>
    /// Where the first row stands down; how far below a row's name its words stand, and its choice; how far apart the
    /// lines of its words stand, and the rows of the randomizer's features; and the room between one part and the next.
    /// </summary>
    private const int RowsY = 50, WordsBelow = 19, ChoiceBelow = 5, LineStep = 9, FeatureStep = 10, PartGap = 10;

    /// <summary>The lines kept for DIFFICULTY's words, so that nothing under them moves as it changes.</summary>
    private const int DifficultyLines = 2;

    /// <summary>How far a feature's name stands in, and how far past the widest name the choices stand.</summary>
    private const int FeatureIn = 12, ChoiceGap = 14;

    /// <summary>Where the cursor stands from a row in the large lettering, left of it and down from its top; and from a feature's name.</summary>
    private const int CursorLeft = 10, CursorDown = 8, FeatureCursorLeft = 10, FeatureCursorDown = 4;

    /// <summary>The choices a page was left with, and the row the cursor was on, which a page come back to opens with.</summary>
    private sealed record Kept(bool Hard, bool Randomizing, bool Items, RoomRandomizing Rooms, ObjectiveChoice Objectives, RandomizerDifficulty Skill, int Row);

    private readonly Kept? _kept;
    private readonly TapTake _tapTake = new();
    private Kind[] _shown = [];
    private int[] _rowsDown = [];
    private Node2D? _page;
    private OptionsMenuData? _data;
    private OptionsPieces? _pieces;
    private CinematicSprite? _cursor;
    private CornerButtons? _corner;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private int _row;
    private bool _hard, _offered, _randomizing, _items;
    private RoomRandomizing _rooms;
    private RandomizerDifficulty _skill;
    private ObjectiveChoice _objectives = ObjectiveChoice.None;
    private Task<Generation>? _making;
    private List<string> _newGameFacts = [];
    private string? _said;

    /// <summary>The page as a new game opens it: NORMAL, RANDOMIZER OFF, its features as the settings have them.</summary>
    public NewGameMode()
    {
    }

    private NewGameMode(Kept kept) => _kept = kept;

    /// <inheritdoc/>
    protected override void Enter()
    {
        if (_offered = RandomizerFiles.AreIn(Session.Content))
        {
            RandomizerSettings settings = RandomizerFiles.Settings(Session.Content);
            (_items, _rooms, _skill) = (settings.Items, settings.RoomsAtFirst(), settings.Difficulty);
        }

        if (_kept is { } kept)
            (_hard, _randomizing, _items, _rooms, _objectives, _skill, _row) = (kept.Hard, kept.Randomizing && _offered, kept.Items, kept.Rooms, kept.Objectives, kept.Skill, kept.Row);

        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _cursor = cursor;
        _pieces = new OptionsPieces(Session, PauseScreen.OptionsDressOf(Session.Content));
        _page = new Node2D { Name = "Page" };
        layer.AddChild(_page);
        layer.MoveChild(_page, cursor.GetIndex());
        _corner = new CornerButtons(Session, goesBack: true);
        layer.AddChild(_corner);
        Show();
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(_fade.Levels);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        ShowCorner();
        ScreenFade fade = _fade ?? throw NotShown();
        if (!fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then();
        }

        if (_making is { } making)
        {
            if (!making.IsCompleted)
                return this;
            _making = null;
            Made(making.GetAwaiter().GetResult());
            return this;
        }

        CornerButtons corner = _corner ?? throw NotShown();
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            return GoBack();

        // The pointer marks the row it is on as it moves onto it, and a press there chooses it too.
        CinematicSprite cursor = _cursor ?? throw NotShown();
        int? over = corner.On(input.Pointer) ? null : CursorRows.At(input.Pointer.Beside(cursor), _rowsDown);
        (int? pointed, bool taken) = input.Pointer.Asks(over);
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
            if (!taken)
                return this;
        }

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => CursorRows.Flash(cursor.GetParent(), _rowsDown, _row));

        // Up wins when both are pressed, as in the options.
        int move = input.WasAsked(GameAction.MenuUp) ? _shown.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (move != 0 && !taken)
        {
            MoveTo((_row + move) % _shown.Length);
            return this;
        }

        Kind on = _shown[_row];
        int step = input.WasAsked(GameAction.MenuRight) ? 1 : input.WasAsked(GameAction.MenuLeft) ? -1 : 0;
        if (step == 0 && on < Kind.Start && corner.Pressed(input, GameAction.Left.Name))
            step = 1;
        if (step != 0 && !taken && on < Kind.Start)
        {
            Sound(menu => menu.SelectSound);
            StepChoice(step);
            return this;
        }

        // Start begins the game from any row, and A START in the corner on START.
        if (!taken && (input.WasPressed(GameAction.Pause) || (on == Kind.Start && corner.Pressed(input, Data.Controls.A))))
            on = Kind.Start;
        else if (!taken && !input.WasPressed(GameAction.Confirm))
            return this;
        Sound(menu => menu.SelectSound);
        if (on == Kind.Start)
            Begin();
        else
            StepChoice(1);
        return this;
    }

    /// <summary>
    /// Begins the game with its difficulty recorded: with nothing randomized, by the choice of ways to play while a mod gives
    /// one, or else as a new game begins (with its opening, unless its data has it begin in the gunship); or once a world of
    /// the features on is made, at the gunship.
    /// </summary>
    private void Begin()
    {
        _newGameFacts = _hard ? [HardModeRules.Fact] : [];
        var chosen = new Features(_items, _rooms, _objectives);
        if (!_randomizing || !chosen.Any)
        {
            IReadOnlyList<string> facts = _newGameFacts;
            var kept = new Kept(_hard, _randomizing, _items, _rooms, _objectives, _skill, _row);
            FadeOutTo(() => WaysToPlayMode.AreIn(Session.Content) ? new WaysToPlayMode(facts, () => new NewGameMode(kept)) : GameLoad.OfNewGameBegun(Session, facts));
            return;
        }

        // Everything the worker reads is read here, on the game's own thread; the worker only reckons.
        RandomizerSettings settings = RandomizerFiles.Settings(Session.Content);
        settings.Difficulty = _skill;
        Logic logic = RandomizerFiles.Logic(Session.Content);
        Engine.World.WorldIndex index = Session.WorldIndex;
        MapPool maps = chosen.Rooms == RoomRandomizing.Map ? RandomizerFiles.Maps(Session.Content) : new MapPool();
        EscapeTimes escape = RandomizerFiles.Escape(Session.Content);
        Dictionary<string, ItemGrant> types = RandomizerFiles.Grants(Session.Content, index);
        int seed = System.Random.Shared.Next();
        _making = Task.Run(() => WorldRandomizer.Generate(chosen, settings, logic, index, maps, escape, file => types[file], seed));
        Say("randomizer_making");
    }

    /// <summary>Begins the game in the world made, or says none could be.</summary>
    private void Made(Generation made)
    {
        if (made.Layout is not { } layout)
        {
            Say("randomizer_failed");
            return;
        }

        // A world of MAP records the time of its own escape, which goes with the game.
        if (made.EscapeTime is { } escapeTime)
            _newGameFacts.Add(Escape.ZebesTimeFact(escapeTime));
        _newGameFacts.AddRange(GameObjectives.FactsOf(made.Objectives));
        if (layout.Heads.Count > 0)
            _newGameFacts.AddRange(DoorHeads.EyesBeaten);
        FadeOutTo(() => GameLoad.OfNewGameAtGunship(_newGameFacts, layout));
    }

    /// <summary>Goes back to the choice of saved game, the cartridge's options not stopped at on the way (#4460).</summary>
    private NewGameMode GoBack()
    {
        Sound(menu => menu.SelectSound);
        FadeOutTo(static () => new FileSelectMode());
        return this;
    }

    private void FadeOutTo(Func<GameMode> then)
    {
        ScreenFade fade = _fade ?? throw NotShown();
        fade.FadeOut(fade.Levels);
        _afterFade = then;
    }

    /// <summary>The rows as the page stands: the randomizer's features under it only while it is on.</summary>
    private Kind[] RowsNow() =>
    [
        Kind.Difficulty,
        .. _offered ? [Kind.Randomizer] : Array.Empty<Kind>(),
        .. _randomizing ? [Kind.Items, Kind.Rooms, Kind.Objectives, Kind.Skill] : Array.Empty<Kind>(),
        Kind.Start,
    ];

    /// <summary>Whether a row of <paramref name="kind"/> is one of the randomizer's features, in the small lettering under it.</summary>
    private static bool IsFeature(Kind kind) => kind is Kind.Items or Kind.Rooms or Kind.Objectives or Kind.Skill;

    private static string NameOf(Kind kind) => kind switch
    {
        Kind.Difficulty => "difficulty_heading",
        Kind.Randomizer => "randomizer_heading",
        Kind.Items => "randomizer_items",
        Kind.Rooms => "randomizer_rooms",
        Kind.Objectives => "randomizer_objectives",
        Kind.Skill => "randomizer_difficulty",
        _ => "randomizer_start",
    };

    /// <summary>The words that name what a row of <paramref name="kind"/> is set to, or none for START.</summary>
    private string? ChoiceWords(Kind kind) => kind switch
    {
        Kind.Difficulty => _hard ? "difficulty_hard" : "difficulty_normal",
        Kind.Randomizer => _randomizing ? "menu_on" : "menu_off",
        Kind.Items => _items ? "menu_on" : "menu_off",
        Kind.Rooms => RoomChoice().Words,
        Kind.Objectives => ObjectiveChosen().Words,
        Kind.Skill => SkillChoice().Words,
        _ => null,
    };

    /// <summary>The words under a row of <paramref name="kind"/> saying what its choice does: DIFFICULTY's always, RANDOMIZER's while it is OFF.</summary>
    private string? WordsUnder(Kind kind) => kind switch
    {
        Kind.Difficulty => _hard ? "difficulty_hard_description" : "difficulty_normal_description",
        Kind.Randomizer when !_randomizing => "randomizer_off_description",
        _ => null,
    };

    /// <summary>Steps the choice of the row the cursor is on <paramref name="by"/> on, round again past either end.</summary>
    private void StepChoice(int by)
    {
        _said = null;
        switch (_shown[_row])
        {
            case Kind.Difficulty:
                _hard = !_hard;
                break;
            case Kind.Randomizer:
                _randomizing = !_randomizing;
                break;
            case Kind.Items:
                _items = !_items;
                break;
            case Kind.Rooms:
                _rooms = Stepped(RoomChoices, RoomChoice(), by).Rooms;
                break;
            case Kind.Objectives:
                _objectives = Stepped(ObjectiveChoices, ObjectiveChosen(), by).Objectives;
                break;
            case Kind.Skill:
                _skill = Stepped(SkillChoices, SkillChoice(), by).Difficulty;
                break;
        }

        Show();

        static T Stepped<T>(T[] choices, T from, int by) => choices[(Array.IndexOf(choices, from) + by + choices.Length) % choices.Length];
    }

    private (RoomRandomizing Rooms, string Words) RoomChoice() => RoomChoices.Single(choice => choice.Rooms == _rooms);

    private (ObjectiveChoice Objectives, string Words) ObjectiveChosen() => ObjectiveChoices.Single(choice => choice.Objectives == _objectives);

    private (RandomizerDifficulty Difficulty, string Words) SkillChoice() => SkillChoices.Single(choice => choice.Difficulty == _skill);

    /// <summary>Moves the cursor onto <paramref name="row"/>, with the sound of it moving.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        _said = null;
        Sound(menu => menu.MoveSound);
        Show();
    }

    /// <summary>Has the page say the words named <paramref name="words"/> under START.</summary>
    private void Say(string words)
    {
        _said = words;
        Show();
    }

    /// <summary>
    /// Lays the page as it stands, in a block across the middle of the standard screen as wide as its widest choice or
    /// words can be, so that it stays put as they change: the heading; each row's name, lit where the cursor is on it, its
    /// choice past the widest name, and its words under it; the randomizer's features in the small lettering; the rule
    /// over START, and what is said under it. The cursor stands at the row it is on, and the corner says what the buttons do there.
    /// </summary>
    private void Show()
    {
        Node2D page = _page ?? throw NotShown();
        foreach (Node old in page.GetChildren())
        {
            page.RemoveChild(old);
            old.QueueFree();
        }

        OptionsPieces pieces = _pieces ?? throw NotShown();
        OptionsPieces.AddPageHeading(page, Session.Text.Get("new_game_heading"));
        _shown = RowsNow();
        _row = Math.Min(_row, _shown.Length - 1);

        string Words(string name) => Session.Text.Get(name);
        Kind[] large = [.. _shown.Where(kind => !IsFeature(kind))];
        int choiceX = large.Max(kind => Measured(Words(NameOf(kind)), OptionsMenuLook.Lettering.Large)) + ChoiceGap;
        string[] choices = ["difficulty_normal", "difficulty_hard", .. _offered ? new[] { "menu_on", "menu_off" } : []];
        string[] featureChoices = _offered
            ? ["menu_on", "menu_off", .. RoomChoices.Select(choice => choice.Words), .. ObjectiveChoices.Select(choice => choice.Words), .. SkillChoices.Select(choice => choice.Words)]
            : [];
        string[] described = ["difficulty_normal_description", "difficulty_hard_description", .. _offered ? new[] { "randomizer_off_description" } : []];
        string[] lines = [.. described.SelectMany(words => Words(words).Split('\n'))];
        int width = new[]
        {
            choiceX + choices.Max(words => Measured(Words(words), OptionsMenuLook.Lettering.Small)),
            choiceX + featureChoices.Select(words => OptionsPieces.WidthOf(pieces.Rows, Words(words))).DefaultIfEmpty().Max(),
            lines.Max(line => OptionsPieces.WidthOf(pieces.Rows, line)),
        }.Max();
        int left = (OptionsMenuLook.ScreenWidth - width) / 2, y = RowsY;

        void Large(string name, string words, int x, int down, OptionsMenuLook.Lettering lettering, Color colour)
        {
            (Node2D laid, _) = TitleRestLook.Tight(name, words, lettering, x, down);
            laid.GetNode<CanvasItem>("Letters").Modulate = colour;
            page.AddChild(laid);
        }

        void Small(string name, string words, int x, int down, Color colour)
        {
            var holder = new Node2D { Name = name };
            TitleRestLook.Outline(holder, pieces.Written(name, words, pieces.Rows, colour, x, down));
            page.AddChild(holder);
        }

        var rowsDown = new List<Vector2I>();
        for (int row = 0; row < _shown.Length; row++)
        {
            Kind kind = _shown[row];
            bool on = row == _row;
            Color named = on ? pieces.Lit : pieces.White, chosen = on ? pieces.Lit : pieces.Dim, said = on ? pieces.White : pieces.Dim;
            if (IsFeature(kind))
            {
                Small($"Name{row}", Words(NameOf(kind)), left + FeatureIn, y, named);
                Small($"Choice{row}", Words(ChoiceWords(kind)!), left + choiceX, y, chosen);
                rowsDown.Add(new Vector2I(left + FeatureIn - FeatureCursorLeft, y + FeatureCursorDown));
                y += FeatureStep;
                if (row + 1 < _shown.Length && !IsFeature(_shown[row + 1]))
                    y += PartGap - 2;
                continue;
            }

            if (kind == Kind.Start)
            {
                page.AddChild(OptionsPieces.Rect("Rule", new Rect2I(left, y, width, 1), OptionsPieces.Rule));
                y += PartGap;
                Large($"Name{row}", Words(NameOf(kind)), left, y, OptionsMenuLook.Lettering.Large, named);
                rowsDown.Add(new Vector2I(left - CursorLeft, y + CursorDown));
                string[] saying = _said is { } words ? Words(words).Split('\n') : [];
                for (int line = 0; line < saying.Length; line++)
                    Small($"Said{line}", saying[line], left, y + WordsBelow + line * LineStep, pieces.White);
                continue;
            }

            Large($"Name{row}", Words(NameOf(kind)), left, y, OptionsMenuLook.Lettering.Large, named);
            Large($"Choice{row}", Words(ChoiceWords(kind)!), left + choiceX, y + ChoiceBelow, OptionsMenuLook.Lettering.Small, chosen);
            rowsDown.Add(new Vector2I(left - CursorLeft, y + CursorDown));
            y += WordsBelow;
            string[] under = WordsUnder(kind) is { } description ? Words(description).Split('\n') : [];
            for (int line = 0; line < under.Length; line++)
                Small($"Words{row}_{line}", under[line], left, y + line * LineStep, said);
            if (under.Length > 0)
                y += Math.Max(under.Length, kind == Kind.Difficulty ? DifficultyLines : 0) * LineStep + PartGap;
        }

        _rowsDown = [.. rowsDown.Select(at => at.Y)];
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = PixelPosition.FromWhole(rowsDown[_row].X, rowsDown[_row].Y);
        cursor.ShowPlace();
        ShowCorner();
    }

    /// <summary>How wide <paramref name="words"/> are laid tight in <paramref name="lettering"/>.</summary>
    private static int Measured(string words, OptionsMenuLook.Lettering lettering)
    {
        (Node2D laid, int width) = TitleRestLook.Tight("Measured", words, lettering, 0, 0);
        laid.Free();
        return width;
    }

    /// <summary>The corner's buttons on the row the cursor is on: B BACK, and A START on START or ◀▶ CHANGE on a choice.</summary>
    private void ShowCorner() => (_corner ?? throw NotShown()).Show(
    [
        new CornerButtons.Button(Data.Controls.B, "menu_back"),
        _shown[_row] == Kind.Start
            ? new CornerButtons.Button(Data.Controls.A, "randomizer_start")
            : new CornerButtons.Button(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name),
    ]);

    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    private static InvalidOperationException NotShown() => new("The page of a new game has not been shown.");
}
