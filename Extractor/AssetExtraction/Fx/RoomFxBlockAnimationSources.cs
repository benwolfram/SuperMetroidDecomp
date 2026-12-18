using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Fx;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>
/// Maps the room-FX atlas's picture identities to where the cartridge stores their characters (#1415): the only place
/// the extractor knows the bank-$87 artwork addresses the runtime atlas used to be keyed by.
/// </summary>
internal static partial class RoomFxBlockAnimationSources
{
    /// <summary>Where the cartridge stores <paramref name="segment"/>'s characters.</summary>
    internal static SnesAddress Of(RoomFxAtlasSegment segment) => segment switch
    {
        RoomFxAtlasSegment.Image image => Of(image.Picture),
        RoomFxAtlasSegment.TourianStatueStrip => RoomFxBlockAnimationSourceDefinitions.TourianStatueStrip,
        _ => throw new InvalidDataException($"Undefined room-FX atlas segment {segment}."),
    };

    /// <summary>Where the cartridge stores <paramref name="image"/>'s characters: its object's first picture, then one frame transfer further per picture.</summary>
    /// <exception cref="InvalidDataException">The object has no pictures in the atlas.</exception>
    internal static SnesAddress Of(AnimatedTileImage image)
    {
        (SnesAddress first, int byteCount) = image.Object switch
        {
            BlockAnimation.HorizontalSpikes => Simple(RoomFxBlockAnimationSourceDefinitions.HorizontalSpikes),
            BlockAnimation.VerticalSpikes => Simple(RoomFxBlockAnimationSourceDefinitions.VerticalSpikes),
            BlockAnimation.CrateriaLake => Simple(RoomFxBlockAnimationSourceDefinitions.CrateriaLake),
            BlockAnimation.BrinstarMouth => Simple(RoomFxBlockAnimationSourceDefinitions.BrinstarMouth),
            BlockAnimation.WreckedShipScreen => Simple(RoomFxBlockAnimationSourceDefinitions.WreckedShipScreen),
            BlockAnimation.MaridiaSandCeiling => Simple(RoomFxBlockAnimationSourceDefinitions.MaridiaSandCeiling),
            BlockAnimation.MaridiaSandFalling => Simple(RoomFxBlockAnimationSourceDefinitions.MaridiaSandFalling),
            BlockAnimation.Lava => Simple(RoomFxBlockAnimationSourceDefinitions.Lava),
            BlockAnimation.Acid => Simple(RoomFxBlockAnimationSourceDefinitions.Acid),
            BlockAnimation.Rain => Simple(RoomFxBlockAnimationSourceDefinitions.Rain),
            BlockAnimation.Spores => Simple(RoomFxBlockAnimationSourceDefinitions.Spores),
            BlockAnimation.WreckedShipTreadmillRightwards => new PictureRun(
                RoomFxBlockAnimationSourceDefinitions.WreckedShipTreadmill, RoomFxBlockAnimationLoops.TreadmillFrameByteCount),
            BlockAnimation.WreckedShipTreadmillLeftwards or BlockAnimation.TourianStatuePhantoon or BlockAnimation.TourianStatueRidley
                or BlockAnimation.TourianStatueKraid or BlockAnimation.TourianStatueDraygon
                => throw new InvalidDataException($"{image.Object} has no pictures in the room-FX atlas."),
            _ => throw new InvalidDataException($"Undefined room-FX object {image.Object}."),
        };
        return first.AddWithinBank(image.Index * byteCount);

        PictureRun Simple(SnesAddress start) =>
            new(start, RoomFxBlockAnimationLoops.Require(image.Object).PictureByteCount);
    }

    /// <summary>An object's first picture and the bytes between consecutive pictures.</summary>
    private readonly partial record struct PictureRun(SnesAddress First, int ByteCount);
}
