namespace SuperMetroid.Core.Progression;

/// <summary>
/// The written key of each <see cref="TextLanguage"/> (#2560), written out so renaming a member never changes a name an
/// extracted document spells it by, and the order the options' artwork walks the languages in.
/// </summary>
internal static partial class TextLanguageKeys
{
    /// <summary>Each TextLanguage member's written key.</summary>
    internal static WrittenKeys<TextLanguage> Written { get; } = new(new Dictionary<TextLanguage, string>
    {
        [TextLanguage.English] = "English",
        [TextLanguage.Japanese] = "Japanese",
    });

    /// <summary>The languages in the order the options' artwork lists them: English, then Japanese.</summary>
    internal static IReadOnlyList<TextLanguage> InListedOrder { get; } = Ensure.EveryMemberOnce<TextLanguage>(
    [
        TextLanguage.English,
        TextLanguage.Japanese,
    ]);
}
