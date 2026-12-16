namespace Engine.Input;

/// <summary>
/// A recording of a session (<see cref="InputRecording"/>) played again, asked for by starting the game with
/// <c>--play=&lt;file&gt;</c>: the session starts from the player's files the recording started from, put in a folder of
/// their own so that nothing of the player's is read or written, and each update is given the input the recording
/// holds for it, the picture being the size it was. Once the recording is over nothing is held.
/// </summary>
public sealed class InputPlayback : IInputSource
{
    /// <summary>The argument that asks for a recording to be played, with "=" and the file.</summary>
    private const string Argument = "--play=";

    /// <summary>The player's files the recording starts from, by their path within the player's folder, each its text.</summary>
    private readonly Dictionary<string, string> _files;

    /// <summary>Each update's actions held, buttons pressed, pointer and fingers, the first update's first.</summary>
    private readonly List<(GameAction[] Held, string[] Buttons, Pointer Pointer, Touch[] Touches, Sticks Sticks)> _updates;

    /// <summary>The picture's size as of each update it changed on, in order.</summary>
    private readonly List<(long Update, int Width, int Height)> _screens;

    /// <summary>The update whose input was last given, 0 before the first.</summary>
    private int _given;

    private InputPlayback(string file, Dictionary<string, string> files, List<(GameAction[], string[], Pointer, Touch[], Sticks)> updates, List<(long, int, int)> screens)
    {
        File = file;
        _files = files;
        _updates = updates;
        _screens = screens;
    }

    /// <summary>The recording played.</summary>
    public string File { get; }

    /// <summary>How many updates the recording holds.</summary>
    public int Updates => _updates.Count;

    /// <summary>The mods the recording was made with, the first laid over the rest; none for a recording of an earlier form.</summary>
    public IReadOnlyList<RecordedMod> Mods { get; private init; } = [];

    /// <summary>The file <paramref name="arguments"/> ask to be played, after <c>--play=</c>; null when none asks.</summary>
    public static string? AskedFile(IEnumerable<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        string? asked = arguments.FirstOrDefault(argument => argument.StartsWith(Argument, StringComparison.Ordinal));
        if (asked is null)
            return null;
        string file = asked[Argument.Length..];
        return file.Length > 0 ? Path.GetFullPath(file) : throw new ArgumentException($"\"{asked}\" names no recording to play.");
    }

    /// <summary>Reads the recording at <paramref name="file"/>.</summary>
    /// <exception cref="InvalidDataException">It is not a recording, or a line of it is not one a recording writes.</exception>
    public static InputPlayback Read(string file)
    {
        string[] lines = System.IO.File.ReadAllLines(file);
        if (lines.Length == 0)
            throw new InvalidDataException($"The recording {file} is empty.");
        var start = new RecordingStart();
        ReadLine(file, lines, 0, start.Deserialize);
        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        switch (start.Recording)
        {
            case 1:
                if (start.Options is { } options)
                    files["options.json"] = options;
                foreach ((string name, string save) in Required(file, 0, start.Saves, "saves"))
                    files[$"{InputRecording.SavesFolder}/{name}"] = save;
                break;
            case 2:
            case InputRecording.Form:
                foreach ((string name, string text) in Required(file, 0, start.Files, "files"))
                    files[name] = text;
                break;
            default:
                throw new InvalidDataException($"{file} is no recording of a form this game plays: its first line is {lines[0]}.");
        }

        var updates = new List<(GameAction[], string[], Pointer, Touch[], Sticks)>();
        var screens = new List<(long, int, int)>();

        // The pointer stays where it last moved to, as the recording writes where it stands only as it moves.
        Godot.Vector2I? pointerAt = null;

        // The fingers stay as they were last written, as the recording writes them only as they change.
        Touch[] touches = [];

        // The sticks stay where they were last written, as the recording writes them only as they move.
        Sticks sticks = Sticks.None;
        for (int index = 1; index < lines.Length; index++)
        {
            var line = new RecordingLine();
            ReadLine(file, lines, index, line.Deserialize);
            long update = line.Update;
            if (line.Held is { } held)
            {
                if (update != updates.Count + 1)
                    throw new InvalidDataException($"{file}, line {index + 1}: the input of update {update} follows that of update {updates.Count}.");
                if (line.Pointer is { } moved)
                {
                    if (moved.Count != 2)
                        throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} gives the pointer a place that is not across and down.");
                    pointerAt = new Godot.Vector2I(moved[0], moved[1]);
                }

                var pointer = new Pointer(pointerAt, line.Pointer is not null, line.Press == true, line.Back == true, line.Wheel ?? 0, line.Tap == true, line.Swipe ?? Swipe.None);
                if (line.Touches is { } fingers)
                {
                    if (fingers.Any(finger => finger.Count != 3))
                        throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} gives a finger other than its place, across and down, and its number.");
                    touches = [.. fingers.Select(finger => new Touch(finger[2], new Godot.Vector2I(finger[0], finger[1])))];
                }

                if (line.Sticks is { } pushed)
                {
                    if (pushed.Count != 4)
                        throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} gives the sticks other than each one's across and down.");
                    sticks = new Sticks((pushed[0], pushed[1]), (pushed[2], pushed[3]));
                }

                updates.Add(([.. held.Select(action => new GameAction(action))], [.. Required(file, index, line.Buttons, "buttons")], pointer, touches, sticks));
            }
            else if (line.Screen is { } screen)
            {
                if (screen.Count != 2)
                    throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} gives a size that is not a width and a height.");
                screens.Add((update, screen[0], screen[1]));
            }
            else if (line.Room is null)
            {
                throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} is no line a recording writes.");
            }
        }

        return new InputPlayback(file, files, updates, screens) { Mods = start.Mods ?? [] };
    }

    /// <summary>
    /// Puts the player's files the recording starts from in a new folder of their own under <paramref name="parent"/>,
    /// and says which.
    /// </summary>
    public string Unpack(string parent)
    {
        string folder = Path.Combine(parent, $"{Path.GetFileNameWithoutExtension(File)}-{DateTime.Now:yyyyMMdd-HHmmss}");
        Directory.CreateDirectory(Path.Combine(folder, InputRecording.SavesFolder));
        foreach ((string name, string text) in _files)
        {
            string path = Path.GetFullPath(Path.Combine(folder, name));
            if (!path.StartsWith(Path.GetFullPath(folder) + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException($"The recording {File} holds a file, \"{name}\", outside the player's folder.");
            System.IO.File.WriteAllText(path, text);
        }

        return folder;
    }

    /// <summary>The picture's size, in the game's pixels, the recording has for update <paramref name="update"/>: the last it changed to on or before it.</summary>
    /// <exception cref="InvalidDataException">The recording gives no size by then.</exception>
    public (int Width, int Height) ScreenFor(long update)
    {
        (long Update, int Width, int Height)? last = null;
        foreach ((long Update, int Width, int Height) screen in _screens)
        {
            if (screen.Update > update)
                break;
            last = screen;
        }

        return last is { } size ? (size.Width, size.Height) : throw new InvalidDataException($"The recording {File} gives the picture no size by update {update}.");
    }

    /// <summary>Whether the recording has the picture change size on update <paramref name="update"/>.</summary>
    public bool ScreenChangesOn(long update) => _screens.Any(screen => screen.Update == update);

    /// <inheritdoc/>
    /// <remarks>The next update's actions held; once the recording is over, none.</remarks>
    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        _given++;
        return _given <= _updates.Count ? new HashSet<GameAction>(_updates[_given - 1].Held) : new HashSet<GameAction>();
    }

    /// <inheritdoc/>
    /// <remarks>The buttons the recording has going down in the update whose actions were last given.</remarks>
    public IReadOnlyList<string> TakeButtonsPressed() => _given >= 1 && _given <= _updates.Count ? _updates[_given - 1].Buttons : [];

    /// <inheritdoc/>
    /// <remarks>
    /// The pointer the recording has in the update whose actions were last given; once the recording is over, where it
    /// last stood, asked nothing.
    /// </remarks>
    public Pointer TakePointer() => _given >= 1 && _given <= _updates.Count ? _updates[_given - 1].Pointer
        : _updates.Count > 0 ? _updates[^1].Pointer with { Moved = false, Pressed = false, Back = false, Wheel = 0 } : Pointer.None;

    /// <inheritdoc/>
    /// <remarks>Where the recording has the sticks in the update whose actions were last given; once the recording is over, let go.</remarks>
    public Sticks TakeSticks() => _given >= 1 && _given <= _updates.Count ? _updates[_given - 1].Sticks : Sticks.None;

    /// <inheritdoc/>
    /// <remarks>The fingers the recording has in the update whose actions were last given; once the recording is over, none.</remarks>
    public IReadOnlyList<Touch> TakeTouches() => _given >= 1 && _given <= _updates.Count ? _updates[_given - 1].Touches : [];

    /// <summary>Fills a line's class from line <paramref name="index"/> of the recording.</summary>
    /// <exception cref="InvalidDataException">The line is not one a recording writes.</exception>
    private static void ReadLine(string file, string[] lines, int index, Action<string> fill)
    {
        try
        {
            fill(lines[index]);
        }
        catch (Rebirth.Json.JsonReadException failure)
        {
            throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} is no line a recording writes: {failure.Message}", failure);
        }
    }

    /// <summary>The value <paramref name="name"/> of line <paramref name="index"/>, which that line must have.</summary>
    /// <exception cref="InvalidDataException">The line has none.</exception>
    private static T Required<T>(string file, int index, T? value, string name)
        where T : class =>
        value ?? throw new InvalidDataException($"{file}, line {index + 1} has no \"{name}\".");
}
