namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// The written key of each <see cref="ShownReserveArrow"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ShownReserveArrowKeys
{
    /// <summary>Each ShownReserveArrow member's written key.</summary>
    internal static WrittenKeys<ShownReserveArrow> Written { get; } = new(new Dictionary<ShownReserveArrow, string>
    {
        [ShownReserveArrow.NoReserves] = "NoReserves",
        [ShownReserveArrow.Lit] = "Lit",
        [ShownReserveArrow.Dim] = "Dim",
    });
}
