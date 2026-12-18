using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads the map's scroll arrows' positions from the cartridge, not their controller masks.</summary>
public static partial class MapArrowExtractor
{
    /// <summary>The scroll direction of each cartridge arrow record, in record order.</summary>
    private static readonly MapScrollDirection[] ArrowDirections =
        [MapScrollDirection.Left, MapScrollDirection.Right, MapScrollDirection.Up, MapScrollDirection.Down];

    /// <summary>The most phases an arrow's $FF-terminated animation program may hold before it is rejected as unterminated.</summary>
    private const int MaximumPhases = 255;

    /// <summary>
    /// Each scroll arrow's screen position, one above its record's, checking its animation draws one fixed shape, the
    /// arrow's own, through a terminated program.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">An animation, its shape or its terminator is not as the definitions give.</exception>
    internal static MapArrowPresentation Decode(ISnesAddressSpace bus)
    {
        var arrows = new Dictionary<MapScrollDirection, MapArrowVisual>();
        for (int index = 0; index < ArrowDirections.Length; index++)
        {
            MapScrollDirection direction = ArrowDirections[index];
            int record = MapSourceDefinitions.FileSelectMap.ScrollArrows + index * MapSourceDefinitions.FileSelectMap.ScrollArrowRecordBytes;
            int animation = Read(record + 4);
            if (animation is < 1 or > 9) throw new InvalidDataException("Invalid cartridge map arrow animation.");
            int program = Read(MapSourceDefinitions.Animation.SpritePrograms + (animation - 1) * 2);
            int variants = Read(MapSourceDefinitions.Animation.SpriteBases + (animation - 1) * 2);
            if (Read(MapSourceDefinitions.Menu.ObjectBank | variants) != MapSpriteOrdinals.Spritemaps.Word(MapArrowDefinitions.ArrowPictures[direction]))
                throw new InvalidDataException($"Cartridge arrow shape differs for {direction}.");
            for (int phase = 0; ; phase++)
            {
                int address = MapSourceDefinitions.Menu.ObjectBank | (program + phase * 3);
                if (bus.ReadCartridgeByte(address) == byte.MaxValue) break;
                if (phase == MaximumPhases) throw new InvalidDataException("Unterminated map arrow animation.");
                // Native ignores the middle byte and uses only the final byte as
                // a shape offset. All four retail arrows use their one fixed shape.
                if (bus.ReadCartridgeByte(address + 2) != 0) throw new InvalidDataException("Unexpected varying map arrow shape.");
            }
            arrows.Add(direction, new(new Offset16<ScreenPixels>(Read(record), Read(record + 2) - 1)));
        }
        return new(arrows[MapScrollDirection.Left], arrows[MapScrollDirection.Right], arrows[MapScrollDirection.Up], arrows[MapScrollDirection.Down]);
        ushort Read(int address) => RomDataReader.ReadWordFixedBank(bus, address);
    }
}
