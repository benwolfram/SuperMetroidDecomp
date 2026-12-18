using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="VariaMap"/> only the Godot game's assets use.</summary>
internal static partial class VariaMapRebirthExtensions
{
    extension(VariaMap)
    {
        /// <summary>Whether <paramref name="area"/>'s map station reveals the cell at <paramref name="place"/>.</summary>
        internal static bool IsRevealed(AreaId area, Position16<MapTiles> place)
        {
            byte[] bits = VariaMap.Resource(VariaMap.FileOf(area) + "_data.bin");
            (int page, int column) = Math.DivRem((int)place.X, VariaMap.PageTiles);
            return (bits[page * VariaMap.PageTiles * 4 + place.Y * 4 + column / 8] >> (7 - column % 8) & 1) != 0;
        }

        /// <summary>A tile as the pause screen draws it: explored or not yet, as VARIA colours it; nothing shows clear.</summary>
        internal static RgbaPixel[] PausePixels(VariaMapTile tile, bool explored)
        {
            ushort[] colours = explored ? VariaMap.ExploredColours : VariaMap.UnexploredColours;
            int[] indices = VariaMap.PauseIndices(tile);
            var pixels = new RgbaPixel[VariaMap.TilePixels * VariaMap.TilePixels];
            for (int at = 0; at < pixels.Length; at++)
            {
                if (indices[at] != 0)
                    pixels[at] = RgbColor.FromWord(colours[indices[at]]).ToRgbaPixel();
            }

            return pixels;
        }

        /// <summary>
        /// Where a tile as the pause screen draws it shows its fill, its first colour: opaque white there, clear elsewhere.
        /// The map colours a cell's fill alone with it, as it draws a heated room red and a secret green (#4524, #4525).
        /// </summary>
        internal static RgbaPixel[] PauseFillPixels(VariaMapTile tile) => VariaMap.FillOf(VariaMap.PauseIndices(tile));

        /// <summary>Where a tile as the HUD's map draws it shows its fill, its first colour, as <c>PauseFillPixels</c>.</summary>
        internal static RgbaPixel[] MinimapFillPixels(VariaMapTile tile) => VariaMap.FillOf(VariaMap.MinimapIndices(tile));

        /// <summary>Opaque white where <paramref name="indices"/> name the fill, colour 1; clear elsewhere.</summary>
        private static RgbaPixel[] FillOf(int[] indices)
        {
            var pixels = new RgbaPixel[VariaMap.TilePixels * VariaMap.TilePixels];
            for (int at = 0; at < pixels.Length; at++)
            {
                if (indices[at] == 1)
                    pixels[at] = new RgbaPixel(255, 255, 255);
            }

            return pixels;
        }

        /// <summary>The colour index of each pixel of a tile of VARIA's pause tiles, as shown, flipped as the tile is, row by row.</summary>
        private static int[] PauseIndices(VariaMapTile tile)
        {
            byte[] characters = VariaMap.PauseCharacters.Value;
            int start = tile.Number * VariaMap.PauseTileBytes;
            if (start + VariaMap.PauseTileBytes > characters.Length)
                throw new InvalidDataException($"VARIA's pause tiles hold no tile {tile.Number:X2}.");
            var indices = new int[VariaMap.TilePixels * VariaMap.TilePixels];
            for (int y = 0; y < VariaMap.TilePixels; y++)
            for (int x = 0; x < VariaMap.TilePixels; x++)
            {
                int index = 0;
                for (int plane = 0; plane < 4; plane++)
                    index |= (characters[start + (plane >> 1) * 16 + y * 2 + (plane & 1)] >> (7 - x) & 1) << plane;
                int shownX = tile.FlipHorizontally ? VariaMap.TilePixels - 1 - x : x, shownY = tile.FlipVertically ? VariaMap.TilePixels - 1 - y : y;
                indices[shownY * VariaMap.TilePixels + shownX] = index;
            }

            return indices;
        }

        /// <summary>The colour index of each pixel of a tile of VARIA's HUD map tiles, as shown, flipped as the tile is, row by row.</summary>
        private static int[] MinimapIndices(VariaMapTile tile)
        {
            byte[] characters = VariaMap.MinimapCharacters.Value;
            int start = tile.Number * VariaMap.MinimapTileBytes;
            if (start + VariaMap.MinimapTileBytes > characters.Length)
                throw new InvalidDataException($"VARIA's HUD map tiles hold no tile {tile.Number:X2}.");
            var indices = new int[VariaMap.TilePixels * VariaMap.TilePixels];
            for (int y = 0; y < VariaMap.TilePixels; y++)
            for (int x = 0; x < VariaMap.TilePixels; x++)
            {
                int shownX = tile.FlipHorizontally ? VariaMap.TilePixels - 1 - x : x, shownY = tile.FlipVertically ? VariaMap.TilePixels - 1 - y : y;
                indices[shownY * VariaMap.TilePixels + shownX] = (characters[start + y * 2] >> (7 - x) & 1) | (characters[start + y * 2 + 1] >> (7 - x) & 1) << 1;
            }

            return indices;
        }

        /// <summary>
        /// A tile as the HUD's map draws a cell revealed but not yet explored, from <paramref name="drawn"/>, the tile in the
        /// HUD's colours for such a cell: VARIA fills it with its grey (<c>!unexplored_gray</c>, which <c>Minimap.asm</c>
        /// sets as the HUD's colour for it), where the tile is drawn in its fill, its first colour.
        /// </summary>
        internal static RgbaPixel[] MinimapUnexplored(VariaMapTile tile, RgbaPixel[] drawn)
        {
            if (drawn.Length != VariaMap.TilePixels * VariaMap.TilePixels)
                throw new InvalidDataException($"The HUD's picture of the map tile {tile.Number:X2} has {drawn.Length} pixels.");
            RgbaPixel grey = RgbColor.FromWord(VariaMap.UnexploredColours[1]).ToRgbaPixel();
            int[] indices = VariaMap.MinimapIndices(tile);
            var pixels = (RgbaPixel[])drawn.Clone();
            for (int at = 0; at < pixels.Length; at++)
            {
                if (indices[at] == 1)
                    pixels[at] = grey;
            }

            return pixels;
        }

        /// <summary>A mark as the pause screen draws it, over a tile: in the colour VARIA marks an explored tile's items in.</summary>
        internal static RgbaPixel[] PauseMarkPixels(VariaMapMark mark)
        {
            bool[,] shape = VariaMap.MarkPixels(mark);
            var pixels = new RgbaPixel[VariaMap.TilePixels * VariaMap.TilePixels];
            for (int y = 0; y < VariaMap.TilePixels; y++)
            for (int x = 0; x < VariaMap.TilePixels; x++)
            {
                if (shape[x, y])
                    pixels[y * VariaMap.TilePixels + x] = RgbColor.FromWord(VariaMap.ExploredColours[VariaMap.PauseMarkColour]).ToRgbaPixel();
            }

            return pixels;
        }

        /// <summary>
        /// One cell's half of a door on the maps, as Metroid: Zero Mission draws a door (the owner's picture of its map,
        /// #4522). Across the wall between two cells, where the wall leaves its gap for the way through, the door is a bar
        /// of its colour as long as the gap and as deep as the wall and a pixel into each room, closed off at each end by a
        /// pixel of the wall's white as deep. Each cell's wall is a pixel deep, so each cell holds a half
        /// <c>DoorHalfDeep</c> pixels deep and <c>DoorHalfLong</c> long, its corner <c>DoorHalfStart</c>
        /// pixels along the wall: upright in a side wall, lying in a floor or a ceiling.
        /// </summary>
        internal static RgbaPixel[] DoorHalf(RgbaPixel colour, bool inSideWall)
        {
            var white = new RgbaPixel(255, 255, 255);
            int width = inSideWall ? VariaMap.DoorHalfDeep : VariaMap.DoorHalfLong;
            var pixels = new RgbaPixel[VariaMap.DoorHalfDeep * VariaMap.DoorHalfLong];
            for (int along = 0; along < VariaMap.DoorHalfLong; along++)
            for (int across = 0; across < VariaMap.DoorHalfDeep; across++)
            {
                int x = inSideWall ? across : along, y = inSideWall ? along : across;
                pixels[y * width + x] = along == 0 || along == VariaMap.DoorHalfLong - 1 ? white : colour;
            }

            return pixels;
        }
    }
}
