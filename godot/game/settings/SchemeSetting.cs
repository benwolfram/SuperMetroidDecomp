using Engine.Core;

namespace Game.Settings;

/// <summary>
/// A setting that names a control scheme (#5088): one of the game's own, or one of a mod's by its file's name. It may name
/// one that is not there, its mod switched off or gone; what is played with then is the game's own first
/// (<see cref="Schemes.InstalledSchemes"/>), and the name is kept, so that the mod switched on again is played with again.
/// </summary>
public sealed class SchemeSetting(string name, string first) : Setting(name)
{
    /// <summary>The name written, or the first of the game's own where none is.</summary>
    public string In(SettingValues settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.Find(Name) ?? first;
    }

    /// <summary>Sets it in <paramref name="layer"/> to the scheme named <paramref name="scheme"/>.</summary>
    public void Set(Dictionary<string, string> layer, string scheme)
    {
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentException.ThrowIfNullOrWhiteSpace(scheme);
        layer[Name] = scheme;
    }
}
