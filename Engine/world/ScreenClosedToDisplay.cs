using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// One screen of a room, by where this node stands, closed to the display alone as the room is set up, until it is
/// told to "open" (<see cref="ShownView.CloseToDisplay"/>): for what the cartridge never shows before the player reaches
/// it, which a display wider than the camera's view would. The camera, and play with it, go by the room's own screens
/// as the cartridge's do; only what the display shows beyond the camera's view keeps out of this one. Presentation
/// alone: nothing of play reads it.
/// </summary>
[Tool]
public partial class ScreenClosedToDisplay : Node2D, IPlaced, ITriggerTarget
{
    private Room? _room;

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The screen, by column and row in the room.</summary>
    public Vector2I Screen => new(Mathf.FloorToInt(Position.X / Camera.Screen), Mathf.FloorToInt(Position.Y / Camera.Screen));

    /// <summary>Takes up the room it is in, closing its screen to the display.</summary>
    internal void Setup(Room room)
    {
        _room = room;
        room.Session.Shown.CloseToDisplay(Screen);
    }

    /// <inheritdoc/>
    public void Triggered(string what)
    {
        if (what != "open")
            throw new ArgumentException($"A screen closed to the display can be told to \"open\", not \"{what}\".", nameof(what));
        Room room = _room ?? throw new InvalidOperationException($"The screen closed to the display \"{Name}\" is not in a room that has been set up.");
        room.Session.Shown.OpenToDisplay(Screen);
    }

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, new Vector2I(Camera.Screen, Camera.Screen), Colors.Purple);
}
