using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Title;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Frontend.CeresCinematics;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// The pre-coloured sprite sheets (#1392).
/// </summary>
public static partial class SpriteSheetFamily
{
    /// <summary>
    /// Composes every sheet, in the sheets' own order: what the Godot game's pictures are written from (#1635).
    /// </summary>
    /// <param name="cartridge">The cartridge's decoded parts, and the cartridge for frames no extracted artwork holds and for the ending's colours (#1544).</param>
    internal static NamedConvertedSheet[] Compose(DecodedCartridge cartridge)
    {
        Ensure.NotNull(cartridge);
        ISnesAddressSpace bus = cartridge.Cartridge;
        // The ending's colours and the escape timer's sheet read the cartridge bus, so they are read on this thread; every
        // other sheet composes from the extracted sources and those colours in parallel (#1530), each into its own place,
        // so the order stays the sheets' own.
        var sources = new SpriteSheetSourceCatalog(cartridge, EndingPaletteReader.Read(bus));
        IReadOnlyList<SpriteSheetId> sheets = SpriteSheetDefinitions.Sheets;
        // Each place holds its sheet's name with its composition.
        var composed = new NamedComposedSheet[sheets.Count];
        ExtractionWork.For(0, sheets.Count, index =>
        {
            SpriteSheetId sheet = sheets[index];
            if (sheet != SpriteSheetId.EscapeTimer)
                composed[index] = new NamedComposedSheet(SpriteSheetDefinitions.FileNames[sheet], sources.Compose(sheet));
        });
        for (int index = 0; index < sheets.Count; index++)
        {
            SpriteSheetId sheet = sheets[index];
            if (sheet == SpriteSheetId.EscapeTimer)
                composed[index] = new NamedComposedSheet(SpriteSheetDefinitions.FileNames[sheet], EscapeTimerSheetComposer.Compose(bus));
        }
        return ConvertedSheetFamily.Convert(composed);
    }
}
