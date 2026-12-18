using System.Collections.Frozen;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Spatial;
using System.Collections.Immutable;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>Decodes both escape warnings' typewriter programs.</summary>
public static partial class EscapeTypewriterExtractor
{
    /// <summary>The Ceres and Zebes escape warnings' lines, each its text and where it starts, from their typewriter programs.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A program has an unexpected header or command, an unsupported character, or more than sixteen lines.</exception>
    internal static EscapeTypewriterPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(Enum.GetValues<EscapeTypewriterMessageId>().ToDictionary(id => id, id => new EscapeTypewriterMessage(id, ReadProgram(bus, id))));
    }

    /// <summary>Parses one native warning stream, requiring its delay header and at most sixteen destination-prefixed text lines.</summary>
    private static ImmutableArray<EscapeTypewriterLine> ReadProgram(
        ISnesAddressSpace bus,
        EscapeTypewriterMessageId id)
    {
        int cursor = id switch
        {
            EscapeTypewriterMessageId.Ceres => (int)EscapeSourceDefinitions.CeresWarningText,
            EscapeTypewriterMessageId.Zebes => (int)EscapeSourceDefinitions.ZebesWarningText,
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, "No native escape text source exists."),
        };
        if (bus.ReadCartridgeWord(cursor) != EscapeTypewriterControlWords.Delay ||
            bus.ReadCartridgeWord((cursor + 2)) != EscapeTypewriterDefinitions.CharacterDelayFrames)
        {
            throw new InvalidDataException($"Escape typewriter program {id} has an unexpected delay header.");
        }
        cursor += 4;
        var lines = ImmutableArray.CreateBuilder<EscapeTypewriterLine>();
        for (int lineIndex = 0; lineIndex < 16; lineIndex++)
        {
            if (!EscapeTypewriterControlWords.TryDecode(bus.ReadCartridgeWord(cursor),
                    out EscapeTypewriterCommand command))
                throw new InvalidDataException($"Escape typewriter program {id} expected a destination at ${cursor:X6}.");
            switch (command)
            {
                case EscapeTypewriterCommand.End:
                    return lines.ToImmutable();
                case EscapeTypewriterCommand.LineStart:
                    break;
                default:
                    throw new InvalidOperationException($"Undefined {nameof(EscapeTypewriterCommand)} {command}.");
            }
            int destination = bus.ReadCartridgeWord((cursor + 2));
            cursor += 4;
            var characters = new List<char>();
            while (true)
            {
                // Either control word ends the line's characters.
                if (EscapeTypewriterControlWords.TryDecode(bus.ReadCartridgeWord(cursor), out _)) break;
                char character = (char)bus.ReadCartridgeByte(cursor++);
                if (character is not (' ' or '!' or >= 'A' and <= 'Z'))
                    throw new InvalidDataException(
                        $"Escape typewriter program {id} has unsupported byte ${(byte)character:X2} at ${cursor - 1:X6}.");
                characters.Add(character);
            }
            Position16<PlanePixels> start = StartOf(destination - TilemapWordOf(id));
            lines.Add(new EscapeTypewriterLine(start, new string([.. characters])));
        }
        throw new InvalidDataException($"Escape typewriter program {id} exceeded sixteen lines.");
    }

    /// <summary>
    /// The pixel of the layer the tilemap cell <paramref name="cell"/> words past the program's tilemap start shows at
    /// (#1514, #1601): the tilemap counts its eight-pixel cells row by row through the left screen and then through the
    /// right one.
    /// </summary>
    private static Position16<PlanePixels> StartOf(int cell)
    {
        int screen = cell / TilemapScreenGeometry.CellCount, within = cell % TilemapScreenGeometry.CellCount;
        return new((screen * TilemapScreenGeometry.WidthInTiles + within % TilemapScreenGeometry.WidthInTiles) * ScreenGeometry.BackgroundCellSizePixels,
            within / TilemapScreenGeometry.WidthInTiles * ScreenGeometry.BackgroundCellSizePixels);
    }

    /// <summary>
    /// The VRAM word of the tilemap <paramref name="id"/>'s program types over: the Ceres warning types over BG1, the Zebes
    /// warning over BG2.
    /// </summary>
    private static int TilemapWordOf(EscapeTypewriterMessageId id) => TilemapWords.TryGetValue(id, out int word)
        ? word
        : throw new ArgumentOutOfRangeException(nameof(id), id, "No native escape text source exists.");

    /// <summary>The VRAM word of the tilemap each warning's program types over.</summary>
    private static readonly FrozenDictionary<EscapeTypewriterMessageId, int> TilemapWords =
        new Dictionary<EscapeTypewriterMessageId, int>
        {
            [EscapeTypewriterMessageId.Ceres] = GameplayVramLayout.Bg1TilemapWord,
            [EscapeTypewriterMessageId.Zebes] = GameplayVramLayout.Bg2TilemapWord,
        }.ToFrozenDictionary();
}
