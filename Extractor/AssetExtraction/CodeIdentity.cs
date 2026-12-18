namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The identity of the extractor's shared library, written as it is built from its tokens alone (#4566), so it is the
/// same wherever and however the same code is built: its own, and that of the source generators that write part of it
/// and of the old game's code (the additional files its project marks).
/// </summary>
internal static partial class CodeIdentity
{
    /// <summary>The SHA-256 of the code's tokens, in hexadecimal.</summary>
    internal static partial string Value { get; }
}
