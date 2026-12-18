using Engine.Collision;
using Engine.Mods;
using Engine.Shared;

namespace Engine.Actors;

/// <content>What mods' code is offered of an enemy that is no member as it stands.</content>
public abstract partial class Enemy
{
    /// <summary>The energy it has left.</summary>
    [ForMods]
    private int Energy => Health.Current;

    /// <summary>The energy it began with.</summary>
    [ForMods]
    private int MostEnergy => Health.Maximum;

    /// <summary>Where the player is.</summary>
    [ForMods]
    private PixelPosition PlayerPosition => Target;

    /// <summary>Turns it to face the other way.</summary>
    [ForMods]
    private void TurnRound() => Facing = Facing.Opposite();

    /// <summary>Moves it across by <paramref name="distance"/>, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods("move_across")]
    private MoveResult MoveAcrossFor(Pixels distance) => Room.Mover.MoveAcross(MovingBody(), distance, MoveOptions.AmongBlocks);

    /// <summary>Moves it down by <paramref name="distance"/>, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.</summary>
    /// <param name="distance">How far, in pixels; less than nothing for upward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods("move_down")]
    private MoveResult MoveDownFor(Pixels distance) => Room.Mover.MoveDown(MovingBody(), distance, MoveOptions.AmongBlocks);

    /// <summary>
    /// Walks it across by <paramref name="distance"/>, rightward or, where that is less than nothing, leftward: as
    /// move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks
    /// stopped it.
    /// </summary>
    /// <param name="distance">How far, in pixels; less than nothing for leftward.</param>
    /// <returns>Whether the room's blocks stopped it short.</returns>
    [ForMods("walk")]
    private MoveResult WalkFor(Pixels distance) => Room.Mover.MoveAcross(MovingBody(), distance, Walking);

    /// <summary>How a walk is tried: ground that falls away is followed down as steeply as the steepest slope goes.</summary>
    private static readonly MoveOptions Walking = MoveOptions.AmongBlocks with { ClimbPerPixel = 2, FollowGroundDown = 2 };

    /// <summary>Whether it stands on the room's blocks.</summary>
    [ForMods("is_on_ground")]
    private bool StandsOnGround => Room.Mover.IsOnGround(MovingBody(), MoveOptions.AmongBlocks);

    /// <summary>Shows or hides it, as one that blinks is. Only what is seen changes.</summary>
    /// <param name="shown">True to show it, false to hide it.</param>
    [ForMods]
    private void SetShown(bool shown) => Visible = shown;

    /// <summary>Gives it <paramref name="amount"/> of its energy back, up to what it began with.</summary>
    /// <param name="amount">How much energy, a whole number from 0 up.</param>
    [ForMods]
    private void RestoreEnergy(int amount) => Health.Restore(amount);

    /// <summary>Leaves an effect, the timeline <paramref name="file"/>, at <paramref name="at"/>.</summary>
    /// <param name="file">The timeline's data file, by its path, as "effects/dud_shot.json".</param>
    /// <param name="at">Where in the room it is left.</param>
    [ForMods("leave_effect")]
    private void LeaveEffectAt(string file, PixelPosition at) => LeaveEffect(file, at);

    private Collider MovingBody() => Body ?? throw new InvalidOperationException($"The enemy \"{Name}\" has no collider \"Body\" to move by.");
}
