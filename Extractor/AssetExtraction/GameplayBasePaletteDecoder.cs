using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// Decodes the starting gameplay colours and the common room-sprite colours (#1637): only the sheets read them, to
/// pre-colour what they show, and neither game installs them.
/// </summary>
internal static partial class GameplayBasePaletteDecoder
{
    /// <summary>
    /// Where the sprite colours begin in the gameplay colours: the upper half, whose first row receives the common
    /// sprite colours at every room load.
    /// </summary>
    private const int FirstSpriteColour = CgramPalettes.ColorCount / 2;

    /// <summary>The starting 256 colours and the 16 common-sprite colours of <paramref name="bus"/>.</summary>
    /// <exception cref="InvalidDataException">A colour exceeds RGB5.</exception>
    internal static GameplayBasePalette Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        RgbColor[] initial = Compile(ReadColors(bus, GameplayBasePaletteSourceDefinitions.InitialPalette, CgramPalettes.ColorCount), "initial");
        RgbColor[] commonSprites = Compile(
            ReadColors(bus, GameplayBasePaletteSourceDefinitions.CommonSpritePalette, GameplayBasePaletteFormat.SpriteColorCount), "commonSprites");
        return new GameplayBasePalette(GameplayColourImage.Decode(initial), commonSprites);
    }

    /// <summary>
    /// The eight sprite palette rows as a room load leaves them: the initial image's upper half, with the common sprite
    /// colours in the first row. The enemy-projectile row a room load copies is the initial image's own.
    /// </summary>
    internal static RgbColor[] RoomLoadSpriteColours(ISnesAddressSpace bus)
    {
        RgbColor[] initial = Compile(ReadColors(bus, GameplayBasePaletteSourceDefinitions.InitialPalette, CgramPalettes.ColorCount), "initial");
        int first = FirstSpriteColour;
        RgbColor[] colours = initial.AsSpan(first, CgramPalettes.ColorCount - first).ToArray();
        Compile(ReadColors(bus, GameplayBasePaletteSourceDefinitions.CommonSpritePalette, GameplayBasePaletteFormat.SpriteColorCount), "commonSprites")
            .CopyTo(colours, 0);
        return colours;
    }

    /// <summary>Checks each colour's channels are within RGB5 before converting it to RGB.</summary>
    private static RgbColor[] Compile(PaletteRgb5[] source, string name)
    {
        var result = new RgbColor[source.Length];
        for (int color = 0; color < source.Length; color++)
        {
            PaletteRgb5 entry = source[color];
            if ((uint)entry.Red > 31 || (uint)entry.Green > 31 || (uint)entry.Blue > 31)
                throw new InvalidDataException($"Gameplay {name} color {color} exceeds RGB5.");
            result[color] = entry.ToRgbColor();
        }
        return result;
    }

    /// <summary>Reads <paramref name="count"/> colours from the cartridge at <paramref name="address"/>.</summary>
    private static PaletteRgb5[] ReadColors(ISnesAddressSpace bus, int address, int count)
    {
        var colors = new PaletteRgb5[count];
        for (int color = 0; color < count; color++)
        {
            int word = bus.ReadCartridgeWord(address + color * 2);
            colors[color] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
        }
        return colors;
    }
}
