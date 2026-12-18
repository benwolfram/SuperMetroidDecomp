using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core;
using System.Text;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>Decodes the opening narration's pages.</summary>
public static partial class IntroNarrationExtractor
{
    /// <summary>The six English opening narration pages, each its lines of text, from their checked bank-$8C character scripts.</summary>
    /// <param name="bus">Cartridge source for the page instruction streams and their single-tile glyph payloads.</param>
    /// <remarks>Verifies begin/end/delete commands, marker records, character delays of <see cref="IntroNarrationDefinitions.CharacterDelayFrames"/>, contiguous columns, and the final-page caret/hold sequence.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="InvalidDataException">A script opcode, marker, timing, glyph payload, coordinate sequence, or bounded termination differs from the supported format.</exception>
    internal static IntroNarrationPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(IntroNarrationScriptSources.Pages.ToDictionary(source => source.Id, source => ExtractPage(bus, source)));
    }

    /// <summary>Walks one bounded bank-$8C page script and groups consecutive single-tile glyphs by row.</summary>
    private static IntroNarrationPresentation.NarrationPage ExtractPage(
        ISnesAddressSpace bus,
        IntroNarrationScriptPage page)
    {
        int cursor = checked((ushort)page.InstructionPointer);
        RequireWord(bus, cursor, page.BeginOpcode, $"{page.Id} begin opcode");
        cursor = Add(cursor, 2);
        RequireRecord(bus, cursor, IntroNarrationDefinitions.PageOpeningPauseFrames,
            IntroNarrationScriptDefinitions.MarkerPackedPosition,
            IntroNarrationScriptDefinitions.MarkerDataPointer,
            IntroNarrationScriptDefinitions.DoNothingFunction);
        cursor = Add(cursor, 6);

        var rows = new SortedDictionary<int, StringBuilder>();
        // The row of the last tile placed, none before the first.
        int? previousRow = null;
        int previousColumn = 0;
        for (int record = 0; record < IntroNarrationScriptDefinitions.MaximumRecords; record++)
        {
            int word = ReadWord(bus, cursor);
            if ((word & IntroNarrationScriptDefinitions.InstructionCommandBit) != 0)
            {
                if (page.EndsWithBlinkingCaret &&
                    word == IntroNarrationScriptDefinitions.SetCaretBlinkingOpcode)
                {
                    cursor = Add(cursor, 2);
                    RequireRecord(bus, cursor, IntroNarrationDefinitions.FinalPageHoldFrames,
                        IntroNarrationScriptDefinitions.MarkerPackedPosition,
                        IntroNarrationScriptDefinitions.MarkerDataPointer,
                        IntroNarrationScriptDefinitions.DoNothingFunction);
                    cursor = Add(cursor, 6);
                    word = ReadWord(bus, cursor);
                }
                if (word != page.FinishOpcode || ReadWord(bus, Add(cursor, 2)) !=
                    IntroNarrationScriptDefinitions.DeleteOpcode)
                {
                    throw new InvalidDataException(
                        $"Opening-narration {page.Id} ended with unexpected opcode ${word:X4} at $8C:{cursor:X4}.");
                }
                return new([.. rows.Select(pair => new IntroNarrationLine
                {
                    Row = pair.Key,
                    Text = pair.Value.ToString(),
                })]);
            }

            if (word != IntroNarrationDefinitions.CharacterDelayFrames)
                throw new InvalidDataException(
                    $"Opening-narration {page.Id} character delay was {word}, expected 5.");
            int packedPosition = ReadWord(bus, Add(cursor, 2));
            int dataPointer = ReadWord(bus, Add(cursor, 4));
            int column = packedPosition &
                IntroNarrationScriptDefinitions.PackedPositionXMask;
            int row = LittleEndianBytes.HighByte(packedPosition);
            int drawFunction = ReadWord(bus, dataPointer);
            int dimensions = LittleEndianBytes.Word(ReadByte(bus, Add(dataPointer, 2)), ReadByte(bus, Add(dataPointer, 3)));
            if (drawFunction != IntroNarrationScriptDefinitions.DrawCharacterFunction ||
                dimensions != IntroNarrationScriptDefinitions.SingleTileDimensions)
                throw new InvalidDataException(
                    $"Opening-narration {page.Id} character record at $8C:{cursor:X4} has an invalid glyph payload.");
            if (row != previousRow)
            {
                if (rows.ContainsKey(row) || column != IntroNarrationDefinitions.FirstColumn)
                    throw new InvalidDataException(
                        $"Opening-narration {page.Id} starts row {row} at invalid column {column}.");
                rows.Add(row, new StringBuilder());
                previousRow = row;
                previousColumn = 0;
            }
            if (column != previousColumn + 1)
                throw new InvalidDataException(
                    $"Opening-narration {page.Id} row {row} skips from column {previousColumn} to {column}.");
            rows[row].Append(IntroNarrationGlyphTiles.DecodeGlyph(
                BackgroundTileWords.ToTile(ReadWord(bus, Add(dataPointer, 4)))));
            previousColumn = column;
            cursor = Add(cursor, 6);
        }

        throw new InvalidDataException(
            $"Opening-narration {page.Id} did not terminate within " +
            $"{IntroNarrationScriptDefinitions.MaximumRecords} records.");
    }

    /// <summary>Checks a marker record's duration, packed position, data pointer, and draw callback.</summary>
    private static void RequireRecord(
        ISnesAddressSpace bus,
        int pointer,
        int duration,
        int packedPosition,
        int dataPointer,
        int drawFunction)
    {
        if (ReadWord(bus, pointer) != duration ||
            ReadWord(bus, Add(pointer, 2)) != packedPosition ||
            ReadWord(bus, Add(pointer, 4)) != dataPointer ||
            ReadWord(bus, dataPointer) != drawFunction)
        {
            throw new InvalidDataException(
                $"Opening-narration marker at $8C:{pointer:X4} does not match the retail stream.");
        }
    }

    /// <summary>Requires an exact native opcode at a page-script address.</summary>
    private static void RequireWord(
        ISnesAddressSpace bus,
        int pointer,
        int expected,
        string identity)
    {
        int actual = ReadWord(bus, pointer);
        if (actual != expected)
            throw new InvalidDataException(
                $"Opening-narration {identity} is ${actual:X4}, expected ${expected:X4}.");
    }

    /// <summary>Reads one script byte from the fixed narration bank.</summary>
    private static byte ReadByte(ICartridgeSource bus, int pointer) =>
        bus.ReadCartridgeByte((int)SnesAddress.InBank(
            IntroNarrationScriptDefinitions.ScriptBank, pointer));

    /// <summary>Reads a little-endian narration word with bank-local address wrapping.</summary>
    private static ushort ReadWord(ISnesAddressSpace bus, int pointer) =>
        bus.ReadCartridgeWordFixedBank((int)SnesAddress.InBank(IntroNarrationScriptDefinitions.ScriptBank, pointer));

    /// <summary>Advances a script pointer with native 16-bit bank-local wrapping.</summary>
    private static int Add(int pointer, int bytes) =>
        unchecked((ushort)(pointer + bytes));
}
