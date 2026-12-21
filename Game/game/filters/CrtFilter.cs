using Engine.Core;
using Godot;

namespace Game.Filters;

/// <summary>
/// The game's picture as a television's tube of old shows it (#4546): each of the game's lines a beam of light across
/// the window's pixels, brightest along its middle and wider where it is brighter, the dark between lines; the beam
/// soft from one of the game's pixels to the next across; the tube's red, green and blue stripes; a faint glow about
/// what is bright; and the glass bowed a little, its corners darker. Drawn at the window's own pixels. What is
/// reflected on its glass (<see cref="GlassReflection"/>, #4679) is laid over all of that, flat at its place, its light
/// added as a reflection's is: Samus over the terminal she types at in the opening.
/// </summary>
public sealed partial class CrtFilter : PictureFilter
{
    /// <summary>The names of the uniforms the picture, its size in the game's pixels and its scale are given by.</summary>
    private const string PictureUniform = "picture", PixelsUniform = "pixels", ScaleUniform = "scale";

    /// <summary>The names of the uniforms what is reflected on the glass is given by: its picture, where it lies and how strongly.</summary>
    private const string ReflectionUniform = "reflection", ReflectionAtUniform = "reflection_at", ReflectionStrengthUniform = "reflection_strength";

    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded, blend_disabled;

        uniform sampler2D picture : filter_nearest, repeat_disable;
        // The picture's size in the game's pixels, and how many of the window's each of them takes across.
        uniform vec2 pixels;
        uniform float scale;

        // What is reflected on the glass: its picture, its left, top, width and height in the game's pixels, and how
        // much of its light it adds.
        uniform sampler2D reflection : filter_nearest, repeat_disable;
        uniform vec4 reflection_at;
        uniform float reflection_strength = 0.0;

        // How far the glass bows, how wide a dark line's beam is at its dimmest and at its brightest, in the game's
        // lines, how strong the tube's stripes and the glow are, and how much brighter it is shown to make up the dark
        // between the lines and stripes.
        const float BOW = 0.045;
        const float BEAM_DIM = 0.24;
        const float BEAM_BRIGHT = 0.42;
        const float STRIPES = 0.22;
        const float GLOW = 0.14;
        const float LIFT = 1.55;

        // A pixel of the picture, as light: its colour squared. It is read from one window pixel within it, the middle
        // one or the one after the middle: the middle of a pixel an even scale across lies between two window pixels,
        // and which of them a GPU reads there is chance, which loses a line of words that is not on the grid (#5221).
        vec3 lightAt(vec2 at) {
            if (at.x < 0.0 || at.y < 0.0 || at.x >= pixels.x || at.y >= pixels.y)
                return vec3(0.0);
            vec3 colour = texture(picture, (floor(at) * scale + floor(scale / 2.0) + 0.5) / (pixels * scale)).rgb;
            return colour * colour;
        }

        // One of the game's lines at a place across it, the beam soft from one pixel to the next.
        vec3 lineAt(float line, float across) {
            float from = across - 0.5;
            float left = floor(from);
            float part = smoothstep(0.0, 1.0, smoothstep(0.0, 1.0, from - left));
            return mix(lightAt(vec2(left, line)), lightAt(vec2(left + 1.0, line)), part);
        }

        // How much of a line's beam lies a distance from its middle, in lines; a brighter beam spreads wider.
        vec3 beam(float distance, vec3 light) {
            vec3 width = mix(vec3(BEAM_DIM), vec3(BEAM_BRIGHT), sqrt(light));
            return exp(-(distance * distance) / (2.0 * width * width));
        }

        // What the glass reflects at a pixel of the window, flat over the tube, as light to add.
        vec3 reflected(vec2 shown) {
            vec2 within = shown - reflection_at.xy;
            if (reflection_strength <= 0.0 || within.x < 0.0 || within.y < 0.0 || within.x >= reflection_at.z || within.y >= reflection_at.w)
                return vec3(0.0);
            vec4 colour = texture(reflection, (floor(within) + 0.5) / reflection_at.zw);
            return colour.rgb * colour.a * reflection_strength;
        }

        void fragment() {
            vec2 centred = UV * 2.0 - 1.0;
            centred *= 1.0 + BOW * centred.yx * centred.yx;
            vec2 at = (centred * 0.5 + 0.5) * pixels;
            vec3 glass = reflected(UV * pixels);
            if (abs(centred.x) > 1.0 || abs(centred.y) > 1.0) {
                COLOR = vec4(min(glass, vec3(1.0)), 1.0);
            } else {
                float line = floor(at.y - 0.5);
                float down = at.y - 0.5 - line;
                vec3 above = lineAt(line, at.x), below = lineAt(line + 1.0, at.x);
                vec3 light = above * beam(down, above) + below * beam(1.0 - down, below);

                // The glow: what is bright about here, spread over a few of the game's pixels.
                vec3 glow = vec3(0.0);
                for (int step = -2; step <= 2; step++) {
                    float far = float(step);
                    float weight = exp(-far * far / 2.0);
                    glow += (lightAt(at + vec2(far, 0.0)) + lightAt(at + vec2(0.0, far))) * weight;
                }
                light += glow * (GLOW / 5.0);

                // The tube's stripes, one of the window's pixels each, where a game's pixel is wide enough to hold them.
                float stripe = mod(floor(FRAGCOORD.x), 3.0);
                vec3 stripes = vec3(stripe == 0.0 ? 1.0 : 0.0, stripe == 1.0 ? 1.0 : 0.0, stripe == 2.0 ? 1.0 : 0.0);
                float strength = STRIPES * clamp((scale - 1.0) / 2.0, 0.0, 1.0);
                light *= vec3(1.0 - strength) + stripes * (2.0 * strength);

                // The corners darker, as the glass curves away.
                vec2 edge = smoothstep(vec2(1.0), vec2(0.86), abs(centred));
                light *= LIFT * edge.x * edge.y;
                COLOR = vec4(min(sqrt(light) + glass, vec3(1.0)), 1.0);
            }
        }
        """;

    private static readonly Shader Look = KeptShaders.Of(Code);

    /// <summary>The tube's look as it is shown, once it is; and what is reflected on its glass.</summary>
    private ShaderMaterial? _material;
    private GlassReflection? _reflection;

    /// <summary>Has the glass reflect <paramref name="reflection"/> from now on; null for nothing.</summary>
    public void Reflect(GlassReflection? reflection)
    {
        _reflection = reflection;
        if (_material is not null)
            ShowReflection(_material);
    }

    private void ShowReflection(ShaderMaterial material)
    {
        if (_reflection is not { } reflection)
        {
            material.SetShaderParameter(ReflectionStrengthUniform, 0f);
            return;
        }

        material.SetShaderParameter(ReflectionUniform, reflection.Picture);
        Rect2 at = reflection.At;
        material.SetShaderParameter(ReflectionAtUniform, new Vector4(at.Position.X, at.Position.Y, at.Size.X, at.Size.Y));
        material.SetShaderParameter(ReflectionStrengthUniform, reflection.Strength);
    }

    /// <inheritdoc/>
    public override void Show(Texture2D picture, Vector2I size, int scale)
    {
        ArgumentNullException.ThrowIfNull(picture);
        foreach (Node child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }

        var material = new ShaderMaterial { Shader = Look };
        material.SetShaderParameter(PictureUniform, picture);
        material.SetShaderParameter(PixelsUniform, (Vector2)size);
        material.SetShaderParameter(ScaleUniform, (float)scale);
        ShowReflection(material);
        _material = material;
        AddChild(new ColorRect { Name = "Shown", Size = size, MouseFilter = Control.MouseFilterEnum.Ignore, Material = material });
    }
}
