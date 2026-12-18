using Engine.Actors;

namespace Game;

/// <summary>One a claw may take hold of and carry.</summary>
public interface ICanBeSeized
{
    /// <summary>Takes hold of them with <paramref name="grip"/>.</summary>
    void Seize(Grip grip);

    /// <summary>Lets go of them, if it is <paramref name="grip"/> that holds them.</summary>
    void LetGoOf(Grip grip);

    /// <summary>Lets them go standing, or thrown back where they are let go so.</summary>
    void BeReleased();
}
