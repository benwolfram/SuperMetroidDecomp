using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Missile Station Enhancer (#4806) as an option of the project's mod <c>redux</c>, MISSILE
/// STATION: a missile station fills her Super Missiles and Power Bombs with her Missiles, and works when she is full,
/// nothing of it but the station's data.
/// </summary>
public sealed class ReduxMissileStationChecks
{
    /// <summary>
    /// The project's mod of Super Metroid Redux, with its missile station on and its other options off.
    /// </summary>
    private static readonly ProjectMod Station = new("redux", "missile_station");

    /// <summary>The project's mod of Super Metroid Redux, with its missile station off.</summary>
    private static readonly ProjectMod Without = new("redux", "physics");

    /// <summary>
    /// Samus, short of all three, runs against Green Brinstar's missile station. With the option it fills her Missiles,
    /// Super Missiles and Power Bombs together, on the one update its work ends, as Redux's activation does all three
    /// at once ($84:FFD0, called from $84:8CD2); and, all three full, it takes her again, as Redux's access checks no
    /// longer turn her away ($84:B2EE, $84:B321, $84:AEC5). Without it, it fills her Missiles alone ($84:8CD0), and
    /// turns her away once they are full though the others are not.
    /// </summary>
    [Check]
    public void ReduxsMissileStationRefillsEveryAmmunitionAndWorksWhenFull()
    {
        using (var play = Begin(Station))
        {
            Expect.Equal("10/10 5/5 5/5", UseOnce(play, "with the option"),
                "what she carries after the station, with the option");
            Expect.True(Used(play), "with the option, the station takes her again when she is full");
        }

        using (var play = Begin(Without))
        {
            Expect.Equal("10/10 0/5 1/5", UseOnce(play, "without it"),
                "what she carries after the station, without the option");
            Expect.False(Used(play), "without the option, the station turns her away once her Missiles are full");
        }
    }

    /// <summary>
    /// Begins play in Green Brinstar's missile refill room with <paramref name="mod"/>, Samus right of its station,
    /// facing it, with 2 of 10 Missiles, none of 5 Super Missiles and 1 of 5 Power Bombs.
    /// </summary>
    private static GlitchPlay Begin(ProjectMod mod)
    {
        var play = new GlitchPlay("res://game/rooms/brinstar/green_brinstar_missile_refill.tscn",
            PixelPosition.FromWhole(130, 150), Facing.Left, projectMods: [mod], tasSync: false);
        Inventory inventory = play.Samus.Inventory;
        inventory.SetCapacity(Amounts.Missiles, 10);
        inventory.Restore(Amounts.Missiles, 2);
        inventory.SetCapacity(Amounts.SuperMissiles, 5);
        inventory.Restore(Amounts.SuperMissiles, 0);
        inventory.SetCapacity(Amounts.PowerBombs, 5);
        inventory.Restore(Amounts.PowerBombs, 1);
        play.Steps(30);
        return play;
    }

    /// <summary>
    /// Has her run left against the station until it takes her and holds her until it lets her go, expecting what she
    /// carries to change on one update alone; what she then carries, as each amount over its capacity.
    /// </summary>
    private static string UseOnce(GlitchPlay play, string what)
    {
        Expect.True(Used(play), $"{what}: the station takes her, short of all three");
        string before = Carried(play.Samus.Inventory);
        int changes = 0;
        for (int update = 0; play.Samus.State is UsingStationState; update++)
        {
            if (update == 300)
                throw new CheckFailedException($"{what}: the station held her 300 updates");
            play.Step();
            string now = Carried(play.Samus.Inventory);
            if (now != before)
                changes++;
            before = now;
        }

        Expect.Equal(1, changes, $"{what}: the updates on which what she carries changed");
        return before;
    }

    /// <summary>
    /// Whether the station takes her: she steps right, away from it, for 20 updates, then runs left against it for at
    /// most 60.
    /// </summary>
    private static bool Used(GlitchPlay play)
    {
        for (int update = 0; update < 20; update++)
            play.Step(GameAction.Right);
        for (int update = 0; update < 60; update++)
        {
            play.Step(GameAction.Left);
            if (play.Samus.State is UsingStationState)
                return true;
        }

        return false;
    }

    private static string Carried(Inventory inventory) => string.Join(" ",
        new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs }
            .Select(amount => $"{inventory.Amount(amount)}/{inventory.Capacity(amount)}"));
}
