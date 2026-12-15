using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The dark of a Fireflea room. The room's light comes from its Firefleas: it pulses gently, and each Fireflea
/// that dies leaves the room darker, until with five gone it is as dark as it gets. It is told to "darken".
/// </summary>
/// <remarks>
/// The dark covers everything in the room that gives off no light. That is the owner's wish and beyond the
/// cartridge, which darkens only what lies behind the room and leaves its tiles, Samus and everything standing in
/// it lit. It is Godot's own lighting: a canvas modulate takes the dark from everything drawn in the room, so many
/// of a colour's thirty-one levels, and every light placed in the room (a Fireflea's glow) is lit as strongly as
/// the room is dark, so that what stands at a light's middle shows as it does undarkened. The HUD is no part of
/// the room and is not darkened.
/// </remarks>
public partial class FirefleaDarkness : RoomEffect
{
    /// <summary>How dark the room is with so many Firefleas gone, each out of thirty-one.</summary>
    private static readonly int[] DarknessLevels = [0, 6, 12, 18, 24, 25];

    /// <summary>How much darker the pulse makes it, step by step, each out of thirty-one.</summary>
    private static readonly int[] Pulse = [0, 1, 2, 3, 4, 5, 6, 5, 4, 3, 2, 1];

    /// <summary>How many updates each step of the pulse lasts.</summary>
    private const int PulseStepUpdates = 6;

    private int _killed;
    private int _pulse;
    private int _wait = PulseStepUpdates;

    /// <summary>How dark the room is shown, out of one; less than nothing before any has been shown.</summary>
    private float _shown = -1;

    /// <summary>The share of their strength the room's lights were last given (<see cref="Engine.World.WorldLight.Given"/>).</summary>
    private float _givenShown = -1;

    /// <summary>The room it darkens, from its setting up on.</summary>
    private Room? _in;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        (_killed, _pulse, _wait, _lifted) = (0, 0, PulseStepUpdates, false);
        _in = room;

        (_shown, _givenShown) = (-1, -1);
        Darken(room);
    }

    /// <inheritdoc/>
    public override void Triggered(string what)
    {
        if (what != "darken")
        {
            // Started or stopped, its dark is given or taken back at once.
            base.Triggered(what);
            if (_in is { } room)
                Darken(room);
            return;
        }

        _killed = Math.Min(_killed + 1, DarknessLevels.Length - 1);
    }

    /// <summary>Whether its dark is lifted while a scope looks through the room (<see cref="Lift"/>).</summary>
    private bool _lifted;

    /// <summary>
    /// How dark it makes the room, out of one, lifted or not: none while it is not at work. A scope that lifts it lays
    /// it again itself where the room is to stay dark.
    /// </summary>
    public float Dark => IsActive ? Math.Min(31, DarknessLevels[_killed] + Pulse[_pulse]) / 31f : 0f;

    /// <summary>
    /// Lifts its dark from the whole room, or lays it again: the scope looking through the room lifts it, and lays it
    /// again outside its cone itself, as the cartridge's colour math there is kept outside the beam's window. It keeps
    /// its count and its pulse meanwhile.
    /// </summary>
    public void Lift(bool lifted)
    {
        _lifted = lifted;
        if (_in is { } room)
            Darken(room);
    }

    /// <inheritdoc/>
    protected override void OnStep(Room room)
    {
        // The step showing plays out its time whatever happens. With the room at its darkest, the step that follows
        // is the pulse's own darkest, and it is held there: the pulse does not jump to it.
        if (--_wait <= 0)
        {
            _wait = PulseStepUpdates;
            _pulse = _killed >= DarknessLevels.Length - 1 ? Array.IndexOf(Pulse, 6) : (_pulse + 1) % Pulse.Length;
        }

        Darken(room);
    }

    /// <summary>
    /// Shows the dark as it now stands, none while it is not at work or is lifted: taken from everything drawn in the
    /// room, and every light of the room lit as strongly.
    /// </summary>
    private void Darken(Room room)
    {
        float dark = _lifted ? 0f : Dark;
        float given = room.Session.Light.Given;
        if (dark == _shown && given == _givenShown)
            return;
        (_shown, _givenShown) = (dark, given);

        // The world's one dark takes the room's on top of its own; the room's lights are lit as strongly as all of it.
        room.Session.Light.RoomDark = dark;
        // At the share every light is given (#4673).
        float lit = (1 - room.Session.Light.Left) * given;
        foreach (PointLight2D light in room.FindChildren("*", nameof(PointLight2D), recursive: true, owned: false).OfType<PointLight2D>())
        {
            light.Energy = lit;
            light.Enabled = lit > 0;
        }
    }
}
