namespace SuperMetroid.Core;

/// <summary>
/// The identity of this game's code, written as it is built from its tokens alone (#4566), so it is the same wherever
/// and however the same code is built. The asset extractor reads definitions from it, so the Android game makes its
/// assets again when it changes.
/// </summary>
public static partial class CodeIdentity
{
    /// <summary>The SHA-256 of the code's tokens, in hexadecimal.</summary>
    public static partial string Value { get; }
}
