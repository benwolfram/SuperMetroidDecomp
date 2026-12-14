namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Writes the words of the Godot game's own screens, which the cartridge has none of (<see cref="Rebirth.Shared.OwnWords"/>).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Gives the game's own words, and the Japanese one's own name.</summary>
    private void GiveOwnWords()
    {
        foreach ((string name, string words) in Rebirth.Shared.OwnWords.English)
            Words(name, words);
        JapaneseWords("language", "JAPANESE");
        JapaneseWords("language_flag", "\U0001F1EF\U0001F1F5");
        JapaneseWords("cartridge_language", "japanese");
    }
}
