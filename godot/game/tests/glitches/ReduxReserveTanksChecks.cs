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
/// ($84:8986), and her reserves keep what is left once she is full, refilled by themselves or poured on the pause
/// screen ($82:DC31, $82:AF4F), a refill by themselves holds her safety from the hurt that started it ($82:DC34), and
/// pouring on the pause screen stops as the selector leaves its line or at a press ($82:DC60, $82:AF57); nothing of it
/// but the reserve tank's data, her own and the pause screen's.
/// </summary>
public sealed class ReduxReserveTanksChecks
{
    /// <summary>The project's mod of Super Metroid Redux, its Reserve Tanks on, its other options off.</summary>
    private static readonly ProjectMod On = new("redux", "reserve_tanks");

    /// <summary>The project's mod of Super Metroid Redux, with its Reserve Tanks off.</summary>
    private static readonly ProjectMod Off = new("redux");

    /// <summary>A press down on the equipment page.</summary>
    private static readonly GameAction[] Down = [GameAction.MenuDown];

    /// <summary>A press up on the equipment page.</summary>
    private static readonly GameAction[] Up = [GameAction.MenuUp];

    /// <summary>A press right on the equipment page.</summary>
    private static readonly GameAction[] Right = [GameAction.MenuRight];

    /// <summary>A press left on the equipment page.</summary>
    private static readonly GameAction[] Left = [GameAction.MenuLeft];

    /// <summary>A press of confirm on the equipment page, as the cartridge's A.</summary>
    private static readonly GameAction[] Confirm = [GameAction.Jump, GameAction.Confirm];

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
    /// With no energy left of 99 and her reserves holding 100, refilling by themselves: with the option on the refill
    /// gives her 99 and leaves 1 in them, ending an update later than the cartridge's, on the first update that gives
    /// her nothing, as Redux's refill finds her full ($82:DC46); off, being full empties them, as the cartridge's does,
    /// and the refill ends on that update.
    /// </summary>
    [Check]
    public void TheReservesKeepWhatIsLeftAfterRefillingByThemselves()
    {
        (string on, int onUpdates) = RefilledByThemselves(On);
        (string off, int offUpdates) = RefilledByThemselves(Off);
        Expect.Equal("99 1", on, "her energy and reserves after the refill, with the option on");
        Expect.Equal("99 0", off, "her energy and reserves after the refill, with the option off");
        Expect.Equal(offUpdates + 1, onUpdates, "the refill's updates with the option on, for the cartridge's");
    }

    /// <summary>
    /// With 50 energy of 99 and her reserves holding 100, poured on the pause screen: down to the pouring line and
    /// confirm. With the option on she is full and they keep 51, as Redux's pouring finds her full ($82:AF4F); off,
    /// she is full and they are empty, as the cartridge's pouring leaves them.
    /// </summary>
    [Check]
    public void TheReservesKeepWhatIsLeftAfterPouring()
    {
        Expect.Equal("99 51", Poured(On, (0, Down), (1, Confirm)), "with the option on");
        Expect.Equal("99 0", Poured(Off, (0, Down), (1, Confirm)), "with the option off");
    }

    /// <summary>
    /// With 50 energy of 399 and her reserves holding 200, poured by hand: down to the pouring line and confirm, and
    /// confirm again once they are empty. With the option on all 200 go in, a whole number of sounds' worth, so the
    /// pouring's count runs out on its last update and it is over with the selector still on the pouring line, as
    /// Redux's is ($82:AF4F, its count at 0 taking the way that starts a pouring); the second press starts one that
    /// ends at once, the selector going up, and they still refill by hand. Off, the cartridge's pouring ends with the
    /// selector going up, and the second press switches them to refill by themselves.
    /// </summary>
    [Check]
    public void PouringAWholeCountOfSoundsEndsOnThePouringLine()
    {
        Expect.Equal("250 0 by hand", PouredAll(On), "with the option on");
        Expect.Equal("250 0 by themselves", PouredAll(Off), "with the option off");
    }

    /// <summary>
    /// Pauses with 50 energy of 399 and her reserves holding 200, poured by hand, turns to the equipment page, presses
    /// down and confirm, and confirm again 220 updates later: her energy and reserves then, and how they refill.
    /// </summary>
    private static string PouredAll(ProjectMod mod)
    {
        using GlitchPlay play = ReduxEquipmentPageChecks.Paused([mod], found: 0, setup: samus =>
        {
            GiveReserves(samus, auto: false);
            samus.Inventory.SetCapacity(Amounts.ReserveEnergy, 200);
            samus.Inventory.Restore(Amounts.ReserveEnergy, 200);
            samus.Inventory.SetCapacity(Amounts.Energy, 399);
            samus.Inventory.Restore(Amounts.Energy, 50);
        });
        play.Step(Down);
        play.Step(Confirm);
        play.Steps(220);
        play.Step(Confirm);
        play.Steps(20);
        Inventory inventory = play.Samus.Inventory;
        Expect.True(play.Session.Mode is PauseScreen, "still paused");
        string refill = inventory.IsOn(Equipment.ReserveTank) ? "by themselves" : "by hand";
        return $"{inventory.Amount(Amounts.Energy)} {inventory.Amount(Amounts.ReserveEnergy)} {refill}";
    }

    /// <summary>
    /// With 10 energy and 100 in her reserves, refilling by themselves, a hit of 20 runs her energy out and starts the
    /// refill. With the option on she is still safe from a hurt as it ends, and a second hit of 20 then takes nothing,
    /// as Redux's refill adds one to her count of it every frame ($82:DC34) before the cartridge takes one off
    /// ($A0:9169); off, her safety ran down beneath the refill's 99 updates, and the second hit takes 20.
    /// </summary>
    [Check]
    public void TheRefillHoldsHerSafetyFromTheHurtThatStartedIt()
    {
        Expect.Equal("safe 99", HitAfterRefill(On), "with the option on");
        Expect.Equal("hurt 79", HitAfterRefill(Off), "with the option off");
    }

    /// <summary>
    /// Stands her in a room of floor with 10 energy and her reserves holding 100, refilling by themselves, hits her
    /// for 20, plays until the refill is over and hits her for 20 again: whether she was still safe from a hurt as it
    /// ended, and her energy after the second hit.
    /// </summary>
    private static string HitAfterRefill(ProjectMod mod)
    {
        using GlitchPlay play = ReduxPhysicsChecks.Play("redux_reserve_tanks_safety", mod);
        Samus samus = play.Samus;
        Inventory inventory = samus.Inventory;
        GiveReserves(samus, auto: true);
        play.Steps(10);
        inventory.Restore(Amounts.Energy, 10);
        samus.TakeHit(new Hit(20, HitSide.Enemies, HitKind.Contact), samus.Hurtbox);
        play.Step();
        Expect.True(samus.State is RefillingFromReservesState, "the hit running her energy out starts the refill");
        for (int update = 0; samus.State is RefillingFromReservesState; update++)
        {
            if (update == 400)
                throw new CheckFailedException("The refill did not end in 400 updates.");
            play.Step();
        }

        string safe = samus.IsInvincible ? "safe" : "hurt";
        samus.TakeHit(new Hit(20, HitSide.Enemies, HitKind.Contact), samus.Hurtbox);
        return $"{safe} {inventory.Amount(Amounts.Energy)}";
    }

    /// <summary>
    /// With 50 energy of 99 and her reserves holding 100, poured by hand: down to the pouring line, confirm, and up off
    /// it 20 updates later, then down onto it again 10 updates after that. With the option on the pouring stopped as
    /// the selector left the line and does not go on by itself, as Redux's equipment page zeroes its pouring count
    /// whenever the selector is off that line ($82:AC52, $82:DC60): she has 21 poured, the update of the press up
    /// pouring before the selector moves as the cartridge's does, 71, and they keep 79. Off, the cartridge's goes on as
    /// the selector comes back, and she is full, the reserves empty.
    /// </summary>
    [Check]
    public void LeavingThePouringLineStopsThePouring()
    {
        Expect.Equal("71 79", Poured(On, (0, Down), (1, Confirm), (21, Up), (31, Down)), "with the option on");
        Expect.Equal("99 0", Poured(Off, (0, Down), (1, Confirm), (21, Up), (31, Down)), "with the option off");
    }

    /// <summary>
    /// With 50 energy of 99, her reserves holding 100 and the Hi-Jump Boots had, poured by hand: down to the pouring
    /// line, confirm, right off it into the boots 20 updates later, left from them 10 updates after that, which goes to
    /// the line of how they refill, and down onto the pouring line again 10 updates later. With the option on the
    /// pouring stopped as the selector went to another column, as Redux's page zeroes its count whenever the selector
    /// is anywhere but on that line ($82:AC52, $82:DC60): 71, the press right's update pouring, and they keep 79. Off,
    /// the cartridge's goes on as the selector comes back, and she is full, the reserves empty.
    /// </summary>
    [Check]
    public void GoingToAnotherColumnStopsThePouring()
    {
        (int, GameAction[])[] presses = [(0, Down), (1, Confirm), (21, Right), (31, Left), (41, Down)];
        string[] had = [Equipment.HiJumpBoots];
        Expect.Equal("71 79", PouredHaving(On, had, presses), "with the option on");
        Expect.Equal("99 0", PouredHaving(Off, had, presses), "with the option off");
    }

    /// <summary>
    /// With 50 energy of 99 and her reserves holding 100, poured by hand: down to the pouring line, confirm, and
    /// confirm again 20 updates later. With the option on the second press stops it, with nothing poured on its
    /// update, as Redux's pouring does at a new press of A ($82:AF57): she has the 20 poured, 70, and they keep 80.
    /// Off, the cartridge's pouring takes no notice, and she is full, the reserves empty.
    /// </summary>
    [Check]
    public void APressStopsThePouring()
    {
        Expect.Equal("70 80", Poured(On, (0, Down), (1, Confirm), (21, Confirm)), "with the option on");
        Expect.Equal("99 0", Poured(Off, (0, Down), (1, Confirm), (21, Confirm)), "with the option off");
    }

    /// <summary>
    /// Stands her in a room of floor with no energy left and her reserves holding 100, refilling by themselves, and
    /// plays until the refill is over: her energy and reserves then, and the updates she was refilled on.
    /// </summary>
    private static (string Left, int Updates) RefilledByThemselves(ProjectMod mod)
    {
        using GlitchPlay play = ReduxPhysicsChecks.Play("redux_reserve_tanks_auto", mod);
        Samus samus = play.Samus;
        Inventory inventory = samus.Inventory;
        GiveReserves(samus, auto: true);
        play.Steps(10);
        inventory.Spend(Amounts.Energy, inventory.Amount(Amounts.Energy));
        play.Step();
        Expect.True(samus.State is RefillingFromReservesState, "her energy run out starts the refill");
        int updates = 0;
        for (; samus.State is RefillingFromReservesState; updates++)
        {
            if (updates == 400)
                throw new CheckFailedException("The refill did not end in 400 updates.");
            play.Step();
        }

        return ($"{inventory.Amount(Amounts.Energy)} {inventory.Amount(Amounts.ReserveEnergy)}", updates);
    }

    /// <summary>
    /// Pauses with 50 energy and her reserves holding 100, poured by hand, turns to the equipment page, whose selector
    /// rests on how they refill, and plays 250 updates, pressing each of <paramref name="presses"/> on its update:
    /// her energy and reserves then.
    /// </summary>
    private static string Poured(ProjectMod mod, params (int Update, GameAction[] Press)[] presses) =>
        PouredHaving(mod, [], presses);

    /// <summary>
    /// As <see cref="Poured"/>, with <paramref name="had"/> had as well, for the selector to move onto.
    /// </summary>
    private static string PouredHaving(ProjectMod mod, string[] had, (int Update, GameAction[] Press)[] presses)
    {
        using GlitchPlay play = ReduxEquipmentPageChecks.Paused([mod], found: 0, had: had, setup: samus =>
        {
            GiveReserves(samus, auto: false);
            samus.Inventory.Restore(Amounts.Energy, 50);
        });
        for (int update = 0; update < 250; update++)
            play.Step(presses.FirstOrDefault(press => press.Update == update).Press ?? []);
        Inventory inventory = play.Samus.Inventory;
        Expect.True(play.Session.Mode is PauseScreen, "still paused");
        return $"{inventory.Amount(Amounts.Energy)} {inventory.Amount(Amounts.ReserveEnergy)}";
    }

    /// <summary>Gives her one reserve tank holding 100, refilling by themselves or poured by hand.</summary>
    private static void GiveReserves(Samus samus, bool auto)
    {
        samus.Inventory.Grant(Equipment.ReserveTank);
        samus.Inventory.Switch(Equipment.ReserveTank, auto);
        samus.Inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        samus.Inventory.Restore(Amounts.ReserveEnergy, 100);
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
