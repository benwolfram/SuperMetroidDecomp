using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Engine.Tests.World;

/// <summary>What the world's index takes of a room a check makes by code, which has no file to read it from.</summary>
public static class BuiltRooms
{
    /// <summary>
    /// The outline of <paramref name="room"/>, known as <paramref name="scene"/>, each of its exits as
    /// <paramref name="authored"/> gives it from what the engine's would be, or as that where it is not given.
    /// </summary>
    public static RoomOutline OutlineOf(string scene, Room room, Func<RoomExit, AuthoredExit, AuthoredExit>? authored = null) => new(
        scene, new RoomPlace(room.Area, room.MapCell), [.. room.MapCells], room.MapCellSize,
        [.. room.GetChildren().OfType<RoomExit>().Select(exit => authored?.Invoke(exit, Authored(scene, exit)) ?? Authored(scene, exit))],
        [.. Descendants(room).OfType<Item>().Select(item => new RoomOutline.OutlinedItem(item.Name, item.RememberedAs, item.TypeFile, At: ""))],
        [.. room.GetChildren().OfType<EntryPoint>().Select(entry => entry.Name.ToString())]);

    private static AuthoredExit Authored(string scene, RoomExit exit) => new(
        new ExitRef(scene, exit.Name), exit.LeadsToRoom.Length == 0 ? null : new ExitRef(exit.LeadsToRoom, exit.LeadsToExit), exit.ArrivalPoint);

    private static IEnumerable<Node> Descendants(Node node) => node.GetChildren().SelectMany(child => Descendants(child).Prepend(child));
}
