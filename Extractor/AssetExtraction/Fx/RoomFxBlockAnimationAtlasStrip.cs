using SuperMetroid.Core.Fx;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>
/// The extractor's room-FX atlas PNG (#1409): its file name, pixel geometry and the stable order of the character segments
/// it holds. Only the extractor reads and writes
/// the file, and composes room sheets from its compiled characters (<see cref="RoomFxBlockAnimationAtlasFormat"/>).
/// </summary>
public static partial class RoomFxBlockAnimationAtlasStrip
{
    /// <summary>
    /// Stable PNG strip order: existing simple frames, treadmills, the statue strip, spores, the horizontal spikes, then
    /// the vertical spikes, Crateria's lake, Brinstar's mouth and the Wrecked Ship's screen.
    /// </summary>
    public static IEnumerable<RoomFxAtlasSegment> Segments => EnumerateSegments();

    /// <summary>Yields atlas segments in stable PNG order and checks that their combined byte count matches the extracted geometry.</summary>
    private static IEnumerable<RoomFxAtlasSegment> EnumerateSegments()
    {
        int total = 0;
        IEnumerable<RoomFxAtlasSegment>[] strip =
        [
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.MaridiaSandCeiling)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.MaridiaSandFalling)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.Lava)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.Acid)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.Rain)),
            Treadmill(BlockAnimation.WreckedShipTreadmillRightwards),
            [new RoomFxAtlasSegment.TourianStatueStrip()],
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.Spores)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.HorizontalSpikes)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.VerticalSpikes)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.CrateriaLake)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.BrinstarMouth)),
            Frames(RoomFxBlockAnimationLoops.Require(BlockAnimation.WreckedShipScreen)),
        ];
        foreach (RoomFxAtlasSegment segment in strip.SelectMany(part => part))
        {
            total += segment.ByteCount;
            yield return segment;
        }
        if (total != RoomFxBlockAnimationAtlasFormat.TotalByteCount)
            throw new InvalidOperationException("Compiled room-FX atlas segments do not match the PNG geometry.");

        // Each distinct picture once: the last spike step reuses a picture already present in the strip.
        static IEnumerable<RoomFxAtlasSegment> Frames(BlockAnimation definition) =>
            definition.Images.Select(image => new RoomFxAtlasSegment.Image(image, definition.PictureByteCount));

        // The treadmill's frames, each its own picture.
        static IEnumerable<RoomFxAtlasSegment> Treadmill(BlockAnimation treadmill) =>
            Enumerable.Range(0, RoomFxBlockAnimationAtlasFormat.TreadmillFrameCount).Select(frame =>
                new RoomFxAtlasSegment.Image(treadmill.TreadmillImage(frame), RoomFxBlockAnimationLoops.TreadmillFrameByteCount));
    }
}
