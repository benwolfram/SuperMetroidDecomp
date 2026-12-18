using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Samus.Abilities.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Rooms.Xray;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Reads the blocks the retail X-ray reveal table shows, the tanks' reveals and the special rooms' overlays. Rule selection,
/// copy shape, extensions, and area gating stay in the game's collision dispatcher.
/// </summary>
internal static partial class XrayRevealExtractor
{
    /// <summary>
    /// The tank kinds in the order the cartridge's X-ray reveal lists their draws, after the block pairs' (#2484): the
    /// cartridge's ordering, which the reveals do not keep.
    /// </summary>
    internal static IReadOnlyList<InWorldCollectibleKind> TankDrawOrder { get; } =
    [
        InWorldCollectibleKind.EnergyTank, InWorldCollectibleKind.MissileTank,
        InWorldCollectibleKind.SuperMissileTank, InWorldCollectibleKind.PowerBombTank,
    ];

    /// <summary>
    /// The collision types in the written-out order the reveals follow (#2567), so reordering the type's members never
    /// reorders what is written.
    /// </summary>
    internal static WrittenOrder<RoomCollisionType> CollisionOrder { get; } = new(Ensure.EveryMemberOnce(RoomCollisionTypeKeys.ListedOrder));

    /// <summary>
    /// Checks all 16-by-256 cartridge collision-kind and behaviour reveal results and that the X-ray reveals each item that
    /// shows its own picture by its first frame, and reads the reveal rules, the tanks' reveals and the special rooms'
    /// overlays.
    /// </summary>
    /// <remarks>Drawable rules are grouped by collision kind and definition. Item and room-overlay level words are decoded to appearances by <see cref="RoomLevelWordCodec"/>; room coordinates are unsigned 16-pixel block positions.</remarks>
    /// <exception cref="InvalidDataException">A native rule's command differs from the compiled commands, a pointer/command is invalid, the X-ray reveals an item showing its own picture other than by its block pair's first frame, or a room overlay is empty, unterminated, or contains nonvisual words.</exception>
    internal static XrayRevealBlocks Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var groups = new Dictionary<XrayRevealGroupKey, List<BlockReaction?>>();
        var grouped = new Dictionary<XrayRevealVisualKeyDocument, XrayRevealGroupKey?>();
        foreach (RoomCollisionType type in Enum.GetValues<RoomCollisionType>())
        for (int value = 0; value <= byte.MaxValue; value++)
        foreach (AreaId area in AreaIds.All)
        {
            // The Brinstar-only copy reveals nothing in another area, whose table the extractor resolves to plain solid blocks
            // at the entries Brinstar gives its own Speed Booster blocks (#1805).
            XrayRevealDefinition? native = ReadNative(bus, type, value) is { } read &&
                XrayRevealShapes.RevealsIn(read.Shape, area) ? read : null;
            RoomBlockBehavior behavior = RoomBlockBehaviorCodec.Decode(area, value);
            if (native?.Shape != XrayReveals.Find(type, behavior))
                throw new InvalidDataException(
                    $"Compiled X-ray command {type}/behaviour ${value:X2} in {area} differs from the cartridge.");
            // Every behaviour holding the same reaction for the kind must reveal the same blocks: the reveals are keyed by
            // the reaction, not the behaviour.
            BlockReaction? reaction = behavior.ReactionUnder(type);
            XrayRevealGroupKey? key = native is { } drawn && XrayRevealBlocks.IsDrawable(drawn.Shape, out XrayRevealCopyShape copy)
                ? new XrayRevealGroupKey(type, drawn, copy)
                : null;
            var named = new XrayRevealVisualKeyDocument(type, reaction);
            if (grouped.TryGetValue(named, out XrayRevealGroupKey? earlier))
            {
                if (earlier != key)
                    throw new InvalidDataException($"X-ray reveal {type}/{reaction} differs between the behaviours holding it, at ${value:X2}.");
                continue;
            }
            grouped.Add(named, key);
            if (key is not { } drawable)
                continue;
            if (!groups.TryGetValue(drawable, out List<BlockReaction?>? reactions))
                groups.Add(drawable, reactions = []);
            reactions.Add(reaction);
        }

        XrayRevealVisualDefinition[] mappings = [.. groups
            .OrderBy(pair => CollisionOrder.PlaceOf(pair.Key.Type))
            .ThenBy(pair => pair.Value.OfType<BlockReaction>().Any())
            .ThenBy(pair => pair.Value.OfType<BlockReaction>().Take(1).Select(first => ReactionsOf(pair.Key.Type).ToList().IndexOf(first)).Sum())
            .SelectMany(pair => pair.Value.Select(reaction => new XrayRevealVisualDefinition(pair.Key.Type, reaction,
                pair.Key.Definition.Blocks ?? throw new InvalidOperationException($"Drawable X-ray reveal {pair.Key.Type} shows no blocks."))))];
        // The first draws reveal the item set up in each block pair as that pair's first frame, which shows the item's own
        // picture; the port reveals such an item as its kind's first frame (#1538). The tanks' draws follow, in the order of
        // the tanks' draws, and are kept by the tank's kind (#2115).
        for (int draw = 0; draw < CollectibleBlockPairs.InTurn.Count; draw++)
        {
            CollectibleBlockPairs.Pair pair = CollectibleBlockPairs.InTurn[draw];
            RoomBlockAppearance firstFrame = RoomLevelWordCodec.AppearanceOf(
                CollectiblePairBlockNumbers.Of(new CollectiblePairBlock(pair, CollectibleLook.Primary)), BlockMirroring.None);
            if (ItemDrawAppearance(bus, draw) != firstFrame)
                throw new InvalidDataException($"The X-ray reveals the item in block pair {pair} other than by the pair's first frame.");
        }
        var tanks = new Dictionary<InWorldCollectibleKind, RoomBlockAppearance>();
        for (int place = 0; place < TankDrawOrder.Count; place++)
            tanks.Add(TankDrawOrder[place], ItemDrawAppearance(bus, CollectibleBlockPairs.InTurn.Count + place));
        XrayRoomOverlayBlocks[] rooms = [.. XrayRoomOverlayDefinitions.All.Select(overlay => ReadRoomOverlay(bus, overlay))];
        return new XrayRevealBlocks(mappings, new XrayOverlays(tanks, rooms));
    }

    /// <summary>Walks the bank-$91 collision-kind and behaviour dispatch tables and decodes only the blocks the selected copy shape copies.</summary>
    /// <remarks>A collision-kind table key is a level word holding only the kind's collision bits, decoded by <see cref="RoomLevelWordCodec"/>.</remarks>
    private static XrayRevealDefinition? ReadNative(ISnesAddressSpace bus,
        RoomCollisionType type, int bts)
    {
        for (int entry = SamusSourceDefinitions.XrayRevealBlockTypeTable; ; entry += 4)
        {
            int key = ReadWord(bus, entry);
            if ((RevealTableMarker)key == RevealTableMarker.TableEnd) return null;
            if (RoomLevelWordCodec.Decode(checked((ushort)key)).Collision != type) continue;
            for (int match = ReadWord(bus, entry + 2); ; match += 4)
            {
                int value = ReadWord(bus, match);
                if ((RevealTableMarker)value == RevealTableMarker.TableEnd) return null;
                if ((RevealTableMarker)value != RevealTableMarker.AnyBts && value != bts) continue;
                int pointer = ReadWord(bus, match + 2);
                XrayRevealShape command = SamusIdentityWords.XrayRevealShapes.Decode(
                    ReadWord(bus, pointer), "native X-ray reveal command");
                // A copy command's blocks follow its word in reading order, as many as its shape copies.
                return XrayRevealBlocks.IsDrawable(command, out XrayRevealCopyShape copy)
                    ? new(command, XrayRevealVisualBlocks.ForShape(copy,
                        [.. Enumerable.Range(1, XrayRevealVisualBlocks.CountFor(copy)).Select(operand => RoomCellPicture.OfBlock(ReadWord(bus, pointer + operand * sizeof(ushort))))]))
                    : new(command, null);
            }
        }
    }

    /// <summary>The block item draw <paramref name="index"/> of the X-ray's item draw table reveals.</summary>
    /// <exception cref="InvalidDataException">The draw pointer is invalid.</exception>
    private static RoomBlockAppearance ItemDrawAppearance(ISnesAddressSpace bus, int index)
    {
        int pointer = bus.ReadCartridgeWord((SamusSourceDefinitions.ItemDrawPointers.Value + index * sizeof(ushort)));
        if (pointer is < SnesBusLayout.RomWindowStart or > ushort.MaxValue - 3)
            throw new InvalidDataException($"X-ray item draw pointer ${pointer:X4} is invalid.");
        return RoomLevelWordCodec.DecodeAppearance(bus.ReadCartridgeWord((SamusSourceDefinitions.XrayItemDrawBank.Value | (pointer + 2))));
    }

    /// <summary>Reads one fixed-bank $91 word only after rejecting addresses outside the native table bank.</summary>
    private static ushort ReadWord(ISnesAddressSpace bus, int pointer)
    {
        if (pointer is < SnesBusLayout.RomWindowStart or >= ushort.MaxValue)
            throw new InvalidDataException($"X-ray reveal table crossed bank $91 at ${pointer:X}.");
        return bus.ReadCartridgeWordFixedBank(SamusSourceDefinitions.XrayRevealTableBank.Value | pointer);
    }

    /// <summary>The marker words of the reveal tables, beside the block types and BTS values they hold.</summary>
    private enum RevealTableMarker
    {
        /// <summary>The BTS wildcard: matches any BTS in the selected block family.</summary>
        AnyBts = 0xff00,

        /// <summary>The end marker, closing both the block-type and BTS tables.</summary>
        TableEnd = 0xffff,
    }

    /// <summary>
    /// Reads <paramref name="overlay"/>'s ordered block-coordinate/metatile pairs from its bank-$8F list until the required
    /// zero terminator.
    /// </summary>
    private static XrayRoomOverlayBlocks ReadRoomOverlay(ISnesAddressSpace bus, XrayRoomOverlayDefinition overlay)
    {
        int pointer = XrayRoomOverlaySources.PointerOf(overlay);
        var tiles = new List<XrayRoomOverlayVisual>();
        for (int cursor = pointer; cursor <= ushort.MaxValue - 3; cursor += 4)
        {
            int coordinate = bus.ReadCartridgeWord((SamusSourceDefinitions.XrayRoomOverlayBank.Value | cursor));
            if (coordinate == 0)
            {
                if (tiles.Count == 0)
                    throw new InvalidDataException($"X-ray room overlay ${pointer:X4} is empty.");
                return new XrayRoomOverlayBlocks(overlay, [.. tiles]);
            }
            int word = bus.ReadCartridgeWord((SamusSourceDefinitions.XrayRoomOverlayBank.Value | (cursor + 2)));
            RoomTerrainBlock decoded = RoomLevelWordCodec.Decode(checked((ushort)word));
            if (decoded.Collision != RoomCollisionType.Air)
                throw new InvalidDataException(
                    $"X-ray room overlay ${pointer:X4} carries collision {decoded.Collision} in ${word:X4}.");
            tiles.Add(new XrayRoomOverlayVisual(new Position16<RoomBlocks>(LittleEndianBytes.LowByte(coordinate), LittleEndianBytes.HighByte(coordinate)),
                decoded.Appearance));
        }
        throw new InvalidDataException($"X-ray room overlay ${pointer:X4} has no terminator.");
    }

    /// <summary>A collision kind and the reaction it reads, for checking that each is revealed alike.</summary>
    /// <param name="Type">The collision kind.</param>
    /// <param name="Reaction">The reaction it reads, or null for a kind that reads none.</param>
    private readonly partial record struct XrayRevealVisualKeyDocument(RoomCollisionType Type, BlockReaction? Reaction);

    /// <summary>Every reaction <paramref name="type"/> reads, none for a kind that reads none.</summary>
    private static IReadOnlyList<BlockReaction> ReactionsOf(RoomCollisionType type) =>
        BlockReactionFamilies.Of(type) is { } family ? BlockReactionFamilies.Reactions(family) : [];

}
