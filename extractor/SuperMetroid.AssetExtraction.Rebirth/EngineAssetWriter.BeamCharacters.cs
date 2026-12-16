using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Samus;

namespace SuperMetroid.AssetExtraction.Engine;

public sealed partial class EngineAssetWriter
{
    /// <summary>The colours the plasma beam's characters are written in: those of beams the cartridge never draws it in.</summary>
    private static readonly SamusBeamCombination[] PlasmaCharacterColours = [SamusBeamCombination.Spazer, SamusBeamCombination.Wave];

    /// <summary>How many of the plasma beam's characters, its first, are its own: the others are the spazer's too.</summary>
    private const int PlasmaOwnCharacters = 4;

    /// <summary>How many pixels a side of a character is.</summary>
    private const int CharacterSide = 8;

    /// <summary>
    /// Writes the plasma beam's own characters, as the cartridge uploads them for its shots ($90:AC8D, from the pointers at
    /// $90:C3B1), in the spazer's and the wave beam's colours ($90:C3C9), each a picture of its own, clear where its colour
    /// is the first: <c>samus/shots/characters/plasma/{colours' beam}/{0 to 3}.png</c>. No shot of the cartridge's shows them
    /// so; a mod that fires the spazer and the plasma beam together draws its shots from them, and from pieces of the shots
    /// there are.
    /// </summary>
    private void WriteBeamCharacters()
    {
        ReadOnlySpan<byte> characters = _cartridge.Projectiles.BeamTiles.Resolve(SamusBeamCombination.Plasma).Span;
        foreach (SamusBeamCombination colours in PlasmaCharacterColours)
        {
            RgbColor[] palette = _cartridge.Projectiles.BeamPalettes.Colours(colours);
            for (int character = 0; character < PlasmaOwnCharacters; character++)
            {
                _tree.WritePicture(
                    $"samus/shots/characters/{BeamsName(SamusBeamCombination.Plasma)}/{BeamsName(colours)}/{character}.png", CharacterSide, CharacterSide,
                    CharacterPixels(characters.Slice(character * 32, 32), palette), PictureSource.Made("one of the plasma beam's characters, in another beam's colours"));
            }
        }
    }

    /// <summary>A character of four planes, two bytes a row for each pair, in <paramref name="palette"/>.</summary>
    private static RgbaPixel[] CharacterPixels(ReadOnlySpan<byte> character, RgbColor[] palette)
    {
        var pixels = new RgbaPixel[CharacterSide * CharacterSide];
        for (int y = 0; y < CharacterSide; y++)
        {
            for (int x = 0; x < CharacterSide; x++)
            {
                int bit = 7 - x;
                int index = ((character[2 * y] >> bit) & 1) | (((character[2 * y + 1] >> bit) & 1) << 1)
                    | (((character[16 + 2 * y] >> bit) & 1) << 2) | (((character[17 + 2 * y] >> bit) & 1) << 3);
                pixels[y * CharacterSide + x] = index == 0 ? new RgbaPixel(0, 0, 0, 0) : palette[index].ToRgbaPixel();
            }
        }

        return pixels;
    }
}
