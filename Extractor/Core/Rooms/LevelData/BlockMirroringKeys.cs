namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>
/// The written key of each <see cref="BlockMirroring"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class BlockMirroringKeys
{
    /// <summary>Each BlockMirroring member's written key.</summary>
    internal static WrittenKeys<BlockMirroring> Written { get; } = new(new Dictionary<BlockMirroring, string>
    {
        [BlockMirroring.None] = "None",
        [BlockMirroring.Horizontal] = "Horizontal",
        [BlockMirroring.Vertical] = "Vertical",
        [BlockMirroring.Both] = "Both",
    });

    /// <summary>The BlockMirroring members in the order an extracted document lists them (#2567), written out beside the keys so reordering the members never changes the bytes written.</summary>
    internal static IReadOnlyList<BlockMirroring> ListedOrder { get; } =
    [
        BlockMirroring.None,
        BlockMirroring.Horizontal,
        BlockMirroring.Vertical,
        BlockMirroring.Both,
    ];
}
