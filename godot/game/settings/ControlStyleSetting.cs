using Engine.Core;

namespace Game.Settings;

/// <summary>
/// The control STYLE (#4295): the name of one of the styles offered (<see cref="ControlStyle.Schemes"/>), the game's own
/// and any a mod adds; the first offered until one is set, or where the one set is offered no longer, as when the mod
/// that added it is switched off. Names written before the styles were data (<c>CLASSIC</c>) are read as theirs.
/// </summary>
public sealed class ControlStyleSetting(string name) : Setting(name)
{
    /// <summary>The style set, its name in lower case; empty where none is.</summary>
    public string In(SettingValues settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.Find(Name)?.ToLowerInvariant() ?? "";
    }

    /// <summary>Sets it in <paramref name="layer"/> to the style <paramref name="style"/>.</summary>
    public void Set(Dictionary<string, string> layer, string style)
    {
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentException.ThrowIfNullOrWhiteSpace(style);
        layer[Name] = style.ToLowerInvariant();
    }

    /// <summary>
    /// Sets it in <paramref name="layer"/> to the style <paramref name="by"/> steps on from the one in force for
    /// <paramref name="session"/>, among those offered, round again past either end.
    /// </summary>
    public void Step(GameSession session, Dictionary<string, string> layer, int by)
    {
        ArgumentNullException.ThrowIfNull(session);
        IReadOnlyList<ControlScheme> schemes = ControlStyle.Schemes(session.Content);
        int at = schemes.ToList().FindIndex(scheme => scheme.Name == In(session.Settings));
        Set(layer, schemes[(((Math.Max(at, 0) + by) % schemes.Count) + schemes.Count) % schemes.Count].Name);
    }
}
