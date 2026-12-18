using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core;
using System.Collections.Immutable;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Decodes the typed terrain of every retail room level (#1469) once from the cartridge with
/// <see cref="RoomLevelStreamDecoder"/>: each level's grid of terrain blocks, behaviours and background appearances, and
/// the terrain past its grid, with where each room's door blocks lead (<see cref="RoomDoorBlockExtractor"/>, #2090). The
/// terrain is not artwork: no picture alters terrain, behaviours, slopes, hazards or the terrain beyond a room.
/// </summary>
internal static partial class RoomLevelStreamExtractor
{
    /// <summary>Every retail level's typed terrain and where each room's door blocks lead, decoded from the cartridge.</summary>
    /// <exception cref="InvalidDataException">A compressed level is invalid or malformed.</exception>
    internal static RoomLevelStreams Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        ICartridgeSource cartridge = bus;
        var levels = new Dictionary<RoomLevelId, RoomLevel>(RoomLevelArtworkExtractor.RetailLevels.Count);
        var doorLinks = new Dictionary<RoomLevelId, IReadOnlyDictionary<Position16<RoomBlocks>, int>>();
        foreach ((RoomLevelId level, int width) in RoomLevelArtworkExtractor.RetailLevels.OrderBy(item => item.Key.Name, StringComparer.Ordinal))
        {
            byte[] stream = RomDataReader.Decompress(cartridge, RoomLevelSourceDefinitions.Addresses[level]);
            levels.Add(level, RoomLevelStreamDecoder.Decode(level, stream, width, RoomLevelArtworkExtractor.RetailLevelAreas[level]));
            doorLinks.Add(level, RoomLevelStreamDecoder.DoorLinks(level, stream, width));
        }
        return new RoomLevelStreams(levels, RoomVisualLayoutSourceDefinitions.All, RoomDoorBlockExtractor.Decode(doorLinks),
            RoomDoorBlockExtractor.RetailUses);
    }
}
