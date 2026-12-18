namespace Game.Settings;

/// <summary>
/// One of the game's own settings, set on the options menu: its name in the settings' layers, and how it is read from
/// them and written to one. None is the cartridge's; with each at its default the game looks and plays as it did before
/// the menu existed.
/// </summary>
public abstract class Setting(string name)
{
    /// <summary>The setting's name in the layers.</summary>
    public string Name { get; } = name;
}
