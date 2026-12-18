using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The zaps and blinking lamps of the platforms elevators come to rest on (#4570, the owner's: "The elevator recieval
/// platforms like the one at the top of "business center" should emit light on there electric zaps and blinking
/// surfaces"): an emission map beside each picture a platform's block shows by turns, of what of it changes from picture
/// to picture of that block, the zap leaping in its pillar's window and the lamps blinking on its base, and not the metal
/// about them, which stays as it is. The game glows by the maps and lights the room about them (<c>TileLamps</c>), the
/// platform's tiles being marked as lighting in their layouts.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the emission map of each picture of each elevator platform's blocks.</summary>
    /// <exception cref="InvalidDataException">No room places an elevator platform, or a platform's pictures differ in size or change nowhere.</exception>
    private void WriteElevatorPlatformGlows()
    {
        var tilesets = new HashSet<string>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            if (state.ObjectPopulation.Placements.ToArray().Any(placement => placement.Setup is ElevatorPlatformSetup))
                tilesets.Add(Layouts.TilesetOf(room, state));
        }

        if (tilesets.Count == 0)
            throw new InvalidDataException("No room places an elevator platform, to light its zaps and lamps.");
        var written = new HashSet<string>(StringComparer.Ordinal);
        foreach (string tileset in tilesets)
        {
            bool changes = false;
            foreach ((RoomBlockShapeCell part, IReadOnlyList<string> shown) in Layouts.PlatformPictures(tileset))
            {
                var pictures = shown.Distinct(StringComparer.Ordinal).ToList();
                var read = new List<RgbaPixel[]>();
                Extent16<ImagePixels> size = default;
                foreach (string picture in pictures)
                {
                    Extent16<ImagePixels> own;
                    read.Add(_tree.ReadPicture(picture, out own));
                    if (read.Count > 1 && own != size)
                        throw new InvalidDataException($"The elevator platform's picture {picture} is not the size of the others its block {part.Cell.X}, {part.Cell.Y} shows.");
                    size = own;
                }

                // What glows is what changes from picture to picture of the block; black is the dark behind a zap.
                bool[] changing = new bool[read[0].Length];
                for (int i = 0; i < changing.Length; i++)
                    changing[i] = read.Any(pixels => pixels[i] != read[0][i]);
                changes |= changing.Any(changed => changed);
                for (int p = 0; p < pictures.Count; p++)
                {
                    if (!written.Add(pictures[p]))
                        continue;
                    var emission = new RgbaPixel[changing.Length];
                    bool glows = false;
                    for (int i = 0; i < changing.Length; i++)
                    {
                        RgbaPixel pixel = read[p][i];
                        if (!changing[i] || pixel.A == 0 || (pixel.R | pixel.G | pixel.B) == 0)
                            continue;
                        emission[i] = pixel;
                        glows = true;
                    }

                    // A picture whose changing pixels are all dark glows nothing at that step, and has no map.
                    if (glows)
                        _tree.WriteMap(EngineAssetTree.EmissionPath(pictures[p]), size.X, size.Y, emission, PictureSource.Made("what of an elevator platform gives off light: its zaps and lamps, from its picture"));
                }
            }

            if (!changes)
                throw new InvalidDataException($"No block of the elevator platform drawn in {tileset} changes from picture to picture: it has no zap nor lamp to light.");
        }
    }
}
