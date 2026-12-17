using Engine.Actors;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The HUD on Samus's visor, while the VISOR style shows it: what the HUD draws is laid in it, and it lights it
/// as any glass does (<see cref="VisorGlass"/>), each part powering on in turn, shifting with her as she moves; it darkens the glass's corners
/// under the HUD, red in an escape; its energy beats red while low and flashes red as she is hit; rain gathers and runs on its
/// glass (<see cref="GlassDrops"/>); and it marks the strip's item selected. At her death her suit powers down, and the HUD with it, and the visor comes away from her face.
/// </summary>
public sealed partial class VisorHud : VisorGlass
{
    /// <summary>How far apart the HUD's parts begin to power on, in seconds.</summary>
    private const float Apart = 0.14f;

    private readonly CanvasLayer _glass;
    private readonly VisorCorners _corners = new();
    private readonly VisorMotion _motion = new();
    private long _steppedAt = long.MinValue, _hurtAt = long.MinValue / 2;
    private int _updates;
    private Vector2I _moved;

    // How lit a hit's flash on her energy still is.
    private float _hurt;
    private (Vector2 From, Vector2 To, Vector2 At)? _mark;
    private int _markUpdates;

    /// <summary>The visor of a HUD on the layer <paramref name="layer"/>: its glass lies just under it, over the room, where the pause screen, which raises the HUD over itself, covers it.</summary>
    public VisorHud(int layer)
    {
        _glass = new CanvasLayer { Name = "Glass", Layer = layer - 1 };
        _glass.AddChild(_dropsView);
        _glass.AddChild(_corners);
        _glass.AddChild(_lens);
        AddChild(_glass);
    }

    /// <summary>Shows the glass with the HUD or hides it with it: a hidden layer hides no layer within it.</summary>
    public void ShowGlass(bool shown) => _glass.Visible = shown;

    /// <summary>
    /// Lights the HUD as it now stands: the <paramref name="areas"/> it always shows, in the order they power on, and
    /// <paramref name="centre"/>, what it shows at the top now and then, if anything. An escape with so many
    /// <paramref name="escapeSeconds"/> of its countdown seen, none for none, sounds its alarm on the glass, and, the
    /// countdown nearly out (<paramref name="last"/>), on the countdown.
    /// </summary>
    public void Light(GameSession session, Player samus, IReadOnlyList<Rect2I> areas, VisorPart? centre, float? escapeSeconds, bool last, int margin)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(samus);
        if (!IsInsideTree())
            return;
        // While she dies her suit's power-down alone drives it.
        if (Dying)
            return;
        bool moves = VisorOptics.Moves(session.Settings);
        // The HUD may be shown more than once in an update: the visor moves on once.
        if (session.Clock.Updates != _steppedAt)
        {
            _steppedAt = session.Clock.Updates;
            _updates++;
            // A hit shakes it, once; energy lost any other way (the room's heat, a liquid, a shinespark) does not.
            bool hit = samus.HurtAt != _hurtAt && session.Clock.Updates - samus.HurtAt <= 1;
            _hurtAt = samus.HurtAt;
            Vector2I moved = _motion.Step(samus.Position.ToDisplay(), samus.IsOnGround, hit);
            _moved = moves ? moved : Vector2I.Zero;
            _hurt = hit ? 1 : Math.Max(0, _hurt - 1f / 14);
            StepWater(session, samus, hit, moves);
        }

        float on = moves ? _updates / 60f : LongOn;
        List<VisorPart> parts = Page(areas, on, moves ? Apart : 0);
        // Her energy, the first part, beats red while it is low, and a hit flashes it.
        bool low = samus is Samus she && samus.Inventory.Amount(Amounts.Energy) <= she.Values.LowEnergy;
        float beat = low ? 0.5f + 0.5f * (moves ? VisorCues.Beat(session.UpdateNumber) : 1) : 0;
        if (parts.Count > 0)
            parts[0] = parts[0] with { Red = Math.Max(beat * 0.55f, _hurt * (low ? 1 : 0.5f)) };
        float seconds = escapeSeconds ?? 0;
        if (centre is { } shown)
            parts.Add(shown with { On = moves ? shown.On : LongOn, Red = last ? 1 : 0 });
        Light(parts, margin, _moved, moves ? 1 + 0.45f * MathF.Cos(seconds * 2 * MathF.Tau) : 1);
        (_lit, _margin) = (parts, margin);

        // The glass's edges glow red through an escape, breathing slowly, and twice a second as the time runs out.
        float breath = moves ? 0.5f + 0.5f * MathF.Cos(seconds * MathF.Tau * (last ? 2 : 0.7f)) : 0.5f;
        _corners.Show(1, escapeSeconds is null ? 0 : Math.Min(1, seconds / 0.5f) * (0.2f + 0.22f * breath));
    }

    /// <summary>
    /// The glass switched off at her death, over the room and under the HUD, in place of the corners: a dark lens, darker
    /// toward its edge, as far as <c>off</c>, with fog creeping in from its edge (<c>fog</c>, as far in as <c>fog_reach</c>).
    /// As her suit breaks up it comes away from her face: it grows by <c>lift_scale</c> and rises by <c>lift_y</c> displays,
    /// fading as far as <c>gone</c>, and what it leaves below shows bare.
    /// </summary>
    internal const string LensCode = """
shader_type canvas_item;
render_mode unshaded;
uniform float off = 0.0;
uniform float fog = 0.0;
uniform float fog_reach = 0.0;
uniform float lift_scale = 1.0;
uniform float lift_y = 0.0;
uniform float gone = 0.0;
""" + VisorOptics.Shared + """
const vec3 FOG = vec3(0.59, 0.63, 0.67);

void fragment() {
	vec2 p = (SCREEN_UV - 0.5 + vec2(0.0, lift_y)) / lift_scale;
	float keep = (1.0 - gone) * (1.0 - smoothstep(0.5, 0.6, p.y));
	float lens = off * (0.12 + 0.5 * smoothstep(0.2, 0.7, length(p * vec2(1.0, 0.8))));
	float dark = 1.0 - (1.0 - corners(p + 0.5)) * (1.0 - lens);
	// The display in the rows of one 720 high, as wide as it is.
	vec2 size = vec2(720.0 * SCREEN_PIXEL_SIZE.y / SCREEN_PIXEL_SIZE.x, 720.0);
	float mist = 0.45 * fog * smoothstep(620.0 - 320.0 * fog_reach, 820.0, length(p * size));
	float a = 1.0 - (1.0 - dark) * (1.0 - mist);
	COLOR = vec4(FOG * mist / max(a, 0.001), a * keep);
}
""";

    // How long the power browns out before the parts power off, and when after that each begins to: the map and the
    // countdown first, then the weapon readout, and her energy last; how long the power-off takes to leave the glass dark,
    // how long the energy's last dot lingers, how long after the power-off begins fog comes on the lens, and how long the
    // visor takes to come away; in updates.
    private const int Brownout = 12, PowerDown = 22, DotUpdates = 14, FogAfter = 38, LiftUpdates = 40;
    private static readonly int[] OffFrom = [10, 5];

    // The moment a part powering off has closed to a dot.
    private const float DotSeconds = VisorOptics.CloseSeconds * 0.98f;

    private readonly ColorRect _lens = new()
    {
        Name = "Lens", Visible = false, Size = new Vector2(4000, 4000), Position = new Vector2(-2000, -2000), MouseFilter = Control.MouseFilterEnum.Ignore,
        Material = new ShaderMaterial { Shader = KeptShaders.Of(LensCode) },
    };

    // The parts as last lit, which power down at her death, and the margin they were lit with.
    private List<VisorPart> _lit = [];
    private int _margin;

    // Once she has begun to die, the updates her suit has powered down for, else -1; the updates since her suit began to
    // break up, else -1; the game's update the power-down last stepped for; and the session she dies in.
    private int _dying = -1, _lifting = -1;
    private long _diedThrough;
    private GameSession? _session;

    /// <summary>Whether her death is played on it: her suit powering down, and the HUD with it.</summary>
    public bool Dying => _dying >= 0;

    /// <summary>
    /// Begins her death on it, its glass on <paramref name="layer"/>: from now on her suit's power-down alone drives it, an
    /// update of it for each of the game's, as her death soon stops showing the HUD.
    /// </summary>
    public void BeginDeath(GameSession session, int layer)
    {
        ArgumentNullException.ThrowIfNull(session);
        (_session, _dying, _lifting, _diedThrough, _glass.Layer) = (session, 0, -1, session.UpdateNumber, layer);
        (_corners.Visible, _lens.Visible) = (false, true);
    }

    /// <summary>Ends her death on it, cut short, its glass back on <paramref name="layer"/>: the HUD powers on again.</summary>
    public void EndDeath(int layer)
    {
        (_session, _dying, _updates, _glass.Layer) = (null, -1, 0, layer);
        (_corners.Visible, _lens.Visible) = (true, false);
        RestWater();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // Her death stops the HUD's showing before long: its power-down goes on here, an update of it for each of the
        // game's, so it keeps time with her death whatever the display's rate.
        while (_session is { } session && _dying >= 0 && _diedThrough < session.UpdateNumber)
        {
            _diedThrough++;
            StepDeath(session, ++_dying);
        }
    }

    // Her death on the visor, an update of it: the power browns out twice, then the parts power off one after another,
    // brightening as they close as a tube's picture does, her energy's red fading and its last dot lingering a moment, as
    // the glass darkens to a lens, quickly at first. With the suit off its climate control has stopped: fog creeps in from
    // the lens's edge. As her suit breaks up the visor comes away from her face, growing as it nears and rising off the top
    // of the display, and the whiteout shows bare. With REDUCED MOTION the power does not flicker, and the visor fades away.
    private void StepDeath(GameSession session, int update)
    {
        bool moves = VisorOptics.Moves(session.Settings);
        int off = update - Brownout;
        float left = MathF.Pow(1 - Math.Clamp(off / (float)PowerDown, 0, 1), 2);
        bool dipped = moves && update is (>= 1 and < 4) or (>= 7 and < 10);
        var parts = new List<VisorPart>(_lit.Count);
        for (int at = 0; at < _lit.Count; at++)
        {
            float seconds = (off - (at < OffFrom.Length ? OffFrom[at] : 0)) / 60f;
            float gain = dipped ? 0.3f : 1 + 1.2f * Math.Clamp(seconds / VisorOptics.CloseSeconds, 0, 1);
            parts.Add(_lit[at] with { Off = seconds < 0 ? -1 : seconds, Red = 0, Gain = gain });
        }

        if (parts.Count > 0)
        {
            parts[0] = parts[0] with { Red = _lit[0].Red * left };
            float dot = (parts[0].Off - VisorOptics.CloseSeconds) * 60 / DotUpdates;
            if (dot is >= 0 and < 1)
                parts[0] = parts[0] with { Off = DotSeconds, Gain = 2.2f * (1 - dot) };
        }

        Light(parts, _margin);

        var lens = (ShaderMaterial)_lens.Material;
        lens.SetShaderParameter("off", 1 - left);
        lens.SetShaderParameter("fog", 0.6f * Mathf.SmoothStep(0, 1, (off - FogAfter) / 90f));
        lens.SetShaderParameter("fog_reach", Mathf.SmoothStep(0, 1, (off - FogAfter) / 120f));
        _lifting = session.Mode is DeathMode { SuitBreaksUp: true } ? _lifting + 1 : -1;
        float lift = Math.Clamp(_lifting / (float)LiftUpdates, 0, 1), eased = Mathf.SmoothStep(0, 1, lift);
        lens.SetShaderParameter("lift_scale", moves ? 1 + 0.3f * eased : 1);
        lens.SetShaderParameter("lift_y", moves ? 0.55f * lift * lift : 0);
        lens.SetShaderParameter("gone", eased);
        _lens.Visible = lift < 1;
        DryWater(moves ? 1 + 0.3f * eased : 1, moves ? 0.55f * lift * lift : 0, eased);
    }

    /// <summary>
    /// Marks the item selected by four corners about it, from <paramref name="left"/> to <paramref name="right"/> and
    /// <paramref name="top"/> to <paramref name="bottom"/>, gliding there from the last in whole pixels; none for none.
    /// </summary>
    public void Mark(HudDrawing on, (int Left, int Right, int Top, int Bottom)? about, Color colour, bool moves)
    {
        ArgumentNullException.ThrowIfNull(on);
        if (about is not { } box)
        {
            _mark = null;
            return;
        }

        var to = new Vector2(box.Left, box.Right);
        if (_mark is not { } mark || mark.To != to)
            (_mark, _markUpdates) = ((_mark?.At ?? to, to, _mark?.At ?? to), 0);
        (Vector2 from, _, _) = _mark.Value;
        Vector2 at = from.Lerp(to, moves ? VisorOptics.EaseOut(++_markUpdates / 10f) : 1);
        _mark = (from, to, at);
        int x0 = Mathf.RoundToInt(at.X), x1 = Mathf.RoundToInt(at.Y), y0 = box.Top, y1 = box.Bottom;
        foreach (Rect2I side in new Rect2I[]
        {
            new(x0, y0, 4, 1), new(x0, y0, 1, 4), new(x1 - 3, y0, 4, 1), new(x1, y0, 1, 4),
            new(x0, y1, 4, 1), new(x0, y1 - 3, 1, 4), new(x1 - 3, y1, 4, 1), new(x1, y1 - 3, 1, 4),
        })
            on.Fill(side, colour);
    }
}

/// <summary>
/// How the visor's HUD moves with Samus, in whole game pixels. It rests whenever she keeps on as she is: a change in her
/// movement (setting off, stopping, a jump, its top, a fall) nudges it up to two pixels against the change, and it
/// settles back within a quarter second; landing sinks it as far as she fell fast, and a hit shakes it.
/// </summary>
public sealed class VisorMotion
{
    private Vector2 _at, _speed, _last, _moving, _settled;
    private bool _started, _wasOnGround = true;
    private float _shake;
    private int _updates;

    public Vector2I Step(Vector2 position, bool onGround, bool hit)
    {
        _updates++;
        if (!_started)
            (_started, _last) = (true, position);
        Vector2 moved = position - _last;
        _last = position;
        // A door moves her far in one update, further than a shinespark: no movement to follow.
        if (moved.Length() > 48)
            moved = Vector2.Zero;
        _moving = _moving.Lerp(moved, 0.35f);
        _settled = _settled.Lerp(_moving, 0.08f);

        Vector2 change = _moving - _settled;
        var target = new Vector2(Mathf.Clamp(-change.X * 0.8f, -2, 2), Mathf.Clamp(-change.Y * 0.5f, -2, 2));
        if (onGround && !_wasOnGround)
            _speed.Y += Math.Min(2.2f, Math.Max(0, _moving.Y) * 0.5f + 0.5f);
        if (hit)
            _shake = 12;
        _wasOnGround = onGround;
        _speed += (target - _at) * 0.22f;
        _speed *= 0.6f;
        _at += _speed;
        Vector2 at = _at;
        if (_shake > 0)
        {
            _shake--;
            at.X += (_updates % 4 < 2 ? 1 : -1) * Mathf.Ceil(_shake / 6f);
        }
        return new Vector2I(Mathf.RoundToInt(at.X), Mathf.RoundToInt(at.Y));
    }
}
