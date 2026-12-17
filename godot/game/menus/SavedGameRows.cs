using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The saved games' rows of the pages of saved games in the game's own look, the choice of saved game's
/// (<see cref="FileSelectMode"/>) and IMPORT's (<see cref="ImportSaveMode"/>), drawn from the choice of saved game's
/// pieces (<see cref="FileSelectData"/>): where the rows stand, the rule and the line under them, the page that asks
/// whether a saved game is replaced, and each row: its name, its helmet, ENERGY over a square for each tank, full or
/// empty, and TIME over its hours and minutes, with HARD under them for a game on Hard; or NO DATA.
/// </summary>
public sealed class SavedGameRows(GameSession session, FileSelectData data, OptionsPieces pieces)
{
    /// <summary>
    /// The room a row's name takes, and the rest of its row: the helmet, ENERGY over the tanks, and TIME over the time;
    /// how far ENERGY stands past the name, and TIME past ENERGY.
    /// </summary>
    public const int NameWidth = 64, RowRest = 132, EnergyRight = 28, TimeRight = 64;

    /// <summary>
    /// Where the first row stands down and how far apart they stand; how far above what is under them the rule over it
    /// stands; and where the line under that rule stands down.
    /// </summary>
    public const int RowsY = 55, RowStep = 40, RuleGap = 10, UnderY = 175;

    /// <summary>
    /// On a page that asks whether: how far below the saved game asked about the words under it stand, and the saved game
    /// put over it; how far below those the rule stands; how far below the rule YES stands, and NO below YES.
    /// </summary>
    public const int SaidBelow = 30, IncomingBelow = 50, RuleBelowSaid = 20, RuleBelowIncoming = 35, AnswersBelowRule = 10, AnswerStep = 20;

    /// <summary>Where the cursor stands from a row's name: left of it, and down from its top.</summary>
    public const int CursorLeft = 10, CursorDown = 8;

    /// <summary>
    /// In a row: how far across and down from the name's room the helmet's middle stands, less how far it stands above
    /// the name's top; how far below the name's top the tanks, the time and HARD stand.
    /// </summary>
    private const int HelmetMiddle = 12, HelmetAbove = 5, TanksBelow = 7, TimeBelow = 6, HardBelow = 14;

    private const string TimeWords = "file_select_time";

    /// <summary>The words of each of the game's saved games' names, as the cartridge's pages have them.</summary>
    public static IReadOnlyList<string> NameWords { get; } = ["file_select_samus_a", "file_select_samus_b", "file_select_samus_c"];

    private PixelFont? _lettering;

    /// <summary>The pause screen's options pieces, whose colours and lettering the rows' words share.</summary>
    public OptionsPieces Pieces { get; } = pieces;

    /// <summary>Where the rows' names stand across: the rows' block in the middle of the standard screen.</summary>
    public static int RowLeft => (OptionsMenuLook.ScreenWidth - (NameWidth + RowRest)) / 2;

    /// <summary>Where row <paramref name="row"/> (from nought) stands down on a page of rows.</summary>
    public static int RowY(int row) => RowsY + row * RowStep;

    /// <summary>Where YES (0) or NO (1) stands down on the page that asks whether, the saved game put over the one asked about where <paramref name="incoming"/>.</summary>
    public static int AnswerY(int answer, bool incoming) =>
        RowsY + (incoming ? IncomingBelow + RuleBelowIncoming : SaidBelow + RuleBelowSaid) + AnswersBelowRule + answer * AnswerStep;

    /// <summary>Where the cursor stands beside a row, or an answer, whose top is <paramref name="y"/> down.</summary>
    public static PixelPosition CursorAt(int y) => PixelPosition.FromWhole(RowLeft - CursorLeft, y + CursorDown);

    /// <summary>
    /// Lays in <paramref name="parent"/> the row of a saved game named <paramref name="name"/>, holding
    /// <paramref name="save"/> or nothing, its name's top <paramref name="y"/> down, <paramref name="helmet"/> placed beside
    /// its name and shown; and gives the row and its name's letters, which the cursor lights.
    /// </summary>
    public (Node2D Row, CanvasItem Name) Lay(Node2D parent, string rowName, string name, SaveData? save, CinematicSprite helmet, int y)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(helmet);
        int left = RowLeft, energyX = left + NameWidth + EnergyRight, timeX = energyX + TimeRight;
        var row = new Node2D { Name = rowName };
        parent.AddChild(row);
        (Node2D named, _) = TitleRestLook.Tight("Name", name, OptionsMenuLook.Lettering.Large, left, y);
        row.AddChild(named);
        helmet.Place = PixelPosition.FromWhole(left + NameWidth + HelmetMiddle, y + HelmetMiddle - HelmetAbove);
        helmet.ShowPlace();
        helmet.Visible = true;

        PlacedWordsData energyWords = data.FieldWords["energy"];
        PixelFont tiny = PixelFont.Read(session.Content, energyWords.Lettering);
        // The lettering over the labels is outlined, as the names are, so that it reads over the planet.
        void Write(string written, string words, PixelFont font, int x, int down, Color colour, bool outlined = false)
        {
            var text = new PixelText { Name = written, Font = font, Text = words, Position = new Vector2(x, down), Modulate = colour };
            if (outlined)
                Outlined(row, written, text);
            else
                row.AddChild(text);
        }

        if (save is null)
        {
            PlacedWordsData none = data.FieldWords["no_data"];
            Write("NoData", session.Text.Get(none.Words), PixelFont.Read(session.Content, none.Lettering), energyX, y + 3, Pieces.Dim, outlined: true);
            return (row, named.GetNode<CanvasItem>("Letters"));
        }

        Write("Energy", session.Text.Get(energyWords.Words), tiny, energyX, y - 3, Colors.White);
        int perTank = data.EnergyPerTank, size = data.TankSize, perRow = data.TanksPerRow;
        int energy = save.Amounts.GetValueOrDefault(Data.Amounts.Energy);
        int tanks = save.Capacities.GetValueOrDefault(Data.Amounts.Energy) / perTank;
        for (int tank = 0; tank < tanks; tank++)
        {
            row.AddChild(new Sprite2D
            {
                Name = $"Tank{tank}", Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                Texture = session.Content.LoadTexture(tank < energy / perTank ? data.TankFilled : data.TankEmpty),
                Position = new Vector2(energyX - 1 + tank % perRow * size, y + TanksBelow + tank / perRow * size),
            });
        }

        Write("Time", session.Text.Get(TimeWords), tiny, timeX, y - 3, Colors.White);
        long minutes = save.PlayUpdates / 3600;
        string Two(long number) => number.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        string played = $"{Two(Math.Min(minutes / 60, data.LargestTimePart))}:{Two(minutes % 60)}";
        PixelFont lettering = _lettering ??= PixelFont.Read(session.Content, data.Lettering);
        for (int at = 0; at < played.Length; at++)
            Write($"Played{at}", played[at].ToString(), lettering, timeX + at * data.GlyphWidth, y + TimeBelow, Colors.White, outlined: true);

        // A game on Hard is marked so under its time, lit, in ENERGY's lettering where it has the letters (#3038).
        if (Settings.HardModeRules.IsOn(save))
        {
            PlacedWordsData hard = data.FieldWords["hard"];
            string words = session.Text.Get(hard.Words);
            Write("Hard", words, words.All(tiny.Has) ? tiny : PixelFont.Read(session.Content, hard.Lettering), timeX, y + HardBelow, Pieces.Lit);
        }

        return (row, named.GetNode<CanvasItem>("Letters"));
    }

    /// <summary>The rule across the rows' block, <paramref name="y"/> down.</summary>
    public static void Rule(Node2D parent, string name, int y)
    {
        ArgumentNullException.ThrowIfNull(parent);
        parent.AddChild(OptionsPieces.Rect(name, new Rect2I(RowLeft, y, NameWidth + RowRest, 1), OptionsPieces.Rule));
    }

    /// <summary>A line of <paramref name="words"/> in the rows' lettering, grey, outlined, from the rows' left, <paramref name="y"/> down.</summary>
    public void Said(Node2D parent, string name, string words, int y) => Outlined(parent, name, Pieces.Written(name, words, Pieces.Rows, Pieces.Dim, RowLeft, y));

    /// <summary>
    /// Lays the answers YES over NO under a rule, on the page that asks whether, the saved game put over the one asked
    /// about where <paramref name="incoming"/>; and gives their letters, which the cursor lights, YES first.
    /// </summary>
    public CanvasItem[] Answers(Node2D parent, bool incoming)
    {
        ArgumentNullException.ThrowIfNull(parent);
        Rule(parent, "Rule", AnswerY(0, incoming) - AnswersBelowRule);
        string[] answers = [session.Text.Get("title_menu_yes"), session.Text.Get("title_menu_no")];
        var letters = new CanvasItem[answers.Length];
        for (int answer = 0; answer < answers.Length; answer++)
        {
            (Node2D said, _) = TitleRestLook.Tight(answer == 0 ? "Yes" : "No", answers[answer], OptionsMenuLook.Lettering.Large, RowLeft, AnswerY(answer, incoming));
            parent.AddChild(said);
            letters[answer] = said.GetNode<CanvasItem>("Letters");
        }

        return letters;
    }

    /// <summary>Puts <paramref name="drawn"/> in <paramref name="parent"/>, outlined in black, under a node of its own named <paramref name="name"/>.</summary>
    public static void Outlined(Node parent, string name, CanvasItem drawn)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var holder = new Node2D { Name = name };
        TitleRestLook.Outline(holder, drawn);
        parent.AddChild(holder);
    }
}
