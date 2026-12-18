using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A gameplay room shown as a turning floor: the floor viewport below the lines the HUD covers, and an optional bottom band
/// of the background and sprites, with the pictures fixed in the room behind the floor (#1545). The HUD is its own layer (#1466).
/// </summary>
/// <remarks>Band boundaries are screen lines; the floor's turning is measured from the top of the screen, never from a band's start.</remarks>
public sealed partial record TurningRoomLayer : DisplayLayer
{
}
