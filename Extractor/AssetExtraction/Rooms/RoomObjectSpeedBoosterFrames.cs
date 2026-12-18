using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Extracted, replaceable Speed Booster bomb-reveal visual block, and the editable identity that names it.</summary>
public static partial class RoomObjectSpeedBoosterFrames
{

    /// <summary>The Speed Booster reveal as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Speed Booster", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The artwork identity of the bomb reveal of one Speed Booster block.</summary>
    internal const string BombRevealVisualId = "bomb-reveal";

    /// <summary>The one-block reveal's draw list, built from the block the game writes.</summary>
    internal static RoomObjectDrawLists.DrawList BombReveal =>
        RoomObjectShapeRun.DrawList(SpeedBoosterBlockObjectDrawDefinitions.BombRevealDraw, SpeedBoosterBlockObjectDrawDefinitions.BombRevealShape,
            RoomObjectShapeRun.Row(new(0, 0), 1));

    /// <summary>The sole bomb-reveal draw list.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All => [BombReveal];

    /// <summary>Accepts only the bomb-reveal draw and rejects unrelated PLM drawings.</summary>
    internal static string VisualId(RoomObjectDraw request) => request == SpeedBoosterBlockObjectDrawDefinitions.BombRevealDraw
        ? BombRevealVisualId
        : throw new InvalidDataException($"Speed Booster draw {request} has no visual ID.");
}
