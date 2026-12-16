using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// What bars the way to Mother Brain in a randomizer game with objectives (#5068), as Map Rando's room has it (its Mosaic's
/// <c>MOTHER BRAIN BOSS ROOM.xml</c>): a frame of the room's own blocks before its right door, and four columns of wall in it.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The column of the first of the blocks below, the first row of the columns of wall, and how many blocks tall they are.</summary>
    private const int BarrierLeft = 54, BarrierTop = 4, BarrierHeight = 6, BarrierColumns = 4;

    /// <summary>The block the columns of wall are of.</summary>
    private const int BarrierBlock = 0x30F;

    /// <summary>The frame's blocks: where each lies, and the cartridge's block it is, turned as it is turned.</summary>
    private static readonly (int Column, int Row, int Block, BlockMirroring Mirroring)[] BarrierFrame =
    [
        (53, 2, 0x2E9, BlockMirroring.Vertical), (54, 2, 0x2E6, BlockMirroring.None), (55, 2, 0x2E6, BlockMirroring.None), (56, 2, 0x2E6, BlockMirroring.None),
        (54, 3, 0x2E8, BlockMirroring.Vertical), (55, 3, 0x2E8, BlockMirroring.Vertical), (56, 3, 0x2E8, BlockMirroring.Vertical), (57, 3, 0x2E8, BlockMirroring.Vertical),
        (54, 10, 0x2E8, BlockMirroring.None), (55, 10, 0x2E8, BlockMirroring.None), (56, 10, 0x2E8, BlockMirroring.None), (57, 10, 0x2E8, BlockMirroring.None),
        (54, 11, 0x2E0, BlockMirroring.None), (55, 11, 0x2E0, BlockMirroring.None), (56, 11, 0x2E0, BlockMirroring.None), (57, 11, 0x2E0, BlockMirroring.None),
        (54, 12, 0x30F, BlockMirroring.None), (57, 12, 0x30F, BlockMirroring.None),
        (54, 13, 0x2E1, BlockMirroring.None), (57, 13, 0x2E1, BlockMirroring.None),
    ];

    /// <summary>Gives Mother Brain's room the patches "barrier_frame" and "barrier_1" to "barrier_4", the last of these the farthest from the door.</summary>
    private void WriteObjectiveBarriers(IEnumerable<(RoomDefinition Room, RoomStateSettings State)> states)
    {
        foreach ((RoomDefinition room, RoomStateSettings state) in states)
        {
            Layouts.Patch(room, state, "barrier_frame", new Position16<RoomBlocks>(0, 0),
                [.. BarrierFrame.Select(block => new EngineLayouts.PatchCell(block.Column, block.Row, RoomCollisionType.SolidBlock, block.Block, block.Mirroring))]);
            for (int column = 0; column < BarrierColumns; column++)
            {
                Layouts.Patch(room, state, $"barrier_{BarrierColumns - column}", new Position16<RoomBlocks>((ushort)(BarrierLeft + column), BarrierTop),
                    [.. Enumerable.Range(0, BarrierHeight).Select(row => new EngineLayouts.PatchCell(0, row, RoomCollisionType.SolidBlock, BarrierBlock, BlockMirroring.None))]);
            }
        }
    }
}
