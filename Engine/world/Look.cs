namespace Engine.World;

/// <summary>
/// A kind of the looks laid over the cartridge's, each of which the player switches on or off as one
/// (<see cref="WorldLight.Shows"/>), leaving the game as it looked before that kind existed. Every effect of a kind
/// reads its switch where it decides whether to show, so a new effect comes under its switch by being made.
/// </summary>
public enum Look
{
    /// <summary>
    /// Every lighting effect: the world's darkness and a room's further dark, lights cast onto the room and their shadows,
    /// what gives off light of its own, lit doors, the visor's light, and water darkening what lies deep in it.
    /// </summary>
    Lighting,

    /// <summary>
    /// Every effect drawn in depth in place of the cartridge's pictures: shots, blasts, flares and what is spat, real
    /// water and what lies in a liquid bent by it, heat shimmer, boiling liquids, and the rain, fog, spores and steam.
    /// </summary>
    InDepth,
}
