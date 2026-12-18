namespace SuperMetroid.Core.Frontend.Title;

/// <summary>
/// The written key of each <see cref="TitleCard"/>, written out so renaming a member never changes a name the
/// extraction or an extracted document spells it by.
/// </summary>
internal static partial class TitleCardKeys
{
    /// <summary>Each TitleCard member's written key.</summary>
    internal static WrittenKeys<TitleCard> Written { get; } = new(new Dictionary<TitleCard, string>
    {
        [TitleCard.Year] = "Year",
        [TitleCard.Nintendo] = "Nintendo",
        [TitleCard.Presents] = "Presents",
        [TitleCard.MetroidThree] = "MetroidThree",
    });
}
