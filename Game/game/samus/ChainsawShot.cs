using Engine.World;

namespace Game;

/// <summary>
/// A shot of the Chainsaw (Wave, Spazer and Plasma switched on together, uncharged): still, showing the charge flare's starburst in the Chainsaw's colours, spinning (#4621), it meets what
/// it lies in as it is fired, its Wave scan opening a blue door there, and from its next update on it is gone on any
/// update no power bomb is exploding through, as the cartridge's overread callback falls into the power bomb's (#4113).
/// While one is, it strikes what it touches, again each time it can be struck, and strikes the blast's border with its
/// own hit after the blast does, as the cartridge's Chainsaw runs the Power Bomb's own step (#4374).
/// </summary>
public partial class ChainsawShot : WaveShot
{
    /// <summary>Whether its first update, on which it meets what it lies in whatever else, has been played.</summary>
    private bool _firstPlayed;

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        base.BeforeTravel(room);
        if (_firstPlayed && !room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.IsExploding))
        {
            Leave(room);
            return;
        }

        _firstPlayed = true;

        // While a blast goes on, from its first update, it strikes the blast's border as the blast does, with its own
        // hit, after the blast's: a door the blast's hit would open takes the Chainsaw's in its place (#4374).
        foreach (PowerBomb bomb in room.Projectiles.OfType<PowerBomb>().Where(bomb => bomb.StrikesItsBorder).ToList())
            bomb.StrikeBorder(room, Hit);
    }
}
