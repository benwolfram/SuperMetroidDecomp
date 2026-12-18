using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>Reads Norfair Ridley's colours from the cartridge: its first palettes and its arena's reveal, in the reveal's pointer order.</summary>
public static partial class NorfairRidleyColorExtractor
{
    /// <summary>
    /// Ridley's two first sprite palettes and each reveal step's background colours, read through the reveal's
    /// zero-terminated pointer table.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A reveal pointer lies outside the ROM, the table has no zero terminator, or a colour sets bit 15.</exception>
    internal static NorfairRidleyColorCatalog Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var reveal = new RgbColor[NorfairRidleyRevealDefinitions.RevealStepCount][];
        for (int row = 0; row < reveal.Length; row++)
        {
            int pointer = RomDataReader.ReadWordFixedBank(bus,
                EnemySourceDefinitions.RevealSourcePointers.AddWithinBank(row * sizeof(ushort)));
            if (pointer < SnesBusLayout.RomWindowStart)
                throw new InvalidDataException($"Norfair Ridley reveal row {row} has invalid source ${pointer:X4}.");
            reveal[row] = CartridgeColours.Row(bus, CartridgeBankWindow.At(EnemySourceDefinitions.RidleyBank, pointer),
                NorfairRidleyColorFormat.RevealColorCount, "Norfair Ridley");
        }
        int terminator = RomDataReader.ReadWordFixedBank(bus,
            EnemySourceDefinitions.RevealSourcePointers.AddWithinBank(reveal.Length * sizeof(ushort)));
        if (terminator != 0)
            throw new InvalidDataException("Norfair Ridley reveal has no zero pointer terminator.");
        return new(CartridgeColours.Row(bus, EnemySourceDefinitions.NorfairRidleyInitialColors, NorfairRidleyColorFormat.InitialColorCount,
            "Norfair Ridley"), reveal);
    }
}
