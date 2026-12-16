using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The shimmer of the air in a hot room (the experiment of #3999, in place of the cartridge's swaying of what lies
/// behind the room), in two layers. Everything the room has drawn is seen through rising, wavering heat: it reads back
/// what is already on the screen and draws it again a little bent, the bending drifting upward and stronger toward the
/// display's bottom; what is laid over play (the HUD) is not bent. Behind the room, what lies behind it (its backdrop)
/// wavers again, tighter and quicker, as the far air does through more of the heat, before the room's tiles are drawn
/// over it. Each reads the screen as it stands at its own depth, the screen read again for the nearer layer.
/// Presentation alone: nothing of play reads it.
/// </summary>
public partial class HeatShimmer : BackdropWaveEffect
{
    private const string Near = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear_mipmap;
        uniform float strength = 0.0032;
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
        }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        void fragment() {
            vec2 p = SCREEN_UV * vec2(22.0, 12.0);
            vec2 rising = vec2(0.0, TIME * 1.6);
            float a = noise(p + rising) - 0.5;
            float b = noise(p * 1.9 + rising * 1.4 + vec2(3.7, 1.3)) - 0.5;
            vec2 bend = vec2(a + b * 0.6, (a - b) * 0.35) * strength * mix(0.45, 1.25, SCREEN_UV.y);
            COLOR = texture(screen, SCREEN_UV + bend);
        }
        """;

    // The far layer: the same rising heat, its ripples some three times as close together and quicker, bending less.
    private const string Far = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear_mipmap;
        uniform float strength = 0.0022;
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
        }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        void fragment() {
            vec2 p = SCREEN_UV * vec2(68.0, 38.0);
            vec2 rising = vec2(0.0, TIME * 3.4);
            float a = noise(p + rising) - 0.5;
            float b = noise(p * 2.3 + rising * 1.7 + vec2(5.1, 2.9)) - 0.5;
            vec2 bend = vec2(a + b * 0.7, (a - b) * 0.4) * strength;
            COLOR = texture(screen, SCREEN_UV + bend);
        }
        """;

    private Room? _room;
    private Layer? _near, _far;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        // The cartridge's swaying of what lies behind the room, which shows with the shimmer switched off.
        base.OnSetup(room);
        _room = room;
        // The near layer over all the room has drawn, the screen read afresh for it: the far layer read it first,
        // when only what lies behind the room was drawn.
        AddChild(new BackBufferCopy { Name = "ReadAgain", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZIndex = RoomDepth.Fog - 2, ZAsRelative = false });
        _near = new Layer(this, "Near", Near, RoomDepth.Fog - 2);
        // Just in front of what lies behind the room, behind its tiles.
        _far = new Layer(this, "Far", Far, RoomDepth.Backdrop + 1);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        _near?.QueueRedraw();
        _far?.QueueRedraw();
    }

    /// <summary>Whether the shimmer shows now, in place of the cartridge's swaying of what lies behind the room.</summary>
    private bool Shimmers => _room?.Session.Light.Shows(Look.InDepth) == true;

    /// <summary>What lies behind the room sways as the cartridge's does while the shimmer is switched off; not while it shows.</summary>
    internal override Engine.Ui.RowWave? WaveOver(Room room, int viewTop, int backdropTop) => Shimmers ? null : base.WaveOver(room, viewTop, backdropTop);

    /// <summary>The part of the room the display shows, where a layer is drawn; none while the effect is not on.</summary>
    private Rect2? Shown()
    {
        if (_room is not { } room || !IsActive || !Shimmers)
            return null;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        return new Rect2(shown.Left - Position.X, shown.Top - Position.Y, shown.Width, shown.Height);
    }

    /// <summary>One layer of the shimmer: the part of the room on the display, drawn again through its own bending, at its own depth.</summary>
    private sealed partial class Layer : Node2D
    {
        private readonly HeatShimmer _of;

        public Layer(HeatShimmer of, string name, string code, int depth)
        {
            _of = of;
            Name = name;
            Material = new ShaderMaterial { Shader = KeptShaders.Of(code) };
            ZIndex = depth;
            ZAsRelative = false;
            of.AddChild(this);
        }

        public override void _Draw()
        {
            if (_of.Shown() is { } shown)
                DrawRect(shown, Colors.White);
        }
    }
}
