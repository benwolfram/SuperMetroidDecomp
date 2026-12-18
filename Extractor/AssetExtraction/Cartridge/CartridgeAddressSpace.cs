using SuperMetroid.AssetExtraction.SheetFamilies;

namespace SuperMetroid.AssetExtraction.Cartridge;

/// <summary>
/// The extractor's view of the cartridge: its image read through LoROM CPU addresses. Gameplay code cannot
/// reference this project, and the game keeps no address space of its own, so the cartridge is read only here.
/// </summary>
/// <remarks>
/// The extractor stages nothing in work memory, so this space maps no work RAM: a read the cartridge window does not
/// serve fails at its caller rather than returning bytes nothing wrote (#1688).
/// </remarks>
public sealed partial class CartridgeAddressSpace : ISnesAddressSpace,
    ICartridgeSource
{
    /// <summary>Size in bytes of the unheadered retail Super Metroid ROM image: 3 MiB.</summary>
    public const int RetailRomByteCount = CartridgeFormatDefinitions.RetailRomByteCount;

    /// <summary>Immutable image shared through the cartridge cache and reattached after debugger restore.</summary>
    [NonSerialized] internal byte[] RomImage;
    /// <summary>Digest identifying the cached cartridge image across debugger graph restores.</summary>
    private readonly byte[] _romSha256;

    /// <summary>Creates the extractor view of a shared immutable LoROM image.</summary>
    /// <param name="unheaderedRom">Cartridge bytes without a copier header, containing 1-128 complete 32 KiB banks.</param>
    /// <exception cref="ArgumentException">The image is empty, exceeds 4 MiB, or is not a multiple of 32 KiB.</exception>
    public CartridgeAddressSpace(ReadOnlySpan<byte> unheaderedRom)
    {
        if (unheaderedRom.IsEmpty || unheaderedRom.Length > CartridgeFormatDefinitions.MaximumRomByteCount ||
            unheaderedRom.Length % CartridgeFormatDefinitions.LoRomBankByteCount != 0)
            throw new ArgumentException(
                "ROM must contain one to 128 complete 32 KiB LoROM banks.",
                nameof(unheaderedRom));

        RomImage = CartridgeImageCache.Share(unheaderedRom, out _romSha256);
    }

    /// <summary>Reads the immutable image through an upper-window LoROM CPU address and its mirrored banks.</summary>
    /// <param name="cpuAddress">A 24-bit CPU address with a bank offset of <c>$8000-$FFFF</c>, outside WRAM banks <c>$7E-$7F</c>.</param>
    /// <returns>The cartridge byte mapped to the supplied address.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The address is not 24-bit, selects a lower bank window, or selects a WRAM bank.</exception>
    /// <exception cref="InvalidOperationException">The mapped byte falls beyond the loaded image.</exception>
    public byte ReadCartridgeByte(int cpuAddress)
    {
        int bank = SnesAddressMath.BankNumber(cpuAddress);
        if ((uint)cpuAddress > CartridgeFormatDefinitions.HighestCpuAddress || bank is >= LoRomMemoryBankLayout.FirstWorkRamBank and <= LoRomMemoryBankLayout.LastWorkRamBank ||
            (cpuAddress & 0x8000) == 0)
            throw new ArgumentOutOfRangeException(nameof(cpuAddress), cpuAddress,
                "Cartridge reads require an upper-window LoROM address outside WRAM banks.");

        int offset = ToRomOffset(cpuAddress);
        if ((uint)offset >= RomImage.Length)
            throw new InvalidOperationException(
                $"Cartridge address ${bank:X2}:{SnesAddressMath.OffsetInBank(cpuAddress):X4} is not populated.");
        return RomImage[offset];
    }

    /// <summary>Maps an upper-window LoROM address to a zero-based image offset, folding bank mirrors into the 4 MiB image window.</summary>
    /// <param name="address">A 24-bit address whose bank offset is <c>$8000-$FFFF</c>.</param>
    /// <returns>The offset formed from 32 KiB banks, with the bank's mirror bit removed.</returns>
    /// <remarks>This arithmetic mapping does not check WRAM bank identity or whether an image contains the resulting offset.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">The address is not 24-bit or selects the lower bank window.</exception>
    internal static int ToRomOffset(int address)
    {
        if ((uint)address > CartridgeFormatDefinitions.HighestCpuAddress || (address & 0x8000) == 0)
            throw new ArgumentOutOfRangeException(nameof(address), address,
                "Address is outside the upper LoROM window.");
        int bank = SnesAddressMath.BankNumber(address);
        return ((bank << 15) | (address & 0x7fff)) & 0x3f_ffff;
    }
}
