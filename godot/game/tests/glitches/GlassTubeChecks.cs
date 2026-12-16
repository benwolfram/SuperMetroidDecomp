using Engine.Actors;
using Engine.Actors.Components;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>Checks of the Glass Tunnel's tube as it takes hold of Samus and breaks (#4595).</summary>
public sealed class GlassTubeChecks
{
    /// <summary>
    /// A run set off by the press that cracks the tube is held as it was on that update, its picture standing still
    /// until the tube lets her go, as the cartridge's stationary lock animates nothing: she was left running in place
    /// while it burst (#4595).
    /// </summary>
    [Check]
    public void ARunTheTubeTakesHoldOfStandsStillWhileItBursts()
    {
        using var play = new GlitchPlay("rooms/maridia/glass_tunnel.room", PixelPosition.FromWhole(128, 0), Facing.Right);
        play.Restart(PixelPosition.FromWhole(128, play.RestingY(128, 22)), Facing.Right);
        foreach (Enemy enemy in play.Room.Enemies.ToList())
            play.Room.Remove(enemy);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        play.Step();
        PowerBomb bomb = Captures.LayPowerBomb(samus, samus.Position);
        for (int update = 0; update < 400 && play.Room.Projectiles.Contains(bomb); update++)
            play.Step();
        Expect.False(play.Room.Projectiles.Contains(bomb), "the blast is over");
        Expect.False(samus.State is HeldState, "the tube holds her before she acts");

        play.Step(GameAction.Right);
        Expect.True(samus.State is HeldState { Was: RunningState }, $"the press that cracks the tube holds her running (she is in {samus.State.GetType().Name})");

        ActorVisual picture = samus.GetNode<ActorVisual>("Visual/Picture");
        string held = picture.Picture;
        for (int update = 0; update < 400 && samus.State is HeldState; update++)
        {
            play.Step(GameAction.Right);
            if (samus.State is HeldState)
                Expect.Equal(held, picture.Picture);
        }

        Expect.False(samus.State is HeldState, "the tube lets her go");
    }
}
