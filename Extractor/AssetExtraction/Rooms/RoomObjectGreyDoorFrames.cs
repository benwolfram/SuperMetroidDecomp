using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the twenty grey-door and shared clear-cap frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectGreyDoorFrames
{

    /// <summary>The grey-door cap as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Grey-door", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>Enumerates all twenty authored cap records for artwork import and export.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            foreach (RoomObjectDraw draw in Draws())
            {
                yield return DrawListOf(draw);
            }
        }
    }

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the grey door cap draws.</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a grey door cap draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a grey door cap draw.");

    /// <summary>Builds the draw list of a recognized grey or cleared cap from how its cells collide.</summary>
    internal static bool TryGet(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        bool found = RoomObjectDrawIdentity.TryFrame<GreyDoorCaps.Draw>(request, out GreyDoorCaps.Draw cap);
        list = found ? RoomObjectShapeRun.DrawList(request, cap.Blocks, RoomObjectShapeRun.Line(cap.LineAxis, cap.Blocks)) : default;
        return found;
    }

    /// <summary>Names a cleared opening or grey cap by direction and what it shows (#1994).</summary>
    internal static string VisualId(RoomObjectDraw request)
    {
        if (!RoomObjectDrawIdentity.TryFrame<GreyDoorCaps.Draw>(request, out var draw))
            throw new InvalidDataException($"Grey-door draw {request} has no visual ID.");
        string direction = DoorCapOrientations.VisualName(draw.Orientation);
        return draw.IsCleared ? $"clear-{direction}" : $"grey-{direction}-{DoorCapLookNames.VisualName(draw.Look)}";
    }

    /// <summary>The four cleared openings, then each facing's grey cap closed and sliding aside.</summary>
    private static IEnumerable<RoomObjectDraw> Draws()
    {
        foreach (ColoredDoorOrientation orientation in DoorCapOrientations.InTableOrder)
            yield return GreyDoorCaps.Family.Of(GreyDoorCaps.Draw.ClearedOf(orientation));
        foreach (ColoredDoorOrientation orientation in DoorCapOrientations.InTableOrder)
            foreach (DoorCapLook look in DoorCaps.OpeningLooks)
                yield return GreyDoorCaps.Family.Of(new GreyDoorCaps.Draw(orientation, look));
    }
}
