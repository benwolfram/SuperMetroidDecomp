using Engine.Core;
using Engine.Shared;
using Godot;

namespace Engine.Ui;

/// <summary>
/// The look of a glow that shines red as it is shown (the experiment of #3999): a picture drawn again over itself, added
/// on and unshaded so that the world's dark does not reach it, each pixel a colour effect changes now in the colour it
/// is changed to, as strongly as that is red, and nothing else of the picture. A flash that turns a room's greys red
/// shines red in the flash, more strongly as it reddens, and not at all between flashes; what is pictured red and not
/// changed does not shine by it (#4284). A change of colour is made wherever its colour is drawn: what is drawn with it
/// carries no map of regions.
/// </summary>
public static class RedAsShown
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName SwapCountUniform = "swap_count";
    private static readonly StringName SwapFromUniform = "swap_from";
    private static readonly StringName SwapToUniform = "swap_to";

    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform int swap_count = 0;
        uniform vec3 swap_from[64];
        uniform vec3 swap_to[64];
        // The strength it is drawn at, its modulation: taken before the picture's colour is multiplied in, which in a
        // fragment is already in COLOR, and took the glow down to a sliver of its colour (#4283).
        varying vec4 tint;
        void vertex() {
            tint = COLOR;
        }
        void fragment() {
            vec4 shown = texture(TEXTURE, UV);
            bool changed = false;
            for (int i = 0; i < 64; i++) {
                if (i >= swap_count) {
                    break;
                }
                vec3 apart = abs(shown.rgb - swap_from[i]);
                if (max(apart.r, max(apart.g, apart.b)) < 0.002) {
                    shown.rgb = swap_to[i];
                    changed = true;
                    break;
                }
            }
            // As red as it is: none for a grey, all for a red with half as much of green or blue, or less.
            float red = changed && shown.r > 0.0 ? clamp(2.0 * (shown.r - max(shown.g, shown.b)) / shown.r, 0.0, 1.0) : 0.0;
            COLOR = vec4(shown.rgb * red * tint.rgb, shown.a);
        }
        """;

    /// <summary>
    /// How strongly a glow red as shown is added over its picture so that a pixel in a flash shows in the colour the
    /// flash gives it, as plainly as the cartridge shows it, whatever the world's dark (#4283): what the dark takes of
    /// it, given back. The picture keeps what light is left of its colour; the glow, unshaded, is not darkened, and
    /// adds the rest. Nothing while the dark is not drawn, when the picture shows plainly.
    /// </summary>
    public static Color Plain(World.WorldLight light)
    {
        ArgumentNullException.ThrowIfNull(light);
        float given = 1 - 1 / light.Shining.R;
        return new Color(given, given, given);
    }

    /// <summary>A material that draws in the look, showing no colour changed until it is shown some.</summary>
    public static ShaderMaterial Made() => new() { Shader = KeptShaders.Of(Code) };

    /// <summary>Shows on <paramref name="look"/> the colours an effect shows now, in place of those it showed.</summary>
    /// <exception cref="InvalidOperationException">More colours are changed than the look can show at once.</exception>
    public static void Show(ShaderMaterial look, IReadOnlyList<ColourSwap> swaps)
    {
        ArgumentNullException.ThrowIfNull(look);
        ArgumentNullException.ThrowIfNull(swaps);
        if (swaps.Count > Recolouring.MostSwaps)
            throw new InvalidOperationException($"A glow red as shown shows at most {Recolouring.MostSwaps} changed colours at once, and is shown {swaps.Count}.");
        var from = new Vector3[Recolouring.MostSwaps];
        var to = new Vector3[Recolouring.MostSwaps];
        for (int i = 0; i < swaps.Count; i++)
        {
            from[i] = new Vector3(swaps[i].From.R, swaps[i].From.G, swaps[i].From.B);
            to[i] = new Vector3(swaps[i].To.R, swaps[i].To.G, swaps[i].To.B);
        }

        look.SetShaderParameter(SwapCountUniform, swaps.Count);
        look.SetShaderParameter(SwapFromUniform, from);
        look.SetShaderParameter(SwapToUniform, to);
    }
}
