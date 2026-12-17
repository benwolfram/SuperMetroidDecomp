using Engine.Actors;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The HUD on Samus's visor, while the VISOR style shows it: what the HUD draws is laid in it, and it lights it
/// as any glass does (<see cref="VisorGlass"/>), each part powering on in turn, shifting with her as she moves; it darkens the glass's corners
/// under the HUD, red in an escape; its energy beats red while low and flashes red as she is hit, a hit tears it a moment and, at
/// low energy, the map drops out and the alarm holds, and the map dims now and then; and it marks the strip's item selected.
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

    // A hit's tear: the update since it and how hard it tears; the map's dropout and the alarm's hold after a hit at low
    // energy, each the update since that hit; none while each is not going on.
    private int _tearAt = -1, _dropoutAt = -1, _lowHitAt = -1;
    private float _tearStrength, _tearSeed;
    private (Vector2 From, Vector2 To, Vector2 At)? _mark;
    private int _markUpdates;

    /// <summary>The visor of a HUD on the layer <paramref name="layer"/>: its glass lies just under it, over the room, where the pause screen, which raises the HUD over itself, covers it.</summary>
    public VisorHud(int layer)
    {
        _glass = new CanvasLayer { Name = "Glass", Layer = layer - 1 };
        _glass.AddChild(_corners);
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
        bool moves = VisorOptics.Moves(session.Settings);
        bool low = samus is Samus she && samus.Inventory.Amount(Amounts.Energy) <= she.Values.LowEnergy;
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

            // A hit tears the HUD for a moment, harder at low energy, where the map drops out too and the alarm holds.
            _tearAt = _tearAt is >= 0 and < VisorCues.TearUpdates - 1 ? _tearAt + 1 : -1;
            _dropoutAt = _dropoutAt is >= 0 and < VisorCues.DropoutUpdates - 1 ? _dropoutAt + 1 : -1;
            _lowHitAt = _lowHitAt is >= 0 and < VisorCues.HoldUpdates + VisorCues.HoldEase - 1 ? _lowHitAt + 1 : -1;
            if (hit)
            {
                (_tearAt, _tearStrength, _tearSeed) = (0, low ? 1.4f : 0.6f, session.UpdateNumber % 89);
                if (low)
                    (_dropoutAt, _lowHitAt) = (0, 0);
            }
        }

        float on = moves ? _updates / 60f : LongOn;
        List<VisorPart> parts = Page(areas, on, moves ? Apart : 0);
        // Her energy, the first part, beats red while it is low, held at its peak a while after a hit, and a hit flashes it.
        float beat = low ? 0.5f + 0.5f * (moves ? VisorCues.Held(_lowHitAt, VisorCues.Beat(session.UpdateNumber)) : 1) : 0;
        if (parts.Count > 0)
            parts[0] = parts[0] with { Red = Math.Max(beat * 0.55f, _hurt * (low ? 1 : 0.5f)) };
        // The map, the third, drops out after a hit at low energy and powers on again, and at low energy dims now and then
        // to save power; neither while the visor holds still.
        if (parts.Count > 2 && moves)
        {
            if (VisorCues.Dropout(_dropoutAt) is float back)
                parts[2] = parts[2] with { On = back };
            if (low)
                parts[2] = parts[2] with { Dim = 1 - VisorCues.Ration(session.UpdateNumber) };
        }
        float seconds = escapeSeconds ?? 0;
        if (centre is { } shown)
            parts.Add(shown with { On = moves ? shown.On : LongOn, Red = last ? 1 : 0 });
        float tear = moves ? VisorCues.Tear(_tearAt, _tearStrength) : 0;
        Light(parts, margin, _moved, moves ? 1 + 0.45f * MathF.Cos(seconds * 2 * MathF.Tau) : 1, tear, _tearSeed + Math.Max(0, _tearAt));

        // The glass's edges glow red through an escape, breathing slowly, and twice a second as the time runs out.
        float breath = moves ? 0.5f + 0.5f * MathF.Cos(seconds * MathF.Tau * (last ? 2 : 0.7f)) : 0.5f;
        _corners.Show(1, escapeSeconds is null ? 0 : Math.Min(1, seconds / 0.5f) * (0.2f + 0.22f * breath));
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
