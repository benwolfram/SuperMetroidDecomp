using Engine.Configuration;
namespace Game.Settings;

/// <summary>The game's words (#5253): their language, and what an item's message says. The section of the configuration named for it.</summary>
public sealed record TextSettings
{
    /// <summary>The language a player has who has chosen none: English, as on a new file.</summary>
    public const string DefaultLanguage = "english";

    /// <summary>
    /// The LANGUAGE of the game's words (#4460), which the cartridge keeps with each file: the name of its file of words,
    /// one of the files of the languages folder (#4834); none while the player has chosen none.
    /// </summary>
    public string? Language { get; init; }

    /// <summary>ITEM DESCRIPTIONS (#4787): an item's message is its name over the manual's description of it; off, it is the cartridge's own words. On by default.</summary>
    public bool ItemDescriptions { get; init; } = true;

    /// <summary>The language of the game's words: the one chosen, or English.</summary>
    public string LanguageNow => Language ?? DefaultLanguage;

    /// <summary>These settings with the language <paramref name="by"/> steps on from the one now among <paramref name="languages"/>, round again past either end.</summary>
    /// <exception cref="InvalidOperationException">The language now is not one of them.</exception>
    public TextSettings WithLanguageStepped(IReadOnlyList<string> languages, int by)
    {
        ArgumentNullException.ThrowIfNull(languages);
        if (!languages.Contains(LanguageNow))
            throw new InvalidOperationException($"The language set, \"{LanguageNow}\", is not one of the game's: {string.Join(", ", languages)}.");
        return this with { Language = SettingChoices.Stepped(LanguageNow, languages, by) };
    }

    /// <summary>The name of the words, in each language's file, that say which of the cartridge's languages it is built on.</summary>
    private const string CartridgeLanguageWords = "cartridge_language";

    /// <summary>Which of the cartridge's own languages <paramref name="session"/>'s words are built on.</summary>
    public static string CartridgeLanguageOf(Engine.Core.GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return CartridgeLanguageOf(session.Text);
    }

    /// <summary>Which of the cartridge's own languages <paramref name="words"/> are built on.</summary>
    public static string CartridgeLanguageOf(Engine.Shared.GameText words)
    {
        ArgumentNullException.ThrowIfNull(words);
        return words.Get(CartridgeLanguageWords);
    }
}
