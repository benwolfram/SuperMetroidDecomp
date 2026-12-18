namespace Engine.World.Objects;

/// <summary>
/// What a station does with the player it has taken, and holds, before it asks whether to be used
/// (<see cref="Station.PreludeFor"/>): played one update at a time, the first on the update it took them, and asked
/// after on the update it is done.
/// </summary>
public interface IStationPrelude
{
    /// <summary>Plays one update of it, and says whether it goes on into the next.</summary>
    bool Continues();
}
