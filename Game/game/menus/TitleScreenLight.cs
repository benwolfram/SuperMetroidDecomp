using Engine.Content;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game.Menus;

/// <summary>
/// A green screen of the title's lab giving off light (#4537): the light in the screen's own colour, from its middle,
/// falling on the lab about it and fading out <see cref="Reach"/> points away, that flickers a little, now and then
/// dipping. It is the floor's picture drawn again over it, its colour that of the light falling on it, added on: the
/// light a lamp throws onto what it falls on; the screen itself, which gives the light out, takes none. A light of the renderer's own lights nothing in the title's layer. It is
/// placed on the title's floor and turns with it. Not the cartridge's, whose title throws no light. Presentation alone.
/// </summary>
/// <remarks>
/// Its data, one of the title's "screens", gives where the screen lies ("x", "y", "width", "height", in the floor's own
/// points) and its "colour".
/// </remarks>
public partial class TitleScreenLight : Node2D
{
    /// <summary>
    /// Its look's uniforms, each named once: a name given as text is made a new name each time it is set, an object the
    /// collector must finalize.
    /// </summary>
    private static readonly StringName MiddleUniform = "middle";
    private static readonly StringName ScreenUniform = "screen";
    private static readonly StringName ReachUniform = "reach";
    private static readonly StringName ColourUniform = "colour";
    private static readonly StringName EnergyUniform = "energy";

    private const string Code = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform vec2 middle;
        // The screen itself, its corner and size in the floor's points: it gives the light out and takes none of it.
        uniform vec4 screen;
        uniform float reach;
        uniform vec4 colour : source_color;
        uniform float energy;
        // Where on the floor the pixel lies, in the floor's own points.
        varying vec2 at;

        void vertex() {
            at = VERTEX;
        }

        void fragment() {
            bool itself = all(greaterThanEqual(at, screen.xy)) && all(lessThan(at, screen.xy + screen.zw));
            float near = itself ? 0.0 : 1.0 - clamp(distance(at, middle) / reach, 0.0, 1.0);
            vec4 seen = texture(TEXTURE, UV);
            COLOR = vec4(seen.rgb * colour.rgb * energy * near * near, seen.a);
        }
        """;

    /// <summary>How strong its light is, flickering at its brightest.</summary>
    private const float FullEnergy = 2.2f;

    /// <summary>How far its light reaches from the screen's middle, in the floor's points.</summary>
    private const int Reach = 80;

    /// <summary>How much of its light a flicker takes away at most, and a dip.</summary>
    private const float FlickerDepth = 0.15f, DipDepth = 0.45f;

    /// <summary>How many updates each flicker's look lasts, the fewest and the most; a dip comes about one in this many.</summary>
    private const int ShortestHold = 2, LongestHold = 7, DipsOneIn = 30;

    /// <summary>The floor it lights and its picture.</summary>
    private TurningFloor? _floor;
    private Texture2D? _picture;

    private ShaderMaterial? _look;

    /// <summary>The flicker's own count, from which each look is drawn: the same flicker every time the title shows.</summary>
    private uint _drawn;

    /// <summary>How many more updates its look holds.</summary>
    private int _hold;

    /// <summary>How much of its light the flicker takes away in the look held now.</summary>
    private float _depth;

    /// <summary>
    /// The light the screen <paramref name="screen"/>, one of the title's "screens", throws on <paramref name="floor"/>,
    /// whose picture is loaded from <paramref name="content"/>; <paramref name="index"/> is its place among the screens,
    /// which names it and sets its flicker apart from the others'.
    /// </summary>
    public static TitleScreenLight Of(TitleScreenData screen, int index, TurningFloor floor, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(floor);
        ArgumentNullException.ThrowIfNull(content);
        var middle = new Vector2(screen.X + screen.Width / 2f, screen.Y + screen.Height / 2f);
        var look = new ShaderMaterial { Shader = KeptShaders.Of(Code) };
        look.SetShaderParameter(MiddleUniform, middle);
        look.SetShaderParameter(ScreenUniform, new Vector4(screen.X, screen.Y, screen.Width, screen.Height));
        look.SetShaderParameter(ReachUniform, (float)Reach);
        look.SetShaderParameter(ColourUniform, Engine.Ui.ColourChange.ReadColour(screen.Colour));
        look.SetShaderParameter(EnergyUniform, FullEnergy);
        return new TitleScreenLight
        {
            Name = $"ScreenLight{index}",
            _floor = floor,
            _picture = content.LoadTexture(floor.Picture),
            _look = look,
            Material = look,
            LightMask = 0,
            _drawn = (uint)index * 7919u,
        };
    }

    /// <inheritdoc/>
    public override void _Draw() =>
        (_floor ?? throw new InvalidOperationException($"The screen light \"{Name}\" lights no floor."))
            .DrawLaid(this, _picture ?? throw new InvalidOperationException($"The screen light \"{Name}\" has no picture of its floor."));

    /// <summary>
    /// One update of its flicker: once its look has held, a new one, mostly a little dimmer than full, at times a dip;
    /// given off at <paramref name="given"/> of its strength, the share every light is given (<see
    /// cref="Engine.World.WorldLight.Given"/>, #4673).
    /// </summary>
    public void Step(float given)
    {
        if (--_hold <= 0)
        {
            uint dipDraw = Next(), depthDraw = Next(), holdDraw = Next();
            _depth = dipDraw % DipsOneIn == 0 ? DipDepth : FlickerDepth * (depthDraw % 1000) / 1000f;
            _hold = ShortestHold + (int)(holdDraw % (LongestHold - ShortestHold + 1));
        }

        (_look ?? throw new InvalidOperationException($"The screen light \"{Name}\" has no look.")).SetShaderParameter(EnergyUniform, FullEnergy * (1 - _depth) * given);
    }

    /// <summary>The share of its light its flicker gives in the look held now: one at its brightest.</summary>
    public float Flicker => 1 - _depth;

    /// <summary>The flicker's next number: its count, stirred.</summary>
    private uint Next()
    {
        uint stirred = ++_drawn * 2654435761u;
        stirred ^= stirred >> 15;
        stirred *= 2246822519u;
        return stirred ^ (stirred >> 13);
    }
}
