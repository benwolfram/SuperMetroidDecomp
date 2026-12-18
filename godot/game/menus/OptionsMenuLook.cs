using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The look of the Godot game's own menus, the options menu (<see cref="OptionsMenuMode"/>) and the page of a
/// new game (<see cref="NewGameMode"/>): the options' backdrop, background and cursor, a heading wrapped in the
/// cartridge's heading frame, and words in the cartridge's white lettering, large and small, drawn as text in fonts made of
/// it (<c>game/fonts/</c>, credited in <c>CREDITS.md</c>), with its shadow.
/// </summary>
public static class OptionsMenuLook
{
    /// <summary>The data file of the options, whose background, cursor, fades and sounds these menus use.</summary>
    public const string DataFile = "menus/options.json";

    /// <summary>The two sizes of the menus' white lettering, as the cartridge's file select has them.</summary>
    public enum Lettering
    {
        /// <summary>A page's main entries, as the file select's SAMUS DATA: a character 8 pixels by 16.</summary>
        Large,

        /// <summary>An entry's sub-items, as the file select's DATA CLEAR: a character 8 pixels by 8.</summary>
        Small,
    }

    /// <summary>How wide a character of either lettering is.</summary>
    public const int CellWidth = 8;

    /// <summary>The standard screen's width and height, which the menus are laid out on, and where the names of a page's rows stand across.</summary>
    public const int ScreenWidth = 256, ScreenHeight = 224, NameX = 56;

    /// <summary>
    /// How far a heading's words stand in from either end of their frame, and below its top, as the cartridge's own pages
    /// wrap theirs; and how far in from its edges the frame's corners reach.
    /// </summary>
    private const int HeadingPadding = 16, HeadingY = 8, FrameCorner = 8;

    private static readonly LabelSettings LargeLettering = GD.Load<LabelSettings>("res://game/menus/lettering_large.tres");
    private static readonly LabelSettings SmallLettering = GD.Load<LabelSettings>("res://game/menus/lettering_small.tres");

    /// <summary>The font of the menus' small lettering, which another lettering may fall back on for the characters it lacks.</summary>
    public static Font SmallFont => SmallLettering.Font;

    /// <summary>
    /// <paramref name="words"/> broken into lines of no more than <paramref name="most"/> characters, between words; a
    /// word longer than a line has a line to itself.
    /// </summary>
    public static IReadOnlyList<string> Wrapped(string words, int most)
    {
        ArgumentNullException.ThrowIfNull(words);
        var lines = new List<string>();
        foreach (string word in words.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (lines.Count > 0 && lines[^1].Length + 1 + word.Length <= most)
                lines[^1] += " " + word;
            else
                lines.Add(word);
        }

        return lines;
    }

    /// <summary>How tall a character of <paramref name="lettering"/> is.</summary>
    public static int CellHeight(Lettering lettering) => lettering == Lettering.Large ? 16 : 8;

    /// <summary>
    /// Words in <paramref name="lettering"/>, the corner of their first character's cell at (<paramref name="x"/>,
    /// <paramref name="y"/>): the large font's letters stand two rows into their cell, as the cartridge draws them, and
    /// its line begins at its letters' tops.
    /// </summary>
    public static Label Words(string name, string words, Lettering lettering, int x, int y)
    {
        LabelSettings settings = lettering == Lettering.Large ? LargeLettering : SmallLettering;
        return new Label
        {
            Name = name, Text = Shown(settings.Font, words), LabelSettings = settings, MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = PlaceOf(lettering, x, y),
        };
    }

    /// <summary>
    /// Words in the small lettering in one colour, <paramref name="colour"/>, without its shadow, as words lettered on a
    /// field are, the corner of their first character's cell at (<paramref name="x"/>, <paramref name="y"/>).
    /// </summary>
    public static Label Lettered(string name, string words, Color colour, int x, int y) => new()
    {
        Name = name, Text = Shown(SmallLettering.Font, words), MouseFilter = Control.MouseFilterEnum.Ignore, Position = PlaceOf(Lettering.Small, x, y),
        LabelSettings = new LabelSettings { Font = SmallLettering.Font, FontSize = SmallLettering.FontSize, FontColor = colour },
    };

    /// <summary>
    /// A line the player types into, in the small lettering, its first character's cell's corner at (<paramref name="x"/>,
    /// <paramref name="y"/>) and <paramref name="width"/> wide: on a touch screen it brings up the system's keyboard. What is
    /// typed is shown in capitals, as the lettering draws them; the page of mods asks for a GitHub repository so (#4860),
    /// whose names GitHub reads in either case.
    /// </summary>
    public static LineEdit Entry(string name, int x, int y, int width)
    {
        var entry = new LineEdit { Name = name, Position = PlaceOf(Lettering.Small, x, y), Size = new Vector2(width, CellHeight(Lettering.Small) + 4), Flat = true };
        entry.AddThemeFontOverride("font", SmallLettering.Font);
        entry.AddThemeFontSizeOverride("font_size", SmallLettering.FontSize);
        entry.AddThemeColorOverride("font_color", SmallLettering.FontColor);
        entry.TextChanged += typed =>
        {
            string capitals = typed.ToUpperInvariant();
            if (capitals == typed)
                return;
            int caret = entry.CaretColumn;
            entry.Text = capitals;
            entry.CaretColumn = caret;
        };
        return entry;
    }

    /// <summary>Where words in <paramref name="lettering"/> stand, the corner of their first character's cell at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public static Vector2 PlaceOf(Lettering lettering, int x, int y) => new(x, y + (lettering == Lettering.Large ? 2 : 0));

    /// <summary>Writes <paramref name="words"/> in place of what <paramref name="label"/>, made by <see cref="Words"/>, says.</summary>
    public static void Rewrite(Label label, string words)
    {
        ArgumentNullException.ThrowIfNull(label);
        label.Text = Shown(label.LabelSettings.Font, words);
    }

    /// <summary>
    /// A page's heading, in the large lettering wrapped in the cartridge's heading frame (<c>heading_frame</c> of the
    /// options' data) drawn as wide as the words need, at the screen's top and in the middle of the stretch
    /// <paramref name="width"/> wide from <paramref name="left"/>, on the grid of the characters.
    /// </summary>
    public static Control Heading(GameSession session, OptionsMenuData data, string words, int left, int width)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(words);
        Texture2D frame = session.Content.LoadTexture(data.HeadingFrame);
        int frameWidth = words.Length * CellWidth + 2 * HeadingPadding;
        var heading = new Control
        {
            Name = "Heading", MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = new Vector2(left + (width - frameWidth) / 2 / CellWidth * CellWidth, 0),
        };
        heading.AddChild(new NinePatchRect
        {
            Name = "Frame", Texture = frame, TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
            PatchMarginLeft = FrameCorner, PatchMarginTop = FrameCorner, PatchMarginRight = FrameCorner, PatchMarginBottom = FrameCorner,
            Size = new Vector2(frameWidth, frame.GetHeight()),
        });
        heading.AddChild(Words("Words", words, Lettering.Large, HeadingPadding, HeadingY));
        return heading;
    }

    /// <summary>Words as <paramref name="font"/> can show them: in capitals, with a space for each character it has not.</summary>
    private static string Shown(Font font, string words)
    {
        ArgumentNullException.ThrowIfNull(words);
        // By whole characters, so that one written in two halves, as a flag's letters are (#4870), is looked for whole.
        return string.Concat(words.ToUpperInvariant().EnumerateRunes().Select(character => character.Value == ' ' || font.HasChar(character.Value) ? character.ToString() : " "));
    }

    /// <summary>
    /// Lays the menus' screen over <paramref name="owner"/>, at <paramref name="depth"/> among the screen's layers: the
    /// options' backdrop and background (its planet moved clear of the rows on a wide display, <see cref="LeaningBackground"/>),
    /// within a backing that can be hidden as a whole, and their cursor, which it
    /// gives back with the layer and the backing.
    /// </summary>
    public static (ScreenLayer Layer, CinematicSprite Cursor, Node2D Backing) Lay(Node owner, GameSession session, OptionsMenuData data, int depth)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        var layer = new ScreenLayer { Name = "Screen", Layer = depth };
        owner.AddChild(layer);
        Node2D backing = Backing(session, data);
        layer.AddChild(backing);
        CinematicSprite cursor = CinematicSprite.Of(session.Content, ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, data.Timelines)).Get("cursor"), PixelPosition.Origin);
        cursor.Name = "Cursor";
        layer.AddChild(cursor);
        return (layer, cursor, backing);
    }

    /// <summary>
    /// The menus' backing: the options' backdrop and background, its planet moved clear of the rows on a wide display
    /// (<see cref="LeaningBackground"/>), as the title's pages stand over.
    /// </summary>
    public static Node2D Backing(GameSession session, OptionsMenuData data)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        var backing = new Node2D { Name = "Backing" };
        backing.AddChild(new ScreenCover { Name = "Backdrop", Color = new Color(data.Backdrop) });
        backing.AddChild(new LeaningBackground
        {
            Name = "Background", Centered = false, Texture = session.Content.LoadTexture(data.Background),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, RepeatedBeyond = SidesBeyond.Left | SidesBeyond.Right,
            RepeatedWidth = data.BackgroundStarsWidth,
        });
        return backing;
    }
}
