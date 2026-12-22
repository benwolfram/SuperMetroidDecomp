using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// The HUD on Samus's visor, while the VISOR style shows it: what the HUD draws is laid in it, and it lights it
/// as any glass does (<see cref="VisorGlass"/>), each part powering on in turn, shifting with her as she moves; it darkens the glass's corners
/// under the HUD (with DARK CORNERS on), red in an escape; its energy beats red while low and flashes red as she is hit; the
/// glass's edges warn of low energy, a hit and heat, heat that burns her fogging the glass; and it marks the strip's item selected.
/// </summary>
public sealed partial class VisorHud : VisorGlass
{
    /// <summary>How far apart the HUD's parts begin to power on, in seconds.</summary>
    private const float Apart = 0.14f;

    private readonly CanvasLayer _glass;

    /// <summary>What on the glass shows the room behind it, drawn in the game's own picture: the HUD's own picture (<see cref="DrawGlassIn"/>) has no room in it to read.</summary>
    private readonly CanvasLayer _roomSeenThrough;
    private readonly VisorCorners _corners = new();
    private readonly VisorMotion _motion = new();
    private long _steppedAt = long.MinValue, _hurtAt = long.MinValue / 2;
    private int _updates;
    private Vector2I _moved;

    // How lit a hit's flash and each warning on the glass still is, and the Samus they follow: a new one starts with none lit.
    private float _hurt, _heat;
    private Player? _warnedFor;
    private readonly ColorRect _fog = new()
    {
        Name = "Fog", Visible = false, Size = new Vector2(4000, 4000), Position = new Vector2(-2000, -2000), MouseFilter = Control.MouseFilterEnum.Ignore,
        Material = new ShaderMaterial { Shader = KeptShaders.Of(FogShader) },
    };
    // The screen the fog reads, taken only while there is fog.
    private readonly BackBufferCopy _fogCopy = new() { Name = "FogCopy", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, Visible = false };
    private (Vector2 From, Vector2 To, Vector2 At)? _mark;
    private int _markUpdates;

    /// <summary>The visor of a HUD on the layer <paramref name="layer"/>: its glass lies just under it, over the room, where the pause screen, which raises the HUD over itself, covers it.</summary>
    public VisorHud(int layer)
    {
        _glass = new CanvasLayer { Name = "Glass", Layer = layer - 1 };
        _roomSeenThrough = new CanvasLayer { Name = "RoomSeenThrough", Layer = layer - 1 };
        _glass.AddChild(_corners);
        // The fog reads the screen afresh, not the copy an effect of the room's own (a liquid's, which reads it too) took before the
        // rest of the room was drawn.
        _roomSeenThrough.AddChild(_fogCopy);
        _roomSeenThrough.AddChild(_fog);
        AddChild(_roomSeenThrough);
        AddChild(_glass);
    }

    /// <summary>Shows the glass with the HUD or hides it with it: a hidden layer hides no layer within it.</summary>
    public void ShowGlass(bool shown) => _glass.Visible = _roomSeenThrough.Visible = shown;

    /// <summary>Has the glass drawn in <paramref name="picture"/>, the HUD's own, or with none in the picture the HUD lies in.</summary>
    public void DrawGlassIn(Viewport? picture)
    {
        if (_glass.CustomViewport != picture)
            _glass.CustomViewport = picture;
    }

    /// <summary>
    /// Lights the HUD as it now stands: the <paramref name="areas"/> it always shows, in the order they power on, each saying
    /// whether what is drawn in it brings its own glow (<see cref="HudDrawing.Glows"/>); and <paramref name="centre"/>, what it
    /// shows at the top now and then, if anything. An escape with so many
    /// <paramref name="escapeSeconds"/> of its countdown seen, none for none, sounds its alarm on the glass, and, the
    /// countdown nearly out (<paramref name="last"/>), on the countdown.
    /// </summary>
    public void Light(GameSession session, Player samus, IReadOnlyList<(Rect2I Area, bool OwnGlow)> areas, VisorPart? centre, float? escapeSeconds, bool last, int margin)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(samus);
        if (!IsInsideTree())
            return;
        bool moves = VisorOptics.Moves(session.Configuration);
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
            if (samus != _warnedFor)
                (_warnedFor, _hurt, _heat) = (samus, 0, 0);
            _hurt = hit ? 1 : Math.Max(0, _hurt - 1f / 14);
            // Heat that burns her in the last update: a liquid's burning is no heat. While the room is held still, as through
            // a door, it does not burn her, and the warning holds as it is.
            if (!samus.Stops.HasFlag(Engine.World.Stopped.Surroundings))
            {
                bool heated = samus is Samus hot && session.UpdateNumber - hot.HeatedAt <= 1;
                _heat = VisorCues.Eased(_heat, heated, VisorCues.HeatOnUpdates, VisorCues.HeatOffUpdates);
            }
        }

        float on = moves ? _updates / 60f : LongOn;
        List<VisorPart> parts = [.. Page([.. areas.Select(area => area.Area)], on, moves ? Apart : 0).Select((part, at) => part with { OwnGlow = areas[at].OwnGlow })];
        // Her energy, the first part, beats red while it is low, and a hit flashes it, where the visor's effects show.
        // With the visor still, the beat is held steady, and the flash is held at full until it would have faded.
        bool effects = session.Configuration.Get<DisplaySettings>().OnVisor;
        bool low = effects && samus is Samus she && samus.Inventory.Amount(Amounts.Energy) <= she.Values.LowEnergy;
        float beat = low ? 0.5f + 0.5f * (moves ? VisorCues.Beat(session.UpdateNumber) : 1) : 0;
        float hurt = !effects ? 0 : moves ? _hurt : MathF.Ceiling(_hurt);
        if (parts.Count > 0)
            parts[0] = parts[0] with { Red = Math.Max(beat * 0.55f, hurt * (low ? 1 : 0.5f)) };
        float seconds = escapeSeconds ?? 0;
        if (centre is { } shown)
            parts.Add(shown with { On = moves ? shown.On : LongOn, Red = last ? 1 : 0 });
        Light(parts, margin, _moved, moves ? 1 + 0.45f * MathF.Cos(seconds * 2 * MathF.Tau) : 1);

        // The glass's edges glow red through an escape, breathing slowly, and twice a second as the time runs out.
        float breath = moves ? 0.5f + 0.5f * MathF.Cos(seconds * MathF.Tau * (last ? 2 : 0.7f)) : 0.5f;
        _corners.Show(session.Configuration.Get<DisplaySettings>().DarkensCorners ? 1 : 0,
            escapeSeconds is null ? 0 : Math.Min(1, seconds / 0.5f) * (0.2f + 0.22f * breath));

        // The glass's warnings: heat's amber and its fog pulse slowly, and are steady with REDUCED MOTION.
        float Pulse(int period) => moves ? 0.5f - 0.5f * MathF.Cos(MathF.Tau * (session.UpdateNumber % period) / period) : 0.5f;
        _corners.Warn(beat, hurt, _heat * (0.75f + 0.25f * Pulse(48)));
        float fog = _heat * (0.35f + 0.35f * Pulse(96));
        // Reading the screen costs a copy of it each frame the fog is drawn: it is drawn only while there is some.
        _fog.Visible = _fogCopy.Visible = fog > 0.001f;
        ((ShaderMaterial)_fog.Material).SetShaderParameter("fog", fog);
    }

    /// <summary>
    /// The shader of the fog on the glass, drawn over the room and under the corners, only while there is fog (<c>fog</c>, from nought): it lies
    /// over the room from the glass's edge in, the room under it blurred and paled.
    /// </summary>
    public const string FogShader = """
shader_type canvas_item;
uniform sampler2D screen : hint_screen_texture, filter_linear_mipmap;
uniform float fog = 0.0;

void fragment() {
	// The screen in the units of a 720-row one, as wide as it is.
	vec2 size = vec2(720.0 * SCREEN_PIXEL_SIZE.y / SCREEN_PIXEL_SIZE.x, 720.0);
	float mist = fog * smoothstep(300.0, 820.0, length(SCREEN_UV * size - size * 0.5));
	vec3 seen = texture(screen, SCREEN_UV).rgb;
	// As wide a blur at every resolution: eight of the 720 rows.
	float blur = max(3.0 - log2(720.0 * SCREEN_PIXEL_SIZE.y), 0.0);
	COLOR = vec4(mix(seen, mix(textureLod(screen, SCREEN_UV, blur).rgb, vec3(0.8, 0.84, 0.87), 0.45), mist), 1.0);
}
""";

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
