using System.Threading.Tasks;
using Engine.Content;
using Engine.World;
using Godot;

namespace Game.Menus;

/// <summary>
/// The title's lab as its lit entrance shows it (<see cref="TitleEntrance"/>), not the cartridge's: the floor's
/// picture drawn again over it, opaque, lit only by the scene's own lights. The larva's green glow; the capsule's two
/// lamps, their light running along the column; the green screens, which cast cones of light down onto the desks and
/// the floor before them and a little about their cases, flickering as the title's own screen lights do
/// (<see cref="TitleScreenLight"/>); a cold shaft falling straight down the column onto the capsule; the warm
/// light of the logo; the wall's blue strips, lit out from the column; and the room's own light, dark at its
/// brightest. A light is shut out where the screens' cases and glass stand between
/// (<see cref="LitLab"/>). Light shows in the air only where it passes through it: the cold the capsule pours, a heavy
/// gas churning as it creeps along the floor and lifts as it warms (<see cref="TitleFog"/>), and a faint haze filling the room, each hiding a
/// little of what lies behind it; dust turns in the shaft. What gives light out takes none: the
/// screens' glass and the lamps show their own colours, as bright as they are lit. It is placed on the title's floor
/// and turns with it, beneath the larva, which shows itself. Presentation alone.
/// </summary>
public partial class TitleEntranceLight : Node2D
{
    /// <summary>Its look's uniforms, each named once.</summary>
    private static readonly StringName PartsUniform = "parts", ReachesUniform = "reaches", CornerUniform = "corner", SizeUniform = "size";
    private static readonly StringName FogColourUniform = "fog_colour", FogDensityUniform = "fog_density";
    private static readonly StringName RoomHazeUniform = "room_haze", FogDriftUniform = "fog_drift", GivenUniform = "given";
    private static readonly StringName TimeUniform = "time", AmbientUniform = "ambient", GlowUniform = "glow", GlowReachUniform = "glow_reach";
    private static readonly StringName LampUniform = "lamp", LampReachUniform = "lamp_reach", Screen0Uniform = "screen0", Screen1Uniform = "screen1";
    private static readonly StringName BeamUniform = "beam", FogUniform = "fog", NeonUniform = "neon", NeonReachUniform = "neon_reach", LogoUniform = "logo", TankUniform = "tank", FogLightUniform = "fog_light", FogNearUniform = "fog_near", JarDarkUniform = "jar_dark", ShapeUniform = "shape";
    private static readonly StringName PuffAtUniform = "puff_at", PuffThickUniform = "puff_thick", PuffsUniform = "puffs";

    /// <summary>
    /// The fog: its colour, how thick the cold the capsule pours lies, how much haze fills the rest of the room and how
    /// fast it drifts.
    /// </summary>
    private static readonly Color FogColour = new("12383a");
    private const float FogDensity = 2.2f, RoomHaze = 1, FogDrift = 1;

    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded;
        // The parts of the lab (red the screens' glass, green the lamps, blue the screens' cases) and how much of each
        // light reaches each pixel (red the larva's, green and blue the lamps', the last the shaft's): LitLab.
        uniform sampler2D parts : filter_nearest;
        uniform sampler2D reaches : filter_linear;
        // The floor's picture's corner and size, in the floor's points.
        uniform vec2 corner;
        uniform vec2 size;
        uniform vec3 fog_colour;
        uniform float fog_density;
        uniform float room_haze;
        uniform float fog_drift;
        uniform float given;
        uniform float time;
        uniform float ambient;
        uniform float glow;
        uniform float glow_reach;
        uniform float lamp;
        uniform float lamp_reach;
        uniform float screen0;
        uniform float screen1;
        uniform float beam;
        uniform float fog;
        uniform float neon;
        uniform float neon_reach;
        uniform float logo;
        uniform float tank;
        uniform float fog_light;
        // How far round the capsule its own cold light reaches the fog, in pixels; 0, the whole room.
        uniform float fog_near;
        uniform float jar_dark;
        uniform float shape;
        // The puffs of the cold the capsule pours (TitleFog): each one's middle and half its width and height, and how
        // thick it is; how many there are.
        uniform vec4 puff_at[132];
        uniform float puff_thick[132];
        uniform int puffs;
        // Where on the floor the pixel lies, in the floor's own points.
        varying vec2 at;

        // The left edge of a display 320 wide, in the floor's points: the lab's points start there (LitLab.Left).
        const float LEFT = -32.0;
        // How far a screen's cone of light reaches, and how bright the screens are.
        const float SR = 95.0, SE = 1.1;
        // The one faint light the capsule's inside is held to before the lab lights (jar_dark), as much of it as the dark shape is shown.
        const float JAR_LIGHT = 0.2;
        // The room's faint light on the tank before the lab lights (jar_dark), as it is when the entrance begins.
        const float TANK_AMBIENT = 0.06;

        // The engine's own falloff: full at the middle, nothing at its reach, squared.
        float near(vec2 p, vec2 c, float r) { float n = 1.0 - clamp(distance(p, c) / r, 0.0, 1.0); return n * n; }
        float hash(vec2 q) { return fract(sin(dot(q, vec2(127.1, 311.7))) * 43758.5453); }
        float vnoise(vec2 q) {
            vec2 i = floor(q), f = fract(q);
            f = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
        }
        // Distance from a screen's face, its middle and half its size: nothing inside it.
        float face(vec2 p, vec4 r) { return length(max(abs(p - r.xy) - r.zw, 0.0)); }
        // A screen's cone of light, down and out from its glass toward its side.
        float glass_cone(vec2 p, vec4 r, float side) {
            vec2 apex = vec2(r.x, r.y + r.w), dir = normalize(vec2(side * 0.45, 1.0)), w = p - apex;
            float along = dot(w, dir);
            if (along <= 0.0) return 0.0;
            float across = abs(dir.x * w.y - dir.y * w.x), hw = r.z * 0.8 + along * 0.6;
            float f = 1.0 - clamp(along / SR, 0.0, 1.0);
            return (1.0 - smoothstep(hw * 0.55, hw, across)) * f * f;
        }
        float rim(float d) { float n = 1.0 - clamp(d / 4.0, 0.0, 1.0); return 0.5 * n * n; }

        void vertex() {
            at = VERTEX;
        }

        void fragment() {
            vec2 p = at - vec2(LEFT, 0.0);
            vec4 seen = texture(TEXTURE, UV);
            // Where the picture shows nothing, the air before it still takes light.
            vec3 alb = seen.rgb * seen.a;
            vec4 part = texture(parts, (floor(at) + 0.5 - corner) / size);
            vec4 reach = texture(reaches, (at - corner) / size);
            vec3 GREEN = vec3(0.55, 0.94, 0.06), MET = vec3(0.35, 1.0, 0.6), LAMP = vec3(1.0, 0.38, 0.12);
            vec3 WARM = vec3(1.0, 0.62, 0.25), COLD = vec3(0.5, 0.7, 1.0);
            vec2 jar = vec2(160.0, 145.0), la = vec2(160.0, 108.0), lb = vec2(160.0, 166.0);
            vec4 S0 = vec4(102.5, 154.0, 8.5, 7.0), S1 = vec4(217.5, 150.0, 8.5, 11.0);
            float d0 = face(p, S0), d1 = face(p, S1);
            vec3 glow_lit = MET * glow * near(p, jar, glow_reach) * reach.r;
            vec3 lamp_lit = LAMP * lamp * (near(p, la, lamp_reach) * reach.g + near(p, lb, lamp_reach) * reach.b);
            // The shaft falls from high on the left (LitLab.Shaft) across the open room, widening, and lands on the
            // capsule: whole down to its top lamp, gone by its bottom one.
            vec2 o = vec2(40.0, -20.0), dir = normalize(jar - o), w = p - o;
            float along = dot(w, dir), across = abs(dir.x * w.y - dir.y * w.x);
            float lands = dot(lb - o, dir);
            float land = 1.0 - smoothstep(dot(la - o, dir), lands, along);
            float cone = along > 0.0 ? (1.0 - smoothstep(along * 0.07, along * 0.16, across)) * (1.0 - 0.45 * clamp(along / lands, 0.0, 1.0)) * land : 0.0;
            vec3 beam_lit = COLD * beam * cone * 1.2 * reach.a;
            vec3 logo_lit = WARM * logo * near((p - vec2(160.0, 84.0)) / vec2(1.5, 1.0), vec2(0.0), 140.0);
            // A screen casts a cone down and out from its glass onto the desk and floor before it, and a little light
            // about its own case; nothing up or behind. Its case takes half.
            float c0 = glass_cone(p, S0, -1.0), c1 = glass_cone(p, S1, 1.0);
            float body = part.b;
            vec3 scr = GREEN * SE * (screen0 * (c0 * mix(1.0, 0.5, body) + rim(d0)) + screen1 * (c1 * mix(1.0, 0.5, body) + rim(d1)));
            vec3 lit = (glow_lit + lamp_lit + beam_lit + logo_lit + scr) * given;
            // The tank, outer and in, takes one faint light of the room in every scene, however lit the rest of the
            // room is, until the lab lights (jar_dark), so it is lit alike in all of them.
            vec2 tb = abs(p - vec2(160.0, 138.0));
            float box = (1.0 - smoothstep(22.0, 28.0, tb.x)) * (1.0 - smoothstep(40.0, 48.0, tb.y));
            vec3 col = alb * (mix(ambient, TANK_AMBIENT * shape, box * jar_dark) * given + lit);
            // The tank picked out in the dark: a faint cold light on its own pixels, and its edges catching more, an
            // outline where its brightness steps.
            float in_tank = tank * box;
            // Not the jar the larva lies in: it shows through the larva's shape, and lit, would draw it out.
            vec2 jq = (p - vec2(160.0, 142.0)) / vec2(9.0, 10.0);
            in_tank *= mix(0.15, 1.0, smoothstep(0.7, 1.1, length(jq)));
            // The capsule's inside, its jar and the caps above and below it, held to one faint light whatever else
            // lights the scene, so it reads alike in every scene until the lab lights.
            float inner = (1.0 - smoothstep(11.0, 13.0, abs(p.x - 160.0))) * smoothstep(108.0, 112.0, p.y) * (1.0 - smoothstep(170.0, 174.0, p.y));
            col = mix(col, alb * JAR_LIGHT * shape * given, inner * jar_dark);
            float tank_seen = in_tank;
            in_tank *= 1.0 - inner * jar_dark;
            if (in_tank > 0.001) {
                vec3 Y = vec3(0.3, 0.59, 0.11);
                float l = dot(alb, Y);
                vec4 r = texture(TEXTURE, UV + vec2(TEXTURE_PIXEL_SIZE.x, 0.0)), lft = texture(TEXTURE, UV - vec2(TEXTURE_PIXEL_SIZE.x, 0.0));
                vec4 dn = texture(TEXTURE, UV + vec2(0.0, TEXTURE_PIXEL_SIZE.y)), up = texture(TEXTURE, UV - vec2(0.0, TEXTURE_PIXEL_SIZE.y));
                float edge = max(max(abs(l - dot(r.rgb * r.a, Y)), abs(l - dot(lft.rgb * lft.a, Y))), max(abs(l - dot(dn.rgb * dn.a, Y)), abs(l - dot(up.rgb * up.a, Y))));
                col += (alb * COLD * 0.75 + COLD * smoothstep(0.06, 0.3, edge) * 0.36) * in_tank * given;
            }
            // The glass's inside catches a little of it too, most toward its walls, so that it reads as a tube
            // with something in it rather than a hole.
            float gx = abs(p.x - 160.0);
            float glass = (1.0 - smoothstep(11.0, 13.0, gx)) * smoothstep(110.0, 116.0, p.y) * (1.0 - smoothstep(160.0, 166.0, p.y));
            col += COLD * (0.025 + 0.09 * smoothstep(4.0, 11.0, gx)) * glass * (1.0 - seen.a * 0.6) * max(tank_seen, jar_dark * shape) * given;
            // The wall's blue strips, lit out from the column.
            float strip = step(0.75, alb.b) * step(alb.g, 0.5) * step(alb.r, 0.35) * step(abs(p.x - 160.0), neon_reach);
            col += alb * strip * neon;
            // Air has no colour of its own: it shows only where a light passes through it, and it hides what lies
            // behind it. The cold the capsule pours lies as puffs of a heavy gas (TitleFog), each a soft oval, summed;
            // within it, it churns, billows carried out from the capsule along the floor and turning slowly, so it moves
            // as a gas does, thicker in some places than others. The rest of the room holds a faint haze. The larva's
            // green fills it.
            vec3 air = (glow_lit + lamp_lit * 0.45 + beam_lit + logo_lit * 0.5 + GREEN * SE * (screen0 * c0 + screen1 * c1)) * given + vec3(0.3, 0.42, 0.5) * ambient * given * 0.35;
            float dx = p.x - 160.0, sx = sign(dx), ax = abs(dx);
            // Each puff is sampled through a slowly turning warp, so its edges tear into wisps and curls rather than
            // showing as an oval.
            float ft0 = time * fog_drift;
            vec2 wq0 = vec2(p.x * 0.07 - ft0 * 0.25, p.y * 0.12 + ft0 * 0.1);
            vec2 pw = p + vec2(9.0, 4.0) * (vec2(vnoise(wq0 + vec2(1.0, ft0 * 0.06)), vnoise(wq0 + vec2(7.0, -ft0 * 0.05))) - 0.5)
                + vec2(3.0, 2.0) * (vec2(vnoise(wq0 * 2.7 + 4.0), vnoise(wq0 * 2.7 + 11.0)) - 0.5);
            float gas = 0.0;
            for (int i = 0; i < puffs; i++) {
                vec4 pf = puff_at[i];
                vec2 d = (pw - pf.xy) / pf.zw;
                float e = dot(d, d);
                if (e < 9.0) gas += puff_thick[i] * exp(-e);
            }
            float ft = time * fog_drift;
            vec2 gq = vec2(ax * 0.06 - ft * 0.4 + sx * 13.0, p.y * 0.11 - ft * 0.08);
            float churn = vnoise(gq + 1.7 * vec2(vnoise(gq * 0.5 + vec2(4.0, ft * 0.07)), vnoise(gq * 0.5 + vec2(9.0, -ft * 0.05))));
            float fine = vnoise(gq * 2.6 + vec2(ft * 0.2, 3.0));
            float lay = 1.0 - exp(-gas * (0.6 + 0.7 * churn) * (0.85 + 0.3 * fine) * fog_density);
            float room = room_haze * (0.6 + 0.4 * vnoise(vec2(p.x * 0.02 + time * 0.05 * fog_drift, p.y * 0.03)));
            // The capsule's cold light catches the fog about it, as far as fog_near reaches; beyond that only the
            // room's own lights show it.
            vec2 fromTank = (p - vec2(160.0, 200.0)) / vec2(1.0, 0.6);
            float tank_fog = tank * (fog_near > 0.0 ? exp(-dot(fromTank, fromTank) / (fog_near * fog_near)) : 1.0);
            air += COLD * (tank_fog * 0.3 + fog_light) * given;
            vec3 tint = mix(vec3(1.0), clamp(fog_colour * 2.5, 0.0, 1.0), 0.5);
            vec3 sea = MET * glow * 0.24 * near((p - vec2(160.0, 206.0)) / vec2(1.7, 1.0), vec2(0.0), 175.0) * given;
            // Where it is thick it hides what lies in it, taking the colour of the light in it; its own faint cold
            // shows only while the scene's light is up, so it goes into the dark with the room.
            float hides = clamp(lay * 0.75, 0.0, 0.75);
            col = mix(col, tint * (air * 0.5 + COLD * 0.12 * min(fog_light / 0.6 + tank_fog, 1.0) * given), hides);
            col += tint * ((air + sea) * lay * 0.55 + air * fog * room * 0.07);
            // The shaft shows in the air it falls through.
            col += COLD * beam * cone * 0.32 * given;
            // Dust: a few specks turning slowly in the shaft, seen only where its light catches them.
            float cw = along > 0.0 ? (1.0 - smoothstep(along * 0.09, along * 0.18, across)) * land : 0.0;
            float specks = 0.0;
            if (cw > 0.01) {
                float dust = 0.0;
                for (int i = 0; i < 40; i++) {
                    float fi = float(i);
                    // Each speck sinks slowly down the shaft, swaying across it, and is two pixels wide, to be seen.
                    float al = 20.0 + mod(hash(vec2(fi, 1.0)) * 190.0 + time * (0.8 + hash(vec2(fi, 4.0)) * 1.4), 190.0);
                    float ac = (hash(vec2(fi, 2.0)) - 0.5) * al * 0.2 + 3.0 * sin(time * 0.4 + fi);
                    vec2 mp = o + dir * al + vec2(-dir.y, dir.x) * ac;
                    float tw = 0.5 + 0.5 * sin(time * (1.0 + hash(vec2(fi, 3.0)) * 2.0) + fi * 2.1);
                    vec2 off = floor(p) - floor(mp);
                    dust += step(abs(off.x - 0.5), 1.0) * step(abs(off.y - 0.5), 1.0) * tw;
                }
                specks = clamp(dust * sqrt(cw) * beam * given, 0.0, 1.0);
                col += vec3(0.75, 0.85, 1.0) * dust * sqrt(cw) * beam * 1.3 * given;
            }
            // What gives light out takes none: the screens' glass and the lamps show their own colours. The glass
            // blooms a little into the air before it.
            float b0 = 1.0 - clamp(d0 / 9.0, 0.0, 1.0), b1 = 1.0 - clamp(d1 / 9.0, 0.0, 1.0);
            col += GREEN * 0.07 * (screen0 * b0 * b0 * step(0.001, d0) + screen1 * b1 * b1 * step(0.001, d1));
            // A screen that is off is dead glass: its picture all but gone into a dark, cold grey that takes only a
            // little of the light falling on it, nothing of its own green showing.
            float e = p.x < 160.0 ? screen0 : screen1;
            vec3 dead = (0.25 * dot(alb, vec3(0.3, 0.59, 0.11)) + 0.3) * vec3(0.55, 0.68, 0.75) * 0.02 + vec3(dot(col, vec3(0.3, 0.59, 0.11))) * 0.04;
            // Its writing, half red among the parts, is lit as a case is, and goes dark with the glass.
            float on = clamp(e * 4.0, 0.0, 1.0), lit_glass = step(0.75, part.r), writing = step(0.25, part.r) - lit_glass;
            col = mix(col, mix(dead, alb * (0.2 + 0.6 * e) * (0.94 + 0.06 * step(0.5, fract(p.y * 0.5))), on), lit_glass);
            col = mix(col, mix(dead, col, on), writing);
            col = mix(col, alb * (0.4 + 0.6 * lamp), part.g * clamp(lamp * 3.0, 0.0, 1.0));
            // The air shows over what lies behind where the picture shows nothing: its fog and haze, the shaft
            // through it and the dust it catches.
            // col is already the air over nothing (black); laid over what lies behind at its alpha, it is undone by
            // that alpha, so the fog shows over the empty dark as it does over the lab's parts, not only before them.
            float shows = max(seen.a, clamp(lay + room * fog * 0.2 + beam * cone * given + specks, 0.0, 1.0));
            COLOR = vec4(clamp(col / max(shows, 0.001), 0.0, 1.0), shows);
        }
        """;

    /// <summary>The puffs of the cold the capsule pours, as last shown, kept to be filled again (<see cref="TitleFog"/>).</summary>
    private readonly Vector4[] _puffAt = new Vector4[TitleFog.Most];
    private readonly float[] _puffThick = new float[TitleFog.Most];

    /// <summary>The floor it lights and its picture.</summary>
    private TurningFloor? _floor;
    private Texture2D? _picture;
    private ShaderMaterial? _look;

    /// <summary>The parts of the lab and the light reaching each pixel, found on another thread as it is made (<see cref="LitLab"/>), until they are laid on its look.</summary>
    private Task<(byte[] Parts, byte[] Light)>? _finding;
    private Vector2I _size;

    /// <summary>
    /// The lab on <paramref name="floor"/>, whose picture is loaded from <paramref name="content"/>, as the lit entrance
    /// shows it: unseen until it is first shown. What it needs to know of the lab is found from now on another thread.
    /// </summary>
    public static TitleEntranceLight Of(TurningFloor floor, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(floor);
        ArgumentNullException.ThrowIfNull(content);
        Texture2D picture = content.LoadTexture(floor.Picture);
        var size = (Vector2I)picture.GetSize();
        Vector2I corner = floor.PictureCorner;
        // Found once for the picture where it lies, and kept for every title after that shows it.
        if (_found is not { } found || found.Picture != picture || found.Corner != corner)
            _found = found = (picture, corner, Find(picture, size, corner));

        var look = new ShaderMaterial { Shader = new Shader { Code = Code } };
        look.SetShaderParameter(CornerUniform, (Vector2)corner);
        look.SetShaderParameter(SizeUniform, (Vector2)size);
        look.SetShaderParameter(FogColourUniform, new Vector3(FogColour.R, FogColour.G, FogColour.B));
        look.SetShaderParameter(RoomHazeUniform, RoomHaze);
        return new TitleEntranceLight
        {
            Name = "EntranceLight",
            _floor = floor,
            _picture = picture,
            _look = look,
            _size = size,
            _finding = found.Finding,
            Material = look,
            LightMask = 0,
            Visible = false,
        };
    }

    /// <summary>The picture of the lab last lit, where it lies, and what is found of it (<see cref="LitLab"/>).</summary>
    private static (Texture2D Picture, Vector2I Corner, Task<(byte[] Parts, byte[] Light)> Finding)? _found;

    /// <summary>Finds on another thread what the lit entrance needs to know of <paramref name="picture"/>, <paramref name="size"/> in the game's pixels, its corner at <paramref name="corner"/>.</summary>
    private static Task<(byte[] Parts, byte[] Light)> Find(Texture2D picture, Vector2I size, Vector2I corner)
    {
        // Read at the game's pixels, however finely the picture is drawn.
        Image image = (picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture).GetImage();
        image.Decompress();
        image.Convert(Image.Format.Rgba8);
        if (image.GetSize() != size)
            image.Resize(size.X, size.Y, Image.Interpolation.Nearest);
        byte[] rgba = image.GetData();
        return Task.Run(() => LitLab.Of(rgba, size.X, size.Y, corner.X, corner.Y));
    }


    /// <summary>
    /// Shows the lab as <paramref name="look"/> has it, the screens flickering by <paramref name="flickers"/>, each the
    /// share of its light its title screen light gives now, and every light given out at <paramref name="given"/> of its
    /// strength, the share every light is given (<see cref="WorldLight.Given"/>). The first time, waits for what it needs
    /// to know of the lab, if it is still being found.
    /// </summary>
    public void Show(TitleEntranceLook look, (float Left, float Right) flickers, float given)
    {
        ShaderMaterial material = _look ?? throw new InvalidOperationException($"The entrance light \"{Name}\" has no look.");
        if (_finding is { } finding)
        {
            (byte[] parts, byte[] light) = finding.GetAwaiter().GetResult();
            material.SetShaderParameter(PartsUniform, ImageTexture.CreateFromImage(Image.CreateFromData(_size.X, _size.Y, false, Image.Format.Rgba8, parts)));
            material.SetShaderParameter(ReachesUniform, ImageTexture.CreateFromImage(Image.CreateFromData(_size.X, _size.Y, false, Image.Format.Rgba8, light)));
            _finding = null;
        }

        Visible = true;
        material.SetShaderParameter(GivenUniform, given);
        material.SetShaderParameter(TimeUniform, look.Time);
        material.SetShaderParameter(AmbientUniform, look.Ambient);
        material.SetShaderParameter(GlowUniform, look.Glow);
        material.SetShaderParameter(GlowReachUniform, look.GlowReach);
        material.SetShaderParameter(LampUniform, look.Lamp);
        material.SetShaderParameter(LampReachUniform, look.LampReach);
        material.SetShaderParameter(Screen0Uniform, look.Screen0 * flickers.Left);
        material.SetShaderParameter(Screen1Uniform, look.Screen1 * flickers.Right);
        material.SetShaderParameter(BeamUniform, look.Beam);
        material.SetShaderParameter(FogUniform, look.Fog);
        material.SetShaderParameter(NeonUniform, look.Neon);
        material.SetShaderParameter(NeonReachUniform, look.NeonReach);
        material.SetShaderParameter(LogoUniform, look.LogoLight);
        material.SetShaderParameter(TankUniform, look.Tank);
        material.SetShaderParameter(FogLightUniform, look.FogLight);
        material.SetShaderParameter(FogNearUniform, look.FogNear);
        material.SetShaderParameter(JarDarkUniform, look.JarDark);
        material.SetShaderParameter(ShapeUniform, look.Shape);
        material.SetShaderParameter(FogDriftUniform, FogDrift * look.FogStir);
        material.SetShaderParameter(FogDensityUniform, FogDensity * look.FogThick);
        int puffs = TitleFog.Puffs(look.FogSince, look.FogStops, _puffAt, _puffThick, look.FogStir, look.FogLift);
        material.SetShaderParameter(PuffAtUniform, _puffAt);
        material.SetShaderParameter(PuffThickUniform, _puffThick);
        material.SetShaderParameter(PuffsUniform, puffs);
    }

    /// <inheritdoc/>
    public override void _Draw() =>
        (_floor ?? throw new InvalidOperationException($"The entrance light \"{Name}\" lights no floor."))
            .DrawLaid(this, _picture ?? throw new InvalidOperationException($"The entrance light \"{Name}\" has no picture of its floor."));
}
