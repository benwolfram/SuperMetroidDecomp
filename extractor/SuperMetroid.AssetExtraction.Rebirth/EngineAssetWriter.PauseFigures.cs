using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Pause;
using static SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseEquipmentFiguresDefinitions;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// A lettering for figures on the equipment page (#4806), which no stock page shows and a mod's panels write theirs in: the
/// reserves' figures with the page's own percent sign, in its grey, and a stop and a colon drawn in its white.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Where the lettering of the page's figures is written.</summary>
    private const string FiguresLettering = "pause/equipment_figures";

    /// <summary>
    /// Writes the lettering of the page's figures: the reserves' ten, the page's percent sign, a stop two pixels square
    /// low in its cell and a colon of two pixels; each on the page's black.
    /// </summary>
    private void WriteFiguresLettering()
    {
        DecodedAreaMapPresentation maps = _cartridge.Maps;
        var lettering = new LetteringCells(FiguresLettering, Cell);
        for (int digit = 0; digit < 10; digit++)
        {
            string frame = PauseEquipmentPictures.ReserveDigitFrame(0, digit);
            (RgbaPixel[] pixels, int _, int _) = _sheets.SpritePixels(SpriteSheetId.PausePictures, frame);
            lettering.Add((char)('0' + digit), pixels, frame);
        }

        lettering.Add('.', Mark(maps, [(2, 5), (3, 5), (2, 6), (3, 6)]), "a stop drawn in the page's white");
        lettering.Add(':', Mark(maps, [(3, 2), (3, 6)]), "a colon drawn in the page's white");
        lettering.Add('%', PageCells(maps, "Pause.Equipment.Figures.Percent", [new BackgroundTile(PercentCharacter, MarksPalette, false)], 1),
            "the page's percent sign");
        lettering.Write(_tree);
    }

    /// <summary>A cell of the page's black with <paramref name="drawn"/> pixels in its white, in the palette of its grey marks.</summary>
    private static RgbaPixel[] Mark(DecodedAreaMapPresentation maps, (int X, int Y)[] drawn)
    {
        ReadOnlySpan<RgbColor> colours = maps.Palettes.Pause;
        var cell = new RgbaPixel[Cell * Cell];
        Array.Fill(cell, colours[MarksPalette * 16 + MarkGround].ToRgbaPixel());
        foreach ((int x, int y) in drawn)
            cell[y * Cell + x] = colours[MarksPalette * 16 + MarkInk].ToRgbaPixel();
        return cell;
    }

    /// <summary>The pixels of <paramref name="tiles"/>, <paramref name="width"/> cells across, as the page draws them.</summary>
    private static RgbaPixel[] PageCells(DecodedAreaMapPresentation maps, string name, BackgroundTile[] tiles, int width)
    {
        ScreenPictureSubject subject = ScreenPictureSubject.Page(name, tiles, width);
        ConvertedSheetDocument sheet = SheetConversion.Convert(ScreenPictureSheetComposer.Compose([subject], PausePictureSheet.Characters(maps), maps.Palettes.Pause));
        ConvertedSheetFrameDocument frame = sheet.Frames[name];
        int wide = width * Cell, high = tiles.Length / width * Cell;
        if (frame.Size.X != wide || frame.Size.Y != high)
            throw new InvalidDataException($"The page's cells {name} are drawn {frame.Size.X} by {frame.Size.Y}, not {wide} by {high}.");
        return frame.Picture.Pixels();
    }
}
