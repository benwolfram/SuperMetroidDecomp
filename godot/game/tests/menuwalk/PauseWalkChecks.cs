using Engine.Actors;
using Engine.Input;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the game's own pause screen, the real one, over play in a stand-in room with no ROM, reading it as the player
/// does: its pages turn in a ring each way, as the bar says they will; on the equipment page the directions come to
/// everything she has and confirm switches it; and pause leaves for play from every page.
/// </summary>
public sealed class PauseWalkChecks
{
    /// <summary>The cartridge's R and L, which turn the pages: the actions of play on them as the game's controls stand.</summary>
    private static readonly GameAction R = Actions.AngleUp, L = Actions.AngleDown;

    /// <summary>The pages in the order R turns to them, round from the last to the first.</summary>
    private static readonly string[] Ring = ["map", "equipment", "options"];

    /// <summary>What Samus has: some of each column, so that the selector passes what she has not, and her reserves refilling by themselves.</summary>
    private static readonly string[] Has =
        [Equipment.ChargeBeam, Equipment.WaveBeam, Equipment.PlasmaBeam, Equipment.VariaSuit, Equipment.MorphBall, Equipment.HiJumpBoots, Equipment.SpeedBooster];

    private static void Gives(Inventory inventory)
    {
        foreach (string equipment in Has)
            inventory.Collect(equipment);
        inventory.Collect(Equipment.ReserveTank);
        inventory.SetCapacity(Amounts.ReserveEnergy, 100);
    }

    /// <summary>
    /// The pause opens on the map; R turns on round the ring, map, equipment, CONFIGURATION and the map again, and L back
    /// round it the other way, each to the page the bar's side of it names; and back on CONFIGURATION's row of tabs stays
    /// on it, the turn the way it came going back to the page it was turned from.
    /// </summary>
    [Check]
    public void RAndLTurnThePagesInARingEachWayToThePageTheBarNames()
    {
        using var walk = new PauseWalk(Gives);
        Expect.Equal("map", walk.Shown.Page, "the pause opens on the map");

        foreach ((GameAction button, string name, int step) in new[] { (R, "R", 1), (L, "L", -1) })
        {
            for (int turn = 0; turn < Ring.Length; turn++)
            {
                ShownPause before = walk.Shown;
                int at = Array.IndexOf(Ring, before.Page);
                Expect.True(at >= 0, $"{name}: the screen shows a page of the ring, not {before.Page}");
                string next = Ring[(at + step + Ring.Length) % Ring.Length];
                Expect.Equal(next, step > 0 ? before.Right : before.Left, $"{name} on the {before.Page} page: the bar's {(step > 0 ? "right" : "left")} names the page it turns to");
                ShownPause after = walk.Hold(button, $"{name} held on the {before.Page} page turns it");
                Expect.Equal(next, after.Page, $"{name} on the {before.Page} page turns to the next page round the ring");
            }

            Expect.Equal("map", walk.Shown.Page, $"{name} turned {Ring.Length} times comes round to the map again");
        }

        // CONFIGURATION, turned to from the equipment, is not left by back, and L turns back to the equipment it came from.
        walk.Hold(R, "R on the map turns to the equipment");
        walk.Hold(R, "R on the equipment turns to CONFIGURATION");
        Expect.Equal("options", walk.PressAndSettle(GameAction.Cancel).Page, "back on CONFIGURATION's tabs stays on it");
        Expect.Equal("equipment", walk.Hold(L, "L on CONFIGURATION turns back").Page, "L on CONFIGURATION turns back to the equipment it was turned to from");

        // Turned to from the map with L, R turns back to the map.
        walk.Hold(L, "L on the equipment turns to the map");
        walk.Hold(L, "L on the map turns to CONFIGURATION");
        Expect.Equal("options", walk.Shown.Page, "L on the map turns to CONFIGURATION");
        Expect.Equal("map", walk.Hold(R, "R on CONFIGURATION turns back").Page, "R on CONFIGURATION turns back to the map it was turned to from");
    }

    /// <summary>
    /// On the equipment page the page shows a line for each thing she has and none for what she has not; up, down, left
    /// and right, from line to line, come to every one of them, but the pouring line of her reserves while they refill by
    /// themselves; and confirm on each switches it, the line showing it so, and again switches it back.
    /// </summary>
    [Check]
    public void OnTheEquipmentPageTheDirectionsComeToEverythingSheHasAndConfirmSwitchesIt()
    {
        using var walk = new PauseWalk(Gives);
        Expect.Equal("equipment", walk.Hold(R, "R on the map turns to the equipment").Page, "R on the map turns to the equipment");

        // The pouring line of her reserves is shown, but the selector does not come to it while they refill by themselves.
        string[] expected = [.. new[] { "RESERVE" }.Concat(Has.Select(equipment => NameOf(StandInPauseAssets.Words(equipment, "on")))).Order(StringComparer.Ordinal)];
        string[] shown = [.. walk.Shown.Lines.Select(NameOf).Order(StringComparer.Ordinal)];
        Expect.Equal(string.Join(", ", expected.Append(Pour).Order(StringComparer.Ordinal)), string.Join(", ", shown),
            "the page shows a line for each thing she has, and her reserves, and none for what she has not");

        // From line to line, each way, until every way from every line come to has been tried: those from the line the
        // selector is on first, then those from the nearest line the ways found lead back to.
        var ways = new Dictionary<(string From, GameAction Way), string>();
        var come = new List<string> { NameOf(walk.Shown.Selected ?? throw new CheckFailedException("The selector is on no line as the page is come to.")) };
        while (true)
        {
            string at = NameOf(walk.Shown.Selected ?? throw new CheckFailedException("The selector is on no line."));
            Dictionary<string, List<GameAction>> paths = Paths(ways, at);
            (string From, GameAction Way)[] untried = [.. come.Where(paths.ContainsKey).OrderBy(line => paths[line].Count)
                .SelectMany(line => Directions.Select(way => (line, way))).Where(tried => !ways.ContainsKey(tried))];
            if (untried.Length == 0)
            {
                string[] left = [.. come.Where(line => Directions.Any(way => !ways.ContainsKey((line, way))))];
                Expect.True(left.Length == 0, $"the ways found lead back from {at} to {string.Join(", ", left)}");
                break;
            }

            (string from, GameAction way) = untried[0];
            GoTo(walk, ways, from);
            string to = NameOf(walk.PressAndSettle(way).Selected ?? throw new CheckFailedException($"{way} from {from}: the selector is on no line."));
            ways[(from, way)] = to;
            if (!come.Contains(to))
                come.Add(to);
        }

        Expect.Equal(string.Join(", ", expected), string.Join(", ", come.Order(StringComparer.Ordinal)), "the directions come to every line the page shows");

        foreach (string line in expected)
        {
            GoTo(walk, ways, line);
            string before = LineOf(walk.Shown, line);
            string switched = LineOf(walk.PressAndSettle(GameAction.Confirm), line);
            Expect.Equal(Switched(before), switched, $"confirm on {before} switches it");
            Expect.Equal(line, NameOf(walk.Shown.Selected ?? ""), $"confirm on {before} leaves the selector on it");
            Expect.Equal(before, LineOf(walk.PressAndSettle(GameAction.Confirm), line), $"confirm on {switched} switches it back");
        }
    }

    /// <summary>
    /// Pause held on the map, or on the equipment, and pause pressed once on CONFIGURATION, leave the pause screen for
    /// the play it was laid over; and pausing again opens it again on the map.
    /// </summary>
    [Check]
    public void PauseLeavesForPlayFromEveryPage()
    {
        using var walk = new PauseWalk(Gives);
        foreach (string page in Ring)
        {
            Expect.Equal("map", walk.Shown.Page, $"the pause opens on the map, before leaving from the {page} page");
            for (int turn = 0; walk.Shown.Page != page; turn++)
            {
                if (turn == Ring.Length)
                    throw new CheckFailedException($"R turned round the ring never comes to the {page} page.");
                walk.Hold(R, $"R turns on round the ring to the {page} page");
            }
            walk.LeaveForPlay(GameAction.Pause, held: page != "options", $"pause on the {page} page leaves for play");
            Expect.True(ReferenceEquals(walk.Play, walk.Session.Mode), $"pause on the {page} page leaves for the play the pause was laid over, not {walk.Session.Mode.GetType().Name}");
            walk.Settle();
            Expect.Equal("play", walk.Shown.Page, $"after leaving from the {page} page play goes on");
            walk.Pause();
        }
    }

    /// <summary>The name of the pouring line of her reserves (<see cref="StandInPauseAssets.ReserveTransfer"/>).</summary>
    private const string Pour = "POUR";

    /// <summary>The ways the directions send the selector.</summary>
    private static readonly GameAction[] Directions = [GameAction.MenuUp, GameAction.MenuDown, GameAction.MenuLeft, GameAction.MenuRight];

    /// <summary>Moves the selector to <paramref name="line"/> by the ways found from line to line.</summary>
    private static void GoTo(PauseWalk walk, Dictionary<(string From, GameAction Way), string> ways, string line)
    {
        string at = NameOf(walk.Shown.Selected ?? throw new CheckFailedException("The selector is on no line."));
        if (!Paths(ways, at).TryGetValue(line, out List<GameAction>? path))
            throw new CheckFailedException($"No way found from {at} to {line}.");
        foreach (GameAction way in path)
            walk.PressAndSettle(way);
        Expect.Equal(line, NameOf(walk.Shown.Selected ?? ""), $"the ways found lead from {at} to {line} again");
    }

    /// <summary>The shortest ways from <paramref name="at"/> to each line the ways found lead to, by the presses on the way.</summary>
    private static Dictionary<string, List<GameAction>> Paths(Dictionary<(string From, GameAction Way), string> ways, string at)
    {
        var paths = new Dictionary<string, List<GameAction>> { [at] = [] };
        var queue = new Queue<string>([at]);
        while (queue.Count > 0)
        {
            string from = queue.Dequeue();
            foreach (((string _, GameAction way), string to) in ways.Where(found => found.Key.From == from))
            {
                if (paths.ContainsKey(to))
                    continue;
                paths[to] = [.. paths[from], way];
                queue.Enqueue(to);
            }
        }

        return paths;
    }

    /// <summary>The line of the page named <paramref name="line"/>, as it shows now.</summary>
    private static string LineOf(ShownPause shown, string line) =>
        shown.Lines.SingleOrDefault(words => NameOf(words) == line) ?? throw new CheckFailedException($"The page shows no line {line}: {string.Join(", ", shown.Lines)}.");

    /// <summary>The name of a line, its words but the last, which say how it is set.</summary>
    private static string NameOf(string line) => line[..Math.Max(0, line.LastIndexOf(' '))];

    /// <summary>The line switched: ON and OFF, AUTO and MANUAL, each the other.</summary>
    private static string Switched(string line)
    {
        string set = line[(line.LastIndexOf(' ') + 1)..];
        string other = set switch
        {
            "ON" => "OFF",
            "OFF" => "ON",
            "AUTO" => "MANUAL",
            "MANUAL" => "AUTO",
            _ => throw new CheckFailedException($"The line {line} says nothing of how it is set."),
        };
        return $"{NameOf(line)} {other}";
    }
}
