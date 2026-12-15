using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Pause;
using static SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseEquipmentFiguresDefinitions;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Figures of the game so far that the equipment page may write, which no stock page shows (#4806), for a mod to
/// switch on: the share of the world's items she has found, in a box of one line above the supply box, as wide as it and
/// headed ITEMS, and the time she has played, in a box of one line above the suit box, as wide as it and headed TIME,
/// with the right side of the page a row lower to make room for it. The boxes are drawn from the supply box's own corners, edges and black, its heading written in the
/// supply box's lettering; the figures are written in a lettering of the reserves' figures with the page's own percent
/// sign, in its grey, and a stop drawn in its white.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Where the lettering of the page's figures is written.</summary>
    private const string FiguresLettering = "pause/equipment_figures";

    /// <summary>
    /// Writes the lettering of the page's figures: the reserves' ten, the page's percent sign, a stop two pixels square
    /// low in its cell and a colon of two pixels; each on the page's black. Its data file is given back.
    /// </summary>
    private string WriteFiguresLettering()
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
        return lettering.Write(_tree);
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
        ComposedSpriteSheet sheet = ScreenPictureSheetComposer.Compose([subject], PausePictureSheet.Characters(maps), maps.Palettes.Pause);
        SpriteSheetFrameDocument frame = sheet.Manifest.Frames[name];
        int wide = width * Cell, high = tiles.Length / width * Cell;
        if (frame.Size.X != wide || frame.Size.Y != high)
            throw new InvalidDataException($"The page's cells {name} are drawn {frame.Size.X} by {frame.Size.Y}, not {wide} by {high}.");
        var pixels = new RgbaPixel[wide * high];
        for (int y = 0; y < high; y++)
            sheet.Pixels.AsSpan((frame.Corner.Y + y) * sheet.Size.X + frame.Corner.X, wide).CopyTo(pixels.AsSpan(y * wide, wide));
        return pixels;
    }

    /// <summary>
    /// A box of one line, <paramref name="width"/> cells across, made of the supply box's corners, edges, sides and black:
    /// its notch's edges either side of <paramref name="headingCells"/> cells of black from <paramref name="headingStart"/>.
    /// </summary>
    private BackgroundTile[] OneLineBox(int width, int headingStart, int headingCells)
    {
        BackgroundTile[] page = _cartridge.Maps.Pause.EquipmentBase.CreateTilemap();
        BackgroundTile At(int column, int row) => page[row * PauseEquipmentBaseDefinitions.Columns + column];
        BackgroundTile fill = At(SupplyFillColumn, SupplyInside);
        var box = new BackgroundTile[width * 3];
        for (int column = 0; column < width; column++)
        {
            bool first = column == 0, last = column == width - 1;
            box[column] = first ? At(SupplyLeft, SupplyTop)
                : last ? At(SupplyRight, SupplyTop)
                : column == headingStart - 1 ? At(SupplyNotchStart, SupplyTop)
                : column == headingStart + headingCells ? At(SupplyNotchEnd, SupplyTop)
                : column >= headingStart && column < headingStart + headingCells ? fill
                : At(SupplyLeft + 1, SupplyTop);
            box[width + column] = first ? At(SupplyLeft, SupplyInside) : last ? At(SupplyRight, SupplyInside) : fill;
            box[2 * width + column] = first ? At(SupplyLeft, SupplyBottom) : last ? At(SupplyRight, SupplyBottom) : At(SupplyLeft + 1, SupplyBottom);
        }

        return box;
    }

    /// <summary>
    /// Writes the picture of a box of one line, <paramref name="width"/> cells across with its heading
    /// <paramref name="headingCells"/> cells from <paramref name="headingStart"/>, to <paramref name="picture"/>, and gives
    /// it back placed with its corner at the page's cell (<paramref name="column"/>, <paramref name="row"/>) and its
    /// heading, <paramref name="heading"/> named <paramref name="name"/>, written as the supply box's is in its notch.
    /// </summary>
    private PlacedPictureData OneLineBoxPicture(PlacedPictureData equipmentBase, string picture, int width, int headingStart, int headingCells,
        int column, int row, string name, string heading)
    {
        RgbaPixel[] pixels = PageCells(_cartridge.Maps, picture, OneLineBox(width, headingStart, headingCells), width);
        _tree.WritePicture(picture, width * Cell, 3 * Cell, pixels,
            PictureSource.Made("A box of one line for the equipment page, of the supply box's corners, edges and black"));
        PlacedWordsData supply = equipmentBase.Words.FirstOrDefault(words => words.Words == "pause_heading_supply")
            ?? throw new InvalidDataException("The equipment page's base writes no heading over its supply box.");
        return new PlacedPictureData
        {
            X = equipmentBase.X + column * Cell,
            Y = equipmentBase.Y + row * Cell,
            Picture = picture,
            Words =
            [
                new PlacedWordsData
                {
                    Words = Words(name, heading), Lettering = supply.Lettering, Centred = false,
                    X = headingStart * Cell + supply.X - (SupplyNotchStart + 1) * Cell,
                    Y = supply.Y - SupplyTop * Cell,
                },
            ],
        };
    }

    /// <summary>The figures of the items she has found, not shown: their box, headed ITEMS, and where they are written in it.</summary>
    private PauseFiguresData ItemsFoundFigures(PlacedPictureData equipmentBase, string lettering) => new()
    {
        Lettering = lettering,
        X = equipmentBase.X + ItemsFiguresColumn * Cell,
        Y = equipmentBase.Y + (ItemsTop + 1) * Cell,
        Frame = OneLineBoxPicture(equipmentBase, "pause/pause_equipment_items_box.png", SupplyRight - SupplyLeft + 1, ItemsHeadingStart, ItemsHeadingCells,
            SupplyLeft, ItemsTop, "pause_heading_items", "ITEMS"),
    };

    /// <summary>The figures of the time she has played, not shown: their box, headed TIME, and where they are written in it.</summary>
    private PauseFiguresData PlayTimeFigures(PlacedPictureData equipmentBase, string lettering) => new()
    {
        Lettering = lettering,
        X = equipmentBase.X + TimeFiguresColumn * Cell,
        Y = equipmentBase.Y + (ItemsTop + 1) * Cell,
        Frame = OneLineBoxPicture(equipmentBase, "pause/pause_equipment_time_box.png", TimeWidth, TimeHeadingStart, TimeHeadingCells,
            SuitLeft, ItemsTop, "pause_heading_time", "TIME"),
        Lowers = [RightSideLowered(equipmentBase)],
    };

    /// <summary>
    /// The right side of the page from the suit box's top down, to the page's right edge, moved a row down to make room
    /// for the box of the time played.
    /// </summary>
    private static LoweredPartData RightSideLowered(PlacedPictureData equipmentBase) => new()
    {
        X = equipmentBase.X + SuitLeft * Cell,
        Y = equipmentBase.Y + SuitTop * Cell,
        Width = (PauseEquipmentBaseDefinitions.Columns - SuitLeft) * Cell,
        Height = LoweredRows * Cell,
        Down = Cell,
    };
}
