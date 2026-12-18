namespace Game.Enemies;

/// <summary>
/// An enemy that a power bomb's blast reaches while it takes no other hit, as a Rinka forming does, or a swooper's
/// flames: the cartridge's sweep of the enemies asks nothing of an enemy's ignoring of Samus, which is what keeps her
/// shots and touch off it.
/// </summary>
public interface IReachedByBlast
{
    /// <summary>Whether the blast reaches it now, whatever it answers to the other hits.</summary>
    bool IsReachedByBlast { get; }
}
