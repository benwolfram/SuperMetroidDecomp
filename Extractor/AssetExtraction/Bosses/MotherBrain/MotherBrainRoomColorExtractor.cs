using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads Mother Brain's room colours from the cartridge, following the room-flash program's palette operands.</summary>
internal static partial class MotherBrainRoomColorExtractor
{
    /// <summary>Locates the palette operand of room-flash frame <paramref name="index"/> in the cartridge's flash list.</summary>
    internal static ushort FlashPaletteOperandAddress(int index) =>
        (uint)index < MotherBrainRoomFlashDefinitions.FlashFrameCount
            ? checked((ushort)(MotherBrainRoomFlashSourceDefinitions.FlashList +
                index * MotherBrainRoomFlashSourceDefinitions.FlashEntryBytes +
                MotherBrainRoomFlashSourceDefinitions.FlashPaletteOperandOffset))
            : throw new ArgumentOutOfRangeException(nameof(index));

    /// <summary>
    /// Mother Brain's room colours: each room-flash row the flash program points at, the final room's, her second
    /// phase's attack and rear-leg colours, the room-entry glass shard's and tube projectile's, and the room lights'
    /// recovery frames.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A room-flash row has no palette pointer.</exception>
    internal static MotherBrainRoomColorPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var flash = new RgbColor[MotherBrainRoomFlashDefinitions.FlashFrameCount][];
        for (int index = 0; index < flash.Length; index++)
        {
            int pointer = bus.ReadCartridgeWord(MotherBrainSourceDefinitions.RoomColors.FlashBank | FlashPaletteOperandAddress(index));
            if (pointer == 0)
                throw new InvalidDataException($"Mother Brain room-flash row {index} has no palette pointer.");
            flash[index] = Row(MotherBrainSourceDefinitions.RoomColors.FlashBank | pointer, MotherBrainRoomColorGeometry.SliceColors * 2);
        }
        return new MotherBrainRoomColorPresentation(new MotherBrainRoomColours
        {
            Flash = flash,
            FinalRoom = Row(MotherBrainSourceDefinitions.RoomColors.FlashBank | MotherBrainRoomFlashSourceDefinitions.FinalPalette,
                MotherBrainRoomColorGeometry.SliceColors * 2),
            PhaseTwoAttack = Row(MotherBrainSourceDefinitions.RoomColors.PhaseTwoAttackColors, MotherBrainRoomColorGeometry.PhaseTwoColors),
            PhaseTwoRearLeg = Row(MotherBrainSourceDefinitions.RoomColors.PhaseTwoRearLegColors, MotherBrainRoomColorGeometry.PhaseTwoColors),
            InitialGlassShard = Row(MotherBrainSourceDefinitions.RoomColors.InitialGlassShardColors, MotherBrainRoomColorGeometry.InitialColors),
            InitialTubeProjectile = Row(MotherBrainSourceDefinitions.RoomColors.InitialTubeProjectileColors,
                MotherBrainRoomColorGeometry.InitialColors),
            RecoveryLights = [.. Enumerable.Range(0, MotherBrainRoomColorDefinitions.RecoveryLightsFrames).Select(frame =>
                Row(MotherBrainSourceDefinitions.RoomColors.RecoveryLightsColors(frame), MotherBrainRoomColorGeometry.RecoveryLightsSliceColors * 2))],
        });

        RgbColor[] Row(int source, int count) => CartridgeColours.RowAsShown(bus, source, count);
    }
}
