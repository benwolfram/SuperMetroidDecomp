using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the Crystal Flash's body and bubble colours from the cartridge, not their timing.</summary>
public static partial class CrystalFlashColorExtractor
{
    /// <summary>The bytes of one body record: its colour pointer and its timer word.</summary>
    private const int BodyRecordBytes = 4;

    /// <summary>The ten body frames' colours and the six bubble frames', in the order the game plays them.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static CrystalFlashColors Decode(ISnesAddressSpace bus) => new(
        [.. Enumerable.Range(0, CrystalFlashColorFormat.BodyFrameCount).Select(frame =>
            CartridgeColours.RowAsShown(bus, BodyAddress(bus, frame), CrystalFlashColorFormat.BodyColorCount))],
        [.. Enumerable.Range(0, CrystalFlashColorFormat.BubbleFrameCount).Select(frame =>
            CartridgeColours.RowAsShown(bus, BubbleAddress(bus, frame), CrystalFlashColorFormat.BubbleColorCount))]);

    /// <summary>Where the cartridge holds the body colours of crystal flash frame <paramref name="frame"/>, named by its record.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the flash's frames.</exception>
    internal static int BodyAddress(ISnesAddressSpace bus, int frame)
    {
        Ensure.NotNull(bus);
        if ((uint)frame >= CrystalFlashColorFormat.BodyFrameCount)
            throw new ArgumentOutOfRangeException(nameof(frame));
        return SamusSourceDefinitions.PaletteBank.Value | RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.CrystalFlashBodyRecords.Value + frame * BodyRecordBytes);
    }

    /// <summary>Where the cartridge holds the bubble colours of crystal flash frame <paramref name="frame"/>, named by its pointer.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the bubble's frames.</exception>
    internal static int BubbleAddress(ISnesAddressSpace bus, int frame)
    {
        Ensure.NotNull(bus);
        if ((uint)frame >= CrystalFlashColorFormat.BubbleFrameCount)
            throw new ArgumentOutOfRangeException(nameof(frame));
        return SamusSourceDefinitions.PaletteBank.Value | RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.BubblePointers.Value + frame * sizeof(ushort));
    }
}
