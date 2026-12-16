using Engine.Actors.Components;
using Engine.Core;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Kraid's eyes alight (the experiment of #3999). The pixels of his eyes in the picture his head shows now, as its
/// emission map holds them (his eyes' own colours and the white glints in them, which the extractor finds in each
/// picture of his head), are drawn again over his head, added on and unshaded with the world's dark undone, each in the
/// colour its eye shows now (<see cref="Kraid.EyesShown"/>): red as they rest, in every band of his health; rising to
/// yellow as they glow before he roars; white in the flash of a hit. Each is as bright as that colour's strongest
/// channel, squared, so an eye's darker ring glows dimmer than its middle; a glint white, as bright as the brightest eye.
/// A light in the brightest eye's colour falls about them, shaped as the eyes spread out and softened, and shows in the
/// room's air. While he dies, or his head shows a picture with no eyes, nothing glows. Presentation alone: nothing of
/// play reads it.
/// </summary>
public partial class KraidEyeGlow : Node2D
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName BrightestUniform = "brightest";
    private static readonly StringName EyesUniform = "eyes";
    private static readonly StringName NowUniform = "now";
    private static readonly StringName PicturedUniform = "pictured";
    private static readonly StringName StrengthUniform = "strength";

    /// <summary>How strongly his eyes glow on themselves, the world's dark undone.</summary>
    private const float Glow = 1.2f;

    /// <summary>How strongly their light falls about them at their brightest.</summary>
    private const float LightStrength = 2.2f;

    /// <summary>How far the eyes' softened shape is spread past its own size, for their light.</summary>
    private const float LightReach = 2;

    /// <summary>The most colours his eyes are pictured in.</summary>
    private const int MostEyes = 8;

    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform int eyes = 0;
        uniform vec3 pictured[8];
        uniform vec3 now[8];
        uniform float brightest;
        uniform float strength;
        void fragment() {
            vec4 seen = texture(TEXTURE, UV);
            if (seen.a <= 0.0) {
                discard;
            }
            // A glint is white, as bright as the brightest eye; an eye's pixel is the colour its eye shows now.
            vec3 shown = seen.rgb * brightest;
            for (int eye = 0; eye < eyes; eye++) {
                if (distance(seen.rgb, pictured[eye]) < 0.01) {
                    shown = now[eye];
                }
            }
            float strongest = max(shown.r, max(shown.g, shown.b));
            COLOR = vec4(shown * strongest * strongest * strength, 1.0);
        }
        """;

    /// <summary>The look, compiled once.</summary>
    private static readonly Shader Look = KeptShaders.Of(Code);

    private readonly ShaderMaterial _look = new() { Shader = Look };
    /// <summary>His eyes' light, one for each picture of them (<see cref="Engine.World.LightPerPicture"/>).</summary>
    private Engine.World.LightPerPicture? _lights;

    private Engine.World.LightPerPicture Lights => _lights ??= new Engine.World.LightPerPicture(this, MakeLight);

    /// <summary>
    /// A light of his eyes, off until shown: it lights what is about them, his own body and the room's rock, and does not
    /// show in the room's air: there it hung a red light over the dark before him, from nothing to be seen (the owner's,
    /// 2026-12-02).
    /// </summary>
    private static PointLight2D MakeLight() => new()
    {
        Name = "EyeLight", Enabled = false, ShadowEnabled = false, Height = 60, TextureScale = LightReach, RangeItemCullMask = Engine.World.BehindFront.Lit,
    };

    /// <summary>The emission map of the picture his head shows now; none while nothing glows.</summary>
    private Texture2D? _shown;

    /// <inheritdoc/>
    public override void _Ready()
    {
        Material = _look;
        LightMask = 0;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Kraid kraid = GetParent<Kraid>();
        ActorVisual head = kraid.GetNode<ActorVisual>("Head");
        IReadOnlyList<(Color Pictured, Color Now)> eyes = kraid.EyesShown;
        _shown = head.IsVisibleInTree() && eyes.Count > 0 && kraid.Room.Session.Light.Shows(Engine.World.Look.Lighting) ? head.ShownEmission : null;
        QueueRedraw();
        if (_shown is not { } map)
        {
            Lights.Off();
            return;
        }

        if (eyes.Count > MostEyes)
            throw new InvalidOperationException($"Kraid's eyes are pictured in {eyes.Count} colours; their glow takes {MostEyes} at most.");
        static float Strongest(Color colour) => Math.Max(colour.R, Math.Max(colour.G, colour.B));
        (Color Pictured, Color Now) brightestEye = eyes.MaxBy(eye => Strongest(eye.Now));
        float brightest = Strongest(brightestEye.Now);
        float shining = kraid.Room.Session.Light.Shining.R, given = kraid.Room.Session.Light.Given;
        _look.SetShaderParameter(EyesUniform, eyes.Count);
        _look.SetShaderParameter(PicturedUniform, eyes.Select(eye => new Vector3(eye.Pictured.R, eye.Pictured.G, eye.Pictured.B)).ToArray());
        _look.SetShaderParameter(NowUniform, eyes.Select(eye => new Vector3(eye.Now.R, eye.Now.G, eye.Now.B)).ToArray());
        _look.SetShaderParameter(BrightestUniform, brightest);
        _look.SetShaderParameter(StrengthUniform, Glow * shining * given);
        (ZIndex, ZAsRelative) = (head.ZIndex, head.ZAsRelative);

        PointLight2D light = Lights.Of(Engine.World.GlowLight.ShapeOf(map).Light);
        light.Color = brightest > 0 ? new Color(brightestEye.Now.R / brightest, brightestEye.Now.G / brightest, brightestEye.Now.B / brightest) : Colors.Black;
        light.Energy = LightStrength * brightest * brightest * given;
        light.Position = head.Position + head.ShownMiddle;
        light.Enabled = brightest > 0;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_shown is not { } map)
            return;
        ActorVisual head = GetParent<Kraid>().GetNode<ActorVisual>("Head");
        head.DrawOverPicture(this, map, head.Transform);
    }
}
