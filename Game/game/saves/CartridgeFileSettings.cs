using Engine.Configuration;
using Game.Settings;

namespace Game.Saves;

/// <summary>
/// What the cartridge keeps with each file of the player's settings (#4460): the language its words are in, and its two
/// special settings, MOONWALK and ICON CANCEL. The game keeps them with the player's configuration, one shared by every
/// game (#4647).
/// </summary>
/// <param name="Language">The language, by the name of its file of words.</param>
/// <param name="Moonwalk">MOONWALK (<see cref="ControlSettings.Moonwalk"/>).</param>
/// <param name="IconCancel">ICON CANCEL (<see cref="PlaySettings.IconCancel"/>).</param>
public sealed record CartridgeFileSettings(string Language, bool Moonwalk, bool IconCancel)
{
    /// <summary>These settings as the player's configuration has them.</summary>
    public static CartridgeFileSettings Of(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new(configuration.Get<TextSettings>().LanguageNow, configuration.Get<ControlSettings>().Moonwalk, configuration.Get<PlaySettings>().IconCancel);
    }

    /// <summary>Makes these settings the player's in <paramref name="configuration"/>.</summary>
    public void ApplyTo(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.Update<TextSettings>(text => text with { Language = Language });
        configuration.Update<ControlSettings>(controls => controls with { Moonwalk = Moonwalk });
        configuration.Update<PlaySettings>(play => play with { IconCancel = IconCancel });
    }
}
