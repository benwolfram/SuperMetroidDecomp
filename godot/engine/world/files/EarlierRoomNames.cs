using System.Text.RegularExpressions;

namespace Engine.World;

/// <summary>
/// The names rooms had before version 2.1.0, when each was a scene of the project's and was known by the scene's path: what
/// a player's files and mods made before then call them by. A room's scene <c>res://game/rooms/crateria/parlor.tscn</c> is
/// its file <c>rooms/crateria/parlor.room</c> now (<see cref="RoomBuilder"/>).
/// </summary>
public static partial class EarlierRoomNames
{
    /// <summary><paramref name="text"/>, with every room in it called by its name now.</summary>
    public static string Renamed(string text) => SceneOfARoom().Replace(text, "rooms/$1.room");

    [GeneratedRegex(@"res://game/rooms/(\w+/\w+)\.tscn")]
    private static partial Regex SceneOfARoom();
}
