using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms;

/// <summary>Complete extracted room-layout artwork selected by the room state's level.</summary>
public sealed partial class RoomLevelArtworks
{
    /// <summary>Validated level selection for all extracted room-level visual planes.</summary>
    internal readonly Dictionary<RoomLevelId, RoomLevelArtwork> layouts;

    /// <summary>Copies a level-keyed extraction and requires each of <paramref name="requiredLevels"/> to have a matching non-null layout.</summary>
    /// <param name="layouts">Initial visual layouts keyed by their own <see cref="RoomLevelArtwork.Level"/>.</param>
    /// <param name="requiredLevels">Every room level the assets must cover.</param>
    /// <exception cref="InvalidDataException">A value is null, its level differs from its key, or a required level is absent.</exception>
    public RoomLevelArtworks(IReadOnlyDictionary<RoomLevelId, RoomLevelArtwork> layouts,
        IEnumerable<RoomLevelId> requiredLevels)
    {
        Ensure.NotNull(layouts);
        this.layouts = new Dictionary<RoomLevelId, RoomLevelArtwork>(layouts);
        foreach ((RoomLevelId level, RoomLevelArtwork layout) in this.layouts)
            if (layout is null || layout.Level != level)
                throw new InvalidDataException(
                    $"Room visual layout key {level} must contain its matching nonnull layout.");
        foreach (RoomLevelId level in Ensure.NotNull(requiredLevels))
            if (!this.layouts.ContainsKey(level))
                throw new InvalidDataException(
                    $"Decoded room visual layouts lack required level {level}.");
    }

    /// <summary>Resolves extracted initial artwork by the room state's level, without selecting room state or reading game data.</summary>
    /// <param name="level">The level the room state names, used as the assets key.</param>
    /// <returns>The matching validated visual layout.</returns>
    /// <exception cref="InvalidDataException">The requested level is not extracted.</exception>
    public RoomLevelArtwork Get(RoomLevelId level) =>
        layouts.TryGetValue(level, out RoomLevelArtwork? layout)
            ? layout
            : throw new InvalidDataException(
                $"Decoded room visual layouts lack level {level}.");
}
