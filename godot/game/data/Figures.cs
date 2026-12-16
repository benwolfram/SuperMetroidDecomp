using System.Globalization;
using Engine.Core;

namespace Game.Data;

/// <summary>
/// The figures of the game so far that the words of a screen may write, each by its name in braces where it goes
/// (<c>"{play_hours}:{play_minutes}"</c>): the pause screen's, and the ending's clear time.
/// </summary>
[Engine.Mods.ModNames("Figures")]
public static class Figures
{
    /// <summary>The share of the places items lie in the world whose items she has found, out of a hundred, as three figures, a stop and a tenth: <c>045.0</c>.</summary>
    public const string ItemsFoundPercent = "items_found_percent";

    /// <summary>The hours of the time, in two figures, held at 99: of the time played, or on the ending of the time it shows.</summary>
    public const string PlayHours = "play_hours";

    /// <summary>The minutes of the time past its hours, in two figures.</summary>
    public const string PlayMinutes = "play_minutes";

    /// <summary>The seconds of the time past its minutes, in two figures.</summary>
    public const string PlaySeconds = "play_seconds";

    /// <summary>Each figure of <paramref name="session"/>'s game as it stands, by its name, the time being the time played.</summary>
    public static IReadOnlyDictionary<string, string> Of(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return Of(session, Played(session));
    }

    /// <summary>Each figure of <paramref name="session"/>'s game as it stands, by its name, the time being <paramref name="time"/>.</summary>
    public static IReadOnlyDictionary<string, string> Of(GameSession session, TimeSpan time)
    {
        ArgumentNullException.ThrowIfNull(session);
        IReadOnlyCollection<string> places = [.. session.Layout.Items.Keys];
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ItemsFoundPercent] = Share(places.Count(session.Progress.Has), places.Count),
            [PlayHours] = Two(Math.Min(99, (int)time.TotalHours)),
            [PlayMinutes] = Two(time.Minutes),
            [PlaySeconds] = Two(time.Seconds),
        };
    }

    /// <summary>The time <paramref name="session"/>'s game has been played for, at sixty updates a second, to the second.</summary>
    public static TimeSpan Played(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return TimeSpan.FromSeconds(session.Progress.PlayUpdates / 60);
    }

    /// <summary><paramref name="found"/> out of <paramref name="places"/>, out of a hundred, its tenths cut off and not rounded.</summary>
    internal static string Share(int found, int places)
    {
        int tenths = places == 0 ? 0 : found * 1000 / places;
        return string.Create(CultureInfo.InvariantCulture, $"{tenths / 10:000}.{tenths % 10}");
    }

    private static string Two(int figures) => figures.ToString("00", CultureInfo.InvariantCulture);
}
