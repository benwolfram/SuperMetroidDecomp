using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>
/// The menu missile's and the file-select helmet's frame holds as the extractor reads them from the cartridge (#1615); the
/// game reads them only from the extracted menu presentations.
/// </summary>
internal static partial class MenuAnimationTimings
{
    /// <summary>The ticks the menu missile holds each frame: the one value every frame's timer reload holds.</summary>
    /// <exception cref="InvalidDataException">The cartridge's reloads differ, which one extracted hold cannot carry.</exception>
    internal static int MissileFrameDuration(ISnesAddressSpace bus)
    {
        ICartridgeSource cartridge = bus;
        int duration = RomDataReader.ReadWordFixedBank(cartridge, MenuAnimationSourceDefinitions.MissileFrameDurations);
        for (int frame = 1; frame < MenuMissileAnimationDefinitions.Roll.Count; frame++)
        {
            int reload = RomDataReader.ReadWordFixedBank(cartridge, MenuAnimationSourceDefinitions.MissileFrameDurations + frame * sizeof(ushort));
            if (reload != duration)
                throw new InvalidDataException($"The menu missile's frame {frame} reloads its timer with {reload} ticks, not the {duration} of frame 0.");
        }
        return duration;
    }

    /// <summary>The ticks the file-select helmet holds each frame.</summary>
    internal static int HelmetFrameDuration(ISnesAddressSpace bus) =>
        RomDataReader.ReadWordFixedBank(bus, MenuAnimationSourceDefinitions.HelmetFrameDuration);
}
