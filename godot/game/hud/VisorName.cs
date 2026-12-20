using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// A name on the visor (<see cref="VisorCues.BannerFor"/>): an area's, a station's or a boss's, on one line or two, a line
/// under it in smaller, dimmer letters where it has one, and a rule each side of it. Its letters have a dark edge a pixel
/// about them and a shadow down and right, so they read over a bright room, as an elevator's shaft. As it comes its rules
/// draw outward, then each letter settles from scrambled ones, left to right.
/// </summary>
public sealed partial class VisorName : Node2D
{
    // The rules, the pause screen's grey, and the dimmer grey of the line under the name.
    private static readonly Color RuleGrey = Color.FromHtml("#bdbdbd"), UnderGrey = Color.FromHtml("#7a7a7a");

    private readonly PixelText _upper, _lower, _under;
    private readonly ColorRect _ruleLeft = Rule(), _ruleRight = Rule();

    // Its letters start to decode this many updates in, each this many after the one before.
    private const int DecodeFirst = 6, DecodeApart = 3;

    // Where each copy of a line drawn dark behind it lies from it: a pixel about it all round, and a shadow two more down and right.
    private static readonly Vector2[] Backing =
    [
        new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1),
        new(2, 1), new(1, 2), new(2, 2), new(3, 2), new(2, 3), new(3, 3),
    ];

    // Each line's dark copies, drawn behind it.
    private readonly (PixelText Line, PixelText[] Copies)[] _backings;
    private readonly string _whole, _split, _underWords, _glyphs;
    private readonly int _wholeWidth, _splitWidth, _underWidth;

    // The name as it stands, on one line or two, how wide it is, how long its rules are, and what of it was last shown.
    private string _name, _shown = "";
    private int _width, _rule = VisorCues.RuleMost;

    /// <summary>
    /// The name <paramref name="title"/> in <paramref name="letters"/>, <paramref name="under"/> under it in <paramref name="small"/>,
    /// empty for none, its letters edged and shadowed in <paramref name="shade"/>: the HUD's dark edge, which the visor's glass
    /// draws as darkening the room.
    /// </summary>
    public VisorName(string title, string under, PixelFont letters, PixelFont small, Color shade)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(under);
        ArgumentNullException.ThrowIfNull(letters);
        ArgumentNullException.ThrowIfNull(small);
        Name = "VisorName";
        (_whole, _split, _underWords, _glyphs) = (title, VisorCues.TwoLines(title), under, VisorCues.Scrambled(letters));
        (_wholeWidth, _splitWidth, _underWidth) = (letters.WidthOf(title), _split.Split('\n').Max(letters.WidthOf), small.WidthOf(under));
        (_name, _width) = (_whole, _wholeWidth);
        _upper = new PixelText { Font = letters, HorizontalAlignment = HorizontalAlignment.Center };
        _lower = new PixelText { Font = letters, HorizontalAlignment = HorizontalAlignment.Center };
        _under = new PixelText { Font = small, HorizontalAlignment = HorizontalAlignment.Center, Modulate = UnderGrey };
        _backings = [.. new[] { _upper, _lower, _under }.Select(line => (line, Backing.Select(_ => new PixelText
        {
            Font = line.Font, HorizontalAlignment = HorizontalAlignment.Center, Modulate = shade,
        }).ToArray()))];
        foreach (Node part in _backings.SelectMany(backing => backing.Copies).Concat(new Node[] { _upper, _lower, _under, _ruleLeft, _ruleRight }))
            AddChild(part);
    }

    private static ColorRect Rule() => new() { Color = RuleGrey, Size = new Vector2(0, 1), MouseFilter = Control.MouseFilterEnum.Ignore };

    /// <summary>
    /// Where it can stand between <paramref name="left"/> and <paramref name="right"/> about <paramref name="middle"/>
    /// (<see cref="VisorCues.FitBanner"/>): the line under it never breaks, so it is as wide as the widest it fits by.
    /// </summary>
    public VisorCues.BannerPlace? Fit(int left, int right, int middle) =>
        VisorCues.FitBanner(Math.Max(_wholeWidth, _underWidth), Math.Max(_splitWidth, _underWidth), left, right, middle);

    /// <summary>
    /// Stands it at <paramref name="place"/>, its first line's top at <paramref name="top"/>; <paramref name="inLine"/> with
    /// what is beside it, two lines stand about the one's place. Gives what it covers, its rules and a clear space about it included.
    /// </summary>
    public Rect2I Stand(VisorCues.BannerPlace place, int top, bool inLine)
    {
        (_rule, _name, _width) = (place.Rule, place.TwoLines ? _split : _whole, place.TwoLines ? _splitWidth : _wholeWidth);
        int lines = place.TwoLines ? 2 : 1, tall = 8 * lines + VisorCues.BannerLineGap * (lines - 1);
        int below = _underWords.Length > 0 ? VisorCues.BannerLineGap + 8 : 0;
        // Each line is as wide as its words and centred, an odd width's extra pixel on the right.
        (_upper.Position, _upper.Size) = (new Vector2(-(_width / 2), 0), new Vector2(_width, 8));
        (_lower.Position, _lower.Size) = (new Vector2(-(_width / 2), 8 + VisorCues.BannerLineGap), new Vector2(_width, 8));
        (_under.Position, _under.Size) = (new Vector2(-(_underWidth / 2), tall + VisorCues.BannerLineGap), new Vector2(_underWidth, 8));
        Position = new Vector2(place.Centre, inLine ? top - (tall - 8) / 2 : top);
        foreach ((PixelText line, PixelText[] copies) in _backings)
        {
            for (int at = 0; at < copies.Length; at++)
                (copies[at].Position, copies[at].Size) = (line.Position + Backing[at], line.Size);
        }

        int reach = (Math.Max(_width, _underWidth) + 1) / 2 + VisorCues.BannerClear + (_rule > 0 ? VisorCues.RuleGap + _rule : 0);
        // Its letters' shadow reaches three pixels below them.
        return new Rect2I((Vector2I)Position + new Vector2I(-reach, -2), new Vector2I(reach * 2, 5 + tall + below));
    }

    /// <summary>Whether, <paramref name="updates"/> in, the name reads whole: every letter of it has decoded, where it <paramref name="decodes"/>.</summary>
    public bool Reads(int updates, bool decodes) => !decodes || updates >= VisorCues.Decoded(_name, DecodeFirst, DecodeApart);

    /// <summary>
    /// Shows it <paramref name="updates"/> in, where it <paramref name="decodes"/>: its rules drawing outward, then each letter
    /// resolving from scrambled ones, left to right, and the line under it as the name finishes; else whole.
    /// </summary>
    public void Show(int updates, bool decodes)
    {
        string shown = decodes ? VisorCues.Decoding(_name, updates, DecodeFirst, DecodeApart, _glyphs) : _name;
        if (shown != _shown)
        {
            string[] rows = shown.Split('\n');
            (_shown, _upper.Text, _lower.Text) = (shown, rows[0], rows.Length > 1 ? rows[1] : "");
        }

        string under = decodes ? VisorCues.Decoding(_underWords, updates - DecodeApart * _name.Length, DecodeFirst, DecodeApart, _glyphs) : _underWords;
        if (under != _under.Text)
            _under.Text = under;
        float drawn = (decodes ? Mathf.SmoothStep(0, 1, updates / 5f) : 1) * _rule;
        int left = _width / 2, right = _width - left;
        (_ruleLeft.Position, _ruleLeft.Size) = (new Vector2(-left - VisorCues.RuleGap - drawn, 3), new Vector2(drawn, 1));
        (_ruleRight.Position, _ruleRight.Size) = (new Vector2(right + VisorCues.RuleGap, 3), new Vector2(drawn, 1));
        // A line's text is set only as it changes: setting it lays its letters out again.
        foreach ((PixelText line, PixelText[] copies) in _backings)
        {
            foreach (PixelText copy in copies)
            {
                if (copy.Text != line.Text)
                    copy.Text = line.Text;
            }
        }
    }
}
