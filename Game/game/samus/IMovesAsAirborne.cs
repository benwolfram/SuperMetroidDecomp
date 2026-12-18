namespace Game;

/// <summary>One who may be moving as one in the air, whatever lies under them.</summary>
public interface IMovesAsAirborne
{
    /// <summary>Whether they are.</summary>
    bool MovesAsAirborne { get; }
}
