using Godot;

namespace Game.Effects;

/// <summary>
/// What the experiment's 3D effects (#3999) share to look organic rather than sterile, as the owner found the Fune's
/// fireball (<see cref="SpitInDepth"/>) does: a smooth 3D value noise for shaders, and the shaping a surface takes from
/// it, an outline that is not a mesh's clean edge but pushed in and out by noise that moves with time, so a form is
/// amorphous and alive.
/// </summary>
public static class EffectNoise
{
    /// <summary>
    /// The chance of looks: what one blast's grain differs from another's by, which every look that has any draws from or is
    /// seeded by. It begins the same each time the game starts, where Godot's own begins by the clock, so that the same
    /// play is drawn the same every time and two recordings of it can be held against each other.
    /// </summary>
    public static RandomNumberGenerator Chance { get; } = new() { Seed = 1 };

    /// <summary>
    /// A chance of its own for a look of a room's, seeded by <see cref="Chance"/>. A look asks for it as it first needs it
    /// and not as it is made, as rooms are made to be read too, and never shown.
    /// </summary>
    public static Random OwnChance() => new(unchecked((int)Chance.Randi()));

    /// <summary>A smooth 3D value noise, <c>noise(vec3)</c>, from 0 to 1, for a shader.</summary>
    public const string Code = """
        float hash(vec3 p) {
            p = fract(p * 0.3183099 + 0.1);
            p *= 17.0;
            return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
        }
        float noise(vec3 x) {
            vec3 i = floor(x);
            vec3 f = fract(x);
            f = f * f * (3.0 - 2.0 * f);
            return mix(mix(mix(hash(i), hash(i + vec3(1, 0, 0)), f.x), mix(hash(i + vec3(0, 1, 0)), hash(i + vec3(1, 1, 0)), f.x), f.y),
                       mix(mix(hash(i + vec3(0, 0, 1)), hash(i + vec3(1, 0, 1)), f.x), mix(hash(i + vec3(0, 1, 1)), hash(i + vec3(1, 1, 1)), f.x), f.y), f.z);
        }
        // Two octaves of it moving with time, from about -0.5 to 0.5: what pushes a surface in and out.
        float churn(vec3 where, float offset) {
            return noise(where + vec3(offset, offset * 0.7, TIME * 3.0)) * 0.65 + noise(where * 2.3 - vec3(TIME * 4.0, offset, 0.0)) * 0.35 - 0.5;
        }
        """;

    /// <summary>
    /// How a liquid bends what lies behind it as it moves, for a canvas shader that has a 2D value noise
    /// <c>noise(vec2)</c>: <c>liquid_bend(at, time, below, screen_pixel)</c> is how far to move where the screen is
    /// read, for a point <c>at</c> in the room's pixels, <c>below</c> its surface, the screen's pixel
    /// <c>screen_pixel</c> in size. Less so right at the surface. It warbles quickly enough to be seen as the liquid
    /// moving, not as what lies in it being misshapen (the owner's, 2026-11-30): water and lava alike; and strongly
    /// enough to be seen at all (the owner's, 2026-12-01: half as much again). Its uniform <c>warble</c> is 1 while
    /// the warble is shown (<see cref="Engine.World.Look.InDepth"/>) and 0 while it is switched off.
    /// </summary>
    public const string LiquidBendCode = """
        uniform float warble = 1.0;
        vec2 liquid_bend(vec2 at, float time, float below, vec2 screen_pixel) {
            float t = time * 3.0;
            vec2 drift = vec2(noise(at * 0.07 + vec2(t * 0.35, t * 0.2)),
                noise(at * 0.07 + vec2(17.0 - t * 0.25, t * 0.4))) - 0.5;
            return drift * screen_pixel * 10.5 * warble * smoothstep(0.0, 4.0, below);
        }
        """;

    /// <summary>
    /// A flame's shader, on a strip its head (along 0) at what burns and its tip (along 1) behind it: round at its head,
    /// narrowing to its tip, its edge licked ragged by two layers of noise that move along it, breaking up toward the
    /// tip, its colour a heat from <c>deep</c> at its edge through <c>mid</c> to <c>hot</c> near its head. The Fune's
    /// fireball's (<see cref="SpitInDepth"/>), which the owner took for a perfect reimagining.
    /// </summary>
    public const string FlameCode = """
        shader_type spatial;
        render_mode unshaded, blend_add, cull_disabled, depth_draw_never;
        uniform vec4 hot : source_color;
        uniform vec4 mid : source_color;
        uniform vec4 deep : source_color;
        uniform float seed;
        float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        void fragment() {
            // Along it from its head (0) to its tip (1), and across it from its middle.
            float along = UV.x;
            float across = (UV.y - 0.5) * 2.0;
            float t = TIME * 7.0 + seed;
            float n = noise(vec2(along * 5.0 + t, across * 2.5 + seed)) * 0.6 + noise(vec2(along * 11.0 + t * 1.6, across * 6.0 - t * 0.4)) * 0.4;
            // The flame is round at its head, about the core, and narrows to its tip, its edge licked ragged by the
            // noise, breaking up toward the tip.
            float cap = 0.22;
            float envelope = along < cap ? sqrt(max(0.0, 1.0 - pow((cap - along) / cap, 2.0)))
                : mix(1.0, 0.05, pow((along - cap) / (1.0 - cap), 0.7));
            float width = 0.95 * envelope;
            float body = 1.0 - smoothstep(width * 0.55, width, abs(across) + (n - 0.5) * 0.45);
            body *= 1.0 - smoothstep(0.45, 1.0, along + (n - 0.5) * 0.5);
            float heat = body * (1.0 - along * 0.9) * (0.75 + 0.5 * n);
            vec3 colour = mix(deep.rgb, mid.rgb, smoothstep(0.05, 0.45, heat));
            colour = mix(colour, hot.rgb, smoothstep(0.55, 0.95, heat));
            // The scene is brightened as it is laid over the room (the world's dark undone), so it is drawn at half.
            ALBEDO = colour * body * 0.5;
        }
        """;

    /// <summary>
    /// A form glowing in one colour, added on (<c>colour</c>, its alpha how much of it), its surface pushed in and out by
    /// the moving noise as far as <c>rough_px</c> game pixels, the noise as fine as a shot's: the eye door's spit's ring
    /// and orb.
    /// </summary>
    public const string RoughGlowCode = """
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_back;
        uniform vec4 colour : source_color;
        uniform float rough_px = 0.0;
        uniform float drift = 0.0;
        """ + Code + """
        void vertex() {
            VERTEX += NORMAL * churn(VERTEX * 0.6, drift) * rough_px;
        }
        void fragment() {
            ALBEDO = colour.rgb * colour.a;
        }
        """;

    /// <summary>The rough glow's shader, compiled once.</summary>
    public static readonly Shader RoughGlow = new() { Code = RoughGlowCode };

    /// <summary>The flame's shader, compiled once.</summary>
    public static readonly Shader Flame = new() { Code = FlameCode };
}
