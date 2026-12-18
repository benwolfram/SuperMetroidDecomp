using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Extracted, replaceable bomb and contact-crumble restore visuals, and the editable identities that name them.</summary>
public static partial class RoomObjectLinkedRestoreFrames
{

    /// <summary>The arrangements of each kind's restorations in the order the extractor publishes them: side by side, stacked, square.</summary>
    private static readonly BlockArrangement[] ExportOrder = [BlockArrangement.Horizontal, BlockArrangement.Vertical, BlockArrangement.Square];

    /// <summary>The bomb blocks' restorations, in the order the extractor publishes them.</summary>
    internal static IReadOnlyList<RoomObjectFrameDraw<BombBlockRestoreDraw>> BombBlockRestorations { get; } =
        [.. ExportOrder.Select(layout => LinkedRestoreObjectFamily.BombBlockDraws.Of(new BombBlockRestoreDraw(layout)))];

    /// <summary>The contact crumble blocks' restorations, in the order the extractor publishes them.</summary>
    internal static IReadOnlyList<RoomObjectFrameDraw<ContactCrumbleRestoreDraw>> ContactCrumbleRestorations { get; } =
        [.. ExportOrder.Select(layout => LinkedRestoreObjectFamily.ContactCrumbleDraws.Of(new ContactCrumbleRestoreDraw(layout)))];

    /// <summary>
    /// The linked restoration as the extractor pictures them: every frame's geometry and published name. It reads the
    /// restorations as it is built, so they are declared before it.
    /// </summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Linked restore", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The three bomb-block and three contact-crumble restoration layouts, bomb blocks first.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All =>
        BombBlockRestorations.Select(Export).Concat(ContactCrumbleRestorations.Select(Export));

    /// <summary>Builds the draw list of the bomb-block restoration <paramref name="draw"/>.</summary>
    internal static RoomObjectDrawLists.DrawList Export(RoomObjectFrameDraw<BombBlockRestoreDraw> draw) =>
        RoomObjectShapeRun.DrawList(Ensure.NotNull(draw), draw.Frame.Blocks, RoomObjectShapeRun.Arrangement(draw.Frame.Layout));

    /// <summary>Builds the draw list of the contact crumble restoration <paramref name="draw"/>.</summary>
    internal static RoomObjectDrawLists.DrawList Export(RoomObjectFrameDraw<ContactCrumbleRestoreDraw> draw) =>
        RoomObjectShapeRun.DrawList(Ensure.NotNull(draw), draw.Frame.Blocks, RoomObjectShapeRun.Arrangement(draw.Frame.Layout));

    /// <summary>Maps a restoration draw to its bomb or crumble artwork key and rejects other draws.</summary>
    internal static string VisualId(RoomObjectDraw draw) => draw switch
    {
        RoomObjectFrameDraw<BombBlockRestoreDraw> { Frame.Layout: BlockArrangement.Horizontal } => "bomb-horizontal",
        RoomObjectFrameDraw<BombBlockRestoreDraw> { Frame.Layout: BlockArrangement.Vertical } => "bomb-vertical",
        RoomObjectFrameDraw<BombBlockRestoreDraw> { Frame.Layout: BlockArrangement.Square } => "bomb-square",
        RoomObjectFrameDraw<ContactCrumbleRestoreDraw> { Frame.Layout: BlockArrangement.Horizontal } => "crumble-horizontal",
        RoomObjectFrameDraw<ContactCrumbleRestoreDraw> { Frame.Layout: BlockArrangement.Vertical } => "crumble-vertical",
        RoomObjectFrameDraw<ContactCrumbleRestoreDraw> { Frame.Layout: BlockArrangement.Square } => "crumble-square",
        _ => throw new InvalidDataException($"{draw} is not a linked restoration draw."),
    };

}
