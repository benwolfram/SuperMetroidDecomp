using Engine.Core;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Where the Murder Beam's charged shot strikes (#4622, the owner's ask; its look is open to change): a small void
/// torn in space, the picture about it drawn in and turning and dark at its heart, a crimson rim crackling about it
/// and pulsing. A child of the shot's scene; presentation alone, nothing of play reads it.
/// </summary>
public partial class MurderBeamLook : Node2D
{
    /// <summary>How far the void and its rim reach from the shot's point, in pixels of the game.</summary>
    private const float Reach = 22f;

    private const string VoidCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform float reach = 1.0;
        uniform float seed;
        varying vec2 local;
        """ + EffectNoise.Code + """
        void vertex() {
            local = VERTEX;
        }
        void fragment() {
            vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
            vec2 q = local / reach;
            float r = length(q);
            if (r >= 1.0) {
                discard;
            }
            float angle = atan(q.y, q.x);
            float fall = (1.0 - r) * (1.0 - r);
            float turn = fall * 4.0 + TIME * 2.4;
            vec2 from = mat2(vec2(cos(turn), sin(turn)), vec2(-sin(turn), cos(turn))) * local * (1.0 + 1.2 * fall);
            vec3 colour = texture(screen, SCREEN_UV + (from - local) * per).rgb;
            float pulse = 0.5 + 0.5 * sin(TIME * 5.0 + seed);
            float n = noise(vec3(cos(angle) * 2.5, sin(angle) * 2.5, TIME * 1.7 + seed));
            float rim_at = 0.5 + 0.06 * pulse + 0.18 * (n - 0.5);
            float rim = exp(-pow((r - rim_at) / 0.08, 2.0));
            float heart = smoothstep(rim_at, 0.0, r);
            colour *= 1.0 - 0.92 * heart;
            colour += vec3(0.25, 0.0, 0.05) * heart * (0.5 + 0.5 * n);
            colour += vec3(1.0, 0.1, 0.16) * rim * (1.1 + 0.6 * pulse) + vec3(1.0, 0.65, 0.45) * pow(rim, 6.0) * 0.9;
            float edge = smoothstep(1.0, 0.7, r);
            COLOR = vec4(mix(texture(screen, SCREEN_UV).rgb, colour, edge), 1.0);
        }
        """;

    public override void _Ready()
    {
        AddChild(new BackBufferCopy
        {
            Name = "ReadScreen", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZAsRelative = false, ZIndex = RoomDepth.Overlay + 1,
        });
        var look = new ShaderMaterial { Shader = KeptShaders.Of(VoidCode) };
        look.SetShaderParameter("reach", Reach);
        look.SetShaderParameter("seed", (GlobalPosition.X * 0.37f + GlobalPosition.Y * 0.11f) % 100f);
        var area = new Node2D { Name = "Void", ZAsRelative = false, ZIndex = RoomDepth.Overlay + 1, Material = look };
        area.Draw += () => area.DrawRect(new Rect2(-Reach, -Reach, Reach * 2, Reach * 2), Colors.White);
        AddChild(area);
    }
}
