using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads the colours of Mother Brain's death from the cartridge: the body's and back legs' fade and the corpse's.</summary>
public static partial class MotherBrainDeathColorExtractor
{
    /// <summary>Each of the sixteen stages of the body's fade, body and back legs, and each of the eight of the corpse's.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static MotherBrainDeathColorCatalog Decode(ISnesAddressSpace bus) => new(
        [.. Enumerable.Range(0, MotherBrainDeathColorFormat.BodyFadeFrameCount).Select(frame =>
        {
            int source = MotherBrainSourceDefinitions.Death.BodyFadeColors(frame);
            return new MotherBrainDeathFadeStage(
                CartridgeColours.Row(bus, source, MotherBrainDeathColorFormat.BodyColorCount, "Mother Brain death"),
                CartridgeColours.Row(bus, source + MotherBrainDeathColorFormat.BodyColorCount * sizeof(ushort),
                    MotherBrainDeathColorFormat.BodyColorCount, "Mother Brain death"));
        })],
        [.. Enumerable.Range(0, MotherBrainDeathColorFormat.CorpseFadeFrameCount).Select(frame => CartridgeColours.Row(bus,
            MotherBrainSourceDefinitions.Death.CorpseFadeColors(frame), MotherBrainDeathColorFormat.CorpseColorCount, "Mother Brain death"))]);
}
