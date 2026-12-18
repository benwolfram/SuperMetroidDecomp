using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The glass of Mother Brain's tank gives off light from its surface (#4615, the owner's: "I want mother brains first
/// stage glass shell to emit light on its surface"): an emission map beside each picture her room shows of the tank,
/// whole or breaking, of its glass, the blues of the glass and the white glints where they touch it, and not the wires
/// and the stand within it; and the tiles that show the glass are marked as lighting, so the room about the tank is lit
/// by it (<c>TileLamps</c>). Once the glass is gone its pictures show none, and nothing glows.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the emission map of each picture of the glass of Mother Brain's tank, and marks its tiles as lighting.</summary>
    /// <exception cref="InvalidDataException">No room holds Mother Brain, or her tank's pictures show no glass.</exception>
    private void WriteMotherBrainGlassGlows()
    {
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesHolding(EnemyDefinitionId.MotherBrainBody);
        if (states.Count == 0)
            throw new InvalidDataException("No room holds Mother Brain, to light the glass of her tank.");
        string[] patches = [.. Enum.GetValues<MotherBrainGlassDraw>().Select(GlassPatch)];
        var written = new HashSet<string>(StringComparer.Ordinal);
        var glowing = new HashSet<string>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, RoomStateSettings state) in states)
        {
            foreach (string picture in Layouts.PicturesOfPatches(room, state, patches))
            {
                if (!written.Add(picture))
                    continue;
                RgbaPixel[] pixels;
                Extent16<ImagePixels> size;
                pixels = _tree.ReadPicture(picture, out size);
                var emission = new RgbaPixel[pixels.Length];
                bool glows = false;
                for (int i = 0; i < pixels.Length; i++)
                {
                    (int x, int y) = (i % size.X, i / size.X);
                    bool glass = IsGlass(pixels[i])
                        || (IsGlint(pixels[i]) && ((x > 0 && IsGlass(pixels[i - 1])) || (x < size.X - 1 && IsGlass(pixels[i + 1]))
                            || (y > 0 && IsGlass(pixels[i - size.X])) || (y < size.Y - 1 && IsGlass(pixels[i + size.X]))));
                    if (!glass)
                        continue;
                    emission[i] = pixels[i];
                    glows = true;
                }

                if (!glows)
                    continue;
                _tree.WriteMap(EngineAssetTree.EmissionPath(picture), size.X, size.Y, emission, PictureSource.Made("what of the glass of Mother Brain's tank gives off light, from its picture"));
                glowing.Add(picture);
            }

            if (glowing.Count == 0)
                throw new InvalidDataException($"The pictures of Mother Brain's tank in {room.Name} show no glass to light.");
            Layouts.MarkLighting(room, state, glowing);
        }

        // The glass is blue, the wires and stand grey; its glints are white where they touch it.
        static bool IsGlass(RgbaPixel pixel) => pixel.A != 0 && pixel.B > pixel.R + 0x20;
        static bool IsGlint(RgbaPixel pixel) => pixel.A != 0 && (pixel.R & pixel.G & pixel.B) == 0xff;
    }
}
