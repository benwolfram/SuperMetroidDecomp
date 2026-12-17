using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// A message shown on the glass of Samus's visor, in place of the cartridge's box: a band across the whole display, the room
/// behind it darkened. In it the item, in the pause screen's options box, beside its title; under it how the item is used, and
/// its description smaller under a faint rule, all in the visor's cyan. A station's or the ship's notice is laid otherwise, its
/// words from the left on orange glass, and the answers of its question under them, the one chosen lit (<see cref="BandMessage"/>).
/// </summary>
/// <remarks>
/// It powers on as the message's window first opens, pulls into focus and types its lines out; it shuts as the window closes
/// (<see cref="Open"/>), within the cartridge's updates for closing (<see cref="VisorBandGlass"/>). Its words are drawn off screen
/// once, at the display's own size, with their glow, and the band's shader lays them over the room, on the band alone.
/// </remarks>
public sealed partial class VisorBand : ShownMessage
{
    /// <summary>The data file of what the messages on the visor are drawn with.</summary>
    public const string DataFile = "hud/visor_messages.json";

    /// <summary>The channel of the sound of it closing.</summary>
    private const string CloseChannel = "hud_message_close";

    private const int Pad = 10, FrameSize = 24, FrameGap = 8, Inset = 4, TitleGap = 7, UseGap = 3, RuleAbove = 4, RuleGap = 5, DescriptionGap = 3;

    /// <summary>How far past the band's edges its light and its curve reach, in pixels, and how far its edges lie past what it holds.</summary>
    private const int Reach = 10, EdgeOut = 7;

    /// <summary>How wide the words' column is, in pixels: a column and the item's frame fit on the standard screen with an edge.</summary>
    private const int WordsWidth = 184;

    // The colours the words are drawn in, which the glass turns to the visor's: the pause screen's lit labels' amber, the
    // brightest; white; its panels' grey, dim; and an answer not chosen.
    private static readonly Color Rim = Color.Color8(99, 99, 99), Amber = Color.Color8(255, 181, 0), Unchosen = new(0.5f, 0.5f, 0.5f);

    private readonly GameSession _session;
    private readonly string _closeSound;
    private readonly bool _warm;
    private readonly Control _content = new() { Name = "Content", MouseFilter = MouseFilterEnum.Ignore };
    private readonly int _top, _height;
    private readonly Rect2I? _frame;
    private readonly List<Rect2> _rows = [];

    /// <summary>For each of its lines, the row under the lowest its ink can reach.</summary>
    private readonly List<float> _feet = [];
    private readonly (BandWord Yes, BandWord No, Control Arrow)? _answers;

    // The words as drawn off screen, and what the band's shader is given: the same in the visor's colours, with their glow.
    private readonly SubViewport _drawn = OffScreen("Drawn"), _lit = OffScreen("Lit");
    private readonly ColorRect _band = new() { Name = "Band", MouseFilter = MouseFilterEnum.Ignore, Visible = false };
    private readonly ShaderMaterial _look = new() { Shader = KeptShaders.Of(BandCode) }, _lighting = new() { Shader = KeptShaders.Of(LitCode) };
    private readonly VisorCorners _corners = new() { Visible = false };

    // Its clock, in updates from its first showing (none before), and the update it began to close.
    private int _updates = -1, _closedAt = -1, _lastRadius;

    /// <summary>
    /// The band showing <paramref name="message"/> about the line <paramref name="centreY"/> pixels down the screen, kept below
    /// <paramref name="below"/>; words in <paramref name="font"/>.
    /// </summary>
    public VisorBand(GameSession session, BandMessage message, string font, int centreY, int below)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);
        (_session, _warm) = (session, message.IsNotice);
        (Name, Size, MouseFilter, TextureFilter) = ("VisorBand", GameSession.StandardScreen, MouseFilterEnum.Ignore, TextureFilterEnum.Nearest);
        VisorMessagesData data = DataOf(session.Content);
        _closeSound = data.CloseSound;
        PixelFont letters = PixelFont.Read(session.Content, font);
        var words = new BandLetters(letters, null, InkTop: 0, InkHeight: 6, Space: letters.Cell.X, LineGap: UseGap);

        // Everything is laid from the words' own top left corner, and then put where the band comes to lie.
        var column = new Control { Name = "Words", MouseFilter = MouseFilterEnum.Ignore };
        var lines = new List<Rect2I>();
        int bottom = 0;
        if (!message.IsNotice)
            Add(words.Lay(column, [[new BandPiece(message.Title)]], Vector2I.Zero, WordsWidth, 0, Amber), words);
        if (message.Use.Count > 0)
            Add(words.Lay(column, message.Use, new Vector2I(0, message.IsNotice ? 0 : bottom + TitleGap), WordsWidth, 0, message.IsNotice ? Amber : Colors.White), words);
        if (message.Answers is { } answers)
        {
            // The arrow, then the answers three cells apart.
            int cell = letters.Cell.X, at = bottom + 2 * UseGap, noAt = cell + Math.Max(3, answers.Yes.Length) * cell + 3 * cell;
            var arrow = new Control { Name = "Arrow", MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(0, at) };
            arrow.Draw += () => arrow.DrawColoredPolygon([new Vector2(1, 0), new Vector2(6, 3), new Vector2(1, 6)], Amber);
            var yes = new BandWord(words, answers.Yes, Colors.White) { Name = "Yes", Position = new Vector2(cell, at) };
            var no = new BandWord(words, answers.No, Colors.White) { Name = "No", Position = new Vector2(noAt, at) };
            foreach (Control part in new[] { arrow, yes, no })
                column.AddChild(part);
            _answers = (yes, no, arrow);
            Add([new Rect2I(0, at, noAt + words.WidthOf(answers.No), words.InkHeight)], words);
            Choose(yes: true);
        }

        if (message.Description.Count > 0)
        {
            int rule = bottom + RuleAbove;
            var small = new BandLetters(PixelFont.Read(session.Content, data.SmallLetters), PixelFont.Read(session.Content, data.SmallMarks), InkTop: 2, InkHeight: 5, Space: 3, LineGap: 3);
            List<Rect2I> described = small.Lay(column, message.Description, new Vector2I(0, rule + RuleGap), WordsWidth, DescriptionGap, Colors.White);
            int across = lines.Concat(described).Max(line => line.Size.X);
            column.Draw += () => column.DrawRect(new Rect2(0, rule, across, 1), Rim);
            Add([new Rect2I(0, rule, across, 1)], null);
            Add(described, small);
        }

        int width = lines.Max(line => line.Size.X), framed = message.Picture is null ? 0 : FrameSize + FrameGap, inner = Math.Max(message.Picture is null ? 0 : FrameSize, bottom);
        _height = Pad + inner + Pad;
        // A band taller than the room under the HUD keeps its top in that room and runs off the foot of the screen.
        _top = Math.Max(below + Inset, Math.Min(centreY - _height / 2, GameSession.StandardScreen.Y - Inset - _height));
        var corner = new Vector2I((GameSession.StandardScreen.X - framed - width) / 2, _top + Pad);
        var columnAt = new Vector2I(corner.X + framed, corner.Y);
        column.Position = columnAt;
        _content.AddChild(column);
        if (message.Picture is { } item)
        {
            _frame = new Rect2I(corner, new Vector2I(FrameSize, FrameSize));
            Show(session.Content.LoadTexture(data.Frame));
            Show(item);

            void Show(Texture2D picture) => _content.AddChild(new TextureRect
            {
                Texture = picture, Position = corner + (new Vector2I(FrameSize, FrameSize) - (Vector2I)picture.GetSize()) / 2, MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        _rows.AddRange(lines.Select(line => new Rect2(line.Position + columnAt, line.Size)));
        for (int line = 0; line < _feet.Count; line++)
            _feet[line] += columnAt.Y;
        _drawn.AddChild(_content);
        _lit.AddChild(_drawn);
        _lighting.SetShaderParameter("drawn", _drawn.GetTexture());
        _lit.AddChild(new ColorRect { Name = "Lighting", Material = _lighting, AnchorRight = 1, AnchorBottom = 1 });
        _look.SetShaderParameter("words", _lit.GetTexture());
        _band.Material = _look;
        AddChild(_lit);
        AddChild(_band);
        AddChild(_corners);

        // Lines laid in letters, whose ink may reach below them, or a rule, whose does not.
        void Add(List<Rect2I> laid, BandLetters? letters)
        {
            lines.AddRange(laid);
            _feet.AddRange(laid.Select(line => (float)(letters?.InkFoot(line) ?? line.End.Y)));
            bottom = laid[^1].End.Y;
        }
    }

    private static SubViewport OffScreen(string name) => new()
    {
        Name = name, TransparentBg = true, Disable3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
        CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
    };

    /// <summary>What the messages on the visor are drawn with, as <paramref name="content"/> holds it.</summary>
    public static VisorMessagesData DataOf(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new VisorMessagesData();
        content.ReadData(DataFile, data.Deserialize);
        return data;
    }

    /// <summary>The arrow moves before the answer chosen and it lights, the other dimmed.</summary>
    public override void Choose(bool yes)
    {
        if (_answers is not { } answers)
            return;
        answers.Arrow.Position = answers.Arrow.Position with { X = (yes ? answers.Yes : answers.No).Position.X - answers.Yes.Position.X };
        (answers.Yes.Ink, answers.No.Ink) = yes ? (Colors.White, Unchosen) : (Unchosen, Colors.White);
        DrawWords();
    }

    /// <inheritdoc/>
    public override Rect2? AnswerArea(bool yes)
    {
        if (_answers is not { } answers)
            return null;
        BandWord answer = yes ? answers.Yes : answers.No;
        return new Rect2(((Control)answer.GetParent()).Position + answer.Position, answer.Size);
    }

    /// <summary>
    /// Follows the window: its first opening starts the band's clock, and its closing from its fullest shuts the band, with
    /// its sound.
    /// </summary>
    public override void Open(int centreY, int radius, int fullRadius)
    {
        if (_updates < 0 && radius > 0)
            _updates = 0;
        if (radius < _lastRadius && _closedAt < 0)
        {
            _session.Sounds.PlayMade(CloseChannel, _session.Content.LoadSound(_closeSound));
            _closedAt = _updates;
        }

        _lastRadius = radius;
        QueueRedraw();
    }

    /// <summary>One update of the band's own clock, once it has begun to open.</summary>
    public override void Step()
    {
        if (_updates < 0)
            return;
        _updates++;
        QueueRedraw();
    }

    /// <summary>Has the words drawn again, once: first, as the answer chosen changes, and as the display's size does.</summary>
    private void DrawWords() => (_drawn.RenderTargetUpdateMode, _lit.RenderTargetUpdateMode) = (SubViewport.UpdateMode.Once, SubViewport.UpdateMode.Once);

    /// <summary>
    /// What of the standard screen each line is revealed in, as it is typed: from where the line above's ends, or the band's
    /// top, to as low as its letters' ink can reach, so that its accents and the tails of its commas are revealed with its
    /// letters; a rule as it lies.
    /// </summary>
    internal List<Rect2> Revealed
    {
        get
        {
            var revealed = new List<Rect2>();
            float from = _top;
            for (int row = 0; row < Math.Min(_rows.Count, VisorBandGlass.MostRows); row++)
            {
                Rect2 line = _rows[row];
                float foot = Math.Max(line.End.Y + 1, _feet[row]);
                revealed.Add(line.Size.Y < 3 ? line : new Rect2(line.Position.X, from, line.Size.X, foot - from));
                from = line.Size.Y < 3 ? line.End.Y + 1 : foot;
            }

            return revealed;
        }
    }

    /// <summary>What of the standard screen the words are drawn in, off screen: the band, and what its glow reaches past it.</summary>
    private Rect2 Words => new(0, _top - Reach, GameSession.StandardScreen.X, _height + 2 * Reach);

    /// <inheritdoc/>
    public override void _Draw()
    {
        float? closing = _closedAt < 0 ? null : (_updates - _closedAt) / 60f;
        GlassState state = VisorBandGlass.At(_updates / 60f, closing, _rows, VisorOptics.Moves(_session.Settings));
        _band.Visible = _corners.Visible = _updates >= 0 && (state.Shown || state.Ghost > 0.01f || state.Dot > 0.01f);
        if (!_band.Visible)
            return;

        // The words are drawn at the display's own size, so that the glass reads them pixel for pixel.
        Viewport screen = GetViewport();
        Vector2 target = screen.GetTexture().GetSize();
        Transform2D toScreen = screen.GetFinalTransform() * GetGlobalTransformWithCanvas();
        Vector2 scale = toScreen.Scale;
        Rect2 words = Words;
        var size = (Vector2I)(words.Size * scale).Ceil();
        if (_drawn.Size != size || _drawn.RenderTargetUpdateMode == SubViewport.UpdateMode.Disabled)
        {
            (_drawn.Size, _lit.Size) = (size, size);
            _drawn.CanvasTransform = new Transform2D(0, scale, 0, -words.Position * scale);
            _lighting.SetShaderParameter("ring", new Vector2(0.0035f, 0.006f) * target / size);
            DrawWords();
        }

        Rect2 whole = ScreenLayer.WholeDisplayAround(this);
        (_band.Position, _band.Size) = (new Vector2(whole.Position.X, words.Position.Y - Reach), new Vector2(whole.Size.X, words.Size.Y + 2 * Reach));
        _corners.Show(state.Presence * state.There);

        Vector2 At(Vector2 point) => toScreen * point / target;
        Vector4 Span(Rect2 rect)
        {
            Vector2 from = At(rect.Position), to = At(rect.End);
            return new Vector4(from.X, from.Y, to.X, to.Y);
        }
        Vector2 pixel = At(Vector2.One) - At(Vector2.Zero);

        List<Rect2> revealed = Revealed;
        int count = revealed.Count;
        var rows = new Vector4[VisorBandGlass.MostRows];
        var typed = new float[VisorBandGlass.MostRows];
        for (int row = 0; row < count; row++)
            (rows[row], typed[row]) = (Span(revealed[row]), state.Typed[row]);

        float middle = _top + _height / 2f, half = _height / 2f + EdgeOut;
        foreach ((string name, Variant value) in new (string, Variant)[]
                 {
                     ("words_at", Span(new Rect2(words.Position, (Vector2)size / scale))), ("there", state.There), ("warm", _warm ? 1f : 0f),
                     ("open_y", state.Open), ("across", state.Across), ("gain", state.Gain), ("blur", state.Blur),
                     ("pull", state.Scale), ("picture", state.Picture), ("ghost", state.Ghost), ("dot_glow", state.Dot), ("shown", state.Shown ? 1f : 0f),
                     ("jolt", state.Jolt), ("breath", state.Breath), ("rim", state.Rim), ("roll", state.Roll), ("grain", state.Grain),
                     ("spark", state.Letters.Turn), ("spark_glow", state.Letters.Glow), ("spark_share", VisorBandGlass.SparkShare),
                     ("flare", state.Letters.Flare), ("flare_glow", state.Letters.FlareGlow), ("flare_fading", state.Letters.Fading), ("flare_share", VisorBandGlass.FlareShare),
                     ("pixel", pixel), ("centre_y", At(new Vector2(0, middle)).Y), ("half_height", half * pixel.Y),
                     ("picture_rect", _frame is { } frame ? Span(frame) : new Vector4(-1, -1, -1, -1)),
                     ("rows", rows), ("typed", typed), ("row_count", count),
                 })
            _look.SetShaderParameter(name, value);
    }

    /// <summary>The words in the visor's colours, with how much they glow at each place as the fourth of them: a ring of what is drawn about it.</summary>
    private const string LitCode = """
        shader_type canvas_item;
        render_mode unshaded, blend_disabled;
        uniform sampler2D drawn : filter_linear, repeat_disable;
        uniform vec2 ring;

        // The words' own colours turned to the visor's cyan: the amber title brightest, white words cyan, grey dim.
        vec3 cyan(vec3 c) {
            float l = max(c.r, max(c.g, c.b));
            if (c.r > c.g + 0.2) return vec3(0.68, 1.0, 0.97) * l;
            if (l < 0.86 && abs(c.r - c.b) < 0.12) return vec3(0.2, 0.64, 0.6) * l / 0.74;
            return vec3(0.37, 0.94, 0.88) * l;
        }

        void fragment() {
            vec4 m = texture(drawn, UV);
            float around = 0.0;
            for (int i = 0; i < 12; i++) {
                float a = float(i) * 0.5236;
                vec4 by = texture(drawn, UV + vec2(cos(a), sin(a)) * ring);
                around += max(by.r, max(by.g, by.b)) * by.a;
            }
            COLOR = vec4(cyan(m.rgb) * m.a, around / 12.0);
        }
        """;

    /// <summary>
    /// The band over the room: light added to it, and the room behind the band darkened. Positions are fractions of the screen;
    /// <c>pixel</c> is one of the standard screen's pixels.
    /// </summary>
    private const string BandCode = """
        shader_type canvas_item;
        render_mode unshaded, blend_premul_alpha;
        uniform sampler2D words : filter_linear, repeat_disable;
        uniform vec4 words_at;
        uniform float there = 1.0;
        uniform float warm;
        uniform float open_y;
        uniform float across;
        uniform float gain;
        uniform float blur;
        uniform float pull;
        uniform float picture;
        uniform float ghost;
        uniform float dot_glow;
        uniform float shown;
        uniform vec2 jolt;
        uniform float breath;
        uniform float rim;
        uniform float roll;
        uniform float grain;
        uniform float spark;
        uniform float spark_glow;
        uniform float spark_share;
        uniform float flare;
        uniform float flare_glow;
        uniform float flare_fading;
        uniform float flare_share;
        uniform vec2 pixel;
        uniform float centre_y;
        uniform float half_height;
        uniform vec4 picture_rect;
        uniform vec4 rows[16];
        uniform float typed[16];
        uniform int row_count;
        """ + VisorOptics.Shared + """
        // A number from nought to one for a place on the glass at a turn (a spark's or a flare's), alike each time asked.
        // Turns are wrapped so the sine stays small enough to scatter well however long the band is open.
        float pick(vec2 at, float turn) { return fract(sin(dot(at, vec2(12.9898, 78.233)) + mod(turn, 512.0) * 0.731) * 43758.5453); }

        vec4 light_at(vec2 at) {
            vec2 w = (at - words_at.xy) / (words_at.zw - words_at.xy);
            return w.x < 0.0 || w.y < 0.0 || w.x > 1.0 || w.y > 1.0 ? vec4(0.0) : textureLod(words, w, 0.0);
        }

        // The visor's effect on the words, weak enough to leave the shapes of their letters clear, the description's small ones too.
        const float FRINGE = 0.0009, GLOW = 0.45, GHOST = 0.1, ROWS = 0.15;

        void fragment() {
            vec2 s = SCREEN_UV;
            vec2 q = bend(s - jolt, 0.18);
            vec2 middle = vec2(0.5, centre_y);
            q = middle + (q - middle) / pull;
            float d = abs(q.y - centre_y);
            float inside = step(d, half_height * open_y) * step(abs(q.x - 0.5), across) * shown;
            vec2 cq = vec2(q.x, centre_y + (q.y - centre_y) / max(open_y, 0.02));

            vec4 here = light_at(cq);
            vec3 colour = here.rgb;
            if (blur > 0.0001) {
                for (int i = 0; i < 8; i++) {
                    float a = float(i) * 0.785;
                    colour += light_at(cq + vec2(cos(a), sin(a)) * blur * vec2(0.5625, 1.0)).rgb;
                }
                colour /= 9.0;
            } else {
                float fringe = FRINGE * (1.0 + 2.0 * abs(q.x - 0.5));
                colour = vec3(light_at(cq + vec2(fringe, 0.0)).r, here.g, light_at(cq - vec2(fringe, 0.0)).b);
            }

            // How much of this pixel's line is typed, the cursor at its end, and the picture's flash as it comes.
            float reveal = 0.0, cursor = 0.0, flash = 0.0;
            if (all(greaterThanEqual(cq, picture_rect.xy - pixel * 1.5)) && all(lessThanEqual(cq, picture_rect.zw + pixel * 1.5))) {
                reveal = step(0.001, picture);
                flash = (1.0 - picture) * reveal * 1.6;
            } else {
                for (int i = 0; i < row_count; i++) {
                    vec4 l = rows[i];
                    if (cq.y < l.y || cq.y > l.w) continue;
                    float p = typed[i];
                    if (l.w - l.y < 3.0 * pixel.y) {
                        float w = (l.z - l.x) * 0.5;
                        reveal = step(abs(cq.x - l.x - w), w * p) * step(0.001, p);
                    } else {
                        float edge = l.x - 4.0 * pixel.x + (l.z - l.x + 8.0 * pixel.x) * p;
                        reveal = step(cq.x, edge) * step(0.001, p);
                        cursor = step(edge - 3.0 * pixel.x, cq.x) * step(cq.x, edge) * step(p, 0.999) * step(0.001, p) * step(l.w - 7.0 * pixel.y, cq.y);
                    }
                }
            }

            // The background's lines drift down, twenty-eight rows each roll of the bar (four a second; even, so each roll ends
            // where the next begins), drawn soft so they slide rather than strobe.
            float row = 0.5 + 0.5 * sin((q.y / pixel.y - roll * 28.0) * 3.14159);
            vec3 band = vec3(0.016, 0.08, 0.085) * (1.0 + 0.7 * row) * (1.0 + 0.6 * breath) * inside;
            // Behind the words only: a faint bar rolling down the band and a fine grain, as a projector's light hums.
            float down = (q.y - centre_y + half_height) / (2.0 * half_height);
            float off = fract(down - roll + 0.5) - 0.5;
            band += vec3(0.03, 0.1, 0.1) * exp(-off * off / 0.03) * inside;
            vec2 speck = floor(q / pixel);
            band += vec3(0.01, 0.027, 0.027) * fract(sin(dot(speck, vec2(12.9898, 78.233)) + mod(grain, 512.0) * 7.13) * 43758.5453) * inside;
            float edge = abs(d - half_height * open_y);
            float running = rim < -0.5 ? 0.0 : smoothstep(0.16, 0.0, abs(q.x - rim));
            band += vec3(0.37, 0.94, 0.88) * smoothstep(0.0045 + blur, 0.0015, edge) * (1.0 - 30.0 * blur)
                * step(abs(q.x - 0.5), across) * step(0.01, open_y) * (0.65 + 0.5 * breath) * shown;
            band += vec3(0.68, 1.0, 0.97) * smoothstep(0.006, 0.0015, edge) * running * step(abs(q.x - 0.5), across) * 0.35 * shown;

            float lit = inside * reveal * gain * (1.0 - 25.0 * blur);
            // The letters' sparks: now and then a dot of a letter swells and fades, and a soft glow the size of a letter
            // wells up about one and dies away. Only light: nothing about the words moves.
            vec2 dot_at = floor(cq / pixel);
            float lively = 1.0;
            if (spark_glow > 0.0 && pick(dot_at, spark) < spark_share)
                lively += spark_glow;
            if (flare_glow + flare_fading > 0.0) {
                vec2 size = pixel * vec2(6.0, 8.0), cell = floor(cq / size);
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++) {
                        vec2 near = cell + vec2(float(dx), float(dy));
                        vec2 away = (cq - (near + 0.5) * size) / pixel;
                        float soft = exp(-dot(away, away) / 9.0);
                        if (pick(near, flare) < flare_share) lively += flare_glow * soft;
                        if (pick(near, flare - 1.0) < flare_share) lively += flare_fading * soft;
                    }
            }
            lit *= lively;
            vec3 text = colour * lit + colour * flash * inside + vec3(0.68, 1.0, 0.97) * cursor * inside * 0.85;
            text += vec3(0.37, 0.94, 0.88) * here.a * (0.3 + 0.7 * breath) * lit * GLOW;
            text += light_at(cq + vec2(0.006, 0.008)).rgb * lit * GHOST;
            text += light_at(q).rgb * vec3(0.4, 1.0, 0.72) * ghost * (1.0 - min(lit, 1.0));
            text *= 1.0 - ROWS + ROWS * sin(FRAGCOORD.y * 3.14159 / 1.6);

            vec3 light = band + text * 1.15;
            if (open_y > 0.0 && open_y < 1.0) {
                float line = smoothstep(0.0025, 0.0, abs(d - half_height * open_y)) * step(abs(q.x - 0.5), across);
                light += vec3(0.68, 1.0, 0.97) * line * (1.0 - open_y) * 1.5 * shown;
            }
            float r = length((q - middle) * vec2(1.0, 0.5625));
            light += vec3(0.68, 1.0, 0.97) * dot_glow * (smoothstep(0.006, 0.0, r) * 1.5 + smoothstep(0.05, 0.0, r) * 0.35);
            // A notice's glass is orange: the visor's light, not the room behind it, turned from cyan to amber.
            light = mix(light, vec3(light.g, light.g * 0.62, light.r * 0.2), warm);
            float seen = 1.0 - 0.7 * inside;
            COLOR = vec4(light, 1.0 - seen * seen) * there;
        }
        """;
}
