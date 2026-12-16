namespace Engine.Ui;

using System;
using System.Collections.Generic;
using System.Linq;
using Engine.Core;
using Godot;

// TRIAL (REBIRTH_STATION_TOAST=1, REBIRTH_TOAST_FRAME=band|rules|bare): a station's work as a readout on the visor at
// the top centre, in place of what the HUD shows there, that comes and goes by itself as play goes on: what it does decoding at the
// left, its percentage at the right, a segmented bar filling under them a whole cell at a time. It moves in steps, as
// the HUD's readouts do: done, the bar flashes white and the result stands at 100% at once; it holds, then powers off
// as a tube TV does. Its frame: a full-width band of glass with lit edges, as the item
// band's; rules over and under it; or bare, on glass that fades out at its ends.
public partial class VisorToast : Node2D
{
    private static readonly Color Amber = Color.Color8(255, 181, 0), Pale = Color.Color8(255, 226, 160);
    private const int Cells = 25, CellW = 5, Across = Cells * (CellW + 1) - 1, Half = Across / 2 + 4;
    private const int Flash = 4, Hold = 150, Off = 16;
    private const int WordsY = 0, BarY = 11, BottomY = 17;

    private readonly string _frame = System.Environment.GetEnvironmentVariable("REBIRTH_TOAST_FRAME") ?? "band";
    private readonly PixelFont _font, _figures;
    private readonly Lit _words, _percent;
    private readonly string _glyphs;
    private readonly CanvasGroup _group;
    private readonly Node2D _ink;
    private readonly ShaderMaterial _look;
    private string _label = "", _finished = "";
    private float _done;
    private Vector2 _open;
    private int _updates, _doneSince = -1, _offSince = -1;
    private Node? _room;

    private VisorToast(PixelFont font, PixelFont figures, Vector2 at)
    {
        (Name, Position, _font, _figures) = ("VisorToast", at, font, figures);
        _glyphs = new string([.. "0123456789ABCDEFXZ".Where(font.Has)]);
        _words = new Lit(font, Amber, 0f);
        _percent = new Lit(figures, Pale, 0f);
        _look = new ShaderMaterial { Shader = new Shader { Code = Look } };
        _group = new CanvasGroup { FitMargin = 12, ClearMargin = 12, Material = _look };
        _ink = new Node2D();
        _ink.Draw += DrawInk;
        _group.AddChild(_ink);
        _group.AddChild(_words);
        _group.AddChild(_percent);
        AddChild(_group);
    }

    /// <summary>
    /// Plays one update of the readout over <paramref name="play"/>, on play's updates only, so it holds still while
    /// play is paused or covered: it takes the station's work this update, lays a readout as work begins (a new one in
    /// place of one finished or cut off), and powers it off early where play leaves the room before the work is done.
    /// An update the station doesn't report, as one where the room's objects are stopped, holds it as it is.
    /// </summary>
    public static void Follow(PlayingMode play, GameSession session)
    {
        var work = session.StationWork;
        session.StationWork = null;
        var toast = play.GetNodeOrNull<VisorToast>("ToastLayer/VisorToast");
        if (work is { Done: < 1 } && toast is { _doneSince: >= 0 } or { _offSince: >= 0 })
        {
            toast.Name = "VisorToastGoing";
            toast.QueueFree();
            toast = null;
        }

        // Work that begins and ends in one update is laid all the same, and shows itself done.
        if (toast is null && work is { } begun)
            toast = Lay(play, session, begun);
        if (toast is not null)
        {
            // It stands at the top centre, as high as the HUD leaves room, in place of what the HUD shows there.
            toast.Position = toast.Position with { Y = play.Hud?.TopReadoutY ?? 12 };
            toast.Step(work, left: toast._room != play.Room);
        }

        if (play.Hud is { } hud)
            hud.TopReadoutShows = toast is not null && !toast.IsQueuedForDeletion();
    }

    private static VisorToast Lay(PlayingMode play, GameSession session, (string Station, string Label, float Done, string Finished) work)
    {
        PixelFont font = PixelFont.Read(session.Content, "lettering/cut_4.json"),
            figures = PixelFont.Read(session.Content, "messages/lettering/text_font.json");
        if (play.GetNodeOrNull<CanvasLayer>("ToastLayer") is not { } layer)
        {
            // Just over the HUD (6), and under the pause screen (10) and what covers play, as the HUD is.
            layer = new ScreenLayer { Name = "ToastLayer", Layer = 7 };
            play.AddChild(layer);
        }

        var toast = new VisorToast(font, figures, new Vector2(128, (play.Hud?.StripHeight ?? 0) + 12)) { _label = work.Label, _finished = work.Finished, _room = play.Room };
        layer.AddChild(toast);
        return toast;
    }

    /// <summary>Updates the readout takes to power on, as the HUD's parts do: a dot, a line, then open.</summary>
    private const int PowerOn = 12;

    private void Step((string Station, string Label, float Done, string Finished)? work, bool left)
    {
        _updates++;
        if (_offSince >= 0)
            _offSince++;
        else if (_doneSince >= 0)
            _offSince = ++_doneSince >= Flash + Hold ? 0 : -1;
        else if (work is { Done: >= 1 })
            (_done, _doneSince) = (1, 0);
        else if (work is { } going)
            _done = going.Done;
        else if (left)
            _offSince = 0;

        bool finished = _doneSince >= Flash;
        string words = finished ? _finished : Decoding(_label, _updates - 6, 3);
        _words.Set(words, new Vector2(-Half + 4, WordsY));
        string percent = _updates < PowerOn + 2 ? "" : finished ? "100" : $"{(int)(_done * Cells) * 100 / Cells}";
        _percent.Set(percent, new Vector2(Half - 9 - _figures.WidthOf(percent), WordsY));

        // Powering on and off as the HUD's parts do, the off the on backwards: a dot, a bright line, then open.
        int after = _offSince;
        float tb = (after >= 0 ? Off - after : _updates) / 60f;
        float ox = 1 - MathF.Pow(1 - Math.Clamp(tb / 0.07f, 0, 1), 3);
        float oy = tb < 0.07f ? 0.04f : Math.Max(0.04f, 1 - MathF.Pow(1 - Math.Clamp((tb - 0.07f) / 0.13f, 0, 1), 3));
        _open = new Vector2(ox, oy);
        // As the HUD's parts: a flare as it settles open, and brighter as it closes to its line and dot.
        float gain = after < 0 && tb > 0.2f ? 1 + 1.1f * MathF.Exp(-(tb - 0.2f) * 9) : after >= 0 && tb < 0.2f ? 1 + 1.2f * (1 - tb / 0.2f) : 1;
        // The look works on the display's picture, however wide, where the standard screen lies in its middle: each
        // place goes to the display's own, and the display's size is its pixels.
        Transform2D toDisplay = GetGlobalTransformWithCanvas();
        Vector2 screen = GetViewportRect().Size;
        Vector4 OnDisplay(Vector2 from, Vector2 to) => (toDisplay * from / screen, toDisplay * to / screen) is var (a, b) ? new Vector4(a.X, a.Y, b.X, b.Y) : default;
        foreach ((string name, Variant value) in new (string, Variant)[]
                 {
                     ("box", OnDisplay(new Vector2(-Half - 2, -5), new Vector2(Half + 2, BottomY + 4))),
                     ("ox", ox), ("oy", oy), ("gain", gain),
                     ("plain", OnDisplay(new Vector2(Half - 36, -1), new Vector2(Half, 9))),
                     ("bar_from", (toDisplay * new Vector2(0, BarY - 2)).Y / screen.Y), ("screen_px", screen / toDisplay.Scale),
                 })
            _look.SetShaderParameter(name, value);
        if (after >= Off)
            QueueFree();

        QueueRedraw();
        _ink.QueueRedraw();
    }

    public override void _Draw()
    {
        // The glass opens with the readout.
        float top = -5, height = BottomY + 9, mid = top + height / 2, shownHeight = Math.Max(1, height * _open.Y);
        float y0 = mid - shownHeight / 2;
        switch (_frame)
        {
            case "rules":
            {
                var plate = new Rect2(-Half, y0, Half * 2, shownHeight);
                DrawRect(plate, new Color(0.05f, 0.02f, 0, 0.4f));
                DrawRect(new Rect2(-Half, y0, Half * 2, 1), Amber with { A = 0.7f });
                DrawRect(new Rect2(-Half, y0 + shownHeight - 1, Half * 2, 1), Amber with { A = 0.7f });
                // A short drop at each end of each rule.
                foreach (float x in new[] { -Half, Half - 1f })
                {
                    DrawRect(new Rect2(x, y0, 1, Math.Min(3, shownHeight)), Amber with { A = 0.7f });
                    DrawRect(new Rect2(x, y0 + shownHeight - Math.Min(3, shownHeight), 1, Math.Min(3, shownHeight)), Amber with { A = 0.7f });
                }

                break;
            }
            case "bare":
                for (int step = 0; step < 8; step++)
                {
                    float inset = (Half + 24 - step * 4) * _open.X;
                    DrawRect(new Rect2(-inset, y0, inset * 2, shownHeight), new Color(0.05f, 0.02f, 0, 0.07f));
                }

                break;
            default:
            {
                var band = new Rect2(-128, y0, 256, shownHeight);
                DrawRect(band, new Color(0.06f, 0.025f, 0, 0.5f));
                for (float y = y0 + 1; y < y0 + shownHeight; y += 2)
                    DrawRect(new Rect2(-128, y, 256, 1), new Color(1, 0.6f, 0.1f, 0.03f));
                DrawRect(new Rect2(-128, y0, 256, 1), Amber with { A = 0.55f });
                DrawRect(new Rect2(-128, y0 + shownHeight - 1, 256, 1), Amber with { A = 0.55f });
                break;
            }
        }

    }

    private void DrawInk()
    {
        // A clear rect the size of the glass, so the group, and the line it powers on and off with, always covers it.
        _ink.DrawRect(new Rect2(-Half - 2, -5, Across + 12, BottomY + 9), new Color(0, 0, 0, 0.004f));
        if (_updates < PowerOn)
            return;

        // The bar: cells appearing left to right, those done lit whole, the newest brightest, ticks under every fifth;
        // all white as it is done.
        bool flashing = _doneSince is >= 0 and < Flash;
        int shown = Math.Clamp((_updates - PowerOn) * 3, 0, Cells), lit = _doneSince >= 0 ? Cells : (int)(_done * Cells);
        float x0 = -Across / 2f;
        for (int cell = 0; cell < shown; cell++)
        {
            float x = x0 + cell * (CellW + 1);
            Color colour = flashing ? Colors.White : cell == lit - 1 && _doneSince < 0 ? Pale : cell < lit ? Amber : Amber with { A = 0.14f };
            _ink.DrawRect(new Rect2(x, BarY, CellW, 4), colour);
            if (cell % 5 == 0)
                _ink.DrawRect(new Rect2(x, BarY + 5, 1, 1), Amber with { A = 0.4f });
        }

        // The percent sign after the figures, drawn in pixels as the figures' font has none.
        if (_updates >= PowerOn + 2)
            foreach ((int px, int py) in new[] { (0, 0), (4, 0), (3, 1), (2, 2), (1, 3), (0, 4), (4, 4) })
                _ink.DrawRect(new Rect2(Half - 8 + px, WordsY + 2 + py, 1, 1), Pale);
    }

    // The visor HUD's look (VisorLook.GroupShader on the HUD branch), cut down: colour fringe, a dark halo round the
    // ink, bloom and a ghost of it a little deeper, rows on the game's pixels, light that lets the room through, and
    // power on and off as a dot, a bright line, then open.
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

    // The words as they decode: each letter scrambled glyphs a moment, then itself, left to right.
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

    // Words as the HUD draws them: a dark edge a pixel round, the words, and a soft additive glow of them.
    private sealed partial class Lit : Node2D
    {
        private static readonly Vector2[] Round = [new(1, 0), new(-1, 0), new(0, 1), new(0, -1)];
        private readonly List<PixelText> _edge = [], _glow = [];
        private readonly PixelText _main;

        public Lit(PixelFont font, Color colour, float glow)
        {
            // Every letter's ink is drawn white, so a font whose letters are coloured takes the tint whole.
            var whole = new ShaderMaterial { Shader = new Shader { Code = "shader_type canvas_item; varying vec4 tint; void vertex() { tint = COLOR; } void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }" } };
            var add = new ShaderMaterial { Shader = new Shader { Code = "shader_type canvas_item; render_mode blend_add; varying vec4 tint; void vertex() { tint = COLOR; } void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }" } };
            foreach (Vector2 at in glow > 0 ? Round : [])
            {
                var edge = new PixelText { Font = font, Text = "", Position = at, Modulate = new Color(0, 0, 0, 0.6f), Material = whole };
                _edge.Add(edge);
                AddChild(edge);
            }

            foreach (Vector2 at in glow > 0 ? Round : [])
            {
                var halo = new PixelText { Font = font, Text = "", Position = at, Modulate = colour with { A = glow }, Material = add };
                _glow.Add(halo);
                AddChild(halo);
            }

            _main = new PixelText { Font = font, Text = "", Modulate = colour, Material = whole };
            AddChild(_main);
        }

        public void Set(string text, Vector2 at)
        {
            Position = at;
            foreach (PixelText piece in _edge.Concat(_glow).Append(_main))
            {
                if (piece.Text == text)
                    continue;
                piece.Text = text;
                foreach (CanvasItem line in piece.GetChildren().OfType<CanvasItem>())
                    line.UseParentMaterial = true;
            }
        }
    }
}
