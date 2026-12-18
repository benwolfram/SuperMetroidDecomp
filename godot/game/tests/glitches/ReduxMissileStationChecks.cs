using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's missile stations, as an option of the project's mod <c>redux</c>, MISSILE STATION: a missile
/// station refills her Super Missiles and Power Bombs with her Missiles, so it works while any of them is not full, and
/// once all of them are it takes no hold of her (#5204).
/// </summary>
public sealed class ReduxMissileStationChecks
{
    /// <summary>How many updates she runs against the station for: long enough for it to take her and finish.</summary>
    private const int Updates = 300;

    /// <summary>The project's mod of Super Metroid Redux, with its missile station on and its other options off.</summary>
    private static readonly ProjectMod Station = new("redux", "missile_station");

    /// <summary>
    /// Run against with her Missiles full and her Super Missiles not, the station works and fills them; run against with
    /// all three full, it does not take her.
    /// </summary>
    [Check]
    public void ReduxsMissileStationWorksOnlyUntilAllHerAmmunitionIsFull()
    {
        Expect.Equal("worked 10 5 4", RunAgainst(missiles: 10, superMissiles: 2, powerBombs: 4), "her Super Missiles not full");
        Expect.Equal("did not work 10 5 4", RunAgainst(missiles: 10, superMissiles: 5, powerBombs: 4), "all of them full");
    }

    /// <summary>
    /// Has her run left against Green Brinstar's missile station with ten Missiles, five Super Missiles and four Power
    /// Bombs at most and so many of each, and says whether it took her and what she has after.
    /// </summary>
    private static string RunAgainst(int missiles, int superMissiles, int powerBombs)
    {
        using var play = new GlitchPlay("rooms/brinstar/green_brinstar_missile_refill.room",
            PixelPosition.FromWhole(130, 150), Facing.Left, projectMods: [Station], tasSync: false);
        Inventory inventory = play.Samus.Inventory;
        foreach ((string amount, int most, int now) in new[]
                 { (Amounts.Missiles, 10, missiles), (Amounts.SuperMissiles, 5, superMissiles), (Amounts.PowerBombs, 4, powerBombs) })
        {
            inventory.SetCapacity(amount, most);
            inventory.Restore(amount, now);
        }

        bool worked = false;
        for (int update = 0; update < Updates; update++)
        {
            play.Step([GameAction.Left]);
            worked |= play.Samus.State is UsingStationState;
        }

        return $"{(worked ? "worked" : "did not work")} {inventory.Amount(Amounts.Missiles)} {inventory.Amount(Amounts.SuperMissiles)} {inventory.Amount(Amounts.PowerBombs)}";
    }
}
