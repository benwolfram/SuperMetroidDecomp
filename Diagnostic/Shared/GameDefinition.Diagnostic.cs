namespace Engine.Core;

/// <summary>What a game definition gives a diagnostic run (<see cref="FrameTimes"/>), which plays it unattended, nothing pressed.</summary>
public abstract partial class GameDefinition
{
    /// <summary>Whether a diagnostic run's <paramref name="session"/> has played all it plays: the run is written and the program ends.</summary>
    public abstract bool HasDiagnosed(GameSession session);
}
