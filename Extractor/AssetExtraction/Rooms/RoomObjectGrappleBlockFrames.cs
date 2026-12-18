using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the five breakable Grapple-block frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectGrappleBlockFrames
{

    /// <summary>The Grapple block's frames in their authored order (#2567): intact, its rock, pieces and dust, then blank air.</summary>
    private static readonly IReadOnlyList<GrappleBlockDraw> FrameOrder = Ensure.EveryMemberOnce<GrappleBlockDraw>(
    [
        GrappleBlockDraw.Intact,
        GrappleBlockDraw.Rock,
        GrappleBlockDraw.Pieces,
        GrappleBlockDraw.Dust,
        GrappleBlockDraw.Blank,
    ]);
    /// <summary>The Grapple-block as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Grapple-block", Frames, draw => VisualId(RoomObjectDrawIdentity.FrameOf<GrappleBlockDraw>(draw, "Grapple-block")));

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The published artwork identity of a Grapple-block draw.</summary>
    internal static string VisualId(GrappleBlockDraw frame) => frame switch
    {
        GrappleBlockDraw.Intact => "intact",
        GrappleBlockDraw.Rock => "rock",
        GrappleBlockDraw.Pieces => "pieces",
        GrappleBlockDraw.Dust => "dust",
        GrappleBlockDraw.Blank => "blank",
        _ => throw new InvalidOperationException($"Undefined {nameof(GrappleBlockDraw)} {frame}."),
    };

    /// <summary>Enumerates the intact Grapple block, its rock, pieces and dust, and blank air in authored order.</summary>
    internal static IEnumerable<RoomObjectGrappleBlockDrawDefinitions.DrawnBlock> All
    {
        get
        {
            foreach (GrappleBlockDraw frame in FrameOrder)
                yield return GrappleBlockObjectDraws.Drawn(frame);
        }
    }

    /// <summary>Every Grapple-block frame's one-block draw list, built from the collision the game writes.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> Frames =>
        All.Select(draw => RoomObjectDrawListExport.SingleRun(GrappleBlockObjectDraws.Family.Of(draw.Draw), RoomObjectRunDirection.Horizontal, [draw.Collision]));
}
