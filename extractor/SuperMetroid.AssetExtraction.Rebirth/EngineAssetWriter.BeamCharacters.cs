using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Samus;

namespace SuperMetroid.AssetExtraction.Engine;

public sealed partial class EngineAssetWriter
{
    /// <summary>The beams whose characters and colours are written one by one.</summary>
    private static readonly SamusBeamCombination[] CharacterBeams =
    [
        SamusBeamCombination.Power, SamusBeamCombination.Wave, SamusBeamCombination.Ice, SamusBeamCombination.Spazer,
        SamusBeamCombination.Plasma,
    ];

    /// <summary>How many pixels a side of a character is.</summary>
    private const int CharacterSide = 8;

    /// <summary>
    /// Writes each beam's eight characters, as the cartridge uploads them for its shots ($90:AC8D, from the pointers
    /// at $90:C3B1), in each beam's colours ($90:C3C9), every one a picture of its own, clear where its colour is the
    /// first:
    /// <c>samus/shots/characters/{characters' beam}/{colours' beam}/{0 to 7}.png</c>. The shots' sheets draw a beam's
    /// characters in its own colours alone; these let a picture a mod draws from parts draw a
    /// shot in the characters and colours of different beams.
    /// </summary>
    private void WriteBeamCharacters()
    {
        foreach (SamusBeamCombination tiles in CharacterBeams)
        {
            ReadOnlySpan<byte> characters = _cartridge.Projectiles.BeamTiles.Resolve(tiles).Span;
            foreach (SamusBeamCombination colours in CharacterBeams)
            {
                RgbColor[] palette = _cartridge.Projectiles.BeamPalettes.Colours(colours);
                for (int character = 0; character < BeamTileAtlasDefinitions.ByteCount / 32; character++)
                {
                    RgbaPixel[] pixels = CharacterPixels(characters.Slice(character * 32, 32), palette);
                    string path = $"samus/shots/characters/{BeamsName(tiles)}/{BeamsName(colours)}/{character}.png";
                    _tree.WritePicture(path, CharacterSide, CharacterSide, pixels,
                        PictureSource.Made("one of a beam's characters, in a beam's colours"));
                }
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
