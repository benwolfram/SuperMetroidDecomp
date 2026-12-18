using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the reserve tanks' sprites and anchors.</summary>
public static partial class PauseReserveTankExtractor
{
    /// <summary>
    /// The strip's six places (one above each record's row) and its ten pictures' compositions, checking the cartridge
    /// binds each fill level to its picture.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A fill level's binding is not the cartridge's.</exception>
    internal static PauseReserveTankSourcePresentation Decode(ISnesAddressSpace bus)
    {
        for (int index = 0; index < PauseMenuSourceDefinitions.ReserveTankPartialFillCount; index++)
            if (RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveTankPartialFills + index * 2) != PauseReserveTankVisualWords.Ordinals.Word(PartialMap(index)))
                throw new InvalidDataException("Unexpected native reserve fill binding.");
        var anchors = new Offset16<ScreenPixels>[PauseReserveTankDefinitions.AnchorCount];
        int y = unchecked((ushort)(RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveTankYPosition) - 1));
        for (int index = 0; index < anchors.Length; index++)
            anchors[index] = new(RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveTankXPositions + index * 2), checked((ushort)y));
        var frames = new Dictionary<PauseReserveTankVisual, SpriteComposition>();
        foreach (var definition in PauseReserveTankParts.Frames())
            frames.Add(definition.Id, MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, PauseReserveTankVisualWords.Ordinals.Word(definition.Id)), definition.Name));
        return new(anchors, frames, PauseReserveTankFormat.Palette);
    }

    /// <summary>Maps each of eight fill-step indices to $20..$27; both tables agree.</summary>
    /// <param name="index">Entry index, 0..15, covering both identical eight-entry tables.</param>
    /// <returns>The Empty-through-Fill7 spritemap identity selected by index modulo eight; gameplay computes the index using fourteen energy per step.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The index is outside the sixteen entries.</exception>
    private static PauseReserveTankVisual PartialMap(int index) => (uint)index < PauseReserveTankFormat.PartialMapEntries
        ? PauseReserveTankParts.FillLevel(index % PauseReserveTankDefinitions.FillLevels.Length)
        : throw new ArgumentOutOfRangeException(nameof(index));
}
