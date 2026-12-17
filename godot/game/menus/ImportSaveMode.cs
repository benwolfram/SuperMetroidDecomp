using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Saves;
using Godot;

namespace Game.Menus;

/// <summary>
/// IMPORT (#4944): a saved game taken from a Super Metroid cartridge's kept memory, as an emulator keeps it
/// (<c>.srm</c>, <c>.sav</c>), into the game's saved game the cursor was on in the choice of saved game, which opens the
/// system's file chooser itself (<see cref="Choose"/>) and comes here once a file is chosen. In the choice of saved
/// game's own look (<see cref="SavedGameRows"/>), over its planet: IMPORT INTO and the saved game, the file's three
/// saved games as rows, SAVE 1 to SAVE 3, each with its energy and time or NO DATA, the cursor only on those it holds,
/// and under a rule which file they are in. A file of one saved game has no such page. A saved game taken into an empty
/// one is taken at once; into one that holds a game, REPLACE asks first, NO chosen first, the saved game replaced over
/// the one replacing it. A file that cannot be read, holds no saved game of Super Metroid or holds only empty ones says
/// so, alone on the page. The corner (<see cref="CornerButtons"/>) has A IMPORT, X OTHER FILE and B BACK; A CONFIRM and
/// B CANCEL while it asks; A OTHER FILE and B BACK where a file is refused. The game taken up is the cartridge's
/// (<see cref="CartridgeSave"/>): what it carries, its progress, its maps and where it was saved; the cartridge's
/// controls and special settings it keeps with each file are not taken, the player's settings being one set (#4647).
/// A game taken up, or BACK, goes back to the choice of saved game.
/// </summary>
public partial class ImportSaveMode : GameMode
{
    /// <summary>Why a file's saved games are not offered: none is refused, or it cannot be read, holds no saved game of Super Metroid, holds only empty ones, or holds one the game cannot take up.</summary>
    public enum Refusal
    {
        None,
        Unreadable,
        NotASave,
        Empty,
        Failed,
    }

    /// <summary>
    /// A file read as a cartridge's kept memory: its name, the saved games it holds by its slot from nought, why it is
    /// refused, if it is; or, where the file chooser could not be shown, what is said instead.
    /// </summary>
    public sealed record Reading(string File, SortedDictionary<int, CartridgeSave> Offered, Refusal Refused, string? Said = null);

    /// <summary>What the page shows.</summary>
    private enum Page
    {
        /// <summary>Which of the file's saved games to take.</summary>
        Pick,

        /// <summary>Whether the game's saved game, which holds a game, is replaced.</summary>
        Confirm,

        /// <summary>Why the file is refused.</summary>
        Refused,
    }

    /// <summary>The data file of the choice of saved game, whose pieces the page is drawn from.</summary>
    private const string DataFile = "menus/file_select.json";

    /// <summary>How many of the cartridge's saved games its kept memory holds, as many as the game's.</summary>
    private const int CartridgeSlots = 3;

    /// <summary>Where the words of a refused file stand: down between the heading's rule and the corner, and how much of the screen's width they leave at its sides.</summary>
    private const int RefusedTop = 36, RefusedFoot = OptionsMenuLook.ScreenHeight - CornerButtons.Inset - 8, RefusedMargin = 16;

    /// <summary>How far apart lines of words in the rows' lettering stand.</summary>
    private const int LineStep = 9;

    /// <summary>How far below the rule under the rows the line under it stands.</summary>
    private const int UnderBelowRule = 4;

    private readonly List<CinematicSprite> _helmets = [];
    private readonly List<(int Row, CanvasItem Letters)> _named = [];
    private readonly TapTake _tapTake = new();
    private FileSelectData? _data;
    private TimelineSet? _timelines;
    private SavedGameRows? _rows;
    private Node2D? _fields;
    private CinematicSprite? _cursor;
    private CornerButtons? _corner;
    private ScreenFade? _fade;
    private Func<GameMode>? _afterFade;
    private Page _page;
    private Reading _reading;

    /// <summary>The game's saved game the file's goes to, from nought.</summary>
    private readonly int _to;

    /// <summary>The file's saved game the cursor is on, from nought.</summary>
    private int _row;

    /// <summary>Whether the page that asks has YES chosen.</summary>
    private bool _yes;

    /// <summary>The file chooser's answer, waiting for the next update: the file chosen.</summary>
    private string? _chosen;

    /// <summary>Shows <paramref name="reading"/>, the file chosen, to go into the game's saved game <paramref name="to"/>, from nought.</summary>
    public ImportSaveMode(int to, Reading reading)
    {
        _to = to;
        _reading = reading;
    }

    /// <summary>
    /// Opens the system's file chooser for a cartridge's kept memory; <paramref name="chosen"/> is given the file chosen,
    /// and nothing where it is cancelled. Gives what is said where the chooser cannot be shown, or null.
    /// </summary>
    public static string? Choose(GameSession session, Action<string> chosen)
    {
        ArgumentNullException.ThrowIfNull(session);
        Error shown = DisplayServer.FileDialogShow(session.Text.Get("import_choose"), "", "", false, DisplayServer.FileDialogMode.OpenFile,
            ["*.srm", "*.sav"], Callable.From<bool, string[], int>((chose, files, _) =>
            {
                if (chose && files.Length > 0)
                    chosen(files[0]);
            }));
        return shown == Error.Ok ? null : session.Text.Get("menu_chooser_failed", ("error", $"{shown}"));
    }

    /// <summary>Reads the file <paramref name="path"/> names as a cartridge's kept memory (<see cref="Of"/>).</summary>
    public static Reading Read(string path, ContentLibrary content)
    {
        // The chooser may name the file by an address only the engine's own file access can open.
        byte[] bytes = Godot.FileAccess.GetFileAsBytes(path);
        if (bytes.Length == 0)
            GD.PrintErr($"IMPORT: {path} cannot be read: {Godot.FileAccess.GetOpenError()}.");
        Reading reading = Of(path.GetFile(), bytes, content);
        if (reading.Refused is Refusal.NotASave or Refusal.Empty)
            GD.PrintErr($"IMPORT: {path} ({bytes.Length} bytes) holds no saved game of Super Metroid.");
        return reading;
    }

    /// <summary>
    /// The saved games <paramref name="kept"/>, a cartridge's kept memory from the file <paramref name="file"/>, holds by
    /// the cartridge's own rule of its checksums. Nothing is unreadable; less than a cartridge keeps holds no saved game;
    /// as much as it keeps, every checksum failing, holds only empty ones; where one the game cannot take up is all it
    /// holds, it is refused for that.
    /// </summary>
    public static Reading Of(string file, ReadOnlySpan<byte> kept, ContentLibrary content)
    {
        SortedDictionary<int, CartridgeSave> offered = [];
        if (kept.Length == 0)
            return new Reading(file, offered, Refusal.Unreadable);
        if (kept.Length < CartridgeSave.KeptBytes)
            return new Reading(file, offered, Refusal.NotASave);
        bool held = false;
        for (int slot = 0; slot < CartridgeSlots; slot++)
        {
            if (!CartridgeSave.Holds(kept, slot))
                continue;
            held = true;
            try
            {
                offered[slot] = CartridgeSave.OfSlot(kept, slot, content);
            }
            catch (InvalidDataException exception)
            {
                // A saved game the game cannot take up is not offered, and the log says why.
                GD.PrintErr($"IMPORT: saved game {slot + 1} of {file} cannot be taken up: {exception}");
            }
        }

        Refusal refused = offered.Count > 0 ? Refusal.None
            : held ? Refusal.Failed
            : kept.Length == CartridgeSave.KeptBytes ? Refusal.Empty
            : Refusal.NotASave;
        return new Reading(file, offered, refused);
    }

    /// <summary>Whether <paramref name="reading"/> is taken into the game's saved game <paramref name="to"/>, from nought, at once: it offers one saved game, and that one is empty.</summary>
    public static bool TakesAtOnce(GameSession session, int to, Reading reading)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(reading);
        return reading.Offered.Count == 1 && !session.Saves.Has(to + 1);
    }

    /// <summary>Takes the file's saved game <paramref name="from"/> into the game's saved game <paramref name="to"/>, both from nought.</summary>
    public static void Take(GameSession session, Reading reading, int from, int to)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(reading);
        CartridgeSave save = reading.Offered[from];
        session.Saves.Write(to + 1, save.Data);
        GD.Print($"IMPORT: the cartridge's saved game {from + 1} taken up into saved game {to + 1}: {save.Data.Room} at {save.Data.EntryPoint}.");
        foreach (string missing in save.NotCarried)
            GD.Print("IMPORT: not carried: " + missing);
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        FileSelectData data = _data = new FileSelectData();
        Session.Content.ReadData(DataFile, data.Deserialize);
        _timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, data.Timelines));
        _rows = new SavedGameRows(Session, data, new OptionsPieces(Session, PauseScreen.OptionsDressOf(Session.Content)));
        var layer = new ScreenLayer { Name = "Screen" };
        AddChild(layer);
        layer.AddChild(new ScreenCover { Name = "Backdrop", Color = new Color(data.Backdrop) });
        layer.AddChild(new WidePicture
        {
            Name = "Background", Centered = false, Texture = Session.Content.LoadTexture(data.Background),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, RepeatedBeyond = SidesBeyond.Left | SidesBeyond.Right, RepeatedWidth = data.BackgroundStarsWidth,
        });
        _fields = new Node2D { Name = "Fields" };
        layer.AddChild(_fields);
        for (int helmet = 0; helmet < CartridgeSlots; helmet++)
        {
            CinematicSprite shown = CinematicSprite.Of(Session.Content, _timelines.Get("helmet_away"), PixelPosition.Origin);
            shown.Name = $"Helmet{helmet + 1}";
            _helmets.Add(shown);
            layer.AddChild(shown);
        }

        _cursor = CinematicSprite.Of(Session.Content, _timelines.Get("cursor"), PixelPosition.Origin);
        _cursor.Name = "Cursor";
        layer.AddChild(_cursor);
        _corner = new CornerButtons(Session, goesBack: true);
        layer.AddChild(_corner);
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(FadeLength);
        ShowReading(_reading);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        (_cursor ?? throw NotShown()).Step();
        foreach (CinematicSprite helmet in _helmets)
            helmet.Step();
        ScreenFade fade = _fade ?? throw NotShown();
        if (!fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then();
        }

        ShowCorner();
        if (_chosen is { } chosen)
        {
            _chosen = null;
            Reading reading = Read(chosen, Session.Content);
            if (reading.Refused == Refusal.None && TakesAtOnce(Session, _to, reading))
                return TakeAndLeave(reading, reading.Offered.Keys.First());
            ShowReading(reading);
            return this;
        }

        switch (_page)
        {
            case Page.Pick:
                return StepPick(input);
            case Page.Confirm:
                return StepConfirm(input);
            default:
                return StepRefused(input);
        }
    }

    /// <summary>Moves on the page of the file's saved games: up and down among those it holds, A takes one, X chooses another file, B goes back.</summary>
    private GameMode StepPick(GameInput input)
    {
        CornerButtons corner = _corner ?? throw NotShown();
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            return GoBack();
        if (corner.Pressed(input, Data.Controls.X))
        {
            ChooseAgain();
            return this;
        }

        int[] rows = [.. _reading.Offered.Keys];
        (int? pointed, bool taken) = Pointed(input, rows, [.. Enumerable.Range(0, CartridgeSlots).Select(row => SavedGameRows.RowY(row))]);
        if (pointed is { } row && row != _row)
        {
            MoveTo(row);
        }
        else if (!taken && (input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)))
        {
            int at = Array.IndexOf(rows, _row);
            MoveTo(rows[(at + (input.WasAsked(GameAction.MenuUp) ? rows.Length - 1 : 1)) % rows.Length]);
        }

        if (!taken && !Confirms(input) && !corner.Pressed(input, Data.Controls.A))
            return this;
        if (!Session.Saves.Has(_to + 1))
            return TakeAndLeave(_reading, _row);
        Sound(screen => screen.MoveSound);
        _yes = false;
        Show(Page.Confirm);
        return this;
    }

    /// <summary>Moves on the page that asks whether: up and down change the answer; NO or B goes back to the file's saved games, or where the file has only one, to the choice of saved game.</summary>
    private GameMode StepConfirm(GameInput input)
    {
        (int? pointed, bool taken) = Pointed(input, [0, 1], [SavedGameRows.AnswerY(0, incoming: true), SavedGameRows.AnswerY(1, incoming: true)]);
        if (pointed is { } answer && answer == 0 != _yes)
        {
            _yes = answer == 0;
            Sound(screen => screen.MoveSound);
            PlaceCursor();
            if (!taken)
                return this;
        }
        else if (!taken && (input.WasAsked(GameAction.MenuUp) || input.WasAsked(GameAction.MenuDown)))
        {
            _yes = !_yes;
            Sound(screen => screen.MoveSound);
            PlaceCursor();
            return this;
        }

        CornerButtons corner = _corner ?? throw NotShown();
        bool declined;
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            declined = true;
        else if (taken || Confirms(input) || corner.Pressed(input, Data.Controls.A))
            declined = !_yes;
        else
            return this;

        if (!declined)
            return TakeAndLeave(_reading, _row);
        if (_reading.Offered.Count == 1)
            return GoBack();
        Sound(screen => screen.MoveSound);
        Show(Page.Pick);
        return this;
    }

    /// <summary>Moves on the page of a refused file: A chooses another file, B goes back.</summary>
    private GameMode StepRefused(GameInput input)
    {
        CornerButtons corner = _corner ?? throw NotShown();
        if (input.AsksBack || corner.Pressed(input, Data.Controls.B))
            return GoBack();
        if (Confirms(input) || corner.Pressed(input, Data.Controls.A))
            ChooseAgain();
        return this;
    }

    /// <summary>Opens the file chooser again; a file chosen is read on the next update, and a chooser not shown says so.</summary>
    private void ChooseAgain()
    {
        Sound(screen => screen.MoveSound);
        if (Choose(Session, file => _chosen = file) is { } failed)
            ShowReading(new Reading("", [], Refusal.Unreadable, failed));
    }

    /// <summary>Shows <paramref name="reading"/>: the file's saved games, the cursor on the first; the question at once where it offers one; or why it is refused.</summary>
    private void ShowReading(Reading reading)
    {
        _reading = reading;
        _yes = false;
        if (reading.Refused != Refusal.None || reading.Said is not null || reading.Offered.Count == 0)
        {
            Show(Page.Refused);
            return;
        }

        _row = reading.Offered.Keys.First();
        Show(reading.Offered.Count == 1 ? Page.Confirm : Page.Pick);
    }

    /// <summary>Shows <paramref name="page"/>: its heading centred over a short lilac rule, and its rows, question or words.</summary>
    private void Show(Page page)
    {
        _page = page;
        Node2D fields = _fields ?? throw NotShown();
        foreach (Node old in fields.GetChildren())
        {
            fields.RemoveChild(old);
            old.QueueFree();
        }

        _named.Clear();
        foreach (CinematicSprite helmet in _helmets)
            helmet.Visible = false;
        SavedGameRows rows = Rows();
        string heading = page switch
        {
            Page.Pick => Session.Text.Get("import_into", ("slot", SlotName(_to))),
            Page.Confirm => Session.Text.Get("import_confirm", ("slot", SlotName(_to))),
            _ => Session.Text.Get("import_heading"),
        };
        OptionsPieces.AddPageHeading(fields, heading);
        switch (page)
        {
            case Page.Pick:
                for (int row = 0; row < CartridgeSlots; row++)
                {
                    (_, CanvasItem name) = rows.Lay(fields, $"Row{row + 1}", SaveName(row), _reading.Offered.GetValueOrDefault(row)?.Data, _helmets[row], SavedGameRows.RowY(row));
                    _named.Add((row, name));
                }

                SavedGameRows.Rule(fields, "Rule", SavedGameRows.UnderY - SavedGameRows.RuleGap);
                // A long file's name takes the line on to another.
                IReadOnlyList<string> under = OptionsPieces.Wrapped(rows.Pieces.Rows, Session.Text.Get("import_choose_one", ("file", _reading.File.ToUpperInvariant())),
                    SavedGameRows.NameWidth + SavedGameRows.RowRest);
                for (int line = 0; line < under.Count; line++)
                    rows.Said(fields, $"Said{line}", under[line], SavedGameRows.UnderY + UnderBelowRule + line * LineStep);
                break;
            case Page.Confirm:
            {
                rows.Lay(fields, "Replaced", Session.Text.Get(SavedGameRows.NameWords[_to]), Session.Saves.Has(_to + 1) ? Session.Saves.Read(_to + 1) : null,
                    _helmets[0], SavedGameRows.RowsY);
                rows.Said(fields, "Said", Session.Text.Get("file_replaced_with"), SavedGameRows.RowsY + SavedGameRows.SaidBelow);
                rows.Lay(fields, "Incoming", SaveName(_row), _reading.Offered[_row].Data, _helmets[1], SavedGameRows.RowsY + SavedGameRows.IncomingBelow);
                CanvasItem[] answers = rows.Answers(fields, incoming: true);
                for (int answer = 0; answer < answers.Length; answer++)
                    _named.Add((answer, answers[answer]));
                break;
            }

            default:
                ShowRefused(fields);
                break;
        }

        (_cursor ?? throw NotShown()).Visible = page != Page.Refused;
        PlaceCursor();
    }

    /// <summary>Writes why the file is refused, centred, in lines as wide as the screen leaves, midway between the heading and the corner.</summary>
    private void ShowRefused(Node2D fields)
    {
        OptionsPieces pieces = Rows().Pieces;
        string words = _reading.Said ?? Session.Text.Get(_reading.Refused switch
        {
            Refusal.Unreadable => "import_unreadable",
            Refusal.Empty => "import_empty",
            Refusal.Failed => "import_failed",
            _ => "import_not_a_save",
        });
        IReadOnlyList<string> lines = OptionsPieces.Wrapped(pieces.Rows, words, OptionsMenuLook.ScreenWidth - 2 * RefusedMargin);
        int y = (RefusedTop + RefusedFoot) / 2 - lines.Count * LineStep / 2;
        for (int at = 0; at < lines.Count; at++)
        {
            int x = (OptionsMenuLook.ScreenWidth - OptionsPieces.WidthOf(pieces.Rows, lines[at])) / 2;
            SavedGameRows.Outlined(fields, $"Refused{at}", pieces.Written($"Refused{at}", lines[at], pieces.Rows, pieces.White, x, y + at * LineStep));
        }
    }

    /// <summary>The corner's buttons, B BACK rightmost: X OTHER FILE and A IMPORT on the file's saved games; A CONFIRM and B CANCEL while it asks; A OTHER FILE where the file is refused.</summary>
    private void ShowCorner()
    {
        // The corner is laid for the display it is shown on, so not before the page is: every update lays it again.
        CornerButtons corner = _corner ?? throw NotShown();
        if (!corner.IsInsideTree())
            return;
        CornerButtons.Button back = new(Data.Controls.B, "menu_back");
        corner.Show(_page switch
        {
            Page.Pick => [back, new(Data.Controls.X, "import_other_file"), new(Data.Controls.A, "file_import")],
            Page.Confirm => [new(Data.Controls.B, "mods_cancel"), new(Data.Controls.A, "mods_confirm")],
            _ => [back, new(Data.Controls.A, "import_other_file")],
        });
    }

    /// <summary>
    /// The row the pointer asks for, of <paramref name="rows"/>, those the cursor can be on, each a row whose top stands
    /// as far down as <paramref name="tops"/> has it: the row it marks, as it moves onto it or presses it, and whether it takes it.
    /// </summary>
    private (int? Marks, bool Takes) Pointed(GameInput input, int[] rows, int[] tops)
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        int[] rowsDown = [.. tops.Select(top => top + SavedGameRows.CursorDown)];
        int? over = (_corner ?? throw NotShown()).On(input.Pointer) ? null : CursorRows.At(input.Pointer.Beside(cursor), rowsDown);
        (int? marks, bool takes) = input.Pointer.Asks(over is { } row && rows.Contains(row) ? row : null);
        takes = _tapTake.Taken(takes, input.Pointer.Tapped, () => CursorRows.Flash(cursor.GetParent(), rowsDown,
            marks ?? throw new InvalidOperationException("A tap took no row.")));
        return (marks, takes);
    }

    private void MoveTo(int row)
    {
        _row = row;
        Sound(screen => screen.MoveSound);
        PlaceCursor();
    }

    /// <summary>Puts the cursor beside the row or answer chosen, its name lit.</summary>
    private void PlaceCursor()
    {
        ShowCorner();
        int chosen = _page == Page.Confirm ? (_yes ? 0 : 1) : _row;
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = SavedGameRows.CursorAt(_page == Page.Confirm ? SavedGameRows.AnswerY(chosen, incoming: true) : SavedGameRows.RowY(chosen));
        cursor.ShowPlace();
        Color lit = Rows().Pieces.Lit;
        foreach ((int row, CanvasItem letters) in _named)
            letters.Modulate = row == chosen ? lit : Colors.White;
    }

    /// <summary>Takes the file's saved game <paramref name="from"/> up into the game's, then goes back to the choice of saved game, which shows it.</summary>
    private ImportSaveMode TakeAndLeave(Reading reading, int from)
    {
        Sound(screen => screen.ConfirmSound);
        Take(Session, reading, from, _to);
        FadeOutTo(() => new FileSelectMode());
        return this;
    }

    /// <summary>Goes back to the choice of saved game.</summary>
    private ImportSaveMode GoBack()
    {
        Sound(screen => screen.MoveSound);
        FadeOutTo(() => new FileSelectMode());
        return this;
    }

    private void FadeOutTo(Func<GameMode> then)
    {
        (_fade ?? throw NotShown()).FadeOut(FadeLength);
        _afterFade = then;
    }

    /// <summary>How many updates a fade lasts: the choice of saved game's levels of brightness, each so many updates.</summary>
    private int FadeLength => Screen().FadeLevels * Screen().FadeUpdatesPerLevel;

    /// <summary>Whether a choice is confirmed: by confirm or by the pause button, the cartridge's A or Start.</summary>
    private static bool Confirms(GameInput input) => input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause);

    /// <summary>The name of the file's saved game <paramref name="slot"/>, from nought: SAVE and its number.</summary>
    private string SaveName(int slot) => Session.Text.Get("import_save", ("slot", $"{slot + 1}"));

    /// <summary>The letter the game's saved game <paramref name="slot"/> (from nought) is named by.</summary>
    private string SlotName(int slot) => Session.Text.Get(Screen().SlotNames[slot]);

    private void Sound(Func<FileSelectData, string> sound) => Session.Sounds.Request(sound(Screen()), channel: "menu");

    private FileSelectData Screen() => _data ?? throw NotShown();

    private SavedGameRows Rows() => _rows ?? throw NotShown();

    private static InvalidOperationException NotShown() => new("The page of IMPORT has not been shown.");
}
