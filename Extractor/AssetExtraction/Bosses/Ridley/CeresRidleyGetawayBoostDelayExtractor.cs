using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using static SuperMetroid.AssetExtraction.CartridgeTables.CeresSourceDefinitions.FloorAnimation;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>
/// Reads the Speed Booster delays the getaway's wing frames leave behind (#1338, #1479) from the cartridge. The unauthored cadence's stream word names a place in the floor update queue;
/// the getaway queues a capsule frame's descriptors and then a wing frame's there, so the delays are the bytes of the
/// wing's list that land where the cadence reads. The capsule's descriptors, the zero byte after them and the cleared
/// first word all end before that place, so a capsule-only frame leaves the delays as they were and each wing frame's
/// delays depend on that frame alone.
/// </summary>
public static partial class CeresRidleyGetawayBoostDelayExtractor
{
    /// <summary>The value a list's control byte holds after its last descriptor.</summary>
    private const int ListEnd = 0;

    /// <summary>Each wing frame's delays, ten by running frame.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">
    /// A floor update list holds other than its count of descriptors, the cadence's stream word does not name the
    /// queue, the cadence reads past the wing's descriptors, or a delay is longer than the cadence allows.
    /// </exception>
    internal static CeresRidleyGetawayBoostDelays Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        ICartridgeSource cartridge = bus;
        foreach (SnesAddress capsule in CapsuleFrames)
            RequireRuns(cartridge, capsule, CapsuleRunCount);
        int capsuleBytes = CapsuleRunCount * DescriptorBytes;
        int wingStart = FirstQueueByte(cartridge) - capsuleBytes;
        // The capsule's list and the zero written after it end before the cadence's first byte, and its last byte lies
        // within the wing's descriptors.
        if (wingStart <= 0 || wingStart + UnauthoredBoostCadence.FrameCount > WingRunCount * DescriptorBytes)
            throw new InvalidDataException("The unauthored Speed Booster cadence does not read the getaway wing's descriptors alone.");
        Dictionary<CeresFloorActorPicture, IReadOnlyList<int>> wings = WingFrames.ToDictionary(wing => wing.Key, wing =>
        {
            RequireRuns(cartridge, wing.Value, WingRunCount);
            int[] delays = [.. Enumerable.Range(0, UnauthoredBoostCadence.FrameCount)
                .Select(frame => (int)cartridge.ReadCartridgeByte((int)wing.Value.AddWithinBank(wingStart + frame)))];
            foreach (int delay in delays)
            {
                if (delay > UnauthoredBoostCadence.LongestDelay)
                    throw new InvalidDataException(
                        $"Ceres Ridley wing frame {wing.Key} leaves a {delay}-tick delay, outside 0 through {UnauthoredBoostCadence.LongestDelay}.");
            }
            return (IReadOnlyList<int>)delays;
        });
        return new CeresRidleyGetawayBoostDelays(wings[CeresFloorActorPicture.WingsRaised], wings[CeresFloorActorPicture.WingsLowered]);
    }
    /// <summary>
    /// Where in the floor update queue the unauthored cadence's first delay lies: its stream word names a bank-$91 place
    /// below the cartridge half, which shows the queue.
    /// </summary>
    /// <exception cref="InvalidDataException">The stream word names no place whose ten delays lie in the queue.</exception>
    private static int FirstQueueByte(ICartridgeSource cartridge)
    {
        int position = RomDataReader.ReadWordFixedBank(cartridge, SamusSourceDefinitions.UnauthoredBoostStreamWord);
        int queueByte = position - QueueStart;
        if (position >= SamusSourceDefinitions.CartridgeWindowStart || queueByte < 0 || queueByte + UnauthoredBoostCadence.FrameCount > QueueBytes)
            throw new InvalidDataException($"The unauthored Speed Booster stream word ${position:X4} does not name the floor update queue.");
        return queueByte;
    }

    /// <summary>Requires <paramref name="list"/> to hold exactly <paramref name="runs"/> descriptors before its end.</summary>
    /// <exception cref="InvalidDataException">The list ends early or holds more.</exception>
    private static void RequireRuns(ICartridgeSource cartridge, SnesAddress list, int runs)
    {
        for (int run = 0; run < runs; run++)
        {
            if (cartridge.ReadCartridgeByte((int)list.AddWithinBank(run * DescriptorBytes)) == ListEnd)
                throw new InvalidDataException($"Ceres floor update list {list} ends after {run} of its {runs} descriptors.");
        }
        if (cartridge.ReadCartridgeByte((int)list.AddWithinBank(runs * DescriptorBytes)) != ListEnd)
            throw new InvalidDataException($"Ceres floor update list {list} holds more than {runs} descriptors.");
    }
}
