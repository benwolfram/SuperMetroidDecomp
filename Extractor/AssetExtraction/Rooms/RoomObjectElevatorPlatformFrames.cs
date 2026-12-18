using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the three elevator-platform frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectElevatorPlatformFrames
{

    /// <summary>The platform's frames in the extracted file's order (#2567): dim, glowing, bright.</summary>
    private static readonly IReadOnlyList<ElevatorPlatformDraw> FrameOrder = Ensure.EveryMemberOnce<ElevatorPlatformDraw>(
    [
        ElevatorPlatformDraw.Dim,
        ElevatorPlatformDraw.Glowing,
        ElevatorPlatformDraw.Bright,
    ]);

    /// <summary>The elevator-platform as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Elevator platform", DrawLists, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The draw lists of the three platform frames in order.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> DrawLists
    {
        get
        {
            foreach (ElevatorPlatformDraw platform in FrameOrder)
            {
                yield return DrawListOf(ElevatorPlatformDraws.Family.Of(platform));
            }
        }
    }

    /// <summary>Maps a platform draw to its stable artwork identifier.</summary>
    internal static string VisualId(RoomObjectDraw request) =>
        ElevatorPlatformDrawKeys.Written.Of(RoomObjectDrawIdentity.FrameOf<ElevatorPlatformDraw>(request, "elevator-platform draw list"));

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the elevator platform draws.</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a elevator platform draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGetDraw(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a elevator platform draw.");

    /// <summary>
    /// The draw list of a platform frame (#1862): its block shape written as its two upper edge blocks, the object's and
    /// the one three right of it, then the four-block row below them.
    /// </summary>
    internal static bool TryGetDraw(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        if (!RoomObjectDrawIdentity.TryShape(ElevatorPlatformDraws.Family, request, out RoomBlockShape? shape))
        {
            list = default;
            return false;
        }
        list = RoomObjectShapeRun.DrawList(request, shape, RoomObjectShapeRun.Row(new(0, 0), 1), RoomObjectShapeRun.Row(new(3, 0), 1),
            RoomObjectShapeRun.Row(new(0, 1), 4));
        return true;
    }
}
