using Engine.Content;
using Engine.Editor;
using Engine.Tests;
using Engine.World;

namespace Game.Tests.Rooms;

/// <summary>Checks of the rooms' files (#4976), which Godot's editor opens and saves as scenes.</summary>
public sealed class RoomFileChecks
{
    /// <summary>Every room of the game, opened for editing and saved with nothing changed, is the same file to the byte.</summary>
    [Check]
    public void ARoomOpenedAndSavedUnchangedIsTheSameFile()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        IReadOnlyList<PlacedKind> kinds = ProjectDefinition.Loaded.AllPlacedKinds;
        var builder = new RoomBuilder(content, kinds, forEditing: true);
        var writer = new RoomWriter(content, kinds);
        var changed = new List<string>();
        foreach (string path in OwnFiles.All.Keys.Where(path => path.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal)))
        {
            Room room = builder.Build(path);
            using Godot.PackedScene scene = RoomWriter.Pack(room);
            room.Free();
            if (writer.Write(scene) != OwnFiles.All[path])
                changed.Add(path);
        }

        Expect.True(changed.Count == 0, string.Join("\n", changed));
    }

    /// <summary>What the world takes of each room from its file is what the room built from the file has: its place and shape, its exits with the caps at them, its items and its entry points.</summary>
    [Check]
    public void EachRoomsOutlineIsThatOfTheRoomBuilt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        Engine.Core.GameDefinition game = ProjectDefinition.Loaded;
        foreach (string path in game.RoomsIn(content))
        {
            Room room = game.CreateRoom(path, content);
            string built = Written(Game.Tests.Glitches.GlitchGame.OutlineOf(path, room));
            room.Free();
            Expect.Equal(built, Written(game.OutlineOf(path, content)));
        }

        static string Written(RoomOutline outline) => string.Join("\n",
            [$"{outline.Scene} {outline.Place.Written} {string.Join(" ", outline.MapCells)} {outline.MapCellSize} {string.Join(" ", outline.EntryPoints)}",
                .. outline.Exits.Select(exit => $"{exit} {string.Join(" ", ((AuthoredDoor)exit).Caps)}"), .. outline.Items.Select(item => $"{item with { At = "" }}")]);
    }

    /// <summary>
    /// Rooms edited as a mod's are saved in its folder as what it has otherwise than the game alone: an enemy moved, a
    /// door leading elsewhere, a thing taken away and a room added, all of it then in the world the game plays.
    /// </summary>
    [Check]
    public void AModsRoomsAreSavedAsWhatItChanges()
    {
        const string corridor = "rooms/brinstar/waterway_energy_tank.room", added = "rooms/brinstar/added.room";
        string mod = Directory.CreateTempSubdirectory("room-mod-").FullName;
        try
        {
            RoomEditing.UseMod(mod);
            Edit(corridor, corridor, room =>
            {
                Godot.Node2D enemy = room.GetChildren().OfType<Engine.Actors.Enemy>().First();
                enemy.Position += new Godot.Vector2(32, 0);
                room.GetChildren().OfType<RoomExit>().First().LeadsToRoom = added;
                room.GetChildren().OfType<RoomExit>().First().LeadsToExit = "Back";
                room.RemoveChild(room.GetChildren().OfType<Engine.Actors.Enemy>().Last());
            });
            Edit("rooms/brinstar/first_missile.room", added, room =>
            {
                RoomExit door = room.GetChildren().OfType<RoomExit>().First();
                (door.Name, door.LeadsToRoom) = ("Back", corridor);
                door.LeadsToExit = "ToBigPink";
                foreach (Godot.Node item in room.GetChildren().OfType<Engine.World.Objects.Item>().ToArray())
                    room.RemoveChild(item);
            });

            var laid = Rebirth.Json.JsonValue.Parse(File.ReadAllText(Path.Combine(mod, corridor))) as Rebirth.Json.JsonObject;
            Expect.Equal(1, laid!.Members.Count);
            var things = (Rebirth.Json.JsonObject)laid["things"]!;
            Expect.Equal(3, things.Members.Count);
            Expect.Equal(1, things.Members.Count(thing => thing.Value is Rebirth.Json.JsonNull));

            ContentLibrary content = ContentLibrary.ForProject();
            content.LayOver([mod]);
            WorldIndex world = WorldIndex.Of(ProjectDefinition.Loaded, content);
            Expect.True(world.Rooms.Contains(added));
            Expect.Equal(1, world.Exits.Count(exit => exit.LeadsTo == new ExitRef(added, "Back")));
        }
        finally
        {
            RoomEditing.UseMod(null);
            Directory.Delete(mod, recursive: true);
        }

        static void Edit(string path, string saved, Action<Room> change)
        {
            using Godot.PackedScene opened = RoomEditing.Open(path);
            var room = opened.Instantiate<Room>(Godot.PackedScene.GenEditState.Instance);
            change(room);
            using var edited = new Godot.PackedScene();
            Expect.Equal(Godot.Error.Ok, edited.Pack(room));
            room.Free();
            RoomEditing.Save(edited, saved);
        }
    }
}
