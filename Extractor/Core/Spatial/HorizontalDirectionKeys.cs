namespace SuperMetroid.Core.Spatial;

/// <summary>
/// The written key of each <see cref="HorizontalDirection"/> (#2520), written out so renaming a member never changes
/// a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class HorizontalDirectionKeys
{
    /// <summary>Each HorizontalDirection member's written key.</summary>
    internal static WrittenKeys<HorizontalDirection> Written { get; } = new(new Dictionary<HorizontalDirection, string>
    {
        [HorizontalDirection.Left] = "Left",
        [HorizontalDirection.Right] = "Right",
    });
}
