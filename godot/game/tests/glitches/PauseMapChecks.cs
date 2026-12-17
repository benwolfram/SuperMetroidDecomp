using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The pause map's controls as VARIA's (#3032): it moves smoothly, gathering and losing speed, and the cartridge's A
/// switches it to the map of another area explored.
/// </summary>
public sealed class PauseMapChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>
    /// Held right, the map moves by nothing on its first update and gathers a pixel of speed every second update to
    /// two; let go, it loses one every second update to a stop; held left to the edge, it stops there and sounds once.
    /// </summary>
    [Check]
    public void TheMapGathersAndLosesSpeedAndStopsAtItsEdge()
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_scroll", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        var pause = new PauseData();
        play.Session.Content.ReadData("pause/pause.json", pause.Deserialize);
        PauseMapData data = pause.Map;
        Area area = Area.Read(play.Session.Content, "areas/crateria.json");
        var progress = new Progress();
        progress.Record(area.RevealedBy);
        ScrollingMap map = ScrollingMap.Of(data, area, progress, play.Session.Content, play.Session.Text, Vector2I.Zero, Vector2I.Zero, ScrollingMap.MiddleOf(data, area, progress));
        Expect.True(map.CanScroll("right") && map.CanScroll("left"), "the revealed map of Crateria can be moved either way from its middle");

        var right = new GameInput([GameAction.MenuRight], []);
        Expect.Equal("0 1 1 2 2 2", string.Join(" ", Moves(map, right, 6)));
        Expect.Equal("2 1 1 0", string.Join(" ", Moves(map, GameInput.None, 4)));

        var left = new GameInput([GameAction.MenuLeft], []);
        int sounds = 0;
        for (int update = 0; update < Most && (map.CanScroll("left") || sounds == 0); update++)
            sounds += map.StepScroll(left) ? 1 : 0;
        Expect.Equal(1, sounds);
        Expect.False(map.CanScroll("left"), "the map has come to its left edge");
        int stopped = map.Scroll.X;
        Expect.False(map.StepScroll(left), "held on at the edge, it does not sound again");
        Expect.Equal(stopped, map.Scroll.X);
        map.Free();
    }

    /// <summary>The map widened for a wide display, what is shown on it under its markers and over them stays where it stood on the screen (#5141).</summary>
    [Check]
    public void AWiderMapLeavesItsSignsWhereTheyWere()
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_wide", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        var pause = new PauseData();
        play.Session.Content.ReadData("pause/pause.json", pause.Deserialize);
        Area area = Area.Read(play.Session.Content, "areas/crateria.json");
        ScrollingMap map = ScrollingMap.Of(pause.Map, area, new Progress(), play.Session.Content, play.Session.Text, Vector2I.Zero, Vector2I.Zero, Vector2I.Zero);
        TestRunner.Stage.AddChild(map);
        foreach (bool overMarkers in new[] { false, true })
        {
            var sign = new Node2D { Position = new Vector2(100, 80) };
            map.ShowSign(sign, overMarkers);
            map.Widen(0);
            Vector2 before = sign.GlobalPosition;
            map.Widen(14);
            Expect.Equal(before, sign.GlobalPosition, $"over the markers {overMarkers}");
        }

        TestRunner.Stage.RemoveChild(map);
        map.Free();
    }

    /// <summary>
    /// Paused in Crateria with a place of Brinstar explored, A held switches the map to Brinstar's, with no sign of
    /// where Samus is on it; with TAS SYNC on it does not.
    /// </summary>
    [Check]
    public void TheCartridgesASwitchesTheMapToAnotherAreaExploredButNotUnderTasSync()
    {
        (IReadOnlyList<AreaCell> drawn, AreaCell explored, bool here) = ShownAfterA(tasSync: false);
        Expect.Equal(explored, drawn.Single());
        Expect.False(here, "the sign of where Samus is does not show on Brinstar's map");

        (drawn, explored, here) = ShownAfterA(tasSync: true);
        Expect.False(drawn.Contains(explored), "under TAS SYNC the map stays Crateria's");
        Expect.True(here, "under TAS SYNC the sign of where Samus is still shows");
    }

    /// <summary>
    /// The cells the pause map draws after A is held on it until it switches (or a while, if it does not) and let go,
    /// with a cell of Brinstar explored; that cell; and whether the sign of where Samus is shows.
    /// </summary>
    private static (IReadOnlyList<AreaCell> Drawn, AreaCell Explored, bool Here) ShownAfterA(bool tasSync)
    {
        GlitchRoom room = GlitchRoom.Open("pause_map_switch", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        PlayerSettings.TasSync.Set(play.Session.Options.Settings, tasSync);
        Area brinstar = Area.Read(play.Session.Content, "areas/brinstar.json");
        AreaCell explored = brinstar.Cells.First(cell => !cell.Secret);
        play.Session.Progress.MarkExplored(brinstar.Name, explored.Place.X, explored.Place.Y);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        var pause = (PauseScreen)play.Session.Mode;
        var here = (Node2D)pause.FindChild("Here", true, false);

        // Like the map's markers it is seen only within the frame's opening (#5059).
        Expect.True(here.GetParent().GetParent() is Control { ClipContents: true, Name: var opening } && opening == "MarkersOpening", "the sign of where Samus is lies within the map's opening");
        for (int update = 0; update < 120 && here.Visible; update++)
            play.Step(GameAction.Confirm);
        for (int update = 0; update < 60; update++)
            play.Step();
        var cells = (MapView)pause.FindChild("Cells", true, false);
        return (cells.CellsDrawn(), explored, here.Visible);
    }

    /// <summary>How far the map moves across on each of <paramref name="updates"/> updates with <paramref name="input"/>.</summary>
    private static List<int> Moves(ScrollingMap map, GameInput input, int updates)
    {
        var moves = new List<int>();
        for (int update = 0; update < updates; update++)
        {
            int before = map.Scroll.X;
            map.StepScroll(input);
            moves.Add(Math.Abs(map.Scroll.X - before));
        }

        return moves;
    }

    /// <summary>Plays updates with <paramref name="held"/> held until <paramref name="done"/>.</summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held, string what)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step(held);
            if (done())
                return;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
