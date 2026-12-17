using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The options menu's pages as lists, in the look of the game's own menus (<see cref="OptionsMenuLook"/>): the options'
/// backdrop and background, a page's heading in its frame, a line under it and one at its foot where the page has them,
/// and its rows (<see cref="MenuRows"/>) with their settings in a column, the options' cursor beside the row chosen.
/// </summary>
public sealed class ListedOptionsLook : IOptionsLook
{
    /// <summary>Where the line under a heading stands down, between the heading and the rows.</summary>
    private const int SubheadingY = 31;


    /// <summary>How far apart the lines of a page's words above its rows stand, and how many characters a line holds.</summary>
    private const int NoticeStep = 10, NoticeWidth = OptionsMenuLook.ScreenWidth / OptionsMenuLook.CellWidth - 4;

    /// <summary>How far under a row's slot its glyphs stand, and how far apart.</summary>
    private const int GlyphsDown = 2, GlyphGap = 4;

    /// <summary>Where the settings of a page's rows stand across, where the page gives no place of its own.</summary>
    private const int ValueX = 184;

    private readonly GameSession _session;
    private readonly OptionsMenuData _data;
    private readonly ScreenLayer _layer;
    private readonly CinematicSprite _cursor;
    private readonly List<Node> _parts = [];
    private readonly List<(int Row, Control Line)> _glyphLines = [];
    private MessageLettering? _lettering;
    private MenuRows? _rows;
    private IReadOnlyList<OptionsRow> _shown = [];

    /// <summary>
    /// The look laid over <paramref name="owner"/> at <paramref name="depth"/> among the screen's layers, from the options'
    /// <paramref name="data"/>.
    /// </summary>
    public ListedOptionsLook(Node owner, GameSession session, OptionsMenuData data, int depth)
    {
        ArgumentNullException.ThrowIfNull(owner);
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _data = data ?? throw new ArgumentNullException(nameof(data));
        (_layer, _cursor, _) = OptionsMenuLook.Lay(owner, session, data, depth);
    }

    /// <inheritdoc/>
    public void Show(OptionsPage page, IReadOnlyList<OptionsRow> rows, int row)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(rows);
        foreach (Node part in _parts)
            part.QueueFree();
        _parts.Clear();
        _shown = rows;

        Add(OptionsMenuLook.Heading(_session, _data, page.Heading, 0, OptionsMenuLook.ScreenWidth));
        if (page.Subheading is { } subheading)
            Add(Centred("Subheading", subheading, SubheadingY));

        // The page's words stand where its rows would begin, the rows a line under them.
        IReadOnlyList<string> notice = page.Notice is { } words ? OptionsMenuLook.Wrapped(words, NoticeWidth) : [];
        for (int line = 0; line < notice.Count; line++)
            Add(Centred($"Notice{line}", notice[line], MenuRows.PageFirstRowY + line * NoticeStep));
        int firstRowY = MenuRows.PageFirstRowY + (notice.Count > 0 ? (notice.Count + 1) * NoticeStep : 0);

        MenuRows.Values values = page.ValuesFollowNames ? new MenuRows.AfterNames()
            : new MenuRows.Column(page.Values ?? ValueX);
        _rows = Add(new MenuRows([.. rows.Select(each => new MenuRows.Row(each.ShownName, each.Sub))], page.Names ?? OptionsMenuLook.NameX, values, firstRowY));

        // A row's glyphs stand in a line under its setting, a little apart.
        _glyphLines.Clear();
        for (int at = 0; at < rows.Count; at++)
        {
            if (rows[at].Glyphs is null)
                continue;
            Vector2I under = _rows.Under(at);
            // A plain control, its glyphs placed by hand: the Android engine is built without Godot's containers.
            var line = Add(new Control { Name = $"Glyphs{at}", Position = under + new Vector2I(0, GlyphsDown), MouseFilter = Control.MouseFilterEnum.Ignore });
            _glyphLines.Add((at, line));
        }

        ShowValues();
        Choose(row);
    }

    /// <inheritdoc/>
    public void ShowValues()
    {
        MenuRows shown = _rows ?? throw NotShown();
        for (int row = 0; row < _shown.Count; row++)
        {
            shown.Show(row, _shown[row].Shows());
            // A row held as it is, for now, is greyed out (#4517).
            shown.Grey(row, _shown[row].Locked?.Invoke() == true);
        }

        foreach ((int row, Control line) in _glyphLines)
        {
            foreach (Node glyph in line.GetChildren())
                glyph.QueueFree();
            _lettering ??= MessageBoxStyle.Read(_session.Content, _session.Definition.MessageBoxFile).Lettering;
            int x = 0;
            foreach (string name in _shown[row].Glyphs!())
            {
                if (_lettering.GlyphOf(name) is not { } path)
                    continue;
                Texture2D glyph = _session.Content.LoadTexture(path);
                line.AddChild(new TextureRect { Texture = glyph, Position = new Vector2(x, 0), MouseFilter = Control.MouseFilterEnum.Ignore });
                x += glyph.GetWidth() + GlyphGap;
            }
        }
    }

    /// <inheritdoc/>
    public void Choose(int row)
    {
        _cursor.Place = (_rows ?? throw NotShown()).Choose(row);
        _cursor.ShowPlace();
    }

    /// <inheritdoc/>
    public void Step(int row)
    {
        _cursor.Step();
    }

    /// <inheritdoc/>
    public int? RowAt(Pointer pointer) => (_rows ?? throw NotShown()).RowAt(pointer);

    /// <inheritdoc/>
    public bool Scrolls => (_rows ?? throw NotShown()).Scrolls;

    /// <inheritdoc/>
    public void Flash(int row) => (_rows ?? throw NotShown()).Flash(row);

    /// <summary>Small words centred across the standard screen, at <paramref name="y"/> down.</summary>
    private static Label Centred(string name, string words, int y) =>
        OptionsMenuLook.Words(name, words, OptionsMenuLook.Lettering.Small, Math.Max(0, (OptionsMenuLook.ScreenWidth - words.Length * OptionsMenuLook.CellWidth) / 2), y);

    /// <summary>Adds a part of the page shown, which goes as another page is shown.</summary>
    private T Add<T>(T part)
        where T : Node
    {
        _layer.AddChild(part);
        _parts.Add(part);
        return part;
    }

    private static InvalidOperationException NotShown() => new("The options menu's page has not been shown.");
}
