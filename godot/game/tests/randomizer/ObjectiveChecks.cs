using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;
using Game.Randomizer;

namespace Game.Tests.Randomizer;

/// <summary>Checks of a randomizer game's objectives (#5068): what must be done before the way to Mother Brain opens, as Map Rando has it.</summary>
public sealed class ObjectiveChecks
{
    private const string MotherBrainsRoom = "res://game/rooms/tourian/mother_brain.tscn";

    /// <summary>
    /// Come in by Mother Brain's right door, Samus is stopped by a column of wall for each objective not done, the first one's
    /// nearest the door; with none left, or none in the game, she walks past where they stood.
    /// </summary>
    [Check]
    public void AColumnOfWallStandsForEachObjectiveNotDone()
    {
        IReadOnlyList<Objective> bosses = Objectives.Of(ObjectiveChoice.Bosses, new Random(1));
        for (int done = 0; done <= bosses.Count; done++)
        {
            using Glitches.GlitchPlay play = Begun(bosses);
            foreach (Objective objective in bosses.Take(done))
                play.Session.Progress.Record(GameObjectives.FactOf(objective));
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
        using Glitches.GlitchPlay play = Begun([Objective.Kraid]);
        play.Session.Progress.Record(StoryEvents.MotherBrainGlassDestroyed);
        play.RestartThrough("ToTourianEscape1", Facing.Right);
        play.Steps(5);
        MotherBrain brain = play.Room.Enemies.OfType<MotherBrain>().Single();
        brain.HeadHealth = 0;
        play.Steps(10);
        Expect.True(play.Room.Terrain.IsPatchApplied("escape_door"), "with Kraid alive she stands");
        play.Session.Progress.Record(GameObjectives.FactOf(Objective.Kraid));
        play.Steps(10);
        Expect.False(play.Room.Terrain.IsPatchApplied("escape_door"), "with him beaten she falls");
    }

    /// <summary>
    /// The logic counts on no way past the barriers before the objectives are done: with Kraid's room led to by nothing the
    /// world is finished with no objectives and cannot be with the bosses', which are all done where it can be.
    /// </summary>
    [Check]
    public void TheLogicFinishesAWorldOnlyByItsObjectives()
    {
        ContentLibrary content = Randomized();
        RandomizerSettings settings = RandomizerFiles.Settings(content);
        Logic logic = RandomizerFiles.Logic(content);
        WorldIndex index = WorldIndex.Of(ProjectDefinition.Loaded, content);
        Dictionary<string, ItemGrant> types = RandomizerFiles.Grants(content, index);
        Holdings everything = Holdings.Starting(settings).With(index.ItemTypes.Values.Select(file => types[file]));
        foreach (ObjectiveChoice choice in Enum.GetValues<ObjectiveChoice>())
        {
            IReadOnlyList<Objective> objectives = Objectives.Of(choice, new Random(7));
            Reached reached = Traversal.Of(new LogicWorld(logic, index.Authored.LeadsTo, objectives: objectives), everything, settings);
            Expect.True(reached.Finishes, $"{choice}: the world can be finished");
            Expect.Equal("", string.Join(",", objectives.Select(Objectives.FlagOf).Where(flag => !reached.Flags.Contains(flag))), $"{choice}: its objectives are done");
        }

        ExitRef? WithoutKraid(ExitRef exit) => index.Authored.LeadsTo(exit) is { } to && to.Room != PoolMap.SceneOf("brinstar/kraid") ? to : null;
        Expect.True(Traversal.Of(new LogicWorld(logic, WithoutKraid), everything, settings).Finishes, "with no objectives Kraid need not be reached");
        Expect.False(Traversal.Of(new LogicWorld(logic, WithoutKraid, objectives: [Objective.Kraid]), everything, settings).Finishes, "with him an objective he must");
    }

    /// <summary>Each objective is done by something play records, and an X marks each of its cells on the map until then.</summary>
    [Check]
    public void AnXMarksEachObjectiveOnTheMapUntilItIsDone()
    {
        string scenes = string.Concat(Directory.GetFiles(Godot.ProjectSettings.GlobalizePath("res://game/rooms"), "*.tscn", SearchOption.AllDirectories).Select(File.ReadAllText));
        foreach (Objective objective in Enum.GetValues<Objective>())
        {
            string fact = GameObjectives.FactOf(objective);
            Expect.True(scenes.Contains($"\"{fact}\"", StringComparison.Ordinal), $"some room records or asks after {fact}");
            using Glitches.GlitchPlay play = Begun([objective]);
            WorldIndex index = play.Session.WorldIndex;
            play.Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Godot.Vector2I>()));
            (string room, IReadOnlyList<Godot.Vector2I> cells) = GameObjectives.MarkedFor(objective);
            RoomPlace place = play.Session.Layout.PlaceOf(room);
            foreach (string look in new[] { "areas", "hud/areas" })
            {
                AreaMarker[] crosses = [.. Maps.AreaMaps.Shown(play.Session, look, place.Area).Markers.Where(marker => marker.Unless == fact && marker.Picture == "areas/objective.png")];
                Expect.Equal(string.Join(" ", cells.Select(cell => place.MapCell + cell)), string.Join(" ", crosses.Select(cross => cross.Place)), $"{objective}: the cells crossed on {look}");
            }
        }
    }

    private static Glitches.GlitchPlay Begun(IReadOnlyList<Objective> objectives)
    {
        var play = new Glitches.GlitchPlay(MotherBrainsRoom, PixelPosition.FromWhole(48, 180), Facing.Right);
        play.Session.Progress.Record(StoryEvents.AllItemsSpawn);
        foreach (string fact in GameObjectives.FactsOf(objectives))
            play.Session.Progress.Record(fact);
        return play;
    }

    private static ContentLibrary Randomized()
    {
        var content = new ContentLibrary(ContentLibrary.ProjectFolder);
        content.LayOver([Path.GetFullPath(Path.Combine(Godot.ProjectSettings.GlobalizePath("res://"), "..", "Mods", "randomizer", "1.5.0"))]);
        return content;
    }
}
