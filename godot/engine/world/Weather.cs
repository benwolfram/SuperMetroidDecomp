using System.Diagnostics;

namespace Engine.World;

/// <summary>
/// Whether it rains out of doors, for show alone (the owner's, #4331): decided at random as the session begins and again
/// every <see cref="Lasts"/> of real time, by the clock and not by the game's updates, for as long as the game runs.
/// It draws from a generator of its own, never the game's random number, and nothing of play reads it: a room's rain
/// asks it whether to fall, where the room does not say it always falls or never does. The session holds it, so it
/// outlasts the rooms that ask it.
/// </summary>
public sealed class Weather
{
    /// <summary>How long, in real time, each spell of weather lasts before it is decided again.</summary>
    public static readonly TimeSpan Lasts = TimeSpan.FromMinutes(15);

    private readonly Random _chance = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    /// <summary>How many spells have been decided: the one in force is the last.</summary>
    private long _spells;

    private bool _raining;

    /// <summary>What the weather is held at; null while it is decided by chance (<see cref="Hold"/>).</summary>
    private bool? _held;

    /// <summary>Holds the weather at raining, or at not, from now on: for what shows the same play the same every time, as a recording does.</summary>
    public void Hold(bool raining) => _held = raining;

    /// <summary>Whether it rains now.</summary>
    public bool Raining
    {
        get
        {
            if (_held is { } held)
                return held;
            long spell = _clock.Elapsed.Ticks / Lasts.Ticks + 1;
            while (_spells < spell)
            {
                _raining = _chance.Next(2) == 0;
                _spells++;
            }

            return _raining;
        }
    }
}
