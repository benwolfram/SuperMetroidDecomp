using Engine.Content;
using Engine.Input;
using Godot;
using Rebirth.Values;

namespace Engine.Ui;

/// <summary>
/// How a game shows its messages: where a message lies, the window about its middle line that opens before it is read
/// and closes after, when a question reads the player's answer, and what a message the game writes is drawn with. A
/// message the game does not write is the cartridge's box with its words written over it (#4829).
/// </summary>
/// <remarks>
/// The data file is a group of:
/// <list type="bullet">
/// <item><c>notices</c>: the messages the game does not write, by the name of each form: a message's name, with
/// <c>_yes</c> or <c>_no</c> after it for the answer a question shows chosen. Each gives its box without its words
/// (<c>picture</c>), its words by name (<c>words</c>, a line for each of <c>lines</c>, where each begins in the box) and
/// their lettering (<c>lettering</c>, a font's data file), and a question its <c>answers</c>, each words by name, where
/// they lie and their lettering with that answer chosen: yes first, then no.</item>
/// <item><c>centre_y</c>: how far down the screen the window's middle line is, which the picture's own middle lies
/// on.</item>
/// <item><c>full_radius</c>, <c>radius_step</c>: how many lines above and below its middle the open window shows,
/// and by how many it grows or shrinks an update.</item>
/// <item><c>before_opening</c>, <c>after_closing</c>: the updates on which nothing shows before the window begins
/// to open and after it has closed, one entry for each; play goes on after the last of the second. Each entry is
/// a group saying what that update does while the message covers play: <c>music</c>, whether the music waiting
/// gets a turn; <c>sound_turns</c>, how many turns the sounds waiting get; and <c>opens_room</c>, whether the room
/// beneath opens an update of its own (its liquid, its sequences' and its projectiles' openings).</item>
/// <item><c>silences_sounds</c>: whether every sound is asked to stop as a message is shown.</item>
/// <item><c>first_read_updates</c>, <c>updates_between_reads</c>: for a question, how many updates pass between the
/// window being open and the first look at what the player presses, and between one look and the next.</item>
/// <item><c>move_actions</c>: the actions that move a question's choice to the other answer.</item>
/// <item><c>move_sound</c>: the sound of the choice moving, heard the update after it moves.</item>
/// <item><c>written</c>: the lettering of a message the game writes (<see cref="MessageLettering"/>).</item>
/// </list>
/// </remarks>
public sealed class MessageBoxStyle
{
    private MessageBoxStyle()
    {
    }

    /// <summary>
    /// The messages shown as the cartridge laid them out, by the name of each form: a message by its name, a question
    /// by its name and the answer chosen (<see cref="Notice"/>).
    /// </summary>
    public IReadOnlyDictionary<string, NoticeData> Notices { get; private init; } = new Dictionary<string, NoticeData>();

    /// <summary>How far down the screen the window's middle line is, in pixels.</summary>
    public int CentreY { get; private init; }

    /// <summary>How many lines above and below its middle the open window shows.</summary>
    public int FullRadius { get; private init; }

    /// <summary>By how many lines the window grows or shrinks an update.</summary>
    public int RadiusStep { get; private init; }

    /// <summary>What each update does on which nothing shows before the window begins to open, in order.</summary>
    public IReadOnlyList<MessagePauseUpdate> BeforeOpening { get; private init; } = [];

    /// <summary>What each update does on which nothing shows after the window has closed, in order; play goes on after the last.</summary>
    public IReadOnlyList<MessagePauseUpdate> AfterClosing { get; private init; } = [];

    /// <summary>Whether every sound is asked to stop as a message is shown.</summary>
    public bool SilencesSounds { get; private init; }

    /// <summary>
    /// Whether every sound is asked to stop as a message that comes with a fanfare is shown, even where
    /// <see cref="SilencesSounds"/> has none stopped, and even as it opens when another hands back.
    /// </summary>
    public bool FanfareSilencesSounds { get; private init; }

    /// <summary>How many updates pass between a question's window being open and the first look at the player's presses.</summary>
    public int FirstReadUpdates { get; private init; }

    /// <summary>How many updates pass between one look at the player's presses and the next.</summary>
    public int UpdatesBetweenReads { get; private init; }

    /// <summary>The actions that move a question's choice to the other answer.</summary>
    public IReadOnlyList<GameAction> MoveActions { get; private init; } = [];

    /// <summary>The sound of a question's choice moving.</summary>
    public string MoveSound { get; private init; } = "";

    /// <summary>What a message the game writes is drawn with.</summary>
    public MessageLettering Lettering { get; private init; } = null!;

    /// <summary>Reads a style from its data file.</summary>
    /// <exception cref="ContentException">A value is missing or cannot be what it must be.</exception>
    /// <summary>The style of message box the data file at <paramref name="path"/> writes.</summary>
    /// <exception cref="ContentException">The file cannot be read, or its values cannot make one.</exception>
    public static MessageBoxStyle Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new MessageBoxStyleData();
        content.ReadData(path, data.Deserialize);
        return ContentLibrary.Made(path, () => From(data));
    }

    /// <summary>The style of message box <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">Its window does not open in whole steps, or nothing follows its closing.</exception>
    public static MessageBoxStyle From(MessageBoxStyleData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var style = new MessageBoxStyle
        {
            Notices = data.Notices,
            CentreY = data.CentreY,
            FullRadius = data.FullRadius,
            RadiusStep = data.RadiusStep,
            BeforeOpening = [.. data.BeforeOpening.Select(MessagePauseUpdate.From)],
            AfterClosing = [.. data.AfterClosing.Select(MessagePauseUpdate.From)],
            SilencesSounds = data.SilencesSounds,
            FanfareSilencesSounds = data.FanfareSilencesSounds,
            FirstReadUpdates = data.FirstReadUpdates,
            UpdatesBetweenReads = data.UpdatesBetweenReads,
            MoveActions = [.. data.MoveActions.Select(action => new GameAction(action))],
            MoveSound = data.MoveSound,
            Lettering = MessageLettering.From(data.Written),
        };
        if (style.FullRadius <= 0 || style.RadiusStep <= 0 || style.FullRadius % style.RadiusStep != 0)
            throw new InvalidDataException("A message box has a window that does not open to its full height in whole steps.");
        if (style.AfterClosing.Count == 0)
            throw new InvalidDataException("A message box has no update after its window has closed for play to go on after.");
        return style;
    }

    /// <summary>
    /// <paramref name="message"/> as it shows now, of the answer chosen: its box, and its words written over it by text
    /// nodes, each line where the cartridge's lies, in its lettering (#4829).
    /// </summary>
    /// <param name="message">The message, by name.</param>
    /// <param name="answer">For a question, the answer that shows chosen; null for a message that asks nothing.</param>
    /// <param name="content">Where the box and the letterings are read from.</param>
    /// <param name="text">The words, in the language set.</param>
    /// <exception cref="InvalidOperationException">The box shows no such message.</exception>
    /// <exception cref="ContentException">The message's words have not a line for each place it gives one.</exception>
    public Control Notice(string message, bool? answer, ContentLibrary content, Engine.Shared.GameText text)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(text);
        string form = message + answer switch { true => "_yes", false => "_no", null => "" };
        NoticeData notice = Notices.TryGetValue(form, out NoticeData? found) ? found
            : throw new InvalidOperationException($"The message box shows no message \"{form}\".");
        Control shown = MessageBox.PictureOf(content.LoadTexture(notice.Picture));
        string[] lines = text.Get(notice.Words).Split('\n');
        if (lines.Length != notice.Lines.Count)
            throw new ContentException(notice.Picture, $"is the box of {notice.Lines.Count} lines of words, and \"{notice.Words}\" is {lines.Length}.");
        PixelFont lettering = PixelFont.Read(content, notice.Lettering);
        for (int line = 0; line < lines.Length; line++)
            shown.AddChild(new PixelText { Name = $"Line{line}", Font = lettering, Text = lines[line], Position = new Vector2(notice.Lines[line].X, notice.Lines[line].Y) });
        PlacedWords.Lay(shown, notice.Answers, content, text);

        return shown;
    }

    /// <summary>
    /// The answer of the question <paramref name="message"/> that <paramref name="pointer"/> stands on, in
    /// <paramref name="shown"/> as <see cref="Notice"/> laid it out (#4627): yes, no, or none where it stands on neither.
    /// An answer stands where its words are written.
    /// </summary>
    /// <exception cref="InvalidOperationException">The box shows no such question, or its notice has not two answers.</exception>
    public bool? AnswerAt(Input.Pointer pointer, string message, Control shown)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        ArgumentNullException.ThrowIfNull(shown);
        foreach (bool yes in new[] { true, false })
        {
            if (AnswerArea(message, shown, yes) is { } area && pointer.IsOver(shown, area))
                return yes;
        }

        return null;
    }

    /// <summary>
    /// Where the answer <paramref name="yes"/> of the question <paramref name="message"/> is written in
    /// <paramref name="shown"/>, as <see cref="Notice"/> laid it out; none where it is not written there.
    /// </summary>
    /// <exception cref="InvalidOperationException">The box shows no such question, or its notice has not two answers.</exception>
    public Rect2? AnswerArea(string message, Control shown, bool yes)
    {
        ArgumentNullException.ThrowIfNull(shown);
        if (shown is VisorBand { Chooses: true } band)
            return band.AnswerArea(yes);
        NoticeData notice = Notices.TryGetValue(message + "_yes", out NoticeData? found) ? found
            : throw new InvalidOperationException($"The message box shows no question \"{message}\".");
        if (notice.Answers.Count != 2)
            throw new InvalidOperationException($"The question \"{message}\" has {notice.Answers.Count} answers, where it is yes and no.");
        return shown.GetNodeOrNull<PixelText>(notice.Answers[yes ? 0 : 1].Words) is { } words ? new Rect2(words.Position, words.GetMinimumSize()) : null;
    }
}
