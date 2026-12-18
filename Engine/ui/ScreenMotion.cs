using Engine.Core;
using Godot;

namespace Engine.Ui;

/// <summary>
/// Drawn over the whole picture, over its darkness too, what moves the screen as a whole: the picture shown in coarse
/// blocks, as a screen opens out of them, or one picture held and slid away to a side as the picture beneath it slides
/// in from the other, everything below one line and above another staying put. It works from the picture as it is drawn beneath it, and
/// from the one it holds, and draws nothing of its own while neither is asked of it.
/// </summary>
public sealed partial class ScreenMotion : CanvasLayer
{
    /// <summary>The layer it is drawn on, over the screen's darkness (<see cref="ScreenDarkness.CoverLayer"/>).</summary>
    public const int MotionLayer = ScreenDarkness.CoverLayer + 1;

    private static readonly StringName ModeUniform = "mode";
    private static readonly StringName BlockUniform = "block";
    private static readonly StringName PixelUniform = "pixel";
    private static readonly StringName HeldUniform = "held";
    private static readonly StringName MovedUniform = "moved";
    private static readonly StringName LineUniform = "line";
    private static readonly StringName HeldBelowUniform = "held_below";
    private static readonly StringName TopUniform = "top";

    private const string Code = """
        shader_type canvas_item;
        uniform sampler2D screen : hint_screen_texture, filter_nearest;
        uniform sampler2D held : filter_nearest;
        uniform int mode = 0;
        uniform float block = 1.0;
        uniform vec2 pixel = vec2(0.00390625, 0.004464286);
        uniform float moved = 0.0;
        uniform float line = 1.0;
        uniform bool held_below = true;
        uniform float top = 0.0;
        void fragment() {
            vec2 uv = SCREEN_UV;
            if (uv.y < top) {
                COLOR = texture(screen, uv);
            } else if (mode == 1) {
                // The blocks are laid from the line kept still down, and none takes its colour from above it.
                vec2 cell = pixel * block;
                vec2 from = vec2(0.0, top);
                vec2 middle = (floor((uv - from) / cell) + 0.5) * cell + from;
                middle = clamp(middle, from + pixel * 0.5, vec2(1.0) - pixel * 0.5);
                COLOR = texture(screen, middle);
            } else if (uv.y >= line) {
                COLOR = held_below ? texture(held, uv) : texture(screen, uv);
            } else {
                float from = uv.x + moved;
                float to = uv.x + moved - sign(moved);
                if (from >= 0.0 && from < 1.0)
                    COLOR = texture(held, vec2(from, uv.y));
                else if (to >= 0.0 && to < 1.0)
                    COLOR = texture(screen, vec2(to, uv.y));
                else
                    COLOR = vec4(0.0, 0.0, 0.0, 1.0);
            }
        }
        """;

    private readonly ColorRect _cover;
    private readonly ShaderMaterial _look;

    /// <summary>
    /// The picture held: the picture all is drawn in, copied on the graphics card by being drawn once into this one, which
    /// Godot draws before the picture it lies in, and so from that picture as it was last drawn.
    /// </summary>
    private readonly SubViewport _held;
    private readonly TextureRect _copied;
    private bool _holds;
    private int _block = 1;
    private float _blockTop;
    private int _slideUpdates;
    private double _slid;
    private int _way;

    /// <summary>Nothing moving, ready to be asked.</summary>
    public ScreenMotion()
    {
        Name = "ScreenMotion";
        Layer = MotionLayer;
        _look = new ShaderMaterial { Shader = KeptShaders.Of(Code) };
        _cover = new ColorRect { Name = "Motion", MouseFilter = Control.MouseFilterEnum.Ignore, Material = _look, Visible = false };
        _cover.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(_cover);
        _held = new SubViewport { Name = "Held", Disable3D = true, GuiDisableInput = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled };
        _copied = new TextureRect { Name = "Copied", ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        _held.AddChild(_copied);
        AddChild(_held);
    }

    /// <summary>Whether a picture is held, or sliding away.</summary>
    public bool Slides => _holds;

    /// <summary>
    /// Shows the picture in blocks <paramref name="block"/> pixels of the game each way, each the colour of its middle;
    /// at 1 it is shown as it is. What is above <paramref name="top"/>, in the game's pixels from the top of the picture,
    /// is shown as it is. A picture held is shown as it is held, whatever is asked.
    /// </summary>
    public void Mosaic(int block, float top = 0)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(block, 1);
        (_block, _blockTop) = (block, top);
        if (Slides)
            return;
        _look.SetShaderParameter(ModeUniform, 1);
        _look.SetShaderParameter(BlockUniform, (float)block);
        _look.SetShaderParameter(TopUniform, top / GetViewport().GetVisibleRect().Size.Y);
        _look.SetShaderParameter(PixelUniform, PixelOfScreen());
        _cover.Visible = block > 1;
    }

    /// <summary>
    /// Holds the picture as last drawn, shown as it is over whatever comes beneath until it slides away, with everything
    /// from <paramref name="line"/> (in the game's pixels from the top of the picture) down. What is above <paramref name="top"/> is not held: it is
    /// shown as it is drawn beneath, for what stays the same on both pictures, such as the strip across the top of play.
    /// </summary>
    public void Hold(float line, float top = 0)
    {
        Viewport picture = GetViewport();
        _held.Size = GamePicture.PixelsAround(_cover);
        (_copied.Texture, _copied.Size) = (picture.GetTexture(), _held.Size);
        _held.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        _holds = true;
        (_slideUpdates, _slid, _way) = (0, 0, 1);
        _look.SetShaderParameter(ModeUniform, 2);
        _look.SetShaderParameter(HeldUniform, _held.GetTexture());
        float height = picture.GetVisibleRect().Size.Y;
        _look.SetShaderParameter(LineUniform, line / height);
        _look.SetShaderParameter(TopUniform, top / height);
        ShowSlid();
        _cover.Visible = true;
    }

    /// <summary>
    /// Slides the picture held away over <paramref name="updates"/> updates, to the left where <paramref name="forward"/>
    /// and to the right where not, the picture beneath following it in; below the line the held picture gives way to the
    /// one beneath halfway.
    /// </summary>
    public void Slide(bool forward, int updates)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(updates);
        if (!Slides)
            return;
        (_slideUpdates, _slid, _way) = (updates, 0, forward ? 1 : -1);
        ShowSlid();
    }

    /// <summary>
    /// Moves a slide on by the time drawn since the last picture, at the game's sixty updates a second, so that the
    /// picture slides away while another mode has control too, and lets the picture held go at its end.
    /// </summary>
    public override void _Process(double delta)
    {
        if (!Slides || _slideUpdates == 0)
            return;
        _slid += delta * 60;
        if (_slid < _slideUpdates)
        {
            ShowSlid();
            return;
        }

        _holds = false;
        Mosaic(_block, _blockTop);
    }

    /// <summary>Shows the held picture as far slid as the slide has got: easing out, in whole pixels of the game.</summary>
    private void ShowSlid()
    {
        float done = _slideUpdates == 0 ? 0 : (float)(_slid / _slideUpdates);
        float eased = 1 - MathF.Pow(1 - done, 3);
        float pixel = PixelOfScreen().X;
        float moved = MathF.Round(eased / pixel) * pixel;
        _look.SetShaderParameter(MovedUniform, _way * moved);
        _look.SetShaderParameter(HeldBelowUniform, done < 0.5f);
    }

    /// <summary>How much of the picture, across and down, one of the game's pixels is.</summary>
    private Vector2 PixelOfScreen() => Vector2.One / GetViewport().GetVisibleRect().Size;
}
