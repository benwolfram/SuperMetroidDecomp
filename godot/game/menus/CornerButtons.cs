using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// Buttons in the display's bottom right corner, as the title's rest lays its own (#4961): each the glyph of the game's
/// own button, as a key, then its words, from the right, 6 in from the display's edges and 12 apart; the words alone where
/// the game is played by touch. A page lays those that do something on it, and each is taken by its button or by a tap
/// on it, a little round it.
/// </summary>
public sealed partial class CornerButtons : Node2D
{
    /// <summary>
    /// How far the buttons stand in from the display's edges, the room between two of them, between a button's glyph
    /// and its words and between the two glyphs of a button of two, and how far round one a tap takes it.
    /// </summary>
    public const int Inset = 6, Gap = 12, MarkGap = 4, PairGap = 1, Reach = 3;

    /// <summary>
    /// A button: the game's own control it is marked with and pressed by, and the words it is named by; and a second
    /// control marked beside the first, for a button of two, as left and right are to change a value.
    /// </summary>
    public readonly record struct Button(string Control, string Words, string? Paired = null);

    private static readonly int SmallHeight = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small);

    private readonly GameSession _session;
    private readonly bool _goesBack;
    private readonly MessageLettering? _lettering;
    private readonly PixelFont? _font;
    private readonly List<(string Control, Rect2 Area)> _areas = [];
    private (TitleMark Mark, Rect2 Display, Vector2I? At, Button[] Buttons)? _laid;

    /// <summary>
    /// The corner of <paramref name="session"/>'s menus, with no buttons until a page lays them; on a page that
    /// <paramref name="goesBack"/> on cancel, a button that cancels is not taken as the corner's, so going back stays.
    /// </summary>
    public CornerButtons(GameSession session, bool goesBack = false)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _goesBack = goesBack;
        (_lettering, _font) = (LetteringOf(session), FontOf(session));
        Name = "Corner";
    }

    /// <summary>The lettering of the game's messages, whose glyphs of its buttons mark the corner; none for a game that names no message style.</summary>
    public static MessageLettering? LetteringOf(GameSession session) =>
        session.Definition.MessageBoxFile is { Length: > 0 } style ? MessageBoxStyle.Read(session.Content, style).Lettering : null;

    /// <summary>
    /// The lettering of the corner's words: the pause screen's equipment headings', narrower and lighter than the menus';
    /// none where the pause screen has none, the menus' small lettering taking its place.
    /// </summary>
    public static PixelFont? FontOf(GameSession session) =>
        PauseScreen.DataOf(session.Content).Equipment.Base.Words.FirstOrDefault() is { Lettering.Length: > 0 } heading
            ? PixelFont.Read(session.Content, heading.Lettering) : null;

    /// <summary>How the corner is marked now: a controller may have come or gone.</summary>
    public static TitleMark MarkNow() => TitleRest.MarkOf(Godot.Input.GetConnectedJoypads().Count > 0, OS.HasFeature("mobile"));

    /// <summary>
    /// Where the buttons stand instead of the display's corner, where a page has no room under its foot for them: the
    /// right edge of the first and the top of their words' cells; null in the corner.
    /// </summary>
    public Vector2I? At { get; set; }

    /// <summary>Where the words of the buttons at the foot of <paramref name="display"/> stand down: their cells' tops.</summary>
    public static int FootWordsY(Rect2 display) => Mathf.FloorToInt(display.End.Y) - Inset - SmallHeight;

    /// <summary>
    /// Lays <paramref name="buttons"/> in the corner, the first rightmost, none where there are none; laid again only as
    /// they, the display, or how they are marked change.
    /// </summary>
    public void Show(IReadOnlyList<Button> buttons)
    {
        ArgumentNullException.ThrowIfNull(buttons);
        Rect2 display = ScreenLayer.WholeDisplayAround(this);
        TitleMark mark = MarkNow();
        if (_laid is { } laid && laid.Mark == mark && laid.Display == display && laid.At == At && laid.Buttons.SequenceEqual(buttons))
            return;
        _laid = (mark, display, At, [.. buttons]);
        foreach (Node child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }

        _areas.Clear();
        (int edge, int y) = At is { } at ? (at.X, at.Y) : (Mathf.FloorToInt(display.End.X) - Inset, FootWordsY(display));
        foreach (Button button in buttons)
        {
            (Node2D laidButton, Rect2 area) = Lay(_session, _lettering, _font, button.Control, _session.Text.Get(button.Words), mark, edge, y, paired: button.Paired);
            AddChild(laidButton);
            _areas.Add((button.Control, area));
            edge = (int)area.Position.X - Gap;
        }
    }

    /// <summary>Whether <paramref name="input"/> presses the button marked <paramref name="control"/>: by the button bound to it, or by a tap on it while it is laid.</summary>
    public bool Pressed(GameInput input, string control)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!_areas.Any(each => each.Control == control))
            return false;
        if (input.Pointer.Tapped && input.Pointer.On(this) is { } at && _areas.Any(each => each.Control == control && each.Area.Grow(Reach).HasPoint(at)))
            return true;
        // A button that confirms or starts, or cancels on a page that goes back, is not taken as the corner's too.
        IReadOnlyList<string> starts = [.. _session.Options.ButtonsOf(GameAction.Confirm.Name), .. _session.Options.ButtonsOf(GameAction.Pause.Name),
            .. _goesBack ? _session.Options.ButtonsOf(GameAction.Cancel.Name) : []];
        return _session.Options.Bindings.GetValueOrDefault(control) is { } buttons && input.ButtonsPressed.Any(button => buttons.Contains(button) && !starts.Contains(button));
    }

    /// <summary>Whether the pointer stands on a button of the corner, which a page's rows then take nothing of.</summary>
    public bool On(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        return IsVisibleInTree() && pointer.On(this) is { } at && _areas.Any(each => each.Area.Grow(Reach).HasPoint(at));
    }

    /// <summary>
    /// The rows of the corner's words' cells their letters are drawn in, from the top: from the top of an H to the row
    /// under its foot, the line the words sit on.
    /// </summary>
    public static (int Top, int End) WordsInk(PixelFont? font)
    {
        if (font is not { } corner || corner.RegionOf('H') is not { } region)
            return (0, SmallHeight);
        Image picture = corner.Picture.GetImage();
        picture.Decompress();
        Rect2I ink = picture.GetRegion((Rect2I)region).GetUsedRect();
        return (ink.Position.Y, ink.End.Y);
    }

    /// <summary>
    /// One button, its glyph and <paramref name="words"/>, ending at <paramref name="edge"/>, its words
    /// <paramref name="y"/> down, in <paramref name="font"/> or the menus' small lettering; and where its glyph and words lie.
    /// A button of two controls, as left and right are to change a value, has the glyph of each, side by side.
    /// </summary>
    public static (Node2D Button, Rect2 Area) Lay(GameSession session, MessageLettering? lettering, PixelFont? font, string control, string words,
        TitleMark mark, int edge, int y, (int Top, int End)? wordsInk = null, string? paired = null)
    {
        ArgumentNullException.ThrowIfNull(session);
        var holder = new Node2D { Name = control };
        (Node2D laid, int wordsWidth) = font is not null
            ? TitleRestLook.Tight("Words", words, font, 0, y)
            : TitleRestLook.Tight("Words", words, OptionsMenuLook.Lettering.Small, 0, y);
        (int top, int end) = wordsInk ?? WordsInk(font);
        Texture2D[] glyphs = mark == TitleMark.Glyph && lettering is not null
            ? [.. new[] { control, paired }.OfType<string>().Select(each => lettering.GlyphOf(session.Options.ControlOf(each))).OfType<string>()
                .Select(picture => TitleRestLook.Keycap(TitleRestLook.Fitted(TitleRestLook.White(session.Content.LoadTexture(picture)), end - top)))]
            : [];
        int markWidth = glyphs.Length == 0 ? 0 : glyphs.Sum(glyph => glyph.GetWidth()) + (glyphs.Length - 1) * PairGap + MarkGap;
        int left = edge - wordsWidth - markWidth, pen = left;
        foreach (Texture2D glyph in glyphs)
        {
            var marked = new Node2D { Name = "Glyph" };
            Rect2I ink = glyph.GetImage().GetUsedRect();
            TitleRestLook.Outline(marked, new TextureRect
            {
                Name = "Glyph", Texture = glyph, MouseFilter = Control.MouseFilterEnum.Ignore,
                // The glyph stands in the middle of the words' letters, from their tops to the line they sit on.
                Position = new Vector2(pen, y + (top + end - ink.Position.Y - ink.End.Y) / 2),
            });
            holder.AddChild(marked);
            pen += glyph.GetWidth() + PairGap;
        }

        laid.Position = laid.Position with { X = left + markWidth };
        holder.AddChild(laid);
        return (holder, new Rect2(left, y, markWidth + wordsWidth, SmallHeight));
    }
}
