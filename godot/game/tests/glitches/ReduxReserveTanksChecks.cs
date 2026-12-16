using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Reserve Tanks, Nodever2's and Benox50's reserve tank fixes: a reserve tank comes full
/// ($84:8986); nothing of it but the reserve tank's data.
/// </summary>
public sealed class ReduxReserveTanksChecks
{
    /// <summary>The project's mod of Super Metroid Redux, its Reserve Tanks on, its other options off.</summary>
    private static readonly ProjectMod On = new("redux", "reserve_tanks");

    /// <summary>The project's mod of Super Metroid Redux, with its Reserve Tanks off.</summary>
    private static readonly ProjectMod Off = new("redux");

    /// <summary>
    /// With one reserve tank holding 40, a second collected in the Morph Ball's room raises her reserves to 200 and,
    /// with the option on, fills them to it, as Redux's grant stores the new capacity as what they hold ($84:8986);
    /// off, they hold 40 still, as the cartridge's grant gives none.
    /// </summary>
    [Check]
    public void AReserveTankComesFull()
    {
        Expect.Equal("200/200", Collected(On), "with the option on");
        Expect.Equal("40/200", Collected(Off), "with the option off");
    }

    /// <summary>
    /// Lays a reserve tank where the Morph Ball lies in the open, walks her into it with one tank holding 40, and says
    /// what her reserves hold over what they can as its message comes up.
    /// </summary>
    private static string Collected(ProjectMod mod)
    {
        using var play = new GlitchPlay(
            "res://game/rooms/brinstar/morph_ball.tscn", PixelPosition.FromWhole(1360, 640), Facing.Left,
            projectMods: [mod], tasSync: false);
        GameSession session = play.Session;
        WorldIndex index = session.WorldIndex;
        var items = new Dictionary<string, string>(index.Authored.Items)
        {
            ["morph_ball_exposed_morph_ball"] = "items/reserve_tank.json",
        };
        session.UseLayout(
            index.Laid(index.Authored.Leads, items, index.Authored.Places, new Dictionary<string, Godot.Vector2I>()));
        play.Restart(PixelPosition.FromWhole(1080, play.RestingY(1080, 40)), Facing.Right);
        Inventory inventory = play.Samus.Inventory;
        inventory.Grant(Equipment.ReserveTank);
        inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        inventory.Restore(Amounts.ReserveEnergy, 40);
        for (int update = 0; session.Mode is not MessageBoxMode; update++)
        {
            if (update > 120)
                throw new CheckFailedException("She did not collect the reserve tank in 120 updates.");
            play.Step(GameAction.Right);
        }

        return $"{inventory.Amount(Amounts.ReserveEnergy)}/{inventory.Capacity(Amounts.ReserveEnergy)}";
    }
}
