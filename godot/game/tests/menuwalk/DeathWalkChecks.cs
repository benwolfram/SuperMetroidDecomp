using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Data;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks Samus's death, the real one, in play on stand-in assets with no ROM: she falls onto spikes that take more energy
/// than she has, and what follows is read as the player sees it. Everything but her goes black, she breaks up as all
/// whitens, and the game over screen comes up with the cursor beside yes, whose answers leave for where they should;
/// the pause is refused all the while; and reserves that refill by themselves save her, where reserves left to be
/// poured by hand do not.
/// </summary>
public sealed class DeathWalkChecks
{
    /// <summary>The most updates anything the walk waits for may take: her fall, her death, the screens that follow.</summary>
    private const int Most = 240;

    /// <summary>
    /// How long play is watched for a death that should not come: longer than her fall to the spikes and the refill
    /// from her reserves take, and shorter than the safety the touch leaves her, after which the spikes hurt her again.
    /// </summary>
    private const int Watched = 60;

    private static string Yes => StandInContinueAssets.Words["game_over_yes"];

    private static string No => StandInContinueAssets.Words["game_over_n_o"];

    /// <summary>
    /// The spikes empty her energy and her death begins: everything but her goes black and she is shown over it, then
    /// everything whitens, and the game over screen follows, nothing else between, coming up with yes and no and the
    /// cursor beside yes.
    /// </summary>
    [Check]
    public void SheDiesOnTheSpikesAndTheGameOverScreenFollowsWithTheCursorOnYes()
    {
        using var walk = new DeathWalk(_ => { });
        Dies(walk, "with no reserves");
        WatchesTheDeath(walk, pausing: false);
        ShownGameOver shown = ComesUp(walk);
        Expect.Equal($"{Yes}, {No}", string.Join(", ", shown.Answers), "the answers the game over screen shows after her death, top to bottom");
        Expect.Equal(Yes, shown.Pointed, "the game over screen comes up after her death with the cursor beside yes");
    }

    /// <summary>Pause, pressed again and again from the first update of her death to the game over screen, opens nothing.</summary>
    [Check]
    public void PauseIsRefusedWhileSheDies()
    {
        using var walk = new DeathWalk(_ => { });
        Dies(walk, "with no reserves");
        WatchesTheDeath(walk, pausing: true);
    }

    /// <summary>No, after her death, fades the game over screen out and leaves for the title.</summary>
    [Check]
    public void NoAfterHerDeathLeavesForTheTitle()
    {
        using var walk = new DeathWalk(_ => { });
        Dies(walk, "with no reserves");
        WatchesTheDeath(walk, pausing: false);
        ComesUp(walk);
        walk.Press(GameAction.MenuDown);
        walk.Press(GameAction.Confirm);
        FadesOutThen<TitleMode>(walk, "no after her death");
    }

    /// <summary>Yes, after her death in a game saved at a station, fades the game over screen out and leaves for the map of where it was saved.</summary>
    [Check]
    public void YesAfterHerDeathLeavesForTheMapOfWhereTheGameWasSaved()
    {
        using var walk = new DeathWalk(_ => { });
        Dies(walk, "with no reserves");
        WatchesTheDeath(walk, pausing: false);
        ComesUp(walk);
        walk.Press(GameAction.Confirm);
        FadesOutThen<SaveMapMode>(walk, "yes after her death in a game saved at a station");
    }

    /// <summary>
    /// Reserves with energy in them, refilling by themselves (AUTO), save her when the spikes empty her energy: play goes
    /// on, and no death comes; the spikes did hit her, and her reserves were poured into her energy, as the HUD's figures
    /// would show.
    /// </summary>
    [Check]
    public void ReservesThatRefillByThemselvesSaveHer()
    {
        using var walk = new DeathWalk(inventory => Reserves(inventory, auto: true));
        Inventory inventory = walk.Session.Player.Inventory;
        int reserves = inventory.Amount(Amounts.ReserveEnergy);
        bool hit = false;
        for (int update = 0; update < Watched; update++)
        {
            int energy = inventory.Amount(Amounts.Energy);
            walk.Wait(1);
            hit |= inventory.Amount(Amounts.Energy) < energy;
            Expect.True(walk.Mode is PlayingMode,
                $"with reserves that refill by themselves she is saved and play goes on; {walk.Mode.GetType().Name} is shown {update + 1} updates in");
        }

        Expect.True(hit, $"the spikes hit her within {Watched} updates, her energy falling");
        Expect.True(inventory.Amount(Amounts.ReserveEnergy) < reserves,
            $"her reserves were poured into her energy: {inventory.Amount(Amounts.ReserveEnergy)} left of {reserves}");
        Expect.True(inventory.Amount(Amounts.Energy) > 0, $"her energy is refilled from her reserves: {inventory.Amount(Amounts.Energy)}");
    }

    /// <summary>Reserves with energy in them, left to be poured by hand (MANUAL), do not save her: she dies on the spikes and the game over screen follows.</summary>
    [Check]
    public void ReservesLeftToBePouredByHandDoNotSaveHer()
    {
        using var walk = new DeathWalk(inventory => Reserves(inventory, auto: false));
        Dies(walk, "with reserves left to be poured by hand");
        WatchesTheDeath(walk, pausing: false);
        ComesUp(walk);
    }

    /// <summary>Gives her reserve tanks, full, refilling by themselves or left to be poured by hand.</summary>
    private static void Reserves(Inventory inventory, bool auto)
    {
        inventory.Collect(Equipment.ReserveTank);
        inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        inventory.Fill(Amounts.ReserveEnergy);
        inventory.Switch(Equipment.ReserveTank, auto);
    }

    /// <summary>Plays until play gives way, which must be to her death at her first touch of the spikes.</summary>
    private static void Dies(DeathWalk walk, string how)
    {
        walk.WaitUntil(() => walk.Mode is not PlayingMode, Watched, $"She did not die at her first touch of the spikes {how}");
        walk.Shown<DeathMode>($"her energy emptied on the spikes {how}");
    }

    /// <summary>
    /// Plays her death through to the game over screen, pressing pause on every other update if <paramref name="pausing"/>:
    /// nothing but the death is shown until the game over screen, and it shows everything but her black with her over
    /// it, and then everything whitened.
    /// </summary>
    private static void WatchesTheDeath(DeathWalk walk, bool pausing)
    {
        bool blackWithHer = false, whitened = false;
        for (int update = 0; walk.Mode is not GameOverMode; update++)
        {
            if (update >= Most)
                throw new CheckFailedException($"Her death did not end within {Most} updates.");
            DeathMode death = walk.Mode as DeathMode
                ?? throw new CheckFailedException($"Her death gave way to {walk.Mode.GetType().Name} {update} updates in{(pausing ? ", pause pressed through it" : "")}, not to the game over screen.");
            ShownDeath shown = ShownDeath.Of(death);
            blackWithHer |= shown.Black && shown.SamusShown;
            if (shown.Whitened)
            {
                Expect.True(blackWithHer, "everything but her goes black with her shown over it before it whitens");
                whitened = true;
            }

            if (pausing)
                walk.Press(GameAction.Pause);
            else
                walk.Wait(1);
        }

        Expect.True(blackWithHer, "her death shows everything but her black, and her over it");
        Expect.True(whitened, "her death whitens everything before the game over screen");
    }

    /// <summary>Waits until the game over screen has come up out of the black, and reads it.</summary>
    private static ShownGameOver ComesUp(DeathWalk walk)
    {
        walk.WaitUntil(() => walk.Mode is GameOverMode screen && ShownGameOver.Of(screen).Dark == 0f, Most, "The game over screen did not come up after her death");
        return ShownGameOver.Of(walk.Shown<GameOverMode>("after her death"));
    }

    /// <summary>The game over screen fades out from the answer, still showing, and then the <typeparamref name="T"/> is shown.</summary>
    private static void FadesOutThen<T>(DeathWalk walk, string answer) where T : GameMode
    {
        Expect.True(walk.Mode is GameOverMode, $"{answer}: the game over screen stays while it fades out; {walk.Mode.GetType().Name} is shown");
        walk.WaitUntil(() => walk.Mode is not GameOverMode, Most, $"{answer}: the game over screen did not leave");
        walk.Shown<T>(answer);
    }
}
