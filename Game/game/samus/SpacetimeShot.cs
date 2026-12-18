using Engine.Actors;
using Engine.World;

namespace Game;

/// <summary>
/// A shot of the Spacetime Beam (Ice, Spazer and Plasma switched on together): as it is launched, on the press, it asks
/// for the beam's travel (<see cref="SpacetimeTravel"/>), whose gathering tears space about Samus
/// (<see cref="SpacetimeFold"/>, #4623).
/// </summary>
public partial class SpacetimeShot : Projectile
{
    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.OnLaunched(room);
        SpacetimeTravel.Of(room.Session).Ask();
    }
}
