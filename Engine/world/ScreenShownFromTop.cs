using Godot;

namespace Engine.World;

/// <summary>
/// One screen of a room, by where this node stands, whose top the display keeps at its own top while the camera's view
/// rests in it (<see cref="ShownView.ShowFromTop"/>), for as long as the room is played: for a screen in which the
/// camera lets its view rest lower than in the screen beside it, where a display taller than the camera's view would
/// follow the view down as it comes in and up again as it leaves, though the display could show the whole of both from
/// one place (#5319). The camera, and play with it, go by the room's own screens as the cartridge's do. Presentation
/// alone: nothing of play reads it.
/// </summary>
[Tool]
public partial class ScreenShownFromTop : Node2D, IPlaced
{
    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The screen, by column and row in the room.</summary>
    public Vector2I Screen => new(Mathf.FloorToInt(Position.X / Camera.Screen), Mathf.FloorToInt(Position.Y / Camera.Screen));

    /// <summary>Takes up the room it is in, keeping its screen's top at the display's.</summary>
    internal void Setup(Room room) => room.Session.Shown.ShowFromTop(Screen);

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, new Vector2I(Camera.Screen, Camera.Screen), Colors.SkyBlue);
}
