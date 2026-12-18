using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The extracted room background character sheets, which the extractor composes the rooms' pre-coloured pictures
/// from (#1392, #1466); gameplay reads none.
/// </summary>
public sealed partial class RoomCharacterAtlases
{
    /// <summary>Copied lookup by character sheet; the RoomCharacterAtlas instances are shared and immutable.</summary>
    internal readonly Dictionary<RoomCharacterSet, RoomCharacterAtlas> byRoomCharacterSet;

    /// <summary>Copies the lookup and requires an entry for every retail graphics set's character sheet.</summary>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    /// <exception cref="InvalidDataException">A graphics set's character sheet is missing or null.</exception>
    public RoomCharacterAtlases(RoomCharacterAtlas cre,
        IReadOnlyDictionary<RoomCharacterSet, RoomCharacterAtlas> sheets)
    {
        Cre = Ensure.NotNull(cre);
        Ensure.NotNull(sheets);
        foreach (TilesetDefinition tileset in RoomTilesets.All)
        {
            RoomCharacterSet required = tileset.Characters;
            if (!sheets.TryGetValue(required, out RoomCharacterAtlas? value) || value is null)
                throw new InvalidDataException($"RoomCharacterAtlases lacks graphics set {tileset.GraphicsSet}'s {required}.");
        }
        byRoomCharacterSet = new Dictionary<RoomCharacterSet, RoomCharacterAtlas>(sheets);
    }

    /// <summary>The common room elements, shared by every graphics set.</summary>
    public RoomCharacterAtlas Cre { get; }

    /// <summary>The extracted RoomCharacterAtlas for <paramref name="set"/>.</summary>
    /// <exception cref="InvalidDataException">None is extracted for <paramref name="set"/>.</exception>
    public RoomCharacterAtlas Get(RoomCharacterSet set) =>
        byRoomCharacterSet.TryGetValue(set, out RoomCharacterAtlas? value)
            ? value
            : throw new InvalidDataException($"No RoomCharacterAtlas is installed for {set}.");
}
