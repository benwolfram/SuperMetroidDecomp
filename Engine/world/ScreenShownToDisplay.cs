using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// One screen of a room, by where this node stands, shown to the display alone though closed to the camera
/// (<see cref="ShownView.ShowToDisplay"/>), for as long as the room is played: for a room whose camera keeps to one
/// screen at the room's edge, where a display wider than the camera's view would stand about that screen and show
/// nothing past the room's edge; it shows the screen beside it instead, and keeps the room's edge at its own. The
/// camera, and play with it, go by the room's own screens as the cartridge's do. Presentation alone: nothing of play
/// reads it.
/// </summary>
[Tool]
public partial class ScreenShownToDisplay : Node2D, IPlaced
{
    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The screen, by column and row in the room.</summary>
    public Vector2I Screen => new(Mathf.FloorToInt(Position.X / Camera.Screen), Mathf.FloorToInt(Position.Y / Camera.Screen));

    /// <summary>Takes up the room it is in, showing its screen to the display.</summary>
    internal void Setup(Room room) => room.Session.Shown.ShowToDisplay(Screen);

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, new Vector2I(Camera.Screen, Camera.Screen), Colors.Teal);
}
