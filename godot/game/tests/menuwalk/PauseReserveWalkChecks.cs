using Engine.Actors;
using Engine.Input;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks her reserves and the hyper beam on the equipment page of the game's own pause screen, the real one, over play
/// in a stand-in room with no ROM, reading the page as the player does: confirm on the pouring line pours her reserves
/// into her energy until she is full or they are empty; the selector passes the pouring line while they refill by
/// themselves or hold nothing; the hyper beam closes the beams; and the HUD's energy opens the pause on the equipment.
/// </summary>
/// <remarks>
/// Play here shows no HUD (<see cref="PauseGame"/>), the strip whose figures show her energy: her energy is read from
/// her inventory, which that strip draws, and her reserves from the page's figures and bar.
/// </remarks>
public sealed class PauseReserveWalkChecks
{
    /// <summary>The cartridge's R, which turns to the next page, and L, back.</summary>
    private static readonly GameAction R = Actions.AngleUp, L = Actions.AngleDown;

    /// <summary>The words of the lines of her reserves (<see cref="StandInPauseAssets"/>).</summary>
    private const string Manual = "RESERVE MANUAL", Auto = "RESERVE AUTO", Pour = "POUR RESERVES";

    /// <summary>The words of the line of the first beam she has, the line the selector goes to down from her reserves.</summary>
    private static readonly string Beam = StandInPauseAssets.Words(Equipment.ChargeBeam, "on");

    /// <summary>The most updates a pouring may take.</summary>
    private const int Most = 400;

    /// <summary>
    /// Her reserves not refilling by themselves, with energy to give and her energy short of full: down from the line of
    /// how they refill comes to the pouring line, which pours nothing by itself; confirm there pours them into her energy
    /// a unit an update, her energy rising as the figures of her reserves fall, by itself, until she is full or they are
    /// empty, whichever is first. Either way the figures then show none, the bar's tanks are all empty, what they held
    /// past her being full is gone, as on the cartridge, and the selector is back on the line of how they refill.
    /// </summary>
    [Check]
    public void ConfirmOnThePourLinePoursHerReservesIntoHerEnergyUntilSheIsFullOrTheyAreEmpty()
    {
        // (energy, most energy, reserves, most reserves, the bar before, energy after)
        (int Energy, int MostEnergy, int Reserves, int MostReserves, string Bar, int After)[] cases =
        [
            (30, 99, 150, 200, "full part cap", 99),
            (30, 299, 40, 100, "part cap", 70),
        ];
        foreach ((int energy, int mostEnergy, int reserves, int mostReserves, string bar, int after) in cases)
        {
            string what = $"{reserves} of reserves into {energy} of {mostEnergy} energy";
            using var walk = OnEquipment(Manually(energy, mostEnergy, reserves, mostReserves));
            Expect.Equal(Manual, walk.Shown.Selected, $"{what}: the equipment page is come to with the selector on how her reserves refill");
            Expect.Equal($"{reserves:000}", Reserves(walk).Figures, $"{what}: the figures show what her reserves hold");
            Expect.Equal(bar, string.Join(" ", Reserves(walk).Bar), $"{what}: the bar shows her reserves' tanks");

            Expect.Equal(Pour, walk.PressAndSettle(GameAction.MenuDown).Selected, $"{what}: down from how her reserves refill comes to the pouring line");
            Expect.Equal(energy, Energy(walk), $"{what}: the selector come to the pouring line pours nothing by itself");
            Expect.Equal($"{reserves:000}", Reserves(walk).Figures, $"{what}: the selector come to the pouring line leaves her reserves as they are");

            walk.Press(GameAction.Confirm);
            int poured = reserves - int.Parse(Reserves(walk).Figures, System.Globalization.CultureInfo.InvariantCulture);
            Expect.True(poured > 0 && Energy(walk) == energy + poured, $"{what}: confirm begins the pouring, her energy rising by what her reserves fall: they show {Reserves(walk)}, her energy {Energy(walk)}");

            // A unit an update, by itself, until it stops.
            for (int update = 0; Reserves(walk).Figures != "000"; update++)
            {
                if (update == Most)
                    throw new CheckFailedException($"{what}: the pouring does not end within {Most} updates; {Reserves(walk)}, her energy {Energy(walk)}.");
                (int was, string held) = (Energy(walk), Reserves(walk).Figures);
                walk.Wait(1);
                if (Reserves(walk).Figures == "000")
                    break;
                Expect.Equal(was + 1, Energy(walk), $"{what}: her energy rises a unit an update as her reserves pour, from {was}");
                Expect.Equal($"{int.Parse(held, System.Globalization.CultureInfo.InvariantCulture) - 1:000}", Reserves(walk).Figures, $"{what}: her reserves fall a unit an update as they pour, from {held}");
                Expect.True(Energy(walk) < mostEnergy, $"{what}: her energy rises no further than full as her reserves pour: {Energy(walk)} of {mostEnergy}");
            }

            walk.Settle();
            Expect.Equal(after, Energy(walk), $"{what}: the pouring stops with her energy {(after == mostEnergy ? "full" : "risen by all her reserves held")}");
            Expect.Equal("000", Reserves(walk).Figures, $"{what}: the pouring stops with her reserves empty");
            Expect.Equal(mostReserves / 100, Reserves(walk).Bar.Count(tank => tank == "empty"), $"{what}: the bar shows every tank of her reserves empty: {Reserves(walk)}");
            Expect.Equal(Manual, walk.Shown.Selected, $"{what}: the pouring done, the selector is back on how her reserves refill");

            // With nothing left to pour, the line is passed on the way down, and confirm pours nothing.
            Expect.Equal(Beam, walk.PressAndSettle(GameAction.MenuDown).Selected, $"{what}: down from how her emptied reserves refill passes the pouring line");
            Expect.Equal(after, Energy(walk), $"{what}: her energy stays as the pouring left it");
        }
    }

    /// <summary>
    /// The pouring line is shown, but the selector does not come to it while her reserves refill by themselves, or while
    /// they hold nothing to pour: down from how they refill goes past it to the first beam, and back up to how they refill;
    /// her energy is as it was. Confirm on the line of how they refill sets them not to refill by themselves, and down
    /// then comes to the pouring line.
    /// </summary>
    [Check]
    public void ThePourLineIsPassedWhileHerReservesRefillByThemselvesOrHoldNothing()
    {
        (string What, Action<Inventory> Gives, string Line)[] cases =
        [
            ("refilling by themselves", inventory => { Manually(30, 99, 50, 100)(inventory); inventory.Switch(Equipment.ReserveTank, true); }, Auto),
            ("holding nothing", Manually(30, 99, 0, 100), Manual),
        ];
        foreach ((string what, Action<Inventory> gives, string line) in cases)
        {
            using var walk = OnEquipment(gives);
            Expect.True(walk.Shown.Lines.Contains(Pour), $"her reserves {what}: the pouring line is shown: {walk.Shown}");
            Expect.Equal(line, walk.Shown.Selected, $"her reserves {what}: the page is come to with the selector on how they refill");
            Expect.Equal(Beam, walk.PressAndSettle(GameAction.MenuDown).Selected, $"her reserves {what}: down from how they refill passes the pouring line to the first beam");
            Expect.Equal(line, walk.PressAndSettle(GameAction.MenuUp).Selected, $"her reserves {what}: up from the first beam comes back to how they refill");
            Expect.Equal(30, Energy(walk), $"her reserves {what}: her energy is as it was");
        }

        using var auto = OnEquipment(inventory => { Manually(30, 99, 50, 100)(inventory); inventory.Switch(Equipment.ReserveTank, true); });
        Expect.Equal(Manual, auto.PressAndSettle(GameAction.Confirm).Selected, "confirm on her reserves refilling by themselves sets them not to");
        Expect.Equal(Pour, auto.PressAndSettle(GameAction.MenuDown).Selected, "her reserves set not to refill by themselves, down comes to the pouring line");
    }

    /// <summary>
    /// The hyper beam on, its picture stands in the place of the beams, which show no lines; the directions, from line to
    /// line, come to everything else she has and never to a beam.
    /// </summary>
    [Check]
    public void TheHyperBeamClosesTheBeamsToTheSelector()
    {
        string[] beams = [Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.PlasmaBeam];
        string[] others = [Equipment.VariaSuit, Equipment.MorphBall, Equipment.SpeedBooster];
        void Gives(Inventory inventory)
        {
            foreach (string equipment in beams.Concat(others).Append(Equipment.HyperBeam))
                inventory.Collect(equipment);
            inventory.Collect(Equipment.ReserveTank);
            inventory.SetCapacity(Amounts.ReserveEnergy, 100);
        }

        using var walk = OnEquipment(Gives);
        Expect.True(ShowsHyperBeam(walk), "the hyper beam on, its picture shows on the page");
        string[] expected = [.. others.Select(equipment => StandInPauseAssets.Words(equipment, "on")).Append(Auto).Order(StringComparer.Ordinal)];
        Expect.Equal(string.Join(", ", expected.Append(Pour).Order(StringComparer.Ordinal)), string.Join(", ", walk.Shown.Lines.Order(StringComparer.Ordinal)),
            "the hyper beam on, the page shows a line for everything she has but the beams");

        // Every way from every line come to, each tried from the line the page is come to on by the ways found to it.
        var paths = new Dictionary<string, GameAction[]> { [walk.Shown.Selected ?? throw new CheckFailedException("The selector is on no line.")] = [] };
        var tried = new Queue<string>(paths.Keys);
        while (tried.Count > 0)
        {
            string from = tried.Dequeue();
            foreach (GameAction way in new[] { GameAction.MenuUp, GameAction.MenuDown, GameAction.MenuLeft, GameAction.MenuRight })
            {
                Again(walk);
                foreach (GameAction step in paths[from])
                    walk.PressAndSettle(step);
                string to = walk.PressAndSettle(way).Selected ?? throw new CheckFailedException($"{way} from {from}: the selector is on no line.");
                Expect.True(BesideALine(walk), $"the hyper beam on, {way} from {from} leaves the selector beside a line the page shows, not on a beam's place");
                Expect.True(expected.Contains(to), $"the hyper beam on, {way} from {from} comes to {to}, no line of hers but the beams'");
                if (paths.TryAdd(to, [.. paths[from], way]))
                    tried.Enqueue(to);
            }
        }

        Expect.Equal(string.Join(", ", expected), string.Join(", ", paths.Keys.Order(StringComparer.Ordinal)), "the hyper beam on, the directions come to every line the page shows");
    }

    /// <summary>
    /// Pause asked for by the HUD's energy, the pause button and the equipment's own action together as its part of the
    /// strip presses them (#4627), opens the pause on the equipment page, where the pause button alone opens it on the map.
    /// </summary>
    /// <remarks>Play here shows no HUD (<see cref="PauseGame"/>): its press is made as the HUD's energy makes it.</remarks>
    [Check]
    public void TheHudsEnergyOpensThePauseOnTheEquipmentPage()
    {
        using var walk = new PauseWalk(Manually(30, 99, 50, 100));
        Expect.Equal("map", walk.Shown.Page, "pause alone opens on the map");
        walk.LeaveForPlay(GameAction.Pause, held: true, "pause held on the map leaves for play");
        walk.Settle();
        walk.Press(GameAction.Pause, Actions.PauseOnEquipment);
        walk.Wait(Most);
        Expect.Equal("equipment", walk.Shown.Page, "pause asked for by the HUD's energy opens on the equipment page");
        Expect.Equal("map", walk.Shown.Left, "opened on the equipment, the bar's left names the map, which L turns back to");
        Expect.Equal(Manual, walk.Shown.Selected, "opened on the equipment, the selector is on how her reserves refill");
        Expect.Equal("map", walk.Hold(L, "L on the equipment turns to the map").Page, "L on the equipment opened by the HUD's energy turns to the map");
    }

    /// <summary>
    /// What gives her <paramref name="energy"/> of <paramref name="mostEnergy"/> energy and reserves of
    /// <paramref name="reserves"/> of <paramref name="mostReserves"/> that do not refill by themselves, and a beam.
    /// </summary>
    private static Action<Inventory> Manually(int energy, int mostEnergy, int reserves, int mostReserves) => inventory =>
    {
        inventory.Collect(Equipment.ChargeBeam);
        inventory.Collect(Equipment.ReserveTank);
        inventory.Switch(Equipment.ReserveTank, false);
        inventory.SetCapacity(Amounts.ReserveEnergy, mostReserves);
        inventory.Restore(Amounts.ReserveEnergy, reserves);
        inventory.SetCapacity(Inventory.Energy, mostEnergy);
        inventory.Restore(Inventory.Energy, energy);
    };

    /// <summary>The walk paused with what <paramref name="gives"/> gives her, and turned on to the equipment page.</summary>
    private static PauseWalk OnEquipment(Action<Inventory> gives)
    {
        var walk = new PauseWalk(gives, StandInPauseMaps.Write);
        try
        {
            Expect.Equal("equipment", walk.Hold(R, "R on the map turns to the equipment").Page, "R on the map turns to the equipment");
            return walk;
        }
        catch
        {
            walk.Dispose();
            throw;
        }
    }

    /// <summary>Turns to the map and back, so that the selector lies again where it lies as the equipment page is come to.</summary>
    private static void Again(PauseWalk walk)
    {
        walk.Hold(L, "L on the equipment turns to the map");
        walk.Hold(R, "R on the map turns to the equipment");
    }

    /// <summary>Her energy, as the strip across the top of play shows it.</summary>
    private static int Energy(PauseWalk walk) => walk.Session.Player.Inventory.Amount(Inventory.Energy);

    /// <summary>
    /// Whether the selector stands beside a line the page shows, as the stand-in data lays it, a cell left of the line's
    /// words (<see cref="StandInPauseAssets"/>), and not where no line is shown.
    /// </summary>
    private static bool BesideALine(PauseWalk walk)
    {
        if (Nodes<Godot.Sprite2D>(walk.Session.Mode).FirstOrDefault(node => node.Name == "Selector" && node.IsVisibleInTree()) is not { } selector)
            return false;
        Godot.Vector2 at = selector.GetGlobalTransformWithCanvas().Origin + new Godot.Vector2(8, 0);
        return Nodes<Engine.Ui.PixelText>(walk.Session.Mode).Where(line => line.IsVisibleInTree()).Any(line => line.Name.ToString().StartsWith(StandInPauseAssets.LinePrefix, StringComparison.Ordinal)
            && line.GetGlobalTransformWithCanvas().Origin.IsEqualApprox(at));
    }

    /// <summary>Every node beneath <paramref name="root"/> of <typeparamref name="T"/>, but those going.</summary>
    private static IEnumerable<T> Nodes<T>(Godot.Node root) where T : Godot.Node =>
        root.GetChildren().Where(child => !child.IsQueuedForDeletion())
            .SelectMany(child => (child is T found ? [found] : Enumerable.Empty<T>()).Concat(Nodes<T>(child)));

    /// <summary>Whether the page shows the hyper beam's picture, by its words.</summary>
    private static bool ShowsHyperBeam(PauseWalk walk) => Words(walk.Session.Mode).Contains(StandInPauseMaps.HyperWords);

    /// <summary>The names of the words shown beneath <paramref name="node"/>, but those going.</summary>
    private static IEnumerable<string> Words(Godot.Node node) => node.GetChildren().Where(child => !child.IsQueuedForDeletion())
        .SelectMany(child => child is Engine.Ui.PixelText words && words.IsVisibleInTree() ? [words.Name.ToString()] : Words(child));

    /// <summary>What the page shows of her reserves.</summary>
    private static ShownReserves Reserves(PauseWalk walk) => ShownReserves.Of(walk.Session.Mode);
}
