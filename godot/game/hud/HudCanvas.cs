using Engine.Core;
using Godot;

namespace Game;

/// <summary>What the HUD draws on: it shows the pictures and rectangles it is given (<see cref="HudDrawing"/>), and nothing else.</summary>
public partial class HudCanvas : Node2D
{
    private HudDrawing _drawing = new();
    private HudGlow? _glow;

    /// <summary>Shows <paramref name="drawing"/> in place of what it showed, and behind it the glow of what brings its own.</summary>
    public void Show(HudDrawing drawing)
    {
        ArgumentNullException.ThrowIfNull(drawing);
        _drawing = drawing;
        if (_glow is null)
        {
            _glow = new HudGlow { Name = "Glow", ShowBehindParent = true };
            AddChild(_glow);
        }

        _glow.Show(drawing);
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach (HudDrawing.Drawn drawn in _drawing.All.Where(drawn => drawn.Edged))
            DrawEdge(drawn);
        foreach (HudDrawing.Drawn drawn in _drawing.All)
        {
            if (drawn.Picture is not { } picture)
                DrawRect(drawn.Area, drawn.Colour);
            else if (drawn.Edged)
                DrawTextureRectRegion(picture, drawn.Area.Grow(-drawn.Scale), new Rect2(Vector2.One, picture.GetSize() - 2 * Vector2.One), drawn.Colour);
            else
                DrawTextureRect(picture, drawn.Area, tile: false, drawn.Colour);
        }
    }

    /// <summary>
    /// The glow behind what the HUD draws that brings its own (<see cref="HudDrawing.Glows"/>, #5157), as light added to what
    /// lies under it: a picture's glow map for the size it is drawn at, in the picture's tint, reaching past it; and about a
    /// rectangle the same light as four copies of it lying aslant, the map's way, would give.
    /// </summary>
    private sealed partial class HudGlow : Node2D
    {
        /// <summary>How far a glow reaches past what it is about, in the HUD's pixels, as the glow maps are made; and the light of a rectangle's each copy.</summary>
        private const int Reach = 2;

        /// <summary>How bright the glow is at most, which a glow map holds its light as a share of; and how much of it shows.</summary>
        private const float Most = 0.6f, Strength = 0.252f;

        private const string Code = """
            shader_type canvas_item;
            render_mode blend_premul_alpha, unshaded;
            varying vec4 tint;
            void vertex() { tint = COLOR; }
            void fragment() { COLOR = vec4(texture(TEXTURE, UV).rgb * tint.rgb * STRENGTH, 0.0); }
            """;

        private HudDrawing _drawing = new();

        public HudGlow() => Material = new ShaderMaterial
        {
            Shader = KeptShaders.Of(Code.Replace("STRENGTH", Strength.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)),
        };

        public void Show(HudDrawing drawing)
        {
            _drawing = drawing;
            QueueRedraw();
        }

        public override void _Draw()
        {
            foreach (HudDrawing.Drawn drawn in _drawing.All.Where(drawn => drawn.Glows))
            {
                if (drawn.Picture is null)
                {
                    foreach (Vector2I aslant in new Vector2I[] { new(-Reach, -Reach), new(Reach, -Reach), new(-Reach, Reach), new(Reach, Reach) })
                        DrawRect(new Rect2(drawn.Area.Position + aslant, drawn.Area.Size), drawn.Colour * new Color(0.25f, 0.25f, 0.25f));
                }
                else if (drawn.Glow is { } glow)
                {
                    DrawTextureRect(glow, new Rect2(drawn.Area.Position - new Vector2I(Reach, Reach), glow.GetSize()), tile: false, drawn.Colour * new Color(Most, Most, Most));
                }
            }
        }
    }

    /// <summary>The edge of one thing: the outermost pixel of a picture's each side, or the edge's colour about a rectangle.</summary>
    private void DrawEdge(HudDrawing.Drawn drawn)
    {
        if (drawn.Picture is not { } picture)
        {
            Rect2 about = drawn.Area.Grow(drawn.Scale);
            Rect2 within = drawn.Area;
            DrawRect(new Rect2(about.Position, about.Size.X, drawn.Scale), _drawing.Edge);
            DrawRect(new Rect2(about.Position.X, within.End.Y, about.Size.X, drawn.Scale), _drawing.Edge);
            DrawRect(new Rect2(about.Position.X, within.Position.Y, drawn.Scale, within.Size.Y), _drawing.Edge);
            DrawRect(new Rect2(within.End.X, within.Position.Y, drawn.Scale, within.Size.Y), _drawing.Edge);
            return;
        }

        Vector2 size = picture.GetSize();
        foreach (Rect2 side in new Rect2[] { new(0, 0, size.X, 1), new(0, size.Y - 1, size.X, 1), new(0, 1, 1, size.Y - 2), new(size.X - 1, 1, 1, size.Y - 2) })
            DrawTextureRectRegion(picture, new Rect2(drawn.Area.Position + side.Position * drawn.Scale, side.Size * drawn.Scale), side);
    }
}
