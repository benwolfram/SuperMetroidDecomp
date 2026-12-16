using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Pre-assembles and pre-colours each tileset's gameplay message boxes (#1392, #1466): one image of each form the message
/// box shows (<see cref="GameplayMessageArtwork.Forms"/>), named by the form, painted from the extracted messages' words
/// over the HUD's characters in the tileset's standard BG3 colours with the two colours a message box installs.
/// </summary>
internal static partial class MessageBoxSheetComposer
{
    /// <summary>Composes <paramref name="tileset"/>'s message box images.</summary>
    internal static ComposedSpriteSheet Compose(RoomBlockSheetInputs inputs, TilesetDefinition tileset)
    {
        Ensure.NotNull(inputs);
        GameplayMessageArtwork messages = inputs.Maps.Messages;
        RgbColor[] colours = RoomStaticPaletteImage.Colours(inputs.Palettes.Get(tileset.Palette));
        colours[MessageBoxColourDefinitions.LightInk] = MessageBoxColourDefinitions.Light;
        colours[MessageBoxColourDefinitions.DarkInk] = MessageBoxColourDefinitions.Dark;
        int width = SuperMetroid.AssetExtraction.Hud.GameplayMessageTilemapDefinitions.TilemapWidth;
        ReadOnlySpan<byte> characters = inputs.Hud.Bytes.Span;
        var pictures = new PaintedPictures(SpriteImageColours.TwoBppBackground);
        foreach (ShownMessage form in GameplayMessageArtwork.Forms())
        {
            BackgroundTile[] tiles = messages.Tiles(form);
            var canvas = RoomTileCanvas.OfCharacters(width, tiles.Length / width);
            for (int index = 0; index < tiles.Length; index++)
            {
                BackgroundTile tile = tiles[index];
                canvas.PaintTwoBppTile(index % width * RoomTileCanvas.CharacterPixels, index / width * RoomTileCanvas.CharacterPixels, tile,
                    characters.Slice(tile.Tile * RoomTileCanvas.TwoBppCharacterBytes, RoomTileCanvas.TwoBppCharacterBytes));
            }
            pictures.Add(form.FrameName, canvas);
        }
        return pictures.ToSheet(colours);
    }
}
