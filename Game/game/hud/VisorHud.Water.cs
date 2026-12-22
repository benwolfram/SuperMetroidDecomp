using Engine.Actors;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game;

// Rain on the visor's glass (GlassDrops), in the game's picture under the HUD, so that only the room bends through a bead.
public sealed partial class VisorHud
{
    private readonly GlassDrops _drops = new(4931);

    /// <summary>The water on the glass.</summary>
    internal GlassDrops Drops => _drops;

    private readonly GlassDropsView _dropsView = new() { Name = "Drops" };

    // Whether Samus stood on the ground at the last update, to find her landing.
    private bool _dropsGrounded = true;

    // Where across the room Samus was at the last update: a dash and a shinespark move her with no velocity of hers.
    private float? _dropsAcross;

    // The room's rain and its lightning, found as the glass first sees it and again whenever it takes on an effect.
    private Room? _dropsRoom;
    private int _dropsRoomEffects;
    private readonly List<RoomEffect> _rain = [];
    private readonly List<ColourEffect> _lightning = [];

    // Rain falls on the glass in a room where it rains; going under washes it off, and she comes out with it clear. What
    // she does moves it: the air as she runs, a landing or a hit, a spin and a speed boost. With REDUCED MOTION the glass
    // stays clear. An update of it for each of the game's.
    private void StepWater(GameSession session, Player samus, bool hit, bool moves)
    {
        if (!moves || session.RoomInPlay is not { } room)
        {
            _drops.Clear();
            _dropsView.Show(_drops);
            _dropsAcross = null;
            return;
        }

        if (room != _dropsRoom || room.Effects.Count != _dropsRoomEffects)
        {
            (_dropsRoom, _dropsRoomEffects) = (room, room.Effects.Count);
            _rain.Clear();
            _lightning.Clear();
            foreach (RoomEffect effect in room.Effects)
            {
                if (effect.EffectName == "rain")
                    _rain.Add(effect);
                if (effect is ColourEffect colours && colours.EffectName.Contains("lightning", StringComparison.Ordinal))
                    _lightning.Add(colours);
            }
        }

        bool raining = false;
        foreach (RoomEffect rain in _rain)
            raining |= rain.IsActive;
        bool under = room.Liquid is { IsMet: true } water && Player.IsUnder(water, samus.Head);
        Vector2 screen = GetViewport().GetVisibleRect().Size;
        // A window with no height (minimised, or put away on Android) keeps the glass as wide as it last was.
        if (screen.Y > 0)
            _drops.Width = GlassDrops.Height * screen.X / screen.Y;
        bool grounded = samus.IsOnGround;
        float across = samus.Position.ToDisplay().X, moved = across - (_dropsAcross ?? across);
        _dropsAcross = across;
        // Moved far in one update, as through a door, she makes no wind.
        if (Math.Abs(moved) > 48)
            moved = 0;
        var push = new GlassDrops.Push(
            -moved * 0.6f,
            grounded && !_dropsGrounded || hit,
            samus.State is SpinJumpingState,
            samus is Samus { IsBoosting: true } || samus.State is ShinesparkState);
        _dropsGrounded = grounded;
        _drops.Step(raining, under, push);

        _dropsView.Show(_drops);
        if (!_dropsView.Visible)
            return;

        // The beads keep to the game's pixel grid, take the room's light, and catch every lightning flash.
        Transform2D grid = GetGlobalTransformWithCanvas();
        float flash = 0;
        foreach (ColourEffect lightning in _lightning)
        {
            if (lightning.IsActive)
                flash = Math.Max(flash, Mathf.SmoothStep(0.35f, 0.95f, lightning.Light));
        }

        _dropsView.Light(grid.X.Length(), grid.Origin, session.Light.Left, flash);
    }
}
