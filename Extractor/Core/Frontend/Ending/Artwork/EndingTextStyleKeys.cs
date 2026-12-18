namespace SuperMetroid.Core.Frontend.Ending.Artwork;

/// <summary>
/// The written key of each <see cref="EndingTextStyle"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class EndingTextStyleKeys
{
    /// <summary>Each EndingTextStyle member's written key.</summary>
    internal static WrittenKeys<EndingTextStyle> Written { get; } = new(new Dictionary<EndingTextStyle, string>
    {
        [EndingTextStyle.ResultSmall] = "ResultSmall",
        [EndingTextStyle.CopyrightLarge] = "CopyrightLarge",
        [EndingTextStyle.PercentageSmall] = "PercentageSmall",
        [EndingTextStyle.FinalLarge] = "FinalLarge",
    });
}
