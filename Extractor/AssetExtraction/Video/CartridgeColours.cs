using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Video;

/// <summary>
/// Reads the cartridge's colour tables (#1512): each colour is one stored word (<see cref="ColourWordCodec"/>) whose
/// top bit, which is not a colour bit, is clear.
/// </summary>
internal static partial class CartridgeColours
{
    /// <summary>The <paramref name="count"/> colours stored one after another from <paramref name="address"/>, in its bank.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <param name="address">Where the first colour's word lies.</param>
    /// <param name="count">How many colours are read.</param>
    /// <param name="owner">Whose colours they are, naming them in a rejection.</param>
    /// <exception cref="InvalidDataException">A word sets bit 15, which no colour sets.</exception>
    internal static RgbColor[] Row(ISnesAddressSpace bus, int address, int count, string owner)
    {
        Ensure.NotNull(bus);
        var colours = new RgbColor[count];
        for (int index = 0; index < count; index++)
        {
            int at = address + index * ColourWordCodec.ByteCount;
            int word = RomDataReader.ReadWordFixedBank(bus, at);
            if (!RgbColor.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException($"{owner} color ${at:X6} has an unrepresentable high bit.");
            colours[index] = RgbColor.FromWordIgnoringTopBit(word);
        }
        return colours;
    }

    /// <summary>
    /// The <paramref name="count"/> colours stored one after another from <paramref name="address"/>, in its bank, as the
    /// palette hardware shows them: a word's top bit is dropped. The Samus tables are read so, as the game copies them.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <param name="address">Where the first colour's word lies.</param>
    /// <param name="count">How many colours are read.</param>
    internal static RgbColor[] RowAsShown(ISnesAddressSpace bus, int address, int count)
    {
        byte[] words = RomDataReader.ReadFixedBank(Ensure.NotNull(bus), address, count * ColourWordCodec.ByteCount);
        return [.. Enumerable.Range(0, count).Select(index =>
            RgbColor.FromWordIgnoringTopBit(LittleEndianBytes.Word(words[index * 2], words[index * 2 + 1])))];
    }

    /// <summary>
    /// The rows of a table that holds one row for each identity of <paramref name="tableOrder"/>, in that order, by
    /// identity, in <paramref name="keyOrder"/>'s order.
    /// </summary>
    /// <param name="tableOrder">The identities in the order the table holds their rows.</param>
    /// <param name="keyOrder">The same identities in the order the rows are kept.</param>
    /// <param name="row">The table's row at a place.</param>
    /// <exception cref="InvalidDataException">The two orders do not hold the same identities.</exception>
    internal static Dictionary<T, RgbColor[]> TableRows<T>(IReadOnlyList<T> tableOrder, IReadOnlyList<T> keyOrder, Func<int, RgbColor[]> row)
        where T : notnull
    {
        Ensure.NotNull(tableOrder);
        Ensure.NotNull(row);
        if (Ensure.NotNull(keyOrder).Count != tableOrder.Count)
            throw new InvalidDataException("A colour table's rows and the identities they colour differ in number.");
        return keyOrder.ToDictionary(identity => identity, identity =>
        {
            int place = tableOrder.ToList().IndexOf(identity);
            return place >= 0 ? row(place) : throw new InvalidDataException($"A colour table holds no row for {identity}.");
        });
    }
}
