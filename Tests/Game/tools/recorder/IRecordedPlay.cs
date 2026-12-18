using Engine.Core;

namespace Game.Tools;

/// <summary>
/// What the recorder records (<see cref="Recorder"/>): a game played an update at a time, the title's demos
/// (<see cref="AttractPlay"/>) or a recorded movie (<see cref="MoviePlay"/>), its sound played into the recording's.
/// </summary>
public interface IRecordedPlay : IDisposable
{
    /// <summary>The game being played now.</summary>
    GameSession Session { get; }

    /// <summary>Where in what is played the game is, for the line over the picture: empty where it says no more than the game's update.</summary>
    string Place { get; }

    /// <summary>Plays one update of the game, and the sounds' host's turn after it; returns whether it was the last to record.</summary>
    bool Step();

    /// <summary>What is to be said of the play once it is recorded, beside the recording's own account; empty when nothing.</summary>
    string Account { get; }
}
