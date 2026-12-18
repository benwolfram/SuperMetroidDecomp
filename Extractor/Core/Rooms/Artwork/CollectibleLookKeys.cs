namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// The written key of each <see cref="CollectibleLook"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CollectibleLookKeys
{
    /// <summary>Each CollectibleLook member's written key.</summary>
    internal static WrittenKeys<CollectibleLook> Written { get; } = new(new Dictionary<CollectibleLook, string>
    {
        [CollectibleLook.Primary] = "Primary",
        [CollectibleLook.Alternate] = "Alternate",
    });

    /// <summary>The CollectibleLook members in the order the assets list them (#2567), written out beside the keys so reordering the members never reorders them.</summary>
    internal static IReadOnlyList<CollectibleLook> ListedOrder { get; } =
    [
        CollectibleLook.Primary,
        CollectibleLook.Alternate,
    ];
}
