namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>
/// The written key of each <see cref="ScrollingSky"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ScrollingSkyKeys
{
    /// <summary>Each ScrollingSky member's written key.</summary>
    internal static WrittenKeys<ScrollingSky> Written { get; } = new(new Dictionary<ScrollingSky, string>
    {
        [ScrollingSky.Land] = "Land",
        [ScrollingSky.Ocean] = "Ocean",
    });
}
