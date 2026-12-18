using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Godot;

namespace Game.Effects;

/// <summary>
/// The look of fog (the experiment of #3999, in place of the cartridge's tiled fog picture): banks of mist of a changing
/// thickness, two layers of soft noise drifting past each other at the cartridge fog's own drift; or a low haze, thick
/// over the ground and gone a little way up (#4407). Drawn over a place, it shows the mist of that place's own pixels,
/// so it stays where it is as the view moves. A room's fog and haze (<see cref="RealFog"/>) and the title's haze over
/// its floor (<see cref="TitleHaze"/>, #4536) are drawn in it.
/// </summary>
/// <remarks>
/// A low haze is given where the ground lies beneath each tile of the place it is drawn over: a picture of a pixel a
/// tile, its red the height, in that place's pixels, of the ground beneath the tile at the tile's first pixel across,
/// <see cref="NoGround"/> where there is none, and its green how far that ground falls for each pixel across: a
/// slope's surface, so that the haze lies along a stair rather than in steps a tile wide (#4589); nothing for level
/// ground.
/// </remarks>
public static class HazeLook
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName DriftUniform = "drift";
    private static readonly StringName GroundUniform = "ground";
    private static readonly StringName TileSizeUniform = "tile_size";
    private static readonly StringName LowUniform = "low";

    private const string Code = """
        shader_type canvas_item;
        uniform vec4 tint : source_color = vec4(0.66, 0.68, 0.78, 1.0);
        uniform float density = 0.6;
        // How far the fog drifts each second, in the room's pixels: the cartridge fog's own drift.
        uniform vec2 drift;
        // A low haze: thick over the ground and gone a little way up. Where the ground lies beneath each tile of the
        // room, in the room's pixels, and how big the room is.
        uniform bool low = false;
        uniform sampler2D ground : filter_nearest;
        uniform float tile_size = 16.0;
        // Full precision throughout (#4850): the room's pixels and the drift carry the noise's places far from nought, and a
        // phone's GPU, working them at half precision, broke the fog into flat blocks.
        varying highp vec2 world;
        void vertex() {
            world = VERTEX;
        }
        // A whole-number hash of a place of the noise's lattice (#4850): exact on any GPU however far the drift has carried
        // the fog, where the sine of a great number that it replaces is not.
        float hash(highp vec2 p) {
            highp uint h = uint(int(p.x)) * 1597334677u ^ uint(int(p.y)) * 3812015801u;
            h = (h ^ (h >> 16u)) * 2246822519u;
            h ^= h >> 13u;
            return float(h & 16777215u) / 16777215.0;
        }
        float noise(highp vec2 p) {
            highp vec2 i = floor(p);
            highp vec2 f = fract(p);
            highp vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        // Where the ground lies beneath a column of tiles in a row, at a pixel across: along a slope's surface, level
        // elsewhere (#4589).
        float ground_under(int column, int row, float x) {
            ivec2 tiles = textureSize(ground, 0);
            int across = clamp(column, 0, tiles.x - 1);
            vec2 lies = texelFetch(ground, ivec2(across, clamp(row, 0, tiles.y - 1)), 0).rg;
            return lies.r + lies.g * (x - (float(across) * tile_size + 0.5));
        }
        // How thick a low haze lies at a place over the ground beneath a column of tiles in a row: full on the
        // ground, thinning to nothing four tiles up and soon gone below it, nothing where no ground lies beneath.
        float lying_over(int column, int row, vec2 at) {
            float floor_y = ground_under(column, row, at.x);
            return at.y <= floor_y ? 1.0 - smoothstep(0.0, 64.0, floor_y - at.y) : 1.0 - smoothstep(0.0, 16.0, at.y - floor_y);
        }
        // How thick it lies at a place: as over the two columns it lies between, the nearer the more, so it changes
        // smoothly across and spills a little way off a ledge's end; and none within the ground itself, thinning away
        // over its top four pixels rather than stopping at a line (#4536).
        float lying(vec2 at) {
            float across = at.x / tile_size - 0.5;
            int left = int(floor(across));
            int row = int(floor(at.y / tile_size));
            float own = ground_under(int(floor(at.x / tile_size)), row, at.x);
            return mix(lying_over(left, row, at), lying_over(left + 1, row, at), fract(across)) * (1.0 - smoothstep(own, own + 4.0, at.y));
        }
        float fbm(highp vec2 p) {
            float v = 0.0;
            float a = 0.5;
            for (int k = 0; k < 5; k++) {
                v += a * noise(p);
                p *= 2.03;
                a *= 0.5;
            }
            return v;
        }
        void fragment() {
            // The banks drift as the cartridge's fog does; the wisps a little faster, so the two pass each other.
            highp vec2 banked = (world - drift * TIME) / 110.0;
            highp vec2 wisped = (world - drift * 1.4 * TIME) / 110.0;
            float banks = fbm(banked * vec2(0.7, 1.4));
            float wisps = fbm(wisped * 2.1 + vec2(7.3, 2.1));
            float thick = smoothstep(0.32, 0.82, banks * 0.65 + wisps * 0.35);
            if (low) {
                // Lying over the ground beneath it, spread twenty-four pixels either way so it thins away at a
                // ledge's end rather than stopping at the edge of a tile: taken no more than three quarters of a tile
                // apart, so each tile's change from the next overlaps the others' and they thin it smoothly, five
                // takings over a room's tiles of sixteen pixels and seventeen over the title's of four (#4536).
                float apart = min(12.0, tile_size * 0.75);
                int reach = int(round(24.0 / apart));
                float spread = 0.0;
                for (int k = -reach; k <= reach; k++) {
                    spread += lying(world + vec2(float(k) * apart, 0.0));
                }
                thick = (0.35 + 0.65 * thick) * spread / float(2 * reach + 1) * 0.75;
            }
            COLOR = vec4(tint.rgb, thick * density);
        }
        """;

    /// <summary>How many updates the game plays a second, over which the look's drift each update is spread.</summary>
    private const int UpdatesPerSecond = 60;

    /// <summary>Where the ground lies beneath a tile with none beneath it: so far above it that no haze lies there.</summary>
    public const float NoGround = -100000f;

    /// <summary>Fog through all of a place, drifting as <paramref name="look"/>, a fog's look data, says.</summary>
    public static ShaderMaterial Fog(OverlayLookData look) => Made(look);

    /// <summary>
    /// A low haze over the ground in <paramref name="ground"/> (where the ground lies beneath each tile of
    /// <paramref name="tileSize"/> pixels), drifting as <paramref name="look"/>, a fog's look data, says.
    /// </summary>
    public static ShaderMaterial LowHaze(OverlayLookData look, Texture2D ground, int tileSize)
    {
        ShaderMaterial made = Made(look);
        made.SetShaderParameter(LowUniform, true);
        made.SetShaderParameter(GroundUniform, ground);
        made.SetShaderParameter(TileSizeUniform, (float)tileSize);
        return made;
    }

    /// <summary>The look, drifting as <paramref name="look"/> says.</summary>
    private static ShaderMaterial Made(OverlayLookData look)
    {
        ArgumentNullException.ThrowIfNull(look);
        FinePoint drift = look.Drift;
        var made = new ShaderMaterial { Shader = KeptShaders.Of(Code) };
        made.SetShaderParameter(DriftUniform, new Vector2(drift.X.ToDisplay(), drift.Y.ToDisplay()) * UpdatesPerSecond);
        return made;
    }
}
