using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// A room and the state its selection chose: the room's fixed definition and the settings of that state.
/// </summary>
/// <remarks>
/// A room's state is chosen from progress as the room loads: its events, bosses and inventory. A new game's Ceres start
/// has none of them, so it takes each room's default state.
/// <c>FallingCameraOffset</c> and <c>RisingCameraOffset</c> are how many pixels above Samus the camera aims its top as she falls and as she rises.
/// <c>UsesIsolatedDoorTransition</c> is the definition's flag that door transitions read: when the
/// source or destination room sets it, the transition hides the foreground below the HUD and does not keep the colours
/// of the door, item and block pictures every room shares while the source room fades.
/// </remarks>
public sealed partial record SelectedRoom(RoomDefinition Definition, RoomStateSettings State)
{
}
