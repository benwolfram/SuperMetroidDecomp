namespace Engine.World;

/// <summary>
/// A thing set in the room's rock: a door's cap, a face block (#4402). A shake that throws the room's tiles throws it with
/// them, as it is part of the wall it stands in, so a Super Missile's blast shakes the doors and the skull blocks as it
/// shakes the rock about them; and an enemy set in rock takes no shake of its own while the rock is thrown, which
/// cancelled the rock's across. Presentation alone: where it is in play does not move.
/// </summary>
public interface ISetInRock
{
}
