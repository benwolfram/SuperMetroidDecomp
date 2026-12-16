using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Game.Tests.Glitches;

namespace Game.Tests;

/// <summary>Checks of a room made ready ahead of Samus's coming into it, as a door's passage does it (#4938).</summary>
public sealed class RoomPreparationChecks
{
    /// <summary>
    /// The Wrecked Ship's attic is made ready with the ship dead: its backdrop of the ship with its power on, which has a
    /// screen that moves there alone, is no part of it, and stopped the game (#5050).
    /// </summary>
    [Check]
    public void TheAtticIsMadeReadyWithTheShipDead()
    {
        const string attic = "res://game/rooms/wrecked_ship/attic.tscn";
        GlitchRoom room = GlitchRoom.Open("prepares_attic", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        var playing = (PlayingMode)play.Session.Mode;
        playing.PrepareRoom(attic, "ToWreckedShipMainShaft");
        playing.PrepareMore();
        playing.PrepareMore();
        playing.ChangeRoom(attic, new Engine.World.RoomEntry("ToWreckedShipMainShaft", PixelVelocity.Zero, Facing.Right));
        Expect.Equal("wrecked_ship_power_off", play.Room.Terrain.Graphics);
    }
}
