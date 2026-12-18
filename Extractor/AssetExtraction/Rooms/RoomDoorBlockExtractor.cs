using SuperMetroid.Core;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Where every retail room's door blocks lead (#2090): for each room and each level its states use, each door its door
/// blocks lead through, with the blocks leading through it. The cartridge numbers a door block's door by its position in
/// the room's door list (<see cref="RoomDoorListDefinitions"/>); the extractor resolves that position once, so nothing the
/// game loads holds a list or a position in one.
/// </summary>
/// <remarks>
/// A level is the room's own, but a save or map room's level is shared by several rooms, each leading the same door
/// blocks through its own doors, so each room's door blocks are given in each of its levels. A door block whose
/// position lies past its room's list leads nowhere and is not named, as no door of the room is at that position; Samus
/// meeting one fails loudly (<c>RoomLevelData.DoorExitAt</c>).
/// </remarks>
internal static partial class RoomDoorBlockExtractor
{
    /// <summary>The name the elevator ride goes by, which is no door definition.</summary>
    private const string ElevatorRideName = "ElevatorPseudoDoor";

    /// <summary>
    /// Every retail room's use of each level its states use, the complete domain of door blocks, each of which the catalog
    /// requires (<see cref="RoomLevelStreams"/>).
    /// </summary>
    internal static IEnumerable<RoomLevelUse> RetailUses => RetailRooms.All.SelectMany(room =>
        RoomStateLists.GetStates(room).Select(state => state.Level).Distinct().Select(level => new RoomLevelUse(room, level)));

    /// <summary>
    /// Where every retail room's door blocks lead in each level its states use, from each level's door blocks and the
    /// position in the room's door list each leads through: by room and level name, and within each, by the name of the
    /// exit and then by row and column.
    /// </summary>
    internal static IReadOnlyDictionary<RoomLevelUse, IReadOnlyList<RoomDoorBlock>> Decode(
        IReadOnlyDictionary<RoomLevelId, IReadOnlyDictionary<Position16<RoomBlocks>, int>> doorLinks)
    {
        Ensure.NotNull(doorLinks);
        var doorBlocks = new Dictionary<RoomLevelUse, IReadOnlyList<RoomDoorBlock>>();
        foreach (RoomLevelUse use in RetailUses.OrderBy(use => use.Room.Name, StringComparer.Ordinal).ThenBy(use => use.Level.Name, StringComparer.Ordinal))
            doorBlocks.Add(use, Exits(use.Room, use.Level, doorLinks[use.Level]));
        return doorBlocks;
    }

    /// <summary>The blocks leading through each exit of <paramref name="room"/> in one of its levels, by the exit's name.</summary>
    private static RoomDoorBlock[] Exits(RoomDefinition room, RoomLevelId level, IReadOnlyDictionary<Position16<RoomBlocks>, int> links)
    {
        if (links.Count == 0)
            return [];
        IReadOnlyList<DoorBlockExit> list = RoomDoorListDefinitions.ByRoom.TryGetValue(room, out IReadOnlyList<DoorBlockExit>? doors)
            ? doors
            : throw new InvalidDataException($"Room {room.Name} has door blocks in level {level} but no door list.");
        var exits = new SortedDictionary<string, RoomDoorBlock[]>(StringComparer.Ordinal);
        foreach (IGrouping<DoorBlockExit, Position16<RoomBlocks>> exit in links
                     .Where(link => link.Value < list.Count)
                     .OrderBy(link => link.Key.Y).ThenBy(link => link.Key.X)
                     .GroupBy(link => list[link.Value], link => link.Key))
            exits.Add(NameOf(exit.Key), [.. exit.Select(block => new RoomDoorBlock(block, exit.Key))]);
        return [.. exits.Values.SelectMany(blocks => blocks)];
    }

    /// <summary>The name an exit goes by: its door's, or the elevator ride's.</summary>
    internal static string NameOf(DoorBlockExit exit) => exit is DoorBlockExit.ThroughDoor { Door: var door } ? door.Name : ElevatorRideName;

}
