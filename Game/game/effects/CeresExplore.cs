using Godot;

namespace Game.Effects;

/// <summary>EXPLORATION ONLY, not to be committed to the real branch: which looks the CERES_EXPLORE variable asks for.</summary>
public static class CeresExplore
{
    private static readonly string Asked = System.Environment.GetEnvironmentVariable("CERES_EXPLORE") ?? "";

    /// <summary>Steam drawn at the game's own pixels: flat shades, dithered edges.</summary>
    public static bool PixelSteam => Asked.Contains("pixel", StringComparison.Ordinal) && !Chunky;

    /// <summary>Each wisp drawn in chunky game-sized pixels, its fade kept soft.</summary>
    public static bool Chunky => Asked.Contains("chunky", StringComparison.Ordinal) || Stepped;

    /// <summary>Each wisp a pixel-art puff, its edge in hard steps, its fade kept smooth.</summary>
    public static bool Stepped => Asked.Contains("stepped", StringComparison.Ordinal);

    /// <summary>How many shades the pixel steam is drawn in: none (smooth) for "pixelsoft", six for "pixelshade", else four, dithered.</summary>
    public static float Shades => Asked.Contains("pixelsoft", StringComparison.Ordinal) ? 0 : Asked.Contains("pixelshade", StringComparison.Ordinal) ? 6 : 4;

    /// <summary>Whether the shades are dithered into each other.</summary>
    public static bool Dithers => !Asked.Contains("pixelsoft", StringComparison.Ordinal) && !Asked.Contains("pixelshade", StringComparison.Ordinal);

    /// <summary>Steam dimmed and tinted toward the room's light.</summary>
    public static bool TintedSteam => Asked.Contains("tint", StringComparison.Ordinal);

    /// <summary>A flash and sparks at each blast.</summary>
    public static bool BlastFlash => Asked.Contains("flash", StringComparison.Ordinal);

    /// <summary>Each blast tears chunks out of the shaft's walls, with the door's explosion, in place of sparks.</summary>
    public static bool Rubble => Asked.Contains("rubble", StringComparison.Ordinal);

    /// <summary>The elevator lifts Samus away as she leaves: she turns to face the screen, and the arrival's pad carries her up.</summary>
    public static bool Lift => Asked.Contains("lift", StringComparison.Ordinal);

    /// <summary>Ceres's great blast breaks the station into tumbling pieces, with a shockwave, a shake and blasts among the wreck.</summary>
    public static bool Wreck => Asked.Contains("wreck", StringComparison.Ordinal);

    /// <summary>Snaps what a canvas group draws to the game's pixels, in few shades, dithered.</summary>
    public const string PixelShader = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_nearest;
        uniform float pixel = 2.0;
        uniform float shades = 4.0;
        uniform bool dithers = true;
        const float bayer[16] = float[](0.0, 8.0, 2.0, 10.0, 12.0, 4.0, 14.0, 6.0, 3.0, 11.0, 1.0, 9.0, 15.0, 7.0, 13.0, 5.0);
        void fragment() {
            vec2 cell = floor(FRAGCOORD.xy / pixel);
            vec2 uv = (cell + 0.5) * pixel * SCREEN_PIXEL_SIZE;
            vec4 c = textureLod(screen, uv, 0.0);
            int i = int(mod(cell.x, 4.0)) + int(mod(cell.y, 4.0)) * 4;
            float threshold = (bayer[i] + 0.5) / 16.0;
            float q;
            if (shades <= 0.0) {
                q = c.a;
            } else if (dithers) {
                float a = clamp(pow(c.a, 0.75) * 1.5, 0.0, 1.0);
                q = floor(a * shades + threshold) / shades * 0.75;
            } else {
                // Rounded up, so a faint wisp keeps its faintest shade to the end rather than dropping out.
                q = ceil(c.a * shades - 0.15) / shades;
            }
            vec3 rgb = c.a > 0.0001 ? c.rgb / c.a : vec3(0.0);
            COLOR = vec4(rgb, q);
        }
        """;
}
