using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The extracted pictures of the blocks room-object setups and block reactions write of their own accord (#1580): for
/// each <see cref="RoomObjectSetupBlock"/>, the block of the room's block sheet it shows and how that block is mirrored.
/// The extractor pictures every one; the game shows it as extracted. How each collides stays with the setup that writes it.
/// </summary>
public sealed partial class RoomObjectSetupBlocks
{
    /// <summary>Holds the pictures, which the extractor has checked name every setup block once.</summary>
    /// <param name="blocks">What each setup block shows, owned by these pictures.</param>
    internal RoomObjectSetupBlocks(IReadOnlyDictionary<RoomObjectSetupBlock, RoomBlockAppearance> blocks) =>
        All = Ensure.NotNull(blocks);

    /// <summary>What every setup block shows.</summary>
    internal IReadOnlyDictionary<RoomObjectSetupBlock, RoomBlockAppearance> All { get; }
}
