using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Extracted, replaceable Maridia elevatube PLM visual block, and the editable identity that names it.</summary>
public static partial class RoomObjectMaridiaElevatubeFrames
{

    /// <summary>The Maridia elevatube as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Maridia elevatube", AllDraws, DrawVisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>Stable asset identity assigned to the elevatube's one-block artwork.</summary>
    internal const string VisualId = "elevatube-block";

    /// <summary>The elevatube's one-block draw list, built from the block the game writes.</summary>
    internal static RoomObjectDrawLists.DrawList BlockDrawList =>
        RoomObjectShapeRun.DrawList(MaridiaElevatubeObjectDefinitions.BlockDraw, MaridiaElevatubeObjectDefinitions.Shape,
            RoomObjectShapeRun.Row(new(0, 0), 1));

    /// <summary>The sole elevatube draw list.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> AllDraws => [BlockDrawList];

    /// <summary>Maps the elevatube draw to its asset identity and rejects unrelated draws.</summary>
    internal static string DrawVisualId(RoomObjectDraw request) => request == MaridiaElevatubeObjectDefinitions.BlockDraw
        ? VisualId
        : throw new InvalidDataException($"Maridia elevatube draw {request} has no visual ID.");
}
