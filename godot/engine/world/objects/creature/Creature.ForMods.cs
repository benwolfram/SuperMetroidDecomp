using Engine.Mods;

namespace Engine.World.Objects;

/// <content>What mods' code is offered of a creature that is no member as it stands.</content>
public abstract partial class Creature
{
    /// <summary>Moves it across by <paramref name="distance"/>, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods("move_across")]
    private bool MoveAcrossFor(Pixels distance) => MoveAcrossBy(distance);

    /// <summary>Moves it down by <paramref name="distance"/>, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods("move_down")]
    private bool MoveDownFor(Pixels distance) => MoveDownBy(distance);
}
