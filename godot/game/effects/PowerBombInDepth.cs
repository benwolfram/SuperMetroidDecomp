using Engine.Actors.Components;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// A power bomb's explosion drawn anew (#4320, the experiment of #3999), in place of the cartridge's oval and its glow.
/// Over the fuse's last updates the picture within the blast's full reach is drawn in toward the bomb. As the fuse
/// runs out the pinch is let go from the bomb outward: its release ripples out as a ring through the picture, a stone's
/// ripple on a pond, the pinch still held beyond the ring until it passes (#4385), while the cartridge's first quick
/// sweep of its oval plays. From then a ball of fire with a noisy, churning surface fills the explosion,
/// as large as the cartridge's oval as it grows and as bright as the cartridge's glow as it fades, lighting the
/// room. The enemies the blast kills crumble to dust (<see cref="DustCrumble"/>). With effects in depth switched off
/// (<see cref="Look.InDepth"/>) none of it is drawn and the bomb draws the cartridge's oval, its light alone lighting the
/// room as the oval burns (#4639). Presentation alone: it
/// reads the bomb it belongs to, and nothing of play reads it.
/// </summary>
public partial class PowerBombInDepth : Node2D
{
    /// <summary>Over how many of the fuse's last updates the picture is drawn in.</summary>
    private const int PullUpdates = 24;

    /// <summary>How many updates the pinch's release takes to ripple out, and how far it runs, in the blast's full reaches.</summary>
    private const int WaveUpdates = 20;

    private const float WaveReach = 1.4f;

    /// <summary>How far the ripple of the release moves the picture to and fro at first, in pixels of the game.</summary>
    private const float WavePush = 9f;

    /// <summary>The picture bent: drawn in within the full reach beyond the release's ring, and rippled about the ring.</summary>
    private const string BendCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform vec2 radii = vec2(1.0);
        uniform float pull;
        uniform float wave_at;
        uniform float wave_push;
        varying vec2 local;
        void vertex() {
            local = VERTEX;
        }
        void fragment() {
            // How far the screen's reading moves for a pixel of the game, across and down.
            vec2 per = vec2(dFdx(SCREEN_UV.x) / dFdx(local.x), dFdy(SCREEN_UV.y) / dFdy(local.y));
            vec2 q = local / radii;
            float r = length(q);
            vec2 from = local;
            vec3 added = vec3(0.0);

            // Drawn in: within the full reach each point shows what lay further out, most toward the bomb; let go
            // within the release's ring as it runs out.
            if (r < 1.0 && r > wave_at) {
                float drawn = pull * 0.6 * (1.0 - r) * (1.0 - r);
                from *= 1.0 + drawn;
                added += vec3(0.75, 0.45, 1.0) * pull * pull * 0.35 * pow(1.0 - r, 3.0);
            }

            // The release: about its ring the picture swings to and fro as the pinch springs back, a ripple on a
            // pond, the crests running out ahead of the trough at the ring itself, dying away behind it.
            if (wave_at >= 0.0 && r > 0.0001) {
                float d = r - wave_at;
                float ring = exp(-(d * d) / 0.012);
                from -= normalize(local) * sin(d * 28.0 + 1.5708) * ring * wave_push;
            }

            COLOR = vec4(texture(screen, SCREEN_UV + (from - local) * per).rgb + added, 1.0);
        }
        """;

    /// <summary>
    /// The ball of fire: a sphere seen face on, its outline pushed in and out by moving noise, its surface churning
    /// flame from white-hot where it faces the viewer through yellow and orange to red toward its edge, a purple glow
    /// at its rim, all as bright as <c>glow</c> says.
    /// </summary>
    private const string BlastCode = """
        shader_type canvas_item;
        render_mode unshaded, blend_add;
        uniform vec2 radii = vec2(1.0);
        uniform float glow;
        uniform float heat;
        uniform float seed;
        varying vec2 local;
        """ + EffectNoise.Code + """
        void vertex() {
            local = VERTEX;
        }
        void fragment() {
            vec2 q = local / radii;
            float angle = atan(q.y, q.x);
            float edge = 1.0 + churn(vec3(cos(angle) * 2.2, sin(angle) * 2.2, 0.0), seed) * 0.14;
            float r = length(q) / edge;
            if (r >= 1.0) {
                discard;
            }
            float facing = sqrt(1.0 - r * r);
            vec3 p = vec3(q / edge, facing);
            float n = noise(p * 3.0 + vec3(seed, 0.0, TIME * 1.4)) * 0.5
                + noise(p * 6.5 - vec3(0.0, TIME * 2.1, seed)) * 0.3
                + noise(p * 13.0 + vec3(TIME * 3.2, seed, 0.0)) * 0.2;
            float t = clamp(heat * (0.3 + 0.85 * facing) + (n - 0.5) * 0.95, 0.0, 1.0);
            vec3 fire = t > 0.75 ? mix(vec3(1.0, 0.85, 0.3), vec3(1.0, 1.0, 0.92), (t - 0.75) / 0.25)
                : t > 0.45 ? mix(vec3(1.0, 0.45, 0.05), vec3(1.0, 0.85, 0.3), (t - 0.45) / 0.3)
                : t > 0.2 ? mix(vec3(0.55, 0.08, 0.04), vec3(1.0, 0.45, 0.05), (t - 0.2) / 0.25)
                : mix(vec3(0.0), vec3(0.55, 0.08, 0.04), t / 0.2);
            vec3 rim = vec3(0.6, 0.2, 0.85) * pow(1.0 - facing, 2.0) * (0.6 + 0.8 * n);
            COLOR = vec4((fire + rim) * glow, 1.0);
        }
        """;

    private readonly BackBufferCopy _read = new()
    {
        Name = "ReadScreen", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZAsRelative = false, ZIndex = RoomDepth.Overlay + 1, Visible = false,
    };

    private readonly Area _bend;
    private readonly Area _blast;
    private readonly PointLight2D _light = new()
    {
        Name = "Light", Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        ShadowItemCullMask = 1 | BlocksLight.Mask, Color = new Color(1, 0.7f, 0.4f), Enabled = false,
    };

    public PowerBombInDepth()
    {
        Name = "InDepth";
        AddChild(_read);
        _bend = new Area(this, "Bend", BendCode, RoomDepth.Overlay + 1);
        _blast = new Area(this, "Blast", BlastCode, RoomDepth.Overlay + 2);
        AirLight.ShowIn(_light);
        AddChild(_light);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (GetParent() is not PowerBomb bomb || bomb.GetParent() is not Room room)
        {
            HideUnshown(bend: true, blast: true);
            return;
        }

        // With effects in depth switched off the bomb draws the cartridge's oval, and only the ball of fire's light is
        // left of this, lighting the room as the oval burns (#4639).
        bool inDepth = room.Session.Light.Shows(Look.InDepth);

        IReadOnlyList<int> ovals = bomb.ShownOvals, glows = bomb.ShownGlows;
        float full = ovals.Count == 0 ? 0 : ovals.Max();
        var reach = new Vector2(full, bomb.DownOf(full));
        int shown = bomb.BlastShown;

        // Drawn in over the fuse's last updates, gathering pace; from the blast's first update on, the pinch is let go
        // from the bomb outward, held as it was beyond the release's ring.
        float run = shown >= 0 && shown <= WaveUpdates ? (float)shown / WaveUpdates : -1;
        float pull = run >= 0 ? 1 : bomb.FuseLeft is > 0 and <= PullUpdates ? Mathf.Pow(1 - (float)bomb.FuseLeft / PullUpdates, 2) : 0;
        bool bending = inDepth && full > 0 && (pull > 0 || run >= 0);
        if (bending)
        {
            float waveAt = run >= 0 ? WaveReach * (1 - Mathf.Pow(1 - run, 2)) : -1;
            _bend.Show(reach * (WaveReach + 0.2f), ("radii", reach), ("pull", pull), ("wave_at", waveAt), ("wave_push", run >= 0 ? WavePush * (1 - run) : 0f));
        }

        // The ball of fire follows the cartridge's oval once its first quick sweep is done.
        float peak = glows.Count == 0 ? 0 : glows.Max(Brightness);
        bool burning = shown >= 0 && shown >= SweepEnd(ovals) && shown < ovals.Count && ovals[shown] > 0 && shown < glows.Count && peak > 0;
        if (burning)
        {
            float bright = Brightness(glows[shown]) / peak;
            var radii = new Vector2(ovals[shown], bomb.DownOf(ovals[shown]));
            if (inDepth)
                _blast.Show(radii * 1.2f, ("radii", radii), ("glow", 1.3f * bright), ("heat", 0.35f + 0.65f * bright), ("seed", Seed(bomb)));
            else
                _blast.Visible = false;
            _light.Enabled = bright > 0.02f;
            // At the share every light is given (#4673); the blast drawn stands in for the cartridge's oval, and shows whatever it.
            _light.Energy = 3.2f * bright * room.Session.Light.Given;
            _light.TextureScale = Math.Max(0.2f, radii.X / 110f);
        }

        HideUnshown(bend: !bending, blast: !burning);
    }

    /// <summary>Hides what is not shown now.</summary>
    private void HideUnshown(bool bend, bool blast)
    {
        if (bend)
            _bend.Visible = false;
        if (blast)
        {
            _blast.Visible = false;
            _light.Enabled = false;
        }

        _read.Visible = _bend.Visible;
    }

    /// <summary>
    /// The step at which the cartridge's oval, done with its first quick sweep out, starts again from small: the first
    /// that is smaller than the one before it; none, the first step, where it only grows.
    /// </summary>
    private static int SweepEnd(IReadOnlyList<int> ovals)
    {
        for (int step = 1; step < ovals.Count; step++)
        {
            if (ovals[step] < ovals[step - 1])
                return step;
        }

        return 0;
    }

    /// <summary>How bright a glow of the cartridge's is: its brightest part, red, green or blue.</summary>
    private static float Brightness(int glow) => Math.Max((glow >> 16) & 255, Math.Max((glow >> 8) & 255, glow & 255));

    /// <summary>Where the fire's noise starts for this bomb, by where it lies, so no two bombs burn alike.</summary>
    private static float Seed(PowerBomb bomb) => (bomb.Position.X.Whole * 0.37f + bomb.Position.Y.Whole * 0.11f) % 50f;

    /// <summary>An area about the bomb drawn by a shader of its own, at its own depth.</summary>
    private sealed partial class Area : Node2D
    {
        private readonly ShaderMaterial _look;
        private Vector2 _half;

        public Area(Node owner, string name, string code, int depth)
        {
            Name = name;
            _look = new ShaderMaterial { Shader = KeptShaders.Of(code) };
            Material = _look;
            (ZIndex, ZAsRelative, Visible) = (depth, false, false);
            owner.AddChild(this);
        }

        /// <summary>Shows it reaching <paramref name="half"/> each way from the bomb, its shader told <paramref name="values"/>.</summary>
        public void Show(Vector2 half, params (string Name, Variant Value)[] values)
        {
            foreach ((string name, Variant value) in values)
                _look.SetShaderParameter(name, value);
            Visible = true;
            _half = half;
            QueueRedraw();
        }

        public override void _Draw() => DrawRect(new Rect2(-_half, _half * 2), Colors.White);
    }
}
