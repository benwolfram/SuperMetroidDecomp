using Engine.Core;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A station's work read out on the visor where the HUD gives it room (<see cref="GameHud.TopReadoutAt"/>), in place of
/// its done message and of what the HUD shows there, coming and going by itself as play goes on: what it does decoding
/// on a row of its own, and under it a bar of cells filling a whole cell at a time, its percentage just after it. Done,
/// the bar flashes white and what it says done stands at 100% at once; it holds, then powers off. It powers on and off as the
/// visor HUD's parts do, a dot, a bright line, then open, on bare glass that fades out at its ends, and its ink is drawn
/// through a cut-down copy of the visor HUD's look.
/// </summary>
/// <remarks>
/// It is narrow enough for the top of the display's middle between her energy and the map on the narrowest display,
/// 104 pixels across. Its words are in the HUD's large letters where they fit across it, else, in some languages, in
/// the pause screen's small ones. It lies on a layer just over the HUD's and under the pause screen's.
/// </remarks>
public partial class StationReadout : Node2D
{
    /// <summary>Its layer: just over the HUD (6), and under the pause screen (10) and what covers play.</summary>
    public const int ReadoutLayer = 7;

    /// <summary>Where it lies under play: its layer, and itself in it.</summary>
    public const string LayerName = "StationReadoutLayer", NodeName = "StationReadout";

    private static readonly Color Amber = Color.Color8(255, 181, 0), Pale = Color.Color8(255, 226, 160);
    // Its half width; its bar's cells, each 3 pixels and a gap, and how far the bar reaches; where its figures begin, 3
    // pixels after the bar; and the rows of its words, its figures, its bar and its bottom.
    private const int Half = 52, Cells = StationReadoutClock.Cells, CellW = 3, Across = Cells * (CellW + 1) - 1;
    private const int FiguresX = -Half + Across + 3, WordsY = 0, FiguresY = 10, BarY = 12, BottomY = 18;

    private readonly PixelFont _figures;
    private readonly Lit _words, _percent;
    private readonly string _glyphs;
    private readonly Node2D _ink;
    private readonly ShaderMaterial _look;
    private readonly string _working, _finished;
    private readonly Node? _room;

    /// <summary>Its clock: how far along the work is, and how far it has come on, flashed, held and powered off.</summary>
    public StationReadoutClock Clock { get; private set; } = new();

    private StationReadout(PixelFont font, PixelFont figures, string working, string finished, Node? room)
    {
        (Name, _figures, _working, _finished, _room) = (NodeName, figures, working, finished, room);
        _glyphs = new string([.. "0123456789ABCDEFXZ".Where(font.Has)]);
        _words = new Lit(font, Amber);
        _percent = new Lit(figures, Pale);
        _look = new ShaderMaterial { Shader = new Shader { Code = Look } };
        var group = new CanvasGroup { FitMargin = 12, ClearMargin = 12, Material = _look };
        _ink = new Node2D();
        _ink.Draw += DrawInk;
        group.AddChild(_ink);
        group.AddChild(_words);
        group.AddChild(_percent);
        AddChild(group);
    }

    /// <summary>
    /// Plays one update of the readout over <paramref name="play"/>, on play's updates alone, so it holds still while
    /// play is paused or covered: it takes the station's work this update (<see cref="GameSession.StationWork"/>), lays a
    /// readout as work begins, a new one in place of one finished or cut off, and powers it off early where play leaves
    /// the room before the work is done. An update the station does not report, as one the room's objects are stopped
    /// on, holds it as it is. Work that begins and ends in one update is read out all the same, done.
    /// </summary>
    public static void Follow(PlayingMode play, GameSession session)
    {
        ArgumentNullException.ThrowIfNull(play);
        ArgumentNullException.ThrowIfNull(session);
        var work = session.StationWork;
        session.StationWork = null;
        var readout = play.GetNodeOrNull<StationReadout>($"{LayerName}/{NodeName}");
        if (work is { Done: < 1 } && readout is { Clock.Ending: true })
        {
            // The one going makes way at once: its name is free for the new one.
            readout.Name = NodeName + "Going";
            readout.QueueFree();
            readout = null;
        }

        if (readout is null && work is { } begun)
            readout = Lay(play, session, begun.Working, begun.Finished);
        if (readout is not null)
        {
            // It stands where the HUD gives it room, in place of what the HUD shows there; on a display taller than the
            // standard screen it keeps to the top with the HUD, above the rows it shows more of.
            Vector2I at = play.Hud?.TopReadoutAt(session.Shown) ?? new Vector2I(GameSession.StandardScreen.X / 2, 12);
            readout.Position = new Vector2(at.X, at.Y - session.Shown.Margin.Y);
            readout.Step(work?.Done, left: readout._room != play.Room);
        }

        if (play.Hud is { } hud)
            hud.TopReadoutShows = readout is not null && !readout.IsQueuedForDeletion();
    }

    /// <summary>Where its words, figures and bar lie about its place, in pixels of the standard screen.</summary>
    internal static Rect2 Shown => new(-Half - 2, -5, 2 * Half + 4, BottomY + 9);

    /// <summary>The fonts of its words, the HUD's large letters and the pause screen's small ones, and of its percentage.</summary>
    internal const string WordsFont = "lettering/cut_4.json", SmallWordsFont = "lettering/cut_7.json", FiguresFont = "messages/lettering/text_font.json";

    /// <summary>How wide its words may be, in pixels: right across it.</summary>
    internal const int WordsRoom = 2 * Half;

    /// <summary>Where its percentage ends at 100, in <paramref name="figures"/>: the figures, a pixel, then the sign.</summary>
    internal static int FiguresEnd(PixelFont figures) => FiguresX + figures.WidthOf("100") + 1 + 5;

    /// <summary>
    /// The letters its words are in: the large ones where both its words fit across it in them, else the small ones, so
    /// that one readout keeps to one size of letters.
    /// </summary>
    internal static PixelFont Lettering(Engine.Content.ContentLibrary content, string working, string finished)
    {
        PixelFont large = PixelFont.Read(content, WordsFont);
        return large.WidthOf(working) <= WordsRoom && large.WidthOf(finished) <= WordsRoom ? large : PixelFont.Read(content, SmallWordsFont);
    }

    private static StationReadout Lay(PlayingMode play, GameSession session, string working, string finished)
    {
        PixelFont font = Lettering(session.Content, working, finished), figures = PixelFont.Read(session.Content, FiguresFont);
        if (play.GetNodeOrNull<CanvasLayer>(LayerName) is not { } layer)
        {
            layer = new ScreenLayer { Name = LayerName, Layer = ReadoutLayer };
            play.AddChild(layer);
        }

        var readout = new StationReadout(font, figures, working, finished, play.Room);
        layer.AddChild(readout);
        return readout;
    }

    private void Step(float? done, bool left)
    {
        Clock = Clock.Step(done, left);
        StationReadoutClock clock = Clock;
        string words = clock.Finished ? _finished : Decoding(_working, clock.Updates - 6, 3);
        _words.Set(words, new Vector2(-Half, WordsY));
        string percent = clock.Updates < StationReadoutClock.PowerOn + 2 ? "" : $"{clock.Percent}";
        _percent.Set(percent, new Vector2(FiguresX, FiguresY));

        // Powering on and off as the HUD's parts do, the off the on backwards: a dot, a bright line, then open; a flare
        // as it settles open, and brighter as it closes to its line and dot.
        (float ox, float oy, float gain) = clock.Opening;
        // The look works on the display's picture, however wide, where the standard screen lies in its middle: each
        // place goes to the display's own, and the display's size is its pixels.
        Transform2D toDisplay = GetGlobalTransformWithCanvas();
        Vector2 screen = GetViewportRect().Size;
        Vector4 OnDisplay(Vector2 from, Vector2 to) => (toDisplay * from / screen, toDisplay * to / screen) is var (a, b) ? new Vector4(a.X, a.Y, b.X, b.Y) : default;
        foreach ((string name, Variant value) in new (string, Variant)[]
                 {
                     ("box", OnDisplay(new Vector2(-Half - 2, -5), new Vector2(Half + 2, BottomY + 4))),
                     ("ox", ox), ("oy", oy), ("gain", gain),
                     ("plain", OnDisplay(new Vector2(FiguresX - 1, FiguresY - 1), new Vector2(Half + 1, FiguresY + 9))),
                     ("bar_from", (toDisplay * new Vector2(0, BarY - 2)).Y / screen.Y), ("screen_px", screen / toDisplay.Scale),
                 })
            _look.SetShaderParameter(name, value);
        // Gone, its name is free at once for the next.
        if (clock.Gone)
        {
            Name = NodeName + "Gone";
            QueueFree();
        }

        QueueRedraw();
        _ink.QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        // The glass opens with the readout, fading out at its ends.
        (float ox, float oy, _) = Clock.Opening;
        float top = -5, height = BottomY + 9, mid = top + height / 2, shownHeight = Math.Max(1, height * oy);
        float y0 = mid - shownHeight / 2;
        for (int step = 0; step < 8; step++)
        {
            float inset = (Half + 4 - step) * ox;
            DrawRect(new Rect2(-inset, y0, inset * 2, shownHeight), new Color(0.05f, 0.02f, 0, 0.07f));
        }
    }

    private void DrawInk()
    {
        // A clear rect the size of the glass, so the group, and the line it powers on and off with, always covers it.
        _ink.DrawRect(new Rect2(-Half - 2, -5, 2 * Half + 4, BottomY + 9), new Color(0, 0, 0, 0.004f));
        StationReadoutClock clock = Clock;
        if (clock.Updates < StationReadoutClock.PowerOn)
            return;

        // The bar: cells appearing left to right, those done lit whole, the newest brightest, ticks under every fifth;
        // all white as it is done.
        int shown = clock.CellsShown, lit = clock.CellsLit;
        float x0 = -Half;
        for (int cell = 0; cell < shown; cell++)
        {
            float x = x0 + cell * (CellW + 1);
            Color colour = clock.Flashing ? Colors.White : cell == lit - 1 && !clock.Ending ? Pale : cell < lit ? Amber : Amber with { A = 0.14f };
            _ink.DrawRect(new Rect2(x, BarY, CellW, 4), colour);
            if (cell % 5 == 0)
                _ink.DrawRect(new Rect2(x, BarY + 5, 1, 1), Amber with { A = 0.4f });
        }

        // The percent sign after the figures, drawn in pixels as the figures' font has none.
        if (clock.Updates >= StationReadoutClock.PowerOn + 2)
        {
            int signX = FiguresX + _figures.WidthOf($"{clock.Percent}") + 1;
            foreach ((int px, int py) in new[] { (0, 0), (4, 0), (3, 1), (2, 2), (1, 3), (0, 4), (4, 4) })
                _ink.DrawRect(new Rect2(signX + px, FiguresY + 2 + py, 1, 1), Pale);
        }
    }

    // The visor HUD's look, cut down: colour fringe, a dark halo round the ink, bloom and a ghost of it a little deeper,
    // rows on the game's pixels, light that lets the room through, and power on and off as a dot, a bright line, then open.
    private const string Look = """
shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;
uniform sampler2D hud : hint_screen_texture, filter_linear, repeat_disable;
uniform vec4 box;
uniform float gain = 1.0;
uniform vec4 plain;
uniform float bar_from = 2.0;
uniform float ox = 1.0;
uniform float oy = 1.0;
uniform vec2 screen_px = vec2(256.0, 224.0);
uniform float glow = 0.38;
uniform float depth = 0.22;
uniform float light = 0.7;
uniform float cover = 0.7;
vec4 H(vec2 q) { return texture(hud, q); }
void fragment() {
	vec2 q = SCREEN_UV, px = 1.0 / screen_px;
	vec2 c = (box.xy + box.zw) * 0.5, hb = (box.zw - box.xy) * 0.5;
	float vis = step(abs(q.x - c.x), hb.x * ox) * step(abs(q.y - c.y), max(hb.y * oy, px.y * 0.5));
	vec2 cq = vec2(q.x, c.y + (q.y - c.y) / max(oy, 0.04));
	vec4 m = H(cq);
	float ca = 0.35 * px.x * (1.0 - step(plain.x, cq.x) * step(cq.x, plain.z) * step(plain.y, cq.y) * step(cq.y, plain.w));
	vec3 col = vec3(H(cq + vec2(ca, 0.0)).r, m.g, H(cq - vec2(ca, 0.0)).b);
	float n = 0.0;
	for (int j = 0; j < 8; j++) { vec2 d = vec2(cos(float(j) * 0.785), sin(float(j) * 0.785)) * px; n = max(n, max(H(cq + d).a, H(cq + d * 2.0).a * 0.7)); }
	float halo = min(1.0, cover * 1.4) * n * (1.0 - m.a) * vis;
	vec3 hc = col * vis;
	vec3 b = vec3(0.0);
	for (int j = 0; j < 12; j++) { vec2 d = vec2(cos(float(j) * 0.5236), sin(float(j) * 0.5236)) * px * 2.6; b += H(cq + d).rgb; }
	hc += min(b / 12.0, vec3(0.6)) * 1.4 * glow * vis * (1.0 - m.a);
	hc += H(cq + px * 1.7).rgb * 0.4 * depth * vis * (1.0 - m.a);
	hc *= 1.0 - 0.28 * step(0.6, fract(cq.y * screen_px.y));
	float shows = 1.0 - 0.8 * light;
	hc *= (1.0 + 0.3 * light) * (cq.y > bar_from ? 1.0 + (gain - 1.0) * 0.5 : gain);
	if (oy > 0.0 && oy < 1.0) {
		float e = (1.0 - smoothstep(0.0, px.y, abs(abs(q.y - c.y) - hb.y * oy))) * step(abs(q.x - c.x), hb.x * ox);
		hc += vec3(1.0, 0.9, 0.7) * e * (1.0 - oy) * 1.4;
		halo = max(halo, e * (1.0 - oy));
	}
	COLOR = vec4(hc, clamp(m.a * shows * vis + halo, 0.0, 1.0));
}
""";

    /// <summary>The words as they decode: each letter scrambled glyphs a moment, then itself, left to right.</summary>
    private string Decoding(string word, int updates, int apart)
    {
        var shown = new System.Text.StringBuilder(word.Length);
        for (int i = 0; i < word.Length; i++)
        {
            int at = i * apart;
            char letter = word[i];
            if (letter == ' ' || updates >= at + 4 || _glyphs.Length == 0)
                shown.Append(letter);
            else if (updates < at)
                shown.Append(' ');
            else
                shown.Append(_glyphs[(int)((uint)(i * 374761393 + updates / 2 * 668265263) % (uint)_glyphs.Length)]);
        }

        return shown.ToString();
    }

    /// <summary>Words drawn whole in one colour, whatever colours the font's letters are.</summary>
    private sealed partial class Lit : Node2D
    {
        private readonly PixelText _main;

        public Lit(PixelFont font, Color colour)
        {
            // Every letter's ink is drawn white, so a font whose letters are coloured takes the tint whole.
            var whole = new ShaderMaterial { Shader = new Shader { Code = "shader_type canvas_item; varying vec4 tint; void vertex() { tint = COLOR; } void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }" } };
            _main = new PixelText { Font = font, Text = "", Modulate = colour, Material = whole };
            AddChild(_main);
        }

        public void Set(string text, Vector2 at)
        {
            Position = at;
            if (_main.Text == text)
                return;
            _main.Text = text;
            foreach (CanvasItem line in _main.GetChildren().OfType<CanvasItem>())
                line.UseParentMaterial = true;
        }
    }
}

/// <summary>
/// The clock of a station's readout (<see cref="StationReadout"/>), one step an update of play: how far along the work
/// is, and how far the readout has come on, flashed done, held and powered off.
/// </summary>
public readonly record struct StationReadoutClock
{
    /// <summary>The cells of its bar.</summary>
    public const int Cells = 18;

    /// <summary>Updates it takes to power on, the bar's cells appearing from the last of them; the white flash done; the hold after; the power off.</summary>
    public const int PowerOn = 12, Flash = 4, Hold = 150, Off = 16;

    /// <summary>Updates it has been stepped.</summary>
    public int Updates { get; init; }

    /// <summary>How far along the work is, from nought to one.</summary>
    public float Done { get; init; }

    /// <summary>Updates since the work was done, or -1 before.</summary>
    public int DoneSince { get; init; } = -1;

    /// <summary>Updates since it began to power off, or -1 before.</summary>
    public int OffSince { get; init; } = -1;

    public StationReadoutClock()
    {
    }

    /// <summary>
    /// One update on: the work's report this update, <paramref name="done"/> (1 as it finishes; null for none), or, with
    /// none, whether play has left the work's room, which powers it off early. Done, it flashes, holds, then powers off.
    /// </summary>
    public StationReadoutClock Step(float? done, bool left)
    {
        StationReadoutClock next = this with { Updates = Updates + 1 };
        if (OffSince >= 0)
            return next with { OffSince = OffSince + 1 };
        if (DoneSince >= 0)
            return DoneSince + 1 >= Flash + Hold ? next with { DoneSince = DoneSince + 1, OffSince = 0 } : next with { DoneSince = DoneSince + 1 };
        if (done is >= 1)
            return next with { Done = 1, DoneSince = 0 };
        if (done is { } going)
            return next with { Done = going };
        return left ? next with { OffSince = 0 } : next;
    }

    /// <summary>Whether its work is done, or it powers off: work that begins now lays a new readout in its place.</summary>
    public bool Ending => DoneSince >= 0 || OffSince >= 0;

    /// <summary>Whether its bar flashes white, as the work is done.</summary>
    public bool Flashing => DoneSince is >= 0 and < Flash;

    /// <summary>Whether it says the work is done, after the flash.</summary>
    public bool Finished => DoneSince >= Flash;

    /// <summary>Whether it has powered off, and is gone.</summary>
    public bool Gone => OffSince >= Off;

    /// <summary>The percentage it shows: of whole cells done, 100 once done.</summary>
    public int Percent => DoneSince >= 0 ? 100 : (int)(Done * Cells) * 100 / Cells;

    /// <summary>The cells of the bar shown, three more each update from powering on, and those lit, all once done.</summary>
    public int CellsShown => Math.Clamp((Updates - PowerOn) * 3, 0, Cells);

    /// <inheritdoc cref="CellsShown"/>
    public int CellsLit => DoneSince >= 0 ? Cells : (int)(Done * Cells);

    /// <summary>
    /// How open it is across and down, a dot, a bright line, then open, the off the on backwards; and how bright, a flare
    /// as it settles open, brighter as it closes.
    /// </summary>
    public (float Across, float Down, float Gain) Opening
    {
        get
        {
            bool off = OffSince >= 0;
            float t = (off ? Off - OffSince : Updates) / 60f;
            float across = 1 - MathF.Pow(1 - Math.Clamp(t / 0.07f, 0, 1), 3);
            float down = t < 0.07f ? 0.04f : Math.Max(0.04f, 1 - MathF.Pow(1 - Math.Clamp((t - 0.07f) / 0.13f, 0, 1), 3));
            float gain = !off && t > 0.2f ? 1 + 1.1f * MathF.Exp(-(t - 0.2f) * 9) : off && t < 0.2f ? 1 + 1.2f * (1 - t / 0.2f) : 1;
            return (across, down, gain);
        }
    }
}
