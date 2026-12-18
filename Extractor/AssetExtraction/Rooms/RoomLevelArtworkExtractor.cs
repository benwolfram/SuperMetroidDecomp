using SuperMetroid.Core;
using SuperMetroid.Core.Progression;
using System.Collections.ObjectModel;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;
using SuperMetroid.AssetExtraction.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Decodes what each room level's blocks initially show (#1469), without terrain, collision or behaviours, and which
/// retail levels there are.
/// </summary>
public static partial class RoomLevelArtworkExtractor
{
    /// <summary>Distinct levels selected by retail room states and their row strides.</summary>
    public static IReadOnlyDictionary<RoomLevelId, int> RetailLevels { get; } = BuildRetailLevels();

    /// <summary>
    /// The areas of the retail rooms using each distinct level, in the game's area order: a save or map room's level is
    /// shared by rooms of several areas, which give the area tables' reactions their meaning (#1805).
    /// </summary>
    public static IReadOnlyDictionary<RoomLevelId, IReadOnlyList<AreaId>> RetailLevelAreas { get; } =
        RetailRooms.All
            .SelectMany(header => RoomStateLists.GetStates(header).Select(state => new LevelUse(state.Level, header.Area)))
            .GroupBy(use => use.Level, use => use.Area)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<AreaId>)[.. AreaIds.All.Where(group.Contains)]);

    /// <summary>A retail room state's level and its room's area.</summary>
    /// <param name="Level">The level the state uses.</param>
    /// <param name="Area">The area of the state's room.</param>
    private sealed partial record LevelUse(RoomLevelId Level, AreaId Area);

    /// <summary>Every retail level's initial room visual layout, decoded from the cartridge.</summary>
    /// <exception cref="InvalidDataException">A compressed level, its foreground or behaviour layer, row stride, or background is invalid.</exception>
    internal static RoomLevelArtworks Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var layouts = new Dictionary<RoomLevelId, RoomLevelArtwork>();
        foreach ((RoomLevelId level, int width) in RetailLevels.OrderBy(item => item.Key.Name, StringComparer.Ordinal))
            layouts.Add(level, Decode(bus, level, width));
        return new RoomLevelArtworks(layouts, RoomVisualLayoutSourceDefinitions.All);
    }

    /// <summary>Finds each distinct room level and confirms the states sharing it agree on its block row stride.</summary>
    private static ReadOnlyDictionary<RoomLevelId, int> BuildRetailLevels()
    {
        var levels = new Dictionary<RoomLevelId, int>();
        foreach (RoomDefinition header in RetailRooms.All)
        {
            int width = header.Size.ToRoomBlocks().X;
            foreach (RoomStateSettings state in RoomStateLists.GetStates(header))
            {
                RoomLevelId level = state.Level;
                if (levels.TryGetValue(level, out int existing) && existing != width)
                    throw new InvalidDataException(
                        $"Room level {level} is shared by {existing}- and {width}-block row strides.");
                levels[level] = width;
            }
        }
        return new ReadOnlyDictionary<RoomLevelId, int>(levels);
    }

    /// <summary>Decompresses and decodes one room level and keeps what its blocks show.</summary>
    private static RoomLevelArtwork Decode(ISnesAddressSpace bus, RoomLevelId level, int widthInBlocks)
    {
        byte[] stream = RomDataReader.Decompress(bus, RoomLevelSourceDefinitions.Addresses[level]);
        RoomLevel decoded = RoomLevelStreamDecoder.Decode(level, stream, widthInBlocks, RetailLevelAreas[level]);
        return new RoomLevelArtwork(level, new Extent16<RoomBlocks>(checked((ushort)widthInBlocks), checked((ushort)decoded.Size.Y)),
            [.. decoded.Foreground.Select(block => block.Appearance)], [.. decoded.Background]);
    }
}
