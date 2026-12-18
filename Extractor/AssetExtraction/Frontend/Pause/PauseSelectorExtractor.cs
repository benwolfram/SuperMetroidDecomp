using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Reads the pause equipment selectors' pictures, places and animation from the cartridge.</summary>
public static partial class PauseSelectorExtractor
{
    /// <summary>The visual animation role of each equipment category; suit/miscellaneous items and boots share Equipment.</summary>
    private static readonly Dictionary<PauseEquipmentCategory, string> Groups = new()
    {
        [PauseEquipmentCategory.Reserves] = "Reserve",
        [PauseEquipmentCategory.Beams] = "Beam",
        [PauseEquipmentCategory.Suits] = "Equipment",
        [PauseEquipmentCategory.Boots] = "Equipment",
    };

    /// <summary>
    /// The selectors' places (one above and left of each record's), each category's composition, the animation's phases
    /// and the colour set, checking the cartridge binds the selector pictures and category as the definitions give.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A binding, a phase, the terminator or the colour word is not the cartridge's.</exception>
    internal static PauseSelectorSourcePresentation Decode(ISnesAddressSpace bus)
    {
        if (RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseSelectorVariant) != PauseMenuSourceDefinitions.PauseSelectorCategoryVariable)
            throw new InvalidDataException("Unexpected native selector category binding.");
        var bases = new SnesAddress(PauseMenuSourceDefinitions.PauseSelectorBank.Bank, RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseSelectorBases));
        var columns = PauseMenuSourceDefinitions.SelectorColumns;
        for (int table = 0; table < columns.Length; table++)
            if (RomDataReader.ReadWordFixedBank(bus, bases.AddWithinBank(table * 2)) != PauseMenuSourceDefinitions.SelectorSpritemaps[columns[table][0].Category])
                throw new InvalidDataException("Unexpected native selector sprite binding.");
        var anchors = new Dictionary<string, Offset16<ScreenPixels>>(StringComparer.Ordinal);
        for (int table = 0; table < columns.Length; table++)
        {
            var position = new SnesAddress(PauseMenuSourceDefinitions.PauseSelectorBank.Bank, RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseSelectorPositionPointers.AddWithinBank(table * 2)));
            for (int item = 0; item < columns[table].Length; item++)
                anchors.Add(columns[table][item].Anchor, new(unchecked((ushort)(RomDataReader.ReadWordFixedBank(bus, position.AddWithinBank(item * 4)) - 1)),
                    unchecked((ushort)(RomDataReader.ReadWordFixedBank(bus, position.AddWithinBank(item * 4 + 2)) - 1))));
        }
        var frames = new Dictionary<string, SpriteComposition>();
        // Suits and boots share the Equipment frames, so only the first three categories own a group.
        foreach (PauseEquipmentCategory category in new[] { PauseEquipmentCategory.Reserves, PauseEquipmentCategory.Beams, PauseEquipmentCategory.Suits })
        {
            string name = Ensure.Listed(Groups, category);
            frames.Add(name, MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, PauseMenuSourceDefinitions.SelectorSpritemaps[category]), name));
        }
        int animation = (int)new SnesAddress(PauseMenuSourceDefinitions.PauseSelectorBank.Bank, RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseSelectorAnimation));
        var steps = new List<PauseSelectorPresentation.PauseSelectorStep>();
        for (int i = 0; ; i++)
        {
            int duration = bus.ReadCartridgeByte(animation + i * 3);
            if (duration == byte.MaxValue) break;
            if (i >= PauseSelectorFormat.MaximumPhases || duration == 0 || bus.ReadCartridgeByte(animation + i * 3 + 2) != 0)
                throw new InvalidDataException("Unexpected native selector duration, frame offset or missing terminator.");
            steps.Add(new(new PauseSelectorLook(Groups[PauseEquipmentCategory.Reserves], Groups[PauseEquipmentCategory.Beams],
                Groups[PauseEquipmentCategory.Suits]), duration));
        }
        var palette = new SnesObjAttributeWord(RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseSelectorPalette));
        if (palette.Raw != palette.PaletteBits) throw new InvalidDataException("Invalid native selector palette word.");
        return new(new PauseSelectorPresentation(new PauseSelectorPresentation.PauseSelectorParts
        {
            Anchors = anchors, Steps = steps, InitialDuration = bus.ReadCartridgeByte((int)PauseMenuSourceDefinitions.PauseSelectorInitialTimer),
        }), frames, palette.PaletteIndex);
    }
}
