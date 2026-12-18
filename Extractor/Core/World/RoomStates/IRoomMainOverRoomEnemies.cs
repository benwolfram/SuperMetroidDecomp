namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// A room main whose work acts on one of the room's enemies (#2486): the room's load composes it with that enemy once the
/// room's enemies have loaded and set it up, after <c>RoomMainBehavior.Compose</c>. Only Crocomire's room's rumble
/// is one; every other main is whole from its composition.
/// </summary>
internal interface IRoomMainOverRoomEnemies
{
}
