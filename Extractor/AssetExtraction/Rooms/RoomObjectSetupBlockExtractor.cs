using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The pictures of the blocks room-object setups and block reactions write of their own accord (#1580): the bomb,
/// crumble, Speed Booster, shot, Power Bomb and Super Missile blocks' parents, the struck rescue wall and the Wrecked
/// Ship treadmill's row. Each is read from the level word its setup writes, whose collision is checked against the
/// collision the game gives it.
/// </summary>
internal static partial class RoomObjectSetupBlockExtractor
{
    /// <summary>The setup blocks in their written-out order (#2567): the six block parents, the struck critter wall, then the treadmill idle and running.</summary>
    private static readonly IReadOnlyList<RoomObjectSetupBlock> EntryOrder = Ensure.EveryMemberOnce<RoomObjectSetupBlock>(
    [
        RoomObjectSetupBlock.BombBlockParent,
        RoomObjectSetupBlock.CrumbleBlockParent,
        RoomObjectSetupBlock.SpeedBoosterBlockParent,
        RoomObjectSetupBlock.ShotBlockParent,
        RoomObjectSetupBlock.PowerBombBlockParent,
        RoomObjectSetupBlock.SuperMissileBlockParent,
        RoomObjectSetupBlock.CritterWallStruck,
        RoomObjectSetupBlock.TreadmillIdle,
        RoomObjectSetupBlock.TreadmillRunning,
    ]);

    /// <summary>Every setup block's picture, decoded from the level words its setups write.</summary>
    /// <exception cref="InvalidDataException">A setup's word collides differently, two setups of one block disagree, or a block that keeps the struck block's mirroring is mirrored.</exception>
    internal static RoomObjectSetupBlocks Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new RoomObjectSetupBlocks(EntryOrder.ToDictionary(block => block, block => Picture(bus, block)));
    }

    /// <summary>
    /// The collision the level word holding <paramref name="block"/> carries: the treadmill's row words carry the row's own
    /// collision; every other setup combines the block it substitutes with the struck block's collision, so its word
    /// carries none of its own.
    /// </summary>
    private static RoomCollisionType WordCollision(RoomObjectSetupBlock block) =>
        Ensure.Listed(RoomObjectSetupBlockDefinitions.Blocks, block).WordCollision;

    /// <summary>Whether the game shows <paramref name="block"/> with the struck block's own mirroring, so its picture names a block only.</summary>
    private static bool KeepsStruckMirroring(RoomObjectSetupBlock block) =>
        Ensure.Listed(RoomObjectSetupBlockDefinitions.Blocks, block).KeepsStruckMirroring;

    /// <summary>
    /// Reads every level word that holds <paramref name="block"/>, checks each carries the collision the game gives it
    /// and that they agree, and pictures what the block shows.
    /// </summary>
    /// <exception cref="InvalidDataException">A word collides differently, the words disagree, or the block is mirrored where it may not be.</exception>
    private static RoomBlockAppearance Picture(ISnesAddressSpace bus, RoomObjectSetupBlock block)
    {
        // Every setup block has at least one level word: the first decides the picture, and the rest must agree with it.
        IReadOnlyList<SnesAddress> words = RoomObjectSetupBlockSourceDefinitions.Words[block];
        RoomBlockAppearance picture = Shown(words[0]);
        foreach (SnesAddress address in words.Skip(1))
        {
            if (Shown(address) != picture)
                throw new InvalidDataException($"Room-object setup block {block} shows a different block at {address}.");
        }
        if (KeepsStruckMirroring(block) && picture.Mirroring != BlockMirroring.None)
            throw new InvalidDataException($"Room-object setup block {block} is mirrored, but keeps the struck block's mirroring.");
        return picture;

        RoomBlockAppearance Shown(SnesAddress address)
        {
            RoomTerrainBlock written = RoomLevelWordCodec.Decode(bus.ReadCartridgeWordFixedBank((int)address));
            if (written.Collision != WordCollision(block))
                throw new InvalidDataException($"Room-object setup block {block} collides differently at {address}.");
            return written.Appearance;
        }
    }

}
