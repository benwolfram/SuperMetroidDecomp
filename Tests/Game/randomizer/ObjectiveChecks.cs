using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Randomizer;

/// <summary>
/// Checks of a randomizer game's objectives (#5068): what must be done before the way to Mother Brain opens, as Map Rando has
/// it, as the game plays them from its layout, the Randomizer mod's own (<see cref="RandomizerMod.Objectives"/>).
/// </summary>
public sealed class ObjectiveChecks
{
    private const string MotherBrainsRoom = "rooms/tourian/mother_brain.room";

    /// <summary>
    /// Come in by Mother Brain's right door, Samus is stopped by a column of wall for each objective not done, the first one's
    /// nearest the door; with none left, or none in the game, she walks past where they stood.
    /// </summary>
    [Check]
    public void AColumnOfWallStandsForEachObjectiveNotDone()
    {
        IReadOnlyList<LayoutObjective> bosses = RandomizerMod.Objectives("bosses");
        for (int done = 0; done <= bosses.Count; done++)
        {
            using Glitches.GlitchPlay play = Begun(bosses);
            foreach (LayoutObjective objective in bosses.Take(done))
                play.Session.Progress.Record(objective.Done);
            play.RestartThrough("ToRinkaShaft", Facing.Left);
            int[] standing = [.. Enumerable.Range(0, 4).Where(column => play.Room.Terrain.IsSolidIn(new PixelRect((57 - column) * 16, 64, 16, 96), Engine.Collision.SlopeTreatment.Ignore))];
            Expect.Equal(string.Join(",", Enumerable.Range(done, 4 - done)), string.Join(",", standing), $"{done} done: the columns standing");
            for (int update = 0; update < 120 && play.Samus.Position.X.Whole > 54 * 16; update++)
                play.Step(GameAction.Left);
            Expect.Equal(done == bosses.Count, play.Samus.Position.X.Whole <= 54 * 16, $"{done} done: she is past them, at {play.Samus.Position}");
        }

        using Glitches.GlitchPlay none = Begun([]);
        none.RestartThrough("ToRinkaShaft", Facing.Left);
        Expect.False(none.Room.Terrain.IsSolidIn(new PixelRect(54 * 16, 64, 64, 96), Engine.Collision.SlopeTreatment.Ignore), "with no objectives nothing bars the way");
    }

    /// <summary>However Samus came to her, Mother Brain's first form does not fall until every objective is done.</summary>
    [Check]
    public void MotherBrainDoesNotFallBeforeTheObjectivesAreDone()
    {
        LayoutObjective kraid = RandomizerMod.Objectives().Single(objective => objective.Done == "kraid_defeated");
        using Glitches.GlitchPlay play = Begun([kraid]);
        play.Session.Progress.Record(StoryEvents.MotherBrainGlassDestroyed);
        play.RestartThrough("ToTourianEscape1", Facing.Right);
        play.Steps(5);
        MotherBrain brain = play.Room.Enemies.OfType<MotherBrain>().Single();
        brain.HeadHealth = 0;
        play.Steps(10);
        Expect.True(play.Room.Terrain.IsPatchApplied("escape_door"), "with Kraid alive she stands");
        play.Session.Progress.Record(kraid.Done);
        play.Steps(10);
        Expect.False(play.Room.Terrain.IsPatchApplied("escape_door"), "with him beaten she falls");
    }

    /// <summary>Each objective is done by something play records, and an X marks each of its cells on the map until then.</summary>
    [Check]
    public void AnXMarksEachObjectiveOnTheMapUntilItIsDone()
    {
        string scenes = string.Concat(Engine.Content.OwnFiles.All.Where(file => file.Key.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal)).Select(file => file.Value));
        foreach (LayoutObjective objective in RandomizerMod.Objectives())
        {
            string fact = objective.Done;
            Expect.True(scenes.Contains($"\"{fact}\"", StringComparison.Ordinal), $"some room records or asks after {fact}");
            using Glitches.GlitchPlay play = Begun([objective]);
            (string room, IReadOnlyList<Godot.Vector2I> cells) = (objective.Room, objective.Cells);
            RoomPlace place = play.Session.Layout.PlaceOf(room);
            foreach (string look in new[] { "areas", "hud/areas" })
            {
                AreaMarker[] crosses = [.. Maps.AreaMaps.Shown(play.Session, look, place.Area).Markers.Where(marker => marker.Unless == fact && marker.Picture == "areas/objective.png")];
                Expect.Equal(string.Join(" ", cells.Select(cell => place.MapCell + cell)), string.Join(" ", crosses.Select(cross => cross.Place)), $"{fact}: the cells crossed on {look}");
            }
        }
    }

    private static Glitches.GlitchPlay Begun(IReadOnlyList<LayoutObjective> objectives)
    {
        var play = new Glitches.GlitchPlay(MotherBrainsRoom, PixelPosition.FromWhole(48, 180), Facing.Right);
        play.Session.Progress.Record(StoryEvents.AllItemsSpawn);
        play.LayOutAsAuthored(objectives);
        return play;
    }
}
