namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// How a picture's name and the extracted artwork spell each appearance input (#1466); the extractor reads the spellings
/// back.
/// </summary>
public static partial class AppearanceInputTokens
{
    /// <summary>Kraid's backdrop's spelling.</summary>
    internal const string KraidBackdrop = "kraid-backdrop";

    /// <summary>What an animation's spelling begins with, before its name.</summary>
    internal const string AnimationPrefix = "animation ";

    /// <summary>What an encounter look's spelling begins with, before its encounter and the look's name.</summary>
    internal const string EncounterLookPrefix = "look ";
}
