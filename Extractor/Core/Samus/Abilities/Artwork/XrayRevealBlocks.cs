using System.Collections.Frozen;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Samus.Abilities.Artwork;

/// <summary>
/// The extracted blocks every X-ray copy reveal shows, and the extracted item and special-room overlays. The game's
/// collision and behaviour lookup, copy dimensions, extension traversal and Brinstar-only condition are the game's own; there
/// is no other copy of the blocks (#1596). An extension chain leaving the room shows no block of its own (#1792).
/// </summary>
public sealed partial class XrayRevealBlocks
{
    /// <summary>Extracted reveal blocks keyed by collision kind and reaction.</summary>
    /// <remarks>
    /// Of every collision kind and each reaction it reads (#1722), the constructor requires exactly the pairs whose
    /// reveal draws blocks and rejects duplicates. The player edits the blocks in reveals.json while
    /// the shape and copy dimensions remain fixed, so no single formula can reproduce every valid extraction: retain
    /// this bounded indexed store for the extracted visual data.
    /// </remarks>
    internal readonly Dictionary<XrayRevealVisualKey, XrayRevealVisualBlocks> blocks = [];

    /// <summary>Creates the complete extracted reveal blocks for every drawable reveal rule.</summary>
    /// <param name="entries">Exactly one set of blocks for each drawable collision kind and behaviour; shape selection and copy geometry remain fixed.</param>
    /// <param name="overlays">The extracted item and special-room overlays.</param>
    /// <exception cref="ArgumentNullException">The entry sequence or the overlays are null.</exception>
    /// <exception cref="InvalidDataException">An entry has no drawable rule, shows other blocks than its rule's shape copies, duplicates another pair, or leaves drawable coverage incomplete.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An entry names a block outside the tileset's block set.</exception>
    public XrayRevealBlocks(IEnumerable<XrayRevealVisualDefinition> entries, XrayOverlays overlays)
    {
        Ensure.NotNull(entries);
        Overlays = Ensure.NotNull(overlays);
        foreach ((RoomCollisionType type, BlockReaction? reaction, XrayRevealVisualBlocks visual) in entries)
        {
            if (!IsReadingOf(type, reaction) || XrayReveals.Find(type, reaction) is not { } shape || !IsDrawable(shape, out XrayRevealCopyShape copy))
                throw new InvalidDataException(
                    $"X-ray visual {type}/reaction {reaction} has no drawable reveal rule.");
            if (visual != XrayRevealVisualBlocks.ForShape(copy, visual.InReadingOrder))
                throw new InvalidDataException(
                    $"X-ray visual {type}/reaction {reaction} shows other blocks than its {shape} reveal copies.");
            ValidateBlocks(visual);
            if (!blocks.TryAdd(new XrayRevealVisualKey(type, reaction), visual))
                throw new InvalidDataException(
                    $"X-ray visual {type}/reaction {reaction} appears more than once.");
        }

        foreach (RoomCollisionType type in Enum.GetValues<RoomCollisionType>())
        {
            IReadOnlyList<BlockReaction> readings = BlockReactionFamilies.ReadingsOf(type);
            // A kind that reads no reaction has one rule of its own, under no reaction.
            if (readings.Count == 0)
                RequireCovered(type, null);
            foreach (BlockReaction reaction in readings)
                RequireCovered(type, reaction);
        }

        void RequireCovered(RoomCollisionType type, BlockReaction? reaction)
        {
            bool drawable = XrayReveals.Find(type, reaction) is { } shape &&
                IsDrawable(shape);
            if (drawable != blocks.ContainsKey(new XrayRevealVisualKey(type, reaction)))
                throw new InvalidDataException(
                    $"X-ray visual catalog does not cover reveal rule {type}/reaction {reaction}.");
        }
    }

    /// <summary>The extracted item and special-room overlays.</summary>
    public XrayOverlays Overlays { get; }

    /// <summary>Whether <paramref name="reaction"/> is a reaction <paramref name="type"/> reads, or null for a kind that reads none.</summary>
    private static bool IsReadingOf(RoomCollisionType type, BlockReaction? reaction) => reaction is { } read
        ? BlockReactionFamilies.ReadingsOf(type).Contains(read)
        : BlockReactionFamilies.ReadingsOf(type).Count == 0;

    /// <summary>Rejects a negative reveal block, as an appearance of it would; the tileset's sheet bounds the rest (#2100).</summary>
    private static void ValidateBlocks(XrayRevealVisualBlocks visual)
    {
        foreach (Rooms.Backgrounds.RoomCellPicture block in visual.InReadingOrder)
            _ = RoomBlockAppearance.Of(block.Block);
    }

    /// <summary>Whether this reveal shape carries authored visual blocks.</summary>
    /// <remarks>
    /// The game has seven reachable revealed-block shapes. Five copy one, Brinstar-only one, wide, tall and square
    /// blocks; the other two traverse vertical and horizontal extensions instead. A shape is drawable exactly when it
    /// copies blocks of its own (<see cref="XrayRevealShapeDefinitions"/>).
    /// </remarks>
    private static bool IsDrawable(XrayRevealShape shape) => IsDrawable(shape, out _);

    /// <summary>Whether this reveal shape carries authored visual blocks, and the copy shape it is: <paramref name="copy"/>.</summary>
    public static bool IsDrawable(XrayRevealShape shape, out XrayRevealCopyShape copy) => CopyShapes.TryGetValue(shape, out copy);

    /// <summary>The copy shape each of the five copying reveal shapes is; the two extension shapes are none.</summary>
    private static FrozenDictionary<XrayRevealShape, XrayRevealCopyShape> CopyShapes => field ??= new Dictionary<XrayRevealShape, XrayRevealCopyShape>
    {
        [XrayRevealShape.CopyOne] = XrayRevealCopyShape.CopyOne,
        [XrayRevealShape.CopyBrinstar] = XrayRevealCopyShape.CopyBrinstar,
        [XrayRevealShape.CopyWide] = XrayRevealCopyShape.CopyWide,
        [XrayRevealShape.CopyTall] = XrayRevealCopyShape.CopyTall,
        [XrayRevealShape.CopySquare] = XrayRevealCopyShape.CopySquare,
    }.ToFrozenDictionary();
}
