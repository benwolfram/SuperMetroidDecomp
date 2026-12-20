using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// A name on the visor (<see cref="VisorCues.BannerFor"/>): an area's, a station's or a boss's, on one line or two, a line
/// under it in smaller, dimmer letters where it has one, and a rule each side of it, over a dark band fading out at its ends so
/// it reads over a bright room, as an elevator's shaft. As it comes its rules draw outward, then each letter settles from
/// scrambled ones, left to right.
/// </summary>
public sealed partial class VisorName : Node2D
{
    // The rules, the pause screen's grey, and the dimmer grey of the line under the name.
    private static readonly Color RuleGrey = Color.FromHtml("#bdbdbd"), UnderGrey = Color.FromHtml("#7a7a7a");

    private readonly PixelText _upper, _lower, _under;
    private readonly ColorRect _ruleLeft = Rule(), _ruleRight = Rule();
    private readonly TextureRect _band;
    private readonly string _whole, _split, _underWords, _glyphs;
    private readonly int _wholeWidth, _splitWidth, _underWidth;

    // The name as it stands, on one line or two, how wide it is, how long its rules are, and what of it was last shown.
    private string _name, _shown = "";
    private int _width, _rule = VisorCues.RuleMost;

    /// <summary>
    /// The name <paramref name="title"/> in <paramref name="letters"/>, <paramref name="under"/> under it in <paramref name="small"/>,
    /// empty for none, over a band of <paramref name="shade"/>: the HUD's dark edge, which the visor's glass draws as darkening the room.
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
        _band = Band(shade);
        foreach (Node part in new Node[] { _band, _upper, _lower, _under, _ruleLeft, _ruleRight })
            AddChild(part);
    }

    // The band, full across its middle and fading out over its ends.
    private static TextureRect Band(Color shade) => new()
    {
        Texture = new GradientTexture1D
        {
            Gradient = new Gradient
            {
                Offsets = [0, 0.2f, 0.8f, 1],
                Colors = [shade with { A = 0 }, shade, shade, shade with { A = 0 }],
            },
        },
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.Scale,
        MouseFilter = Control.MouseFilterEnum.Ignore,
    };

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
        int reach = (Math.Max(_width, _underWidth) + 1) / 2 + VisorCues.BannerClear + (_rule > 0 ? VisorCues.RuleGap + _rule : 0);
        (_band.Position, _band.Size) = (new Vector2(-reach, -2), new Vector2(reach * 2, 4 + tall + below));
        return new Rect2I((Vector2I)Position + new Vector2I(-reach, -2), new Vector2I(reach * 2, 4 + tall + below));
    }

    /// <summary>
    /// Shows it <paramref name="updates"/> in, where it <paramref name="decodes"/>: its rules drawing outward, then each letter
    /// resolving from scrambled ones, left to right, and the line under it as the name finishes; else whole.
    /// </summary>
    public void Show(int updates, bool decodes)
    {
        string shown = decodes ? VisorCues.Decoding(_name, updates, 6, 3, _glyphs) : _name;
        if (shown != _shown)
        {
            string[] rows = shown.Split('\n');
            (_shown, _upper.Text, _lower.Text) = (shown, rows[0], rows.Length > 1 ? rows[1] : "");
        }

        _under.Text = decodes ? VisorCues.Decoding(_underWords, updates - 3 * _name.Length, 6, 3, _glyphs) : _underWords;
        float drawn = (decodes ? Mathf.SmoothStep(0, 1, updates / 5f) : 1) * _rule;
        int left = _width / 2, right = _width - left;
        (_ruleLeft.Position, _ruleLeft.Size) = (new Vector2(-left - VisorCues.RuleGap - drawn, 3), new Vector2(drawn, 1));
        (_ruleRight.Position, _ruleRight.Size) = (new Vector2(right + VisorCues.RuleGap, 3), new Vector2(drawn, 1));
    }
}
