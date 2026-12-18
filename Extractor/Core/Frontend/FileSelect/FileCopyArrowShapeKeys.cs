namespace SuperMetroid.Core.Frontend.FileSelect;

/// <summary>
/// The written key of each <see cref="FileCopyArrowShape"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class FileCopyArrowShapeKeys
{
    /// <summary>Each FileCopyArrowShape member's written key.</summary>
    internal static WrittenKeys<FileCopyArrowShape> Written { get; } = new(new Dictionary<FileCopyArrowShape, string>
    {
        [FileCopyArrowShape.ShortDown] = "ShortDown",
        [FileCopyArrowShape.ShortUp] = "ShortUp",
        [FileCopyArrowShape.LongDown] = "LongDown",
        [FileCopyArrowShape.LongUp] = "LongUp",
    });
}
