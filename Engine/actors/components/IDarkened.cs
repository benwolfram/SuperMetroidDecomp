namespace Engine.Actors.Components;

/// <summary>
/// A thing that is at times dark (the experiment of #3999): while it is, what of it gives off light
/// (<see cref="SurfaceEmission"/>) gives none, as a door held shut is a dead grey. Presentation alone: nothing of play
/// reads it.
/// </summary>
public interface IDarkened
{
    /// <summary>Whether it is dark now.</summary>
    bool IsDark { get; }
}
