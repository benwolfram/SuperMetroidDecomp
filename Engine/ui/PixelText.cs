using Godot;

namespace Engine.Ui;

/// <summary>
/// Words in a <see cref="PixelFont"/>, drawn by text nodes (#4829): a <see cref="Label"/> for each line, in the font's
/// lettering (<see cref="PixelFont.Lettering"/>), each character in its own cell, line under line. It can show only the
/// first so many characters, for words that are typed out. It holds no words of its own; it is given them.
/// </summary>
/// <remarks>
/// A line ends at a line feed. Characters are counted as the text has them, line feeds included, so the count of
/// those showing is an index into the text. With no font it can hold words but cannot show them.
/// </remarks>
public partial class PixelText : Control
{
    private readonly List<Label> _lines = [];
    private PixelFont? _font;
    private string _text = "";
    private int _visibleCharacters = -1;
    private HorizontalAlignment _alignment = HorizontalAlignment.Left;

    /// <summary>The font the words are drawn in.</summary>
    public PixelFont? Font
    {
        get => _font;
        set
        {
            _font = value;
            Refresh();
        }
    }

    /// <summary>The words.</summary>
    public string Text
    {
        get => _text;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _text = value;
            Refresh();
        }
    }

    /// <summary>How many of the text's characters show, from its first; less than nought shows them all.</summary>
    public int VisibleCharacters
    {
        get => _visibleCharacters;
        set
        {
            _visibleCharacters = value;
            ShowCharacters();
        }
    }

    /// <summary>
    /// Where each line lies across the node's width: at its left, its middle or its right. A line in the middle
    /// lies on the grid of the font's cells, a half cell to the left when it cannot lie evenly.
    /// </summary>
    public HorizontalAlignment HorizontalAlignment
    {
        get => _alignment;
        set
        {
            _alignment = value;
            PlaceLines();
        }
    }

    /// <summary>The words take no part in what the pointer does.</summary>
    public PixelText()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <inheritdoc/>
    public override Vector2 _GetMinimumSize()
    {
        if (_font is null || _text.Length == 0)
            return Vector2.Zero;
        string[] lines = _text.Split((char)10);
        return new Vector2(lines.Max(_font.WidthOf), (lines.Length - 1) * _font.LineHeight + _font.Cell.Y);
    }

    /// <inheritdoc/>
    public override void _Notification(int what)
    {
        if (what == NotificationResized)
            PlaceLines();
    }

    /// <summary>Makes a text node for each line of the words, in the font's lettering.</summary>
    private void Refresh()
    {
        foreach (Label line in _lines)
        {
            RemoveChild(line);
            line.QueueFree();
        }

        _lines.Clear();
        UpdateMinimumSize();
        if (_text.Length == 0 || _font is not { } font)
            return;
        foreach (char character in _text)
        {
            if (character != (char)10 && !font.Has(character))
                throw new InvalidOperationException($"\"{Name}\" is to show \"{_text}\", and its font has no \"{character}\" (U+{(int)character:X4}).");
        }

        foreach (string words in _text.Split((char)10))
        {
            var line = new Label
            {
                Name = $"Line{_lines.Count}",
                Text = words,
                LabelSettings = font.Lettering,
                VisibleCharactersBehavior = TextServer.VisibleCharactersBehavior.CharsBeforeShaping,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            _lines.Add(line);
            AddChild(line);
        }

        PlaceLines();
        ShowCharacters();
    }

    /// <summary>Lays each line where it lies across the node's width, line under line.</summary>
    private void PlaceLines()
    {
        if (_font is not { } font)
            return;
        for (int row = 0; row < _lines.Count; row++)
        {
            int length = _lines[row].Text.Length, width = font.WidthOf(_lines[row].Text);
            float left = _alignment switch
            {
                HorizontalAlignment.Center when font.IsMonospaced => ((int)Size.X / font.Cell.X - length) / 2 * font.Cell.X,
                HorizontalAlignment.Center => ((int)Size.X - width) / 2,
                HorizontalAlignment.Right => Size.X - width,
                _ => 0,
            };
            _lines[row].Position = new Vector2(left, row * font.LineHeight);
        }
    }

    /// <summary>Shows as many of each line's characters as the count of those showing reaches.</summary>
    private void ShowCharacters()
    {
        int left = _visibleCharacters < 0 ? int.MaxValue : _visibleCharacters;
        foreach (Label line in _lines)
        {
            int length = line.Text.Length;
            line.VisibleCharacters = left >= length ? -1 : Math.Max(0, left);
            // The line feed that ended the line is a character too.
            left = left == int.MaxValue ? left : left - length - 1;
        }
    }
}
