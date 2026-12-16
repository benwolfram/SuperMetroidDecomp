using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// Pictures every image the gameplay HUD can place (#1466): its top row and template, each energy tank, each numeral,
/// each item icon's cells in each shade, the AUTO indicator in each of its states and every minimap cell the extracted maps
/// can show, and the pictures only the Godot game's HUD draws, each its own frame named by the image, under the pause palette.
/// </summary>
internal static partial class HudImageSheet
{
    /// <summary>The energy tank looks in the order the HUD sheet holds them (#2567).</summary>
    private static readonly IReadOnlyList<HudEnergyTank> EnergyTankOrder = Ensure.EveryMemberOnce<HudEnergyTank>(
    [
        HudEnergyTank.Full,
        HudEnergyTank.Empty,
    ]);

    /// <summary>The icon shades in the order the HUD sheet holds each icon's pictures in (#2567).</summary>
    private static readonly IReadOnlyList<HudIconShade> IconShadeOrder = Ensure.EveryMemberOnce<HudIconShade>(
    [
        HudIconShade.Selected,
        HudIconShade.Deselected,
    ]);

    /// <summary>The HUD's icons in the order its sheet holds them (#2567).</summary>
    private static readonly IReadOnlyList<HudIcon> IconOrder = Ensure.EveryMemberOnce<HudIcon>(
    [
        HudIcon.Missile,
        HudIcon.SuperMissile,
        HudIcon.PowerBomb,
        HudIcon.Grapple,
        HudIcon.XRay,
    ]);

    /// <summary>What an icon picture covers, in the order the HUD sheet holds each icon's pictures (#2567).</summary>
    private static readonly IReadOnlyList<HudIconCover> IconCoverOrder = Ensure.EveryMemberOnce<HudIconCover>(
    [
        HudIconCover.Template,
        HudIconCover.Icon,
    ]);

    /// <summary>The reserve indicator looks in the order the HUD sheet holds them (#2567).</summary>
    private static readonly IReadOnlyList<HudReserveIndicator> ReserveIndicatorOrder = Ensure.EveryMemberOnce<HudReserveIndicator>(
    [
        HudReserveIndicator.Filled,
        HudReserveIndicator.Empty,
        HudReserveIndicator.Cleared,
    ]);

    /// <summary>The minimap's shades in the order the HUD sheet holds each cell's pictures (#2567).</summary>
    private static readonly IReadOnlyList<MinimapShade> MinimapShadeOrder = Ensure.EveryMemberOnce<MinimapShade>(
    [
        MinimapShade.Unexplored,
        MinimapShade.Explored,
        MinimapShade.SamusLocation,
    ]);

    /// <summary>
    /// Every image the HUD can place with <paramref name="maps"/>' cells on its minimap, in a stable order: the minimap
    /// keeps showing the last area's map until it next updates, as across an area's elevator, so every area's cells can
    /// show in any room.
    /// </summary>
    internal static IReadOnlyList<HudImage> Images(IEnumerable<IAreaMapView> maps)
    {
        var images = new List<HudImage> { HudTopRowImage.Instance, HudTemplateImage.Instance };
        images.AddRange(EnergyTankOrder.Select(tank => new HudEnergyTankImage(tank)));
        for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
            images.Add(new HudEnergyDigitImage(numeral));
        for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
            images.Add(new HudAmmoDigitImage(numeral));
        HudIconShade?[] shades = [null, .. IconShadeOrder.Select(shade => (HudIconShade?)shade)];
        foreach (HudIcon item in IconOrder)
        {
            foreach (HudIconCover cover in IconCoverOrder)
            {
                // The template unshaded is the template itself, which the HUD never places over its own cells.
                foreach (HudIconShade? shade in shades.Where(shade => cover == HudIconCover.Icon || shade is not null))
                    images.Add(new HudIconImage(item, cover, shade));
            }
        }
        foreach (HudReserveIndicator indicator in ReserveIndicatorOrder)
            images.Add(new HudReserveIndicatorImage(indicator));
        images.Add(HudMinimapHiddenImage.Instance);
        var minimap = new HashSet<HudMinimapCellImage>();
        foreach (IAreaMapView map in Ensure.NotNull(maps))
        {
            for (int y = 0; y < AreaMapSize.HeightInMapTiles; y++)
            for (int x = 0; x < AreaMapSize.WidthInMapTiles; x++)
            {
                MapCell cell = map.Cell(new Position16<MapTiles>((ushort)x, (ushort)y));
                foreach (MinimapShade shade in MinimapShadeOrder)
                {
                    var image = new HudMinimapCellImage(cell, shade);
                    if (minimap.Add(image))
                        images.Add(image);
                }
            }
        }

        images.AddRange(RebirthImages());
        return images;
    }

    /// <summary>
    /// The pictures only the Godot game's HUD draws, VARIA's: its max ammo display (#3031) and its map's tiles and item
    /// marks (#3032, #3041). They are drawn from characters of their own, which no room loads.
    /// </summary>
    private static IEnumerable<HudImage> RebirthImages()
    {
        foreach (HudIconShade shade in IconShadeOrder)
        {
            for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
                yield return new HudMaxAmmoDigitImage(numeral, shade);
            foreach (HudIcon item in VariaMaxAmmoDisplay.Icons)
                yield return new HudMaxAmmoIconImage(item, shade);
        }

        foreach (VariaMapTile tile in VariaMap.Tiles())
        {
            foreach (MinimapShade shade in MinimapShadeOrder)
                yield return new HudVariaMinimapCellImage(tile, shade);
        }

        foreach (VariaMapMark mark in Enum.GetValues<VariaMapMark>())
            yield return new HudVariaMinimapMarkImage(mark);
    }

    /// <summary>Every extracted area map, in area order, whose cells the minimap can show.</summary>
    internal static IEnumerable<IAreaMapView> Maps(ScreenContent maps) =>
        AreaIds.All.Select(Ensure.NotNull(maps).Get);

    /// <summary>
    /// The characters <paramref name="image"/> is drawn from: the cartridge's own; the cartridge's with VARIA's max ammo
    /// display's tiles written over them (#3031); or VARIA's map's own (#3032).
    /// </summary>
    private static HudCharacters CharactersOf(HudImage image) => image switch
    {
        HudMaxAmmoDigitImage or HudMaxAmmoIconImage => HudCharacters.MaxAmmo,
        HudVariaMinimapCellImage or HudVariaMinimapMarkImage => HudCharacters.VariaMinimap,
        _ => HudCharacters.Cartridge,
    };

    /// <summary>The sets of characters the HUD's pictures are drawn from.</summary>
    private enum HudCharacters
    {
        Cartridge,
        MaxAmmo,
        VariaMinimap,
    }

    /// <summary>
    /// Composes the pause HUD sheet: every HUD image <paramref name="maps"/>' HUD can place, painted from the HUD's
    /// characters under the pause palette (#1466), after requiring those characters to picture each minimap cell once
    /// (#1513). A tile naming a character beyond the HUD's shows nothing, as pause shows nothing there.
    /// </summary>
    /// <exception cref="InvalidDataException">Two map characters that picture one minimap cell paint different pixels.</exception>
    internal static ComposedSpriteSheet ComposePause(DecodedAreaMapPresentation maps)
    {
        Ensure.NotNull(maps);
        ReadOnlyMemory<byte> characters = maps.Characters.Hud.Bytes[..HudTileAtlasFormat.CharacterByteCount];
        MapCellCharacters.RequireOnePicturePerCell(new ScreenCharacters(TileInkDepth.FourColours).Place(0, characters));
        ReadOnlyMemory<byte> maxAmmoCharacters = VariaMaxAmmoDisplay.Over(characters.Span);
        ReadOnlyMemory<byte> variaMinimapCharacters = VariaMap.MinimapCharactersWithMarks();
        var pictures = new PaintedPictures(SpriteImageColours.TwoBppBackground);
        // Images showing the same pixels, such as an ammo numeral and the energy numeral it matches, show one picture (#1513).
        foreach (HudImageTiles image in Images(Maps(maps.Game)).Select(maps.GameplayHud.Tiles))
        {
            ReadOnlySpan<byte> drawnFrom = (CharactersOf(image.Image) switch
            {
                HudCharacters.MaxAmmo => maxAmmoCharacters,
                HudCharacters.VariaMinimap => variaMinimapCharacters,
                _ => characters,
            }).Span;
            var canvas = RoomTileCanvas.OfCharacters(image.Size.X, image.Size.Y);
            for (int cell = 0; cell < image.Tiles.Length; cell++)
            {
                BackgroundTile tile = image.Tiles[cell];
                int start = tile.Tile * RoomTileCanvas.TwoBppCharacterBytes;
                if (start + RoomTileCanvas.TwoBppCharacterBytes <= drawnFrom.Length)
                {
                    canvas.PaintTwoBppTile(cell % image.Size.X * RoomTileCanvas.CharacterPixels, cell / image.Size.X * RoomTileCanvas.CharacterPixels,
                        tile, drawnFrom.Slice(start, RoomTileCanvas.TwoBppCharacterBytes));
                }
            }
            pictures.Add(image.Image.FrameName, canvas);
        }
        return pictures.ToSheet(maps.Palettes.Pause[..ImageColourGroup.HalfColours].ToArray());
    }
}
