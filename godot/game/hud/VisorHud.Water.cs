using Engine.Actors;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game;

// Rain on the visor's glass (GlassDrops), on the glass's layer under the HUD, so that only the room bends through a bead.
public sealed partial class VisorHud
{
    private readonly GlassDrops _drops = new(4931);
    private readonly GlassDropsView _dropsView = new() { Name = "Drops" };

    // Whether Samus stood on the ground at the last update, to find her landing.
    private bool _dropsGrounded = true;

    // Rain falls on the glass in a room where it rains; going under washes it off, and she comes out with it clear. What
    // she does moves it: the air as she runs, a landing or a hit, a spin and a speed boost. With REDUCED MOTION the glass
    // stays clear. An update of it for each of the game's.
    private void StepWater(GameSession session, Player samus, bool hit, bool moves)
    {
        if (!moves || session.RoomInPlay is not { } room)
        {
            _drops.Clear();
            _dropsView.Show(_drops);
            return;
        }

        bool raining = room.Effects.Any(effect => effect.EffectName == "rain" && effect.IsActive);
        bool under = room.Liquid is { IsMet: true } water && Player.IsUnder(water, samus.Head);
        Vector2 screen = GetViewport().GetVisibleRect().Size;
        // A window with no height (minimised, or put away on Android) keeps the glass as wide as it last was.
        if (screen.Y > 0)
            _drops.Width = GlassDrops.Height * screen.X / screen.Y;
        bool grounded = samus.IsOnGround;
        var push = new GlassDrops.Push(
            -samus.Velocity.X.ToDisplay() * 0.6f,
            grounded && !_dropsGrounded || hit,
            samus.State is SpinJumpingState,
            samus is Samus { IsBoosting: true } || samus.State is ShinesparkState);
        _dropsGrounded = grounded;
        _drops.Step(raining, under, push);

        // The beads keep to the game's pixel grid, take the room's light, and catch every lightning flash.
        Transform2D grid = GetGlobalTransformWithCanvas();
        float flash = 0;
        foreach (RoomEffect effect in room.Effects)
        {
            if (effect is ColourEffect { IsActive: true } colours && colours.EffectName.Contains("lightning", StringComparison.Ordinal))
                flash = Math.Max(flash, Mathf.SmoothStep(0.35f, 0.95f, colours.Light));
        }

        _dropsView.Show(_drops);
        _dropsView.Light(grid.X.Length(), grid.Origin, session.Light.Left, flash);
    }

    // At her death no more rain comes and what is on the glass dries, fading and coming away with the visor as the lens
    // does: grown by lift_scale about the display's middle and risen by lift_y displays.
    private void DryWater(float scale, float rise, float gone)
    {
        _drops.Dry();
        _dropsView.Show(_drops);
        Vector2 screen = GetViewport().GetVisibleRect().Size;
        _dropsView.Modulate = new Color(1, 1, 1, 1 - gone);
        (_dropsView.Scale, _dropsView.Position) = (new Vector2(scale, scale), screen * 0.5f * (1 - scale) - new Vector2(0, screen.Y * rise));
        _dropsView.Visible &= gone < 1;
    }

    // The visor powers on again after a death cut short: the water lies on the glass as ever.
    private void RestWater() => (_dropsView.Modulate, _dropsView.Scale, _dropsView.Position) = (Colors.White, Vector2.One, Vector2.Zero);
}
