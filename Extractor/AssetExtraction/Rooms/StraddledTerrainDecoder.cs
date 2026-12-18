using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Decodes the terrain a Wave shot's scan past the room's ceiling finds where it lands halfway through a block (#1612): a
/// read from the end of one block to the start of the next, decoded once from <see cref="RoomLevelWordCodec"/> for every
/// first block and every second block, so the game looks up the straddled terrain of the blocks the room holds when the
/// scan reaches them and never knows the level word's layout.
/// </summary>
/// <remarks>
/// The table needs nothing from the cartridge but its level-word layout, which the codec owns: every level word decodes
/// to exactly one terrain block and every terrain block is stored as exactly one level word, so decoding each word once
/// gives each block's two stored halves. A first block's lead is its second stored half, a second block's tail is its
/// first stored half (which only its block number decides), and a lead and tail make the terrain the word stored as
/// that lead followed by that tail decodes to. Blocks that share a lead or a tail form one class (#1709). A block a
/// collectible that shows its own picture writes under it straddles as the number it is stored as
/// (<see cref="CollectiblePairBlockNumbers"/>, #2354).
/// </remarks>
internal static partial class StraddledTerrainDecoder
{
    /// <summary>Every mirroring, in the order the lead classes are listed within a collision kind (#2567).</summary>
    private static readonly WrittenOrder<BlockMirroring> Mirrorings = new(Ensure.EveryMemberOnce(BlockMirroringKeys.ListedOrder));

    /// <summary>Every collision kind, in the order the lead classes are listed (#2567).</summary>
    private static readonly WrittenOrder<RoomCollisionType> Kinds = new(Ensure.EveryMemberOnce(RoomCollisionTypeKeys.ListedOrder));

    /// <summary>How many block numbers a level word names (#2100).</summary>
    private const int BlockCount = RoomLevelWordCodec.BlockNumbers;

    /// <summary>
    /// The straddled terrain decoded from <see cref="RoomLevelWordCodec"/>: every level word decoded once, its halves
    /// giving its block's lead and tail; the blocks sharing a lead, and the block numbers sharing a tail, gathered into
    /// classes; every lead and tail decoded as the word they are stored as; and each block a collectible that shows its own
    /// picture writes under it straddling as the number it is stored as.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The codec does not store every terrain block as exactly one word, the start of a block depends on more than its
    /// number, or blocks of different collision kinds or mirrorings share a lead.
    /// </exception>
    internal static StraddledTerrain<RoomTerrainBlock> Decode()
    {
        var leadOf = new Dictionary<RoomTerrainBlock, int>();
        // Each block's tail, once a level word stores it.
        var storedTail = new Dictionary<int, int>();
        for (int value = 0; value <= ushort.MaxValue; value++)
        {
            RoomTerrainBlock terrain = RoomLevelWordCodec.Decode((ushort)value);
            if (!leadOf.TryAdd(terrain, RoomLevelWordCodec.SecondStoredHalf((ushort)value)))
                throw new InvalidOperationException($"Two level words decode to {terrain}.");
            int block = RoomLevelWordCodec.BlockNumberOf(terrain.Appearance);
            int tail = RoomLevelWordCodec.FirstStoredHalf((ushort)value);
            if (storedTail.TryGetValue(block, out int known) && known != tail)
                throw new InvalidOperationException($"The start of block {block} depends on more than its number.");
            storedTail[block] = tail;
        }
        if (leadOf.Count != Kinds.Count * Mirrorings.Count * BlockCount || storedTail.Count != BlockCount)
            throw new InvalidOperationException("A terrain block is stored as no level word.");
        int[] storedTailOf = [.. Enumerable.Range(0, BlockCount).Select(block => storedTail[block])];

        // Each tail class is named for the first block it holds, and the classes are taken in that order.
        int[][] tailClasses = [.. Enumerable.Range(0, BlockCount)
            .GroupBy(block => storedTailOf[block])
            .Select(blocks => blocks.Order().ToArray())
            .OrderBy(blocks => blocks[0])];
        StraddledTerrainTail[] classTails = [.. tailClasses.Select(blocks => new StraddledTerrainTail(
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"from-block-{blocks[0]}")))];
        var tailOf = new StraddledTerrainTail[BlockCount];
        for (int place = 0; place < tailClasses.Length; place++)
            foreach (int block in tailClasses[place])
                tailOf[block] = classTails[place];

        var leads = new Dictionary<RoomTerrainBlock, StraddledTerrainLead<RoomTerrainBlock>>();
        var tails = new Dictionary<RoomTerrainBlock, StraddledTerrainTail>();
        foreach (IGrouping<int, RoomTerrainBlock> leadClass in leadOf.Keys
            .OrderBy(terrain => Kinds.PlaceOf(terrain.Collision)).ThenBy(terrain => Mirrorings.PlaceOf(terrain.Appearance.Mirroring))
            .ThenBy(terrain => RoomLevelWordCodec.BlockNumberOf(terrain.Appearance))
            .GroupBy(terrain => leadOf[terrain]))
        {
            RoomTerrainBlock first = leadClass.First();
            if (leadClass.Any(terrain => terrain.Collision != first.Collision || terrain.Appearance.Mirroring != first.Appearance.Mirroring))
                throw new InvalidOperationException($"Blocks of more than one collision kind or mirroring share the lead of {first}.");
            var lead = new StraddledTerrainLead<RoomTerrainBlock>(Enumerable.Range(0, tailClasses.Length).ToDictionary(place => classTails[place],
                place => Numbered(RoomLevelWordCodec.Decode(RoomLevelWordCodec.OfStoredHalves(leadClass.Key, storedTailOf[tailClasses[place][0]])))));
            foreach (RoomTerrainBlock terrain in leadClass)
            {
                RoomTerrainBlock numbered = Numbered(terrain);
                int block = RoomLevelWordCodec.BlockNumberOf(terrain.Appearance);
                leads.Add(numbered, lead);
                // The start of a block contributes the same whatever its mirroring and kind.
                tails.Add(numbered, tailOf[block]);
            }
        }

        // Each block a collectible that shows its own picture writes under it straddles, in every mirroring and collision
        // kind, as the numbered block it is stored as (#2354).
        foreach (CollectiblePairBlock pairBlock in CollectiblePairBlock.All)
        {
            int storedAs = CollectiblePairBlockNumbers.Of(pairBlock);
            foreach (RoomCollisionType kind in Kinds)
            {
                foreach (BlockMirroring mirroring in Mirrorings)
                {
                    var numbered = new RoomTerrainBlock(RoomLevelWordCodec.AppearanceOf(storedAs, mirroring), kind);
                    var written = new RoomTerrainBlock(RoomBlockAppearance.Of(pairBlock).WithMirroring(mirroring), kind);
                    leads.Add(written, leads[numbered]);
                    tails.Add(written, tailOf[storedAs]);
                }
            }
        }
        return new StraddledTerrain<RoomTerrainBlock>(leads, tails);
    }

    /// <summary><paramref name="terrain"/> with its picture named by the block number it is stored as.</summary>
    private static RoomTerrainBlock Numbered(RoomTerrainBlock terrain) =>
        new(RoomLevelWordCodec.AppearanceOf(RoomLevelWordCodec.BlockNumberOf(terrain.Appearance), terrain.Appearance.Mirroring), terrain.Collision);
}
