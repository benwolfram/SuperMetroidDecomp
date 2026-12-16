using Engine.Mods;

namespace Engine.Actors;

/// <content>What mods' code is offered of a shot that is no member as it stands.</content>
public partial class Projectile
{
    /// <summary>Ends it where it is, leaving what its data says it leaves.</summary>
    [ForMods("end_now")]
    private void EndNow() => End(Room);

    /// <summary>Moves it across by <paramref name="distance"/>, for one its code moves itself, until the room's blocks are in the way, and says whether they were.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods]
    private bool MoveAcross(Pixels distance) => MoveAcrossMeetingTerrain(Room, distance);

    /// <summary>Moves it down by <paramref name="distance"/>, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods]
    private bool MoveDown(Pixels distance) => MoveDownMeetingTerrain(Room, distance);

    /// <summary>Shows or hides it, as one that flickers is. Only what is seen changes.</summary>
    /// <param name="shown">True to show it, false to hide it.</param>
    [ForMods]
    private void SetShown(bool shown) => Visible = shown;
}
