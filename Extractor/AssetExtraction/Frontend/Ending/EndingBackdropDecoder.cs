using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// Installs the ending scenes' backdrops (#1544): the solid colour each scene shows behind every layer, as one JSON
/// document a player edits in place. The extractor takes each from the first colour of the scene's whole screen of colours,
/// and the backdrops of the space behind the exploding planet from the first colour of each frame of the space's colour
/// effect (#1637); the game loads no other ending colour, as every picture it draws is pre-coloured.
/// </summary>
public static partial class EndingBackdropDecoder
{
    /// <summary>The backdrops the cartridge's ending scenes show.</summary>
    /// <param name="bus">Cartridge import source for the scenes' colours.</param>
    /// <exception cref="InvalidDataException">A scene's colour has an unrepresentable high bit, or a frame of the space's colours is missing.</exception>
    internal static EndingBackdrops Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        EndingPaletteSet colours = EndingPaletteReader.Read(bus);
        EndingSpaceBackdrops space = EndingSpaceBackdropColours.From(
            RoomPaletteFxPresentationExtractor.Decode(bus));
        return new EndingBackdrops(colours[EndingPaletteId.Escape].Backdrop, colours[EndingPaletteId.Explosion].Backdrop,
            colours[EndingPaletteId.Credits].Backdrop, colours[EndingPaletteId.PostCredits].Backdrop, space);
    }
}
