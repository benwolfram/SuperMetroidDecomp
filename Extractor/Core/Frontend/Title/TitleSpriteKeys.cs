namespace SuperMetroid.Core.Frontend.Title;

/// <summary>
/// The written key of each <see cref="TitleSprite"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class TitleSpriteKeys
{
    /// <summary>Each TitleSprite member's written key.</summary>
    internal static WrittenKeys<TitleSprite> Written { get; } = new(new Dictionary<TitleSprite, string>
    {
        [TitleSprite.SuperMetroidLogo] = "SuperMetroidLogo",
        [TitleSprite.NintendoCopyright] = "NintendoCopyright",
    });
}
