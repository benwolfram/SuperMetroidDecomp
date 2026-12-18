using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Collections.Immutable;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Reads the common $FFFE extended-enemy BG2 stream format: each frame's ordered tilemap writes. Component hitbox pointers
/// are the game's data and never part of a frame's look.
/// </summary>
internal static partial class EnemyBg2FrameExtractor
{
    /// <summary>
    /// The ordered BG2 tile writes of each extended frame of <paramref name="definitions"/>, skipping mixed OAM components
    /// when <paramref name="allowMixedOam"/>, keyed by the frame.
    /// </summary>
    /// <exception cref="InvalidDataException">A frame's header, component or stream is not as the format requires.</exception>
    internal static EnemyBg2FrameCatalog Decode(ISnesAddressSpace bus, ImmutableArray<EnemyFrameName> definitions,
        int maximumComponents, string family, bool allowMixedOam = false)
    {
        Ensure.NotNull(bus);
        var frames = new Dictionary<EnemyFrameId, EnemyBg2TilemapWrite[]>();
        foreach (EnemyFrameName frame in definitions)
        {
            SnesAddress location = EnemyFrameCartridgeLookup.Of(frame.Frame);
            int bank = location.Bank;
            int root = (int)location;
            int componentCount = bus.ReadCartridgeByte(root);
            if (componentCount < 1 ||
                componentCount > maximumComponents ||
                componentCount > EnemyBg2FrameLayout.MaximumComponents ||
                bus.ReadCartridgeByte(root + 1) != 0)
                throw new InvalidDataException(
                    $"{family} frame {frame.Frame} at {location} has an invalid extended header.");
            var writes = new List<EnemyBg2TilemapWrite>();
            for (int component = 0; component < componentCount; component++)
            {
                int record = root + 2 + component * 8;
                int stream = bus.ReadCartridgeWord((record + 4));
                if (bus.ReadCartridgeWord((((int)SnesAddress.InBank(bank, stream)))) !=
                    EnemySourceDefinitions.Bg2StreamMarker)
                {
                    if (allowMixedOam)
                        continue;
                    throw new InvalidDataException(
                        $"{family} frame {frame.Frame} at {location} component {component} is not a BG2 stream.");
                }
                // Mixed body roots store OAM-style offsets even on BG2
                // components. ProcessExtendedTilemap ignores both fields.
                if (!allowMixedOam &&
                    (bus.ReadCartridgeWord(record) != 0 || bus.ReadCartridgeWord((record + 2)) != 0))
                    throw new InvalidDataException(
                        $"{family} frame {frame.Frame} at {location} uses an unexpected BG2 component offset.");
                int cursor = unchecked((ushort)(stream + 2));
                bool terminated = false;
                for (int command = 0;
                     command < EnemyBg2FrameLayout.MaximumCommandsPerStream; command++)
                {
                    int address = ((int)SnesAddress.InBank(bank, cursor));
                    int destination = bus.ReadCartridgeWord(address);
                    if (destination == CartridgeFormatDefinitions.ListTerminator)
                    {
                        terminated = true;
                        break;
                    }
                    int count = bus.ReadCartridgeWord((address + 2));
                    int relative = destination - EnemySourceDefinitions.Bg2WorkingTilemap;
                    if (relative < 0 || (relative & 1) != 0 ||
                        count is < 1 or > EnemyBg2FrameLayout.TilemapWidth)
                        throw new InvalidDataException(
                            $"{family} BG2 stream ${bank:X2}:{stream:X4} has an invalid tile run.");
                    int first = relative >> 1;
                    int x = first % EnemyBg2FrameLayout.TilemapWidth;
                    int y = first / EnemyBg2FrameLayout.TilemapWidth;
                    if (y >= EnemyBg2FrameLayout.TilemapHeight ||
                        x + count > EnemyBg2FrameLayout.TilemapWidth)
                        throw new InvalidDataException(
                            $"{family} BG2 stream ${bank:X2}:{stream:X4} crosses its tilemap row.");
                    var tiles = new BackgroundTile[count];
                    for (int tile = 0; tile < count; tile++)
                        tiles[tile] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord(address + 4 + tile * 2));
                    writes.Add(new EnemyBg2TilemapWrite(first, tiles));
                    cursor = unchecked((ushort)(cursor + 4 + count * 2));
                }
                if (!terminated)
                    throw new InvalidDataException(
                        $"{family} BG2 stream ${bank:X2}:{stream:X4} has no terminator.");
            }
            if (writes.Count == 0 || !frames.TryAdd(frame.Frame, [.. writes]))
                throw new InvalidDataException($"{family} BG2 frame {frame.Name} is empty or repeats a native identity.");
        }
        return new EnemyBg2FrameCatalog(frames);
    }
}
