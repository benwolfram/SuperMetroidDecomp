using Godot;

namespace Engine.Ui;

/// <summary>
/// A message the game writes, in place of a picture of it: a title, and lines of words and pictures under it, each line
/// a paragraph that the box breaks where its width needs. A message box draws it in its style's lettering
/// (<see cref="MessageLettering"/>), sized to it.
/// </summary>
/// <param name="Title">The title, in the title's lettering.</param>
/// <param name="Lines">Each paragraph under the title: its pieces in order, words and pictures.</param>
public sealed record WrittenMessage(string Title, IReadOnlyList<IReadOnlyList<WrittenPiece>> Lines)
{
    /// <summary>The picture of what the message is about, as it lay in the room (an item's); null for none.</summary>
    public Texture2D? Picture { get; init; }

    /// <summary>
    /// How many of the lines, from the first, describe what the message is about (an item's description from the instruction
    /// manual); the rest say how it is used. A band draws the description smaller and dimmer, under how it is used.
    /// </summary>
    public int Described { get; init; }

    /// <summary>Whether the message is shown on Samus's visor (<see cref="VisorBand"/>), not in the cartridge's box.</summary>
    public bool OnVisor { get; init; }

    /// <summary>
    /// Whether the message is a notice, a station's or the gunship's, not an item's: on the visor it is laid as one
    /// (<see cref="VisorBand.LayNotice"/>).
    /// </summary>
    public bool Notice { get; init; }

    /// <summary>The words of its two answers, where it asks a question answered yes or no; null where it asks none.</summary>
    public (string Yes, string No)? Answers { get; init; }
}

/// <summary>
/// A piece of a written message's paragraph: words, in the lettering's; a picture laid among them (a button's glyph, an
/// item's icon); or something the game draws itself, of its own size, as it draws it elsewhere (a button's name, as the
/// game's page of buttons draws it).
/// </summary>
public sealed class WrittenPiece
{
    private WrittenPiece(string words, string picture, Control? drawn, Vector2I size)
    {
        Words = words;
        Picture = picture;
        Drawn = drawn;
        Size = size;
    }

    /// <summary>The words; empty for a picture or something drawn.</summary>
    public string Words { get; }

    /// <summary>The picture's path within the assets tree; empty for words or something drawn.</summary>
    public string Picture { get; }

    /// <summary>What the game drew; null for words or a picture.</summary>
    public Control? Drawn { get; }

    /// <summary>The size of what the game drew.</summary>
    public Vector2I Size { get; }

    /// <summary>Words.</summary>
    public static WrittenPiece Of(string words) => new(words ?? throw new ArgumentNullException(nameof(words)), "", null, default);

    /// <summary>A picture, by its path within the assets tree.</summary>
    public static WrittenPiece PictureAt(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return new("", path, null, default);
    }

    /// <summary>Something the game drew, <paramref name="size"/> big, its corner where the piece stands.</summary>
    public static WrittenPiece Of(Control drawn, Vector2I size)
    {
        ArgumentNullException.ThrowIfNull(drawn);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.X);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size.Y);
        return new("", "", drawn, size);
    }
}
