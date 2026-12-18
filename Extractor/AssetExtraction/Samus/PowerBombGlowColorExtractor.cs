using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;

using SuperMetroid.Core.Compatibility;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the Power Bomb explosion's glow colours from the cartridge, not its radius or HDMA.</summary>
/// <remarks>The one decoder of the cartridge's three-byte fixed-colour triplets: each byte keeps its low five bits.</remarks>
public static partial class PowerBombGlowColorExtractor
{
        /// <summary>The five-bit channel in each stored fixed-colour byte.</summary>
        internal const int ComponentMask = 0b1_1111;

    /// <summary>The glow colours of the pre-explosion flash and of the explosion.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static PowerBombGlowColorSet Decode(ISnesAddressSpace bus) =>
        new(Read(Ensure.NotNull(bus), PowerBombGlowSequence.PreExplosion), Read(bus, PowerBombGlowSequence.Explosion));

    /// <summary>One sequence's colours: three channel bytes each, each on the fade scale.</summary>
    private static RgbColor[] Read(ISnesAddressSpace bus, PowerBombGlowSequence sequence)
    {
        byte[] source = RomDataReader.ReadFixedBank(bus, PowerBombColorSources.Start(sequence),
            PowerBombGlowColorFormat.Count(sequence) * SamusSourceDefinitions.PowerBombBytesPerColor);
        return [.. Enumerable.Range(0, PowerBombGlowColorFormat.Count(sequence)).Select(index =>
        {
            int offset = index * SamusSourceDefinitions.PowerBombBytesPerColor;
            return new FadeLevelColour(source[offset] & ComponentMask, source[offset + 1] & ComponentMask, source[offset + 2] & ComponentMask)
                .ToColour();
        })];
    }

}
