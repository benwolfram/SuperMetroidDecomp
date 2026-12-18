using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the open, half-closed and closed frames of Mother Brain's escape gate (#1557).</summary>
public static partial class RoomObjectEscapeGateFrames
{

    /// <summary>The gate frames in the extracted file's order (#2567): open, half closed, closed.</summary>
    private static readonly IReadOnlyList<MotherBrainEscapeGateDraw> FrameOrder = Ensure.EveryMemberOnce<MotherBrainEscapeGateDraw>(
    [
        MotherBrainEscapeGateDraw.Open,
        MotherBrainEscapeGateDraw.HalfClosed,
        MotherBrainEscapeGateDraw.Closed,
    ]);

    /// <summary>The gate as the extractor pictures it: every frame's geometry and published name, keyed by the frame's draw.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        new("Escape-gate", Layouts());

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>
    /// Every gate frame's geometry as the cartridge writes it: one four-cell column from the origin, each cell colliding
    /// as the game's block shape for the frame says (#1608).
    /// </summary>
    private static List<RoomObjectFamilyFrame<RoomObjectDraw>> Layouts()
    {
        var layouts = new List<RoomObjectFamilyFrame<RoomObjectDraw>>();
        foreach (MotherBrainEscapeGateDraw frame in FrameOrder)
        {
            RoomObjectDraw draw = MotherBrainEscapeGateDraws.Family.Of(frame);
            if (!RoomObjectDrawIdentity.TryShape(MotherBrainEscapeGateDraws.Family, draw, out RoomBlockShape? shape))
                throw new InvalidOperationException($"Escape-gate frame {frame} has no shape.");
            layouts.Add(new(draw, RoomObjectShapeRun.Layout(draw, shape, RoomObjectShapeRun.Column(Offset16<RoomBlocks>.Zero, 4)),
                MotherBrainEscapeGateDrawKeys.Written.Of(frame)));
        }
        return layouts;
    }
}
