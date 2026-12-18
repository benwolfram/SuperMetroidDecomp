using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>Decodes the ending's text.</summary>
public static partial class EndingTextExtractor
{
    /// <summary>
    /// The ending's panels (the result credits, the copyright and the Japanese subtitle) and the text it types (the item
    /// percentage and the final message), checking the cartridge's text streams.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="InvalidDataException">A stream command, delay, placement, glyph, character count, or termination differs from the supported layout.</exception>
    internal static EndingTextParts Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        BackgroundTile[] result = ReadCells(bus, EndingSourceDefinitions.EndingResultPanel,
            EndingTextDefinitions.ResultPanelRows * EndingTextDefinitions.TilemapWidth);
        string producedBy = DecodeRow(result, EndingTextDefinitions.ResultProducedBy);
        BackgroundTile[] copyright = ReadCells(bus, EndingSourceDefinitions.EndingCopyrightPanel,
            EndingTextDefinitions.CopyrightRows * EndingTextDefinitions.TilemapWidth);
        string year = DecodeRow(copyright, EndingTextDefinitions.CopyrightYear);
        string company = DecodeRow(copyright, EndingTextDefinitions.CopyrightCompany);
        string percentage = ReadStream(bus, EndingSourceDefinitions.EndingItemPercentage,
            EndingTextSequence.ItemPercentage, out EndingTextCharacter[] percentageCharacters);
        int firstLineLength = EndingTextDefinitions.PercentageHeading.Width;
        if (percentageCharacters.Length != firstLineLength + EndingTextDefinitions.PercentageDetail.Width)
            throw new InvalidDataException("Native item-percentage stream has unexpected text dimensions.");
        string final = ReadStream(bus, EndingSourceDefinitions.EndingFinalMessage,
            EndingTextSequence.FinalMessage, out _);

        BackgroundTile[] subtitle = ReadCells(bus, EndingSourceDefinitions.EndingJapaneseSubtitle,
            EndingTextDefinitions.JapaneseSubtitleRows * EndingTextDefinitions.TilemapWidth);
        return new(EndingTextPresentation.Create(result, producedBy, year, company, subtitle),
            EndingTextPresentation.Typewriter(percentage[..firstLineLength], percentage[firstLineLength..], final));
    }

    /// <summary>Decodes a bounded timed glyph stream while validating command order, positions, and glyph dimensions.</summary>
    private static string ReadStream(ISnesAddressSpace bus, int pointer,
        EndingTextSequence sequence, out EndingTextCharacter[] characters)
    {
        int cursor = pointer;
        RequireMarker(bus, cursor, EndingTypewriterDefinitions.InitialDelayFrames);
        cursor = Add(cursor, 6);
        var text = new List<char>();
        var compiled = new List<EndingTextCharacter>();
        EndingTextRegionDefinition expected = sequence == EndingTextSequence.ItemPercentage
            ? EndingTextDefinitions.PercentageHeading
            : EndingTextDefinitions.FinalMessage;
        for (int record = 0; record < EndingSourceDefinitions.EndingMaximumRecords; record++)
        {
            int word = ReadWord(bus, cursor);
            if ((word & EndingSourceDefinitions.EndingCommandBit) != 0)
            {
                if (sequence == EndingTextSequence.ItemPercentage)
                {
                    RequireWord(word, EndingSourceDefinitions.EndingDrawPercentageOpcode, "percentage count opcode");
                    cursor = Add(cursor, 2);
                    RequireWord(ReadWord(bus, cursor), EndingSourceDefinitions.EndingDrawSubtitleOpcode, "percentage subtitle opcode");
                    cursor = Add(cursor, 2);
                    RequireMarker(bus, cursor, EndingTypewriterDefinitions.PercentageHoldFrames);
                    cursor = Add(cursor, 6);
                    RequireWord(ReadWord(bus, cursor), EndingSourceDefinitions.EndingClearSubtitleOpcode, "percentage clear opcode");
                    cursor = Add(cursor, 2);
                }
                RequireWord(ReadWord(bus, cursor), EndingSourceDefinitions.EndingDeleteOpcode, "ending-text delete opcode");
                characters = compiled.ToArray();
                return new string(text.ToArray());
            }
            RequireWord(word, EndingTypewriterDefinitions.CharacterDelayFrames, "ending-text character delay");
            int packed = ReadWord(bus, Add(cursor, 2));
            int column = packed & EndingSourceDefinitions.EndingPackedPositionXMask;
            int row = LittleEndianBytes.HighByte(packed);
            EndingTextStyle style = sequence == EndingTextSequence.ItemPercentage
                ? EndingTextStyle.PercentageSmall : EndingTextStyle.FinalLarge;
            if (sequence == EndingTextSequence.ItemPercentage && compiled.Count == expected.Width)
                expected = EndingTextDefinitions.PercentageDetail;
            int expectedColumn = expected.Column + compiled.Count -
                (expected == EndingTextDefinitions.PercentageDetail ? EndingTextDefinitions.PercentageHeading.Width : 0);
            if (row != expected.Row || column != expectedColumn)
                throw new InvalidDataException($"Native {sequence} record {record} is at ({column},{row}), expected ({expectedColumn},{expected.Row}).");
            int data = ReadWord(bus, Add(cursor, 4));
            RequireWord(ReadWord(bus, data), EndingSourceDefinitions.EndingDrawFunction, "ending-text draw function");
            int height = ReadByte(bus, Add(data, 3));
            if (ReadByte(bus, Add(data, 2)) != EndingSourceDefinitions.EndingGlyphWidth ||
                height != (style == EndingTextStyle.FinalLarge
                    ? EndingTextDefinitions.LargeGlyphHeight
                    : EndingTextDefinitions.SmallGlyphHeight))
                throw new InvalidDataException($"Native {sequence} glyph has unexpected dimensions.");
            BackgroundTile top = BackgroundTileWords.ToTile(ReadWord(bus, Add(data, 4)));
            char glyph = EndingTextGlyphs.DecodeGlyph(top, style);
            BackgroundTile? bottom = height == EndingTextDefinitions.LargeGlyphHeight
                ? BackgroundTileWords.ToTile(ReadWord(bus, Add(data, 6))) : null;
            if (bottom is { } lower && EndingTextGlyphs.DecodeGlyph(lower, style, bottom: true) != glyph)
                throw new InvalidDataException($"Native {sequence} glyph halves disagree.");
            text.Add(glyph);
            compiled.Add(new(row, column, style, glyph));
            cursor = Add(cursor, 6);
        }
        throw new InvalidDataException($"Native {sequence} did not terminate within the bounded record count.");
    }

    /// <summary>Decodes a fixed panel row and confirms both halves of large copyright glyphs agree.</summary>
    private static string DecodeRow(BackgroundTile[] cells, EndingTextRegionDefinition region)
    {
        var text = new char[region.Width];
        for (int index = 0; index < text.Length; index++)
        {
            int cell = region.Row * EndingTextDefinitions.TilemapWidth + region.Column + index;
            text[index] = EndingTextGlyphs.DecodeGlyph(cells[cell], region.Style);
            if (region.Style == EndingTextStyle.CopyrightLarge &&
                EndingTextGlyphs.DecodeGlyph(cells[cell + EndingTextDefinitions.TilemapWidth],
                    region.Style, bottom: true) != text[index])
                throw new InvalidDataException("Native copyright glyph halves disagree.");
        }
        return new string(text).TrimEnd();
    }

    /// <summary>Decodes a fixed count of native tilemap words into the tiles they place.</summary>
    private static BackgroundTile[] ReadCells(ISnesAddressSpace bus, int pointer, int count)
    {
        var result = new BackgroundTile[count];
        for (int index = 0; index < count; index++)
            result[index] = BackgroundTileWords.ToTile(ReadWord(bus, Add(pointer, index * 2)));
        return result;
    }

    /// <summary>Checks the no-op timing marker's duration, packed position, payload, and function.</summary>
    private static void RequireMarker(ISnesAddressSpace bus, int pointer, int duration)
    {
        RequireWord(ReadWord(bus, pointer), duration, "ending-text marker duration");
        RequireWord(ReadWord(bus, Add(pointer, 2)), EndingSourceDefinitions.EndingMarkerPackedPosition,
            "ending-text marker position");
        RequireWord(ReadWord(bus, Add(pointer, 4)), EndingSourceDefinitions.EndingMarkerData, "ending-text marker payload");
        RequireWord(ReadWord(bus, EndingSourceDefinitions.EndingMarkerData), EndingSourceDefinitions.EndingDoNothingFunction, "ending-text marker function");
    }

    /// <summary>Reports a native ending-text word that differs from its compiled control value.</summary>
    private static void RequireWord(int actual, int expected, string identity)
    {
        if (actual != expected) throw new InvalidDataException(
            $"Native {identity} is ${actual:X4}, expected ${expected:X4}.");
    }

    /// <summary>Reads one bank-local glyph or stream byte from the extractor cartridge.</summary>
    private static byte ReadByte(ICartridgeSource bus, int pointer) =>
        bus.ReadCartridgeByte((int)SnesAddress.InBank(EndingSourceDefinitions.EndingBank, pointer));
    /// <summary>Reads one little-endian bank-local ending-text word from the extractor cartridge.</summary>
    private static ushort ReadWord(ISnesAddressSpace bus, int pointer) =>
        bus.ReadCartridgeWordFixedBank((int)SnesAddress.InBank(EndingSourceDefinitions.EndingBank, pointer));
    /// <summary>Advances a native 16-bit stream pointer by a byte count with cartridge wrap semantics.</summary>
    private static int Add(int pointer, int bytes) => unchecked((ushort)(pointer + bytes));
}
