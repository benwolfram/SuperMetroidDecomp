namespace SuperMetroid.Core.Escape.Artwork;

/// <summary>
/// The written key of each <see cref="EscapeTypewriterMessageId"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class EscapeTypewriterMessageIdKeys
{
    /// <summary>Each EscapeTypewriterMessageId member's written key.</summary>
    internal static WrittenKeys<EscapeTypewriterMessageId> Written { get; } = new(new Dictionary<EscapeTypewriterMessageId, string>
    {
        [EscapeTypewriterMessageId.Ceres] = "Ceres",
        [EscapeTypewriterMessageId.Zebes] = "Zebes",
    });
}
