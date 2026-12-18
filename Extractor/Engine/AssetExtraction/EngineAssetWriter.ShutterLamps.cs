using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The lamps on the housings the growing shutters hang from (#4393): the housing is one of the room's blocks, and its
/// lamp glows, lighting nothing, as a gate's lamp does: an emission map beside the picture of the block each growing
/// shutter is placed on, of the whole lamp where a gate's housing has it: its red disc and the amber glare on it (the
/// owner's, 2026-12-03: "those two yellow pixels are just a glare on the light, the light is supposed to be red"); the
/// housing's white rivets either side are no lamp. The game adds the maps of its tiles' pictures over them, so the
/// glare gives off its own colour, and the disc only the red of its own colour: its brown-red with its own added came
/// out orange, the red alone adds up to red.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the emission map of the block each growing shutter hangs from.</summary>
    /// <exception cref="InvalidDataException">No room places a growing shutter, one is placed by its setup or on no block, or a housing shows no lamp lit.</exception>
    private void WriteShutterLampGlows()
    {
        var housings = new HashSet<string>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            foreach (RoomEnemyPlacement placement in state.EnemyPopulation.Placements.ToArray())
            {
                if (placement.DefinitionId != EnemyDefinitionId.ShutterGrowing)
                    continue;
                Position16<RoomPixels> at = placement.Placing is EnemyPlacedAt placed
                    ? placed.Position
                    : throw new InvalidDataException($"A growing shutter in {room.Name} is placed by its setup, not at a place.");
                housings.Add(Layouts.PictureShownAt(room, state, at.X / EngineLayouts.Block, at.Y / EngineLayouts.Block)
                    ?? throw new InvalidDataException($"The growing shutter at {at.X}, {at.Y} in {room.Name} hangs from a block that shows nothing."));
            }
        }

        if (housings.Count == 0)
            throw new InvalidDataException("No room places a growing shutter, to light the lamp of its housing.");
        foreach (string housing in housings)
        {
            RgbaPixel[] pixels;
            Extent16<ImagePixels> size;
            pixels = _tree.ReadPicture(housing, out size);
            var emission = new RgbaPixel[pixels.Length];
            bool lit = false;
            for (int i = 0; i < pixels.Length; i++)
            {
                (int x, int y) = (i % size.X, i / size.X);
                if (x is < LampLeft or > LampRight || y is < LampTop or > LampBottom || pixels[i].A == 0
                    || !IsLampColour((pixels[i].R << 16) | (pixels[i].G << 8) | pixels[i].B))
                    continue;
                emission[i] = (pixels[i].R << 16 | pixels[i].G << 8 | pixels[i].B) == LampDark
                    ? pixels[i] with { G = 0, B = 0 }
                    : pixels[i];
                lit = true;
            }

            if (!lit)
                throw new InvalidDataException($"The housing {housing} a growing shutter hangs from shows no lamp lit.");
            _tree.WriteMap(EngineAssetTree.EmissionPath(housing), size.X, size.Y, emission, PictureSource.Made("what of a shutter's housing gives off light: its lamps, from its picture"));
        }

        // The housing's lamp is its red disc and the glare on it; white is the rivets'.
        static bool IsLampColour(int colour) => colour is LampDark or 0xffb500;
    }
}
