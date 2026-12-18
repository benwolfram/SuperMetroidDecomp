using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>The room blocks, block behaviours and heights the Chozo statues' hands, slopes and acid use.</summary>
internal static partial class ChozoStatueRoomDefinitions
{
    /// <summary>
    /// How far below the Wrecked Ship statue's middle, in pixels, its footsteps land: where a footstep probes the floor and
    /// where its spike-footstep dust appears.
    /// </summary>
    public const int FootstepDepth = 28;

    /// <summary>
    /// The first of the two slope blocks the Wrecked Ship statue opens and closes in the Bowling Alley; the second is the
    /// block to its right, on the same row.
    /// </summary>
    public static readonly Position16<RoomBlocks> FirstSlopeBlock = new(36, 29);

    /// <summary>The slope written at the first slope block: a slope rising one pixel a column.</summary>
    public static readonly RoomBlockBehavior FirstSlopeBehavior = RoomBlockBehavior.Sloping(new SlopeGeometry(SlopeShapeDefinitions.UnitRise, BlockMirroring.None));

    /// <summary>The slope written at the adjacent slope block: a flat surface at the block's top.</summary>
    public static readonly RoomBlockBehavior SecondSlopeBehavior = RoomBlockBehavior.Sloping(new SlopeGeometry(SlopeShapeDefinitions.Solid, BlockMirroring.None));

    /// <summary>The Power Bomb block whose breaking open triggers the Lower Norfair hand.</summary>
    public static readonly Position16<RoomBlocks> LowerNorfairTriggerBlock = new(4, 8);

    /// <summary>The Wrecked Ship hand's trigger block, where the hand room object is also placed.</summary>
    public static readonly Position16<RoomBlocks> WreckedShipHandBlock = new(74, 23);

    /// <summary>The block where the Wrecked Ship statue's slope-access room objects are placed.</summary>
    public static readonly Position16<RoomBlocks> WreckedShipSlopeAccessBlock = new(23, 29);

    /// <summary>The block where the Lower Norfair hand and room-plug room objects are placed.</summary>
    public static readonly Position16<RoomBlocks> LowerNorfairHandBlock = new(12, 29);
}
