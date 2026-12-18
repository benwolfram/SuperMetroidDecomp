namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The identity of the code that makes the Godot game's assets, written as it is built from its tokens alone (#4566), so
/// it is the same wherever and however the same code is built: its own, and that of the Ogg Vorbis encoder it runs and of
/// the source generators that write part of it (the additional files its project marks). The shared library it decodes
/// the cartridge with has its own (<see cref="AssetExtraction.CodeIdentity"/>).
/// </summary>
internal static partial class CodeIdentity
{
    /// <summary>The SHA-256 of the code's tokens, in hexadecimal.</summary>
    internal static partial string Value { get; }
}
