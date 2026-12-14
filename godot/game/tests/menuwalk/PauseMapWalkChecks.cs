using Engine.Actors;
using Engine.Input;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the map page of the game's own pause screen, the real one, over play in a stand-in room with no ROM, reading it
/// as the player does: A switches the map round the areas she has explored and no other, each map named for its area;
/// the directions move a map the way pressed and stop it at its edges; and pausing again shows her own area's map.
/// </summary>
public sealed class PauseMapWalkChecks
{
    /// <summary>The cartridge's A, which switches the map's area: the action of play on it as the game's controls stand.</summary>
    private static readonly GameAction A = GameAction.Jump;

    /// <summary>The cartridge's R, which turns to the next page, and L, back.</summary>
    private static readonly GameAction R = Actions.AngleUp, L = Actions.AngleDown;

    /// <summary>The most updates a switch of the map may take.</summary>
    private const int Most = 240;

    /// <summary>The most pixels an update the map moves, as the stand-in pause data has it.</summary>
    private const int TopSpeed = 4;

    /// <summary>The edges of the page the map is kept to, as the stand-in pause data has them: left, right, top and bottom.</summary>
    private const int LeftEdge = 0, RightEdge = 256, TopEdge = 16, BottomEdge = 192;

    /// <summary>How wide and tall Brinstar's stand-in map is, in pixels, from its first cell's corner to its last's.</summary>
    private static readonly Vector2 BrinstarSize = new(40 * 8, 30 * 8);

    private static void Gives(Inventory inventory) => inventory.Collect(Equipment.ChargeBeam);

    /// <summary>
    /// The map page opens on the map of Crateria, where she is, named so, with the sign of where she is; A switches it on
    /// to the next area she has explored whose map has cells, in the game's order, Brinstar and then Wrecked Ship, passing
    /// Norfair and Maridia, which she has not explored, and Tourian, whose map has none; and from the last round to
    /// Crateria again. Each map shown is the one its frame names, and only Crateria's shows the sign of where she is.
    /// </summary>
    [Check]
    public void ASwitchesTheMapRoundTheAreasSheHasExploredAndNoOther()
    {
        using var walk = new PauseWalk(Gives, StandInPauseMaps.Write, StandInPauseMaps.Explores);
        Expect.Equal("map", walk.Shown.Page, "the pause opens on the map");
        ExpectShows(walk, Areas.Crateria, "the pause opens");

        string[] order = StandInPauseMaps.Explored;
        for (int turn = 1; turn <= 2 * order.Length; turn++)
        {
            string from = order[(turn - 1) % order.Length], to = order[turn % order.Length];
            Switch(walk, $"A on the map of {from}");
            ExpectShows(walk, to, $"A on the map of {from}, switch {turn}");
        }
    }

    /// <summary>With no other area explored, A held on the map of Crateria switches to none: the map stays Crateria's.</summary>
    [Check]
    public void AWithNoOtherAreaExploredLeavesTheMapAsItIs()
    {
        using var walk = new PauseWalk(Gives, StandInPauseMaps.Write);
        ExpectShows(walk, Areas.Crateria, "the pause opens");
        walk.Wait(Most, A);
        walk.Settle();
        Expect.Equal("map", walk.Shown.Page, "A held with no other area explored stays on the map page");
        ExpectShows(walk, Areas.Crateria, "A held with no other area explored");
    }

    /// <summary>
    /// The map switched to another area stays so while the pages are turned away from it and back; and once the pause is
    /// left for play, pausing again opens on the map of Crateria, where she is, with the sign of where she is.
    /// </summary>
    [Check]
    public void PausingAgainShowsTheMapOfTheAreaSheIsIn()
    {
        using var walk = new PauseWalk(Gives, StandInPauseMaps.Write, StandInPauseMaps.Explores);
        Switch(walk, "A on the map of Crateria");
        ExpectShows(walk, Areas.Brinstar, "A on the map of Crateria");

        walk.Hold(R, "R on the map turns to the equipment");
        Expect.Equal("map", walk.Hold(L, "L on the equipment turns back to the map").Page, "L on the equipment turns back to the map");
        ExpectShows(walk, Areas.Brinstar, "the pages turned away from Brinstar's map and back");

        walk.LeaveForPlay(GameAction.Pause, held: true, "pause held on the map leaves for play");
        walk.Settle();
        walk.Pause();
        Expect.Equal("map", walk.Shown.Page, "pausing again opens on the map");
        ExpectShows(walk, Areas.Crateria, "pausing again after leaving from Brinstar's map");
    }

    /// <summary>
    /// A map no larger than the page shows no arrows, and the directions held do not move it. Brinstar's, larger every
    /// way, shows all four arrows; each direction held moves the map that way, the map going the other way across the
    /// screen and not across it, until its edge on that side has come within the page, where it stops however long the
    /// direction is held, and that way's arrow goes while the other way's shows.
    /// </summary>
    [Check]
    public void TheDirectionsMoveTheMapTheWayPressedAndStopItAtItsEdges()
    {
        using var walk = new PauseWalk(Gives, StandInPauseMaps.Write, StandInPauseMaps.Explores);
        ShownPauseMap crateria = Map(walk);
        Expect.Equal("", string.Join(", ", crateria.Arrows), "Crateria's map, no larger than the page, shows no arrows");
        foreach ((GameAction way, _, _, _) in Ways)
        {
            walk.Wait(60, way);
            walk.Settle();
            Expect.Equal(crateria.Corner, Map(walk).Corner, $"{way} held on Crateria's map, no larger than the page, leaves it where it lies");
        }

        Switch(walk, "A on the map of Crateria");
        ExpectShows(walk, Areas.Brinstar, "A on the map of Crateria");
        Expect.Equal("down, left, right, up", string.Join(", ", Map(walk).Arrows), "Brinstar's map, larger than the page every way, shows every arrow");

        foreach ((GameAction way, string arrow, string back, Vector2 moves) in Ways)
        {
            ShownPauseMap before = Map(walk);
            walk.Wait(12, way);
            ShownPauseMap moving = Map(walk);
            Vector2 moved = moving.Corner - before.Corner;
            Expect.True(moved.Dot(moves) > 0 && moved.Dot(moves.Orthogonal()) == 0,
                $"{way} held moves the map that way, the map going {moves} across the screen and not across it; it went from {before.Corner} to {moving.Corner}");

            // Held until it stops, and as long again: it stays stopped.
            ShownPauseMap stopped = moving;
            for (int update = 0; ; update++)
            {
                if (update == Most)
                    throw new CheckFailedException($"{way} held: the map does not stop within {Most} updates; {Map(walk)}.");
                walk.Wait(TopSpeed * 4, way);
                ShownPauseMap now = Map(walk);
                if (now.Corner == stopped.Corner)
                    break;
                stopped = now;
            }

            walk.Wait(60, way);
            Expect.Equal(stopped.Corner, Map(walk).Corner, $"{way} held on at the map's edge leaves it where it stopped");

            // Where it stops: the map's edge that way just within the page, by no more than the map moves in an update.
            Rect2 drawn = new(stopped.Corner, BrinstarSize);
            (float edge, float page, string side) = arrow switch
            {
                "left" => (drawn.Position.X, LeftEdge, "left"),
                "right" => (drawn.End.X, RightEdge - 1, "right"),
                "up" => (drawn.Position.Y, TopEdge, "top"),
                _ => (drawn.End.Y, BottomEdge - 1, "bottom"),
            };
            float within = arrow is "left" or "up" ? edge - page : page - edge;
            Expect.True(within >= 0 && within < TopSpeed,
                $"{way} held stops the map with its {side} edge within the page's, by less than an update's move: its edge at {edge}, the page's at {page}");

            walk.Settle();
            ShownPauseMap still = Map(walk);
            Expect.False(still.Arrows.Contains(arrow), $"stopped by {way}, the map shows no arrow {arrow}: {still}");
            Expect.True(still.Arrows.Contains(back), $"stopped by {way}, the map shows the arrow {back} it can go back: {still}");
        }
    }

    /// <summary>The ways the directions move the map: the arrow of the way, the other way's arrow, and how the map goes across the screen.</summary>
    private static readonly (GameAction Way, string Arrow, string Back, Vector2 Moves)[] Ways =
    [
        (GameAction.MenuRight, "right", "left", Vector2.Left), (GameAction.MenuLeft, "left", "right", Vector2.Right),
        (GameAction.MenuDown, "down", "up", Vector2.Up), (GameAction.MenuUp, "up", "down", Vector2.Down),
    ];

    /// <summary>What the map page shows now.</summary>
    private static ShownPauseMap Map(PauseWalk walk) => ShownPauseMap.Of(walk.Session.Mode);

    /// <summary>Holds A until the map's name changes, as the switch of area turns the page.</summary>
    private static void Switch(PauseWalk walk, string what)
    {
        string? from = Map(walk).Name;
        walk.Hold(A, () => Map(walk).Name != from, $"{what} switches the map");
        Expect.Equal("map", walk.Shown.Page, $"{what}: the map page shows once the switch is done");
    }

    /// <summary>Expects the map page to show <paramref name="area"/>'s map, named so, and the sign of where Samus is only on Crateria's.</summary>
    private static void ExpectShows(PauseWalk walk, string area, string what)
    {
        ShownPauseMap shown = Map(walk);
        Expect.Equal(StandInPauseMaps.NameOf(area), shown.Name ?? "nothing", $"{what}: the frame names the area of the map shown");
        Expect.Equal(area, string.Join(", ", shown.Drawn), $"{what}: the map's cells are drawn from {area}'s map alone");
        Expect.Equal(area == Areas.Crateria, shown.Here, $"{what}: the sign of where Samus is shows on the map of her own area alone");
    }
}
