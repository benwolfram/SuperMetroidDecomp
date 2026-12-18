using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the frame Samus is shown in at each swing direction, never the physical body placement associated with it.</summary>
internal static partial class GrappleSwingFrameExtractor
{
    /// <summary>
    /// The displayed Samus frame of each grapple swing direction from the cartridge's 256-entry selection by angle
    /// at $9B:C1C2–C2C1. Every angle selects the frame of the swing direction nearest it, so each direction's frame is
    /// read once and every other angle of the direction must select the same frame.
    /// </summary>
    /// <param name="bus">Non-null cartridge source supplying one visual frame selector for each high byte of the native swing angle.</param>
    /// <exception cref="InvalidDataException">Two angles of one swing direction select different frames, or a frame is no swing direction's.</exception>
    /// <remarks>This is an orientation-art selection, not a physical body-offset table; extraction does not modify swing geometry or facing.</remarks>
    internal static GrappleSwingFrames Decode(ICartridgeSource bus)
    {
        var frames = new Dictionary<int, int>();
        for (int angle = 0; angle < CartridgeAngleCount; angle++)
        {
            int frame = bus.ReadCartridgeByte(SamusSourceDefinitions.GrappleSwingFrameByAngle.Value + angle);
            int direction = GrappleSwingDirection.Nearest(new TrigonometryAngle(angle)).Number;
            if (frames.TryGetValue(direction, out int chosen) && chosen != frame)
                throw new InvalidDataException(
                    $"Grapple swing angle {angle} selects frame {frame}, but its swing direction {direction} already selects frame {chosen}.");
            frames[direction] = frame;
        }

        return new(GrappleSwingDirection.All.ToDictionary(direction => direction, direction =>
            frames.TryGetValue(direction.Number, out int frame)
                ? frame is >= 0 and < GrappleSwingDirection.Count
                    ? new GrappleSwingPicture(GrappleSwingDirection.FromNumber(frame))
                    : throw new InvalidDataException($"Grapple swing direction {direction.Number} selects frame {frame}, no swing direction's.")
                : throw new InvalidDataException($"Grapple swing direction {direction.Number} holds no angle.")));
    }

    /// <summary>The cartridge's frame selection holds one entry for each high byte of the swing angle.</summary>
    private const int CartridgeAngleCount = 256;
}
