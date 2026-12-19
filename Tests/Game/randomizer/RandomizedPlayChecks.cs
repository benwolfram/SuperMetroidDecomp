using Engine.Actors;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Tests.Randomizer;

/// <summary>
/// Checks of a randomizer game as the game plays it from its layout (#5242): the Randomizer mod makes the layout, and its
/// own checks judge that (<c>Mods/randomizer/Tests</c>, <see cref="RandomizerModChecks"/>); these play what it lays, read
/// from its own code (<see cref="RandomizerMod"/>), or a layout made here to the same end.
/// </summary>
public sealed class RandomizedPlayChecks
{
    /// <summary>The mod gives a way to play, the randomizer, and the game alone gives none (#5242).</summary>
    [Check]
    public void TheModGivesTheRandomizerAsAWayToPlayAndTheGameAloneDoesNot()
    {
        Expect.False(Menus.WaysToPlayMode.AreIn(ContentLibrary.ForProject()));
        ContentLibrary content = RandomizerMod.Content();
        Expect.True(Menus.WaysToPlayMode.AreIn(content));
        Expect.Equal("Randomizer", Menus.ScriptedScreen.Read(content, "modes/randomizer.json").Name);
    }

    /// <summary>
    /// A way to play's chance given no seed is drawn from a seed of the game's own, another each time: the Randomizer's
    /// page draws each world's seed so. An argument left out of an int? of the game's was 0, not null, so every world was
    /// drawn from the seed 0, and every randomizer game was the same (#5269).
    /// </summary>
    [Check]
    public void AWayToPlaysChanceGivenNoSeedIsDrawnAnewEachTime()
    {
        (double first, double second) = RandomizerMod.UnseededDraws();
        Expect.True(first != second, $"two draws of chance given no seed differ: {first} and {second}");
        Expect.True(first != new System.Random(0).Next(2147483647), $"the first is not drawn from the seed 0: {first}");
    }

    /// <summary>
    /// A job is stopped where it is as the way to play that ran it is left: the world of MAP the Randomizer is making,
    /// stopped as the player goes back from its page, fails there, stopped, and does not go on to the end. A job is not
    /// watched as code that hangs the game, whose notice stood over the page saying it was making the game, and was
    /// stopped by a touch of the screen on a phone (the report of 2026-12-19 that the randomizer was "tweaking").
    /// </summary>
    [Check]
    public void AJobIsStoppedWhereItIsWhenItsWayToPlayIsLeft()
    {
        Rebirth.Scripting.ModValue chosen = Rebirth.Scripting.ModValue.Of([
            new(Rebirth.Scripting.ModValue.Of("items"), Rebirth.Scripting.ModValue.Of(true)),
            new(Rebirth.Scripting.ModValue.Of("rooms"), Rebirth.Scripting.ModValue.Of("map")),
            new(Rebirth.Scripting.ModValue.Of("objectives"), Rebirth.Scripting.ModValue.Of("none")),
            new(Rebirth.Scripting.ModValue.Of("difficulty"), Rebirth.Scripting.ModValue.Of("easy")),
            new(Rebirth.Scripting.ModValue.Of("seed"), Rebirth.Scripting.ModValue.Of(5.0)),
        ]);
        Menus.ModeJob job = RandomizerMod.Generating(chosen);
        job.Stop();
        while (!job.IsOver)
            System.Threading.Thread.Sleep(1);
        Expect.True(job.FailedWith?.Message.Contains("stopped by the player", StringComparison.Ordinal) == true,
            $"it was stopped, not {(job.FailedWith is { } failed ? failed.Message : "made to the end")}");
    }

    /// <summary>
    /// A world of MAP clamps Samus's place within her screen arriving through a sand entry, as Map Rando does (#4948):
    /// Botwoon's right quicksand, joined to East Sand Hole's sand fall as a randomizer map joins them, lets her through 80
    /// pixels into its screen, where East Sand Hole has rock between its shafts; she arrives at 101, the least of Map
    /// Rando's range for the entry, in the sand fall, and falls to its floor, not stuck in the rock beside it, out of sight.
    /// </summary>
    [Check]
    public void AWorldOfMapClampsSamusArrivingThroughASandEntry()
    {
        const string tank = "rooms/maridia/botwoon_energy_tank.room", hole = "rooms/maridia/east_sand_hole.room";
        using var play = new Glitches.GlitchPlay(tank, PixelPosition.FromWhole(848, 200), Facing.Right);
        WorldIndex index = play.Session.WorldIndex;
        var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads)
        {
            [new ExitRef(tank, "ToBotwoonQuicksandRight")] = new ExitRef(hole, "FromEastAqueductQuicksandToEastSandHole"),
        };
        var oneMap = new Dictionary<string, Vector2I> { [index.Authored.Places[hole].Area] = Vector2I.Zero };
        play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, oneMap, clamps: RandomizerMod.SandClamps()));

        int? arrivedAcross = null;
        for (int update = 0; update < 1500 && arrivedAcross is null; update++)
        {
            play.Step();
            if (play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == hole)
                arrivedAcross = play.Samus.Position.X.Whole;
        }

        Expect.True(arrivedAcross is not null, "she comes into East Sand Hole through Botwoon's right quicksand");
        Expect.Equal(0x65, arrivedAcross!.Value);
        play.Steps(200);
        Expect.True(play.Samus.Position.Y.Whole > 400, $"she falls to the floor of East Sand Hole, not held at {play.Samus.Position}");
    }

    /// <summary>
    /// A door the world's layout joins to another than its scenes do carries Samus there: Main Hall's door to the Acid
    /// Statue room, joined to a door of Brinstar that Samus leaves by going right, brings her into that door's room at
    /// that door, the passage taking what it knows of the door from the door she arrives at.
    /// </summary>
    [Check]
    public void ADoorJoinedAnewCarriesSamusToTheDoorTheLayoutJoinsItTo()
    {
        using var play = new Glitches.GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(8, 648), Facing.Right, (0, 512));
        WorldIndex index = play.Session.WorldIndex;
        var hall = new ExitRef("rooms/norfair/main_hall.room", "ToAcidStatue");
        ExitRef statue = index.Exit(hall).LeadsTo ?? throw new CheckFailedException("Main Hall's door leads nowhere.");
        AuthoredDoor other = index.Exits.OfType<AuthoredDoor>()
            .Where(door => door.Travel == Door.Way.Right && door.SamusStep > 0 && door.LeadsTo is { } to && index.Exit(to).LeadsTo == door.Ref
                && index.PlaceOf(door.Ref.Room).Area == "brinstar" && index.PlaceOf(to.Room).Area == "brinstar")
            .OrderBy(door => door.Ref.Written, StringComparer.Ordinal).First();
        ExitRef otherTo = other.LeadsTo!.Value;
        var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads)
        {
            [hall] = other.Ref, [other.Ref] = hall, [statue] = otherTo, [otherTo] = statue,
        };
        play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>()));

        Samus samus = play.Samus;
        samus.ChangeState(new RunningState());
        GameAction[] held = [GameAction.Left, GameAction.Right];
        for (int update = 0; update < 500 && !(play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == other.Ref.Room); update++)
            play.Step(held);
        Expect.Equal(other.Ref.Room, play.Room.SceneFilePath);
        PixelRect doorway = play.Room.Exits.Single(exit => exit.Name == other.Ref.Exit).Area;
        Expect.True(Math.Abs(samus.Position.X.Whole - doorway.Left) < 64, $"she comes in by {other.Ref}, at {samus.Position} beside its doorway {doorway}");
    }

    /// <summary>
    /// In a randomizer game Samus comes into Spore Spawn's room from above while he lives, is in view there, and goes
    /// back out by the door she came in by, as Map Rando has it, whose patch lets go the camera the cartridge holds down
    /// on his chamber: held there she was out of sight, and her shots, gone as they left the view, opened no door.
    /// </summary>
    [Check]
    public void SamusComesIntoSporeSpawnsRoomFromAboveWhileHeLivesAndGoesBackOut()
    {
        const string above = "rooms/brinstar/spore_spawn_super.room", room = "rooms/brinstar/spore_spawn.room";
        using var play = new Glitches.GlitchPlay(above, PixelPosition.FromWhole(64, 139), Facing.Left);
        play.Session.Progress.Record(Data.StoryEvents.AllItemsSpawn);
        Expect.True(GoesThrough(GameAction.Left, room), "she comes into Spore Spawn's room from above");
        play.Steps(120);
        Expect.True(play.Session.Camera.View.Overlaps(play.Samus.BodyRect), $"she is in view: at {play.Samus.Position}, the view {play.Session.Camera.View}");
        Expect.True(GoesThrough(GameAction.Right, above), $"she goes back out by the door she came in by, not held at {play.Samus.Position}");

        // Shoots the door's cap and runs through the doorway.
        bool GoesThrough(GameAction way, string to)
        {
            for (int update = 0; update < 600; update++)
            {
                if (play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == to)
                    return true;
                play.Step(update % 20 == 0 ? [way, GameAction.Attack] : [way]);
            }

            return false;
        }
    }

    /// <summary>
    /// In a randomizer game Samus is in view however she comes to a boss that lives: a map may bring her in by any door of
    /// its room, and Map Rando lets go the cameras the cartridge holds away from those it never has her come in by.
    /// </summary>
    [Check]
    public void SamusIsInViewComingInByAnyDoorOfABossesRoom()
    {
        string[] rooms =
        [
            "brinstar/kraid", "brinstar/spore_spawn", "crateria/bomb_torizo", "maridia/botwoon", "maridia/draygon", "norfair/crocomire",
            "norfair/golden_torizo", "norfair/ridley", "wrecked_ship/phantoon",
        ];
        var unseen = new List<string>();
        foreach (string name in rooms)
        {
            string room = $"rooms/{name}.room";
            using var play = new Glitches.GlitchPlay(room, PixelPosition.FromWhole(128, 128), Facing.Right);
            play.Session.Progress.Record(Data.StoryEvents.AllItemsSpawn);
            foreach (AuthoredDoor door in play.Session.WorldIndex.Exits.OfType<AuthoredDoor>().Where(door => door.Ref.Room == room))
            {
                play.RestartThrough(door.Ref.Exit, door.Travel == Door.Way.Right ? Facing.Left : Facing.Right);
                play.Steps(5);
                if (!play.Session.Camera.View.Overlaps(play.Samus.BodyRect))
                    unseen.Add($"{door.Ref} at {play.Samus.Position}, the view {play.Session.Camera.View}");
            }
        }

        Expect.Equal("", string.Join("; ", unseen));
    }

    /// <summary>
    /// An elevator whose door the world's layout leads nowhere stays at rest (#4941): in the Morph Ball Room, its shaft's
    /// door walled up, Samus stands on the elevator and presses up, as the owner did, and is not carried up into the
    /// walled shaft, where no door would ever take her out.
    /// </summary>
    [Check]
    public void AnElevatorWhoseDoorTheLayoutLeadsNowhereStaysAtRest()
    {
        const string room = "rooms/brinstar/morph_ball.room";
        using var play = new Glitches.GlitchPlay(room, PixelPosition.FromWhole(1360, 680), Facing.Right);
        WorldIndex index = play.Session.WorldIndex;
        var shaft = new ExitRef(room, "ToElevatorToBlueBrinstar");
        ExitRef above = index.Exit(shaft).LeadsTo ?? throw new CheckFailedException("The Morph Ball Room's elevator leads nowhere as authored.");
        var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads) { [shaft] = null, [above] = null };
        play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>()));
        int restingY = play.RestingY(1408, 40);
        play.Restart(PixelPosition.FromWhole(1408, restingY), Facing.Right);
        play.Steps(20);
        for (int press = 0; press < 10; press++)
        {
            play.Step(GameAction.Up);
            play.Steps(5);
        }

        play.Steps(300);
        Samus samus = play.Samus;
        Expect.Equal(room, play.Room.SceneFilePath);
        Expect.False(samus.State is RidingElevatorState, $"she rides no elevator, in {samus.State.GetType().Name}");
        Expect.Equal(restingY, samus.Position.Y.Whole);
    }

    /// <summary>
    /// Every door a world of MAP may deal a colour shows its cap in each colour, in every set of graphics its room is drawn
    /// with: where the cartridge has no door of the colour in a set, the cap was there and not to be seen (#5049).
    /// </summary>
    [Check]
    public void ADoorsCapIsSeenInEveryColourItMayBeDealt()
    {
        ContentLibrary content = RandomizerMod.Content();
        var unseen = new SortedSet<string>(StringComparer.Ordinal);
        foreach (AuthoredDoor door in WorldIndex.Of(ProjectDefinition.Loaded, content).Exits.OfType<AuthoredDoor>())
        {
            if (door.Caps.FirstOrDefault(file => file.StartsWith("objects/door_cap_", StringComparison.Ordinal)) is not { } cap)
                continue;
            string way = cap[(cap.LastIndexOf('_') + 1)..^".json".Length];
            Room room = ProjectDefinition.Loaded.CreateRoom(door.Ref.Room, content);
            string[] layouts = [.. room.Versions.Select(version => version.LayoutFile).Append(room.GetChildren().OfType<Terrain>().Single().LayoutFile).Where(file => file.Length > 0).Distinct()];
            room.Free();
            foreach (string layout in layouts)
            {
                string graphics = content.Data<Rebirth.Values.TerrainLayoutData>(layout).Graphics ?? "";
                foreach (string look in new[] { $"{way}_closed", $"red_{way}_closed", $"green_{way}_closed", $"yellow_{way}_closed" })
                {
                    using Image picture = content.DrawnWith(graphics).LoadTexture($"objects/door_cap/{ContentLibrary.GraphicsPlaceholder}/{look}.png").GetImage();
                    if (!picture.GetUsedRect().HasArea())
                        unseen.Add($"{graphics} {look}");
                }
            }
        }

        Expect.Equal("", string.Join("; ", unseen));
    }

    /// <summary>
    /// Every map of the pool joins into one map of the world (#4928): its doors joined across areas agree where each area
    /// of Zebes lies on it, every area of Zebes is joined, and on the pause screen's and the HUD's maps no two areas' cells
    /// or markers fall at one place (<see cref="Area.Joined"/> refuses that).
    /// </summary>
    [Check]
    public void EveryMapOfThePoolJoinsIntoOneMapOfTheWorld()
    {
        using var play = new Glitches.GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 1160), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        // The first maps of the pool; that every map joins is the mod's own check (Mods/randomizer/Tests/worlds.luau).
        for (int at = 1; at <= 3; at++)
        {
            WorldLayout layout = RandomizerMod.Map(index, at, joined: true);
            IReadOnlyDictionary<string, Vector2I> joined = layout.JoinedAt;
            Expect.Equal(string.Join(",", Data.Areas.All.Where(area => area != Data.Areas.Ceres).Order(StringComparer.Ordinal)), string.Join(",", joined.Keys.Order(StringComparer.Ordinal)), $"on map {at} every area of Zebes is joined");
            foreach (string look in new[] { "areas", "hud/areas" })
            {
                Area whole = Area.Joined(Data.Areas.Crateria, joined.Select(each => (Maps.AreaMaps.Of(play.Session, layout, look, each.Key), each.Value)));
                Expect.True(whole.Cells.All(cell => cell.Place.X >= 0 && cell.Place.Y >= 0), $"on map {at} the {look} whole map begins at its corner");
            }
        }
    }

    /// <summary>
    /// Every item the cartridge's room states hold only under a state of the world (the Wrecked Ship's seven once
    /// Phantoon is defeated, the Final Missile and the Morph Ball Room's power bombs once Zebes is awake, the Pit Room's
    /// missiles once Samus has the Morph Ball and missiles) lies in every state in a randomizer game, as Map Rando's All
    /// Items Spawn patch has it and the logic counts on (#4931, #4932): its room's condition for it holds once the
    /// randomizer's fact is recorded, and the logic takes it with no lock; and the Morph Ball lies in every state.
    /// </summary>
    [Check]
    public void AnItemTheCartridgeHoldsOnlyUnderAStateLiesInEveryStateInARandomizerGame()
    {
        ContentLibrary content = RandomizerMod.Content();
        HashSet<string> locked = [.. RandomizerMod.LockedItems()];
        var spawned = new List<string>();
        // The rooms whose items any state holds once the randomizer's fact is recorded, and the Morph Ball's.
        IEnumerable<string> rooms = Engine.Content.OwnFiles.All
            .Where(file => file.Key.EndsWith(RoomBuilder.Ending, StringComparison.Ordinal) && file.Value.Contains($"\"{Data.StoryEvents.AllItemsSpawn}\"", StringComparison.Ordinal))
            .Select(file => file.Key).Append("rooms/brinstar/morph_ball.room").Distinct().Order(StringComparer.Ordinal);
        foreach (string scene in rooms)
        {
            Room made = ProjectDefinition.Loaded.CreateRoom(scene, content);
            try
            {
                foreach (Item item in ItemsIn(made))
                {
                    if (item.RememberedAs == "morph_ball_exposed_morph_ball")
                        Expect.True(item.PresentWhen is null, "the Morph Ball lies in every state of its room");
                    if (item.PresentWhen is not { Kind: ConditionKind.Any } any
                        || !any.Parts.Any(part => part is { Kind: ConditionKind.FactRecorded } && part.About == Data.StoryEvents.AllItemsSpawn))
                        continue;
                    Expect.False(locked.Contains(item.RememberedAs), $"{item.RememberedAs} is taken in the logic with no lock");
                    spawned.Add(item.RememberedAs);
                }
            }
            finally
            {
                made.Free();
            }
        }

        Expect.Equal(10, spawned.Count, $"the items there in every state in a randomizer game: {string.Join(", ", spawned)}");
    }

    /// <summary>Every item in <paramref name="node"/>, however deep.</summary>
    private static IEnumerable<Item> ItemsIn(Node node) =>
        node.GetChildren().SelectMany(child => child is Item item ? [item] : ItemsIn(child));

    /// <summary>
    /// A world of MAP's maps are made of its rooms' pieces: each looks' map of each area has a moved room's own cells
    /// where the room now lies, drawn from the sheets of the room's own area, and no two rooms' pieces share a cell.
    /// </summary>
    [Check]
    public void AWorldOfMapDrawsEachRoomsOwnCellsWhereItNowLiesFromItsOwnAreasSheets()
    {
        using var play = new Glitches.GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 1160), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        WorldLayout layout = RandomizerMod.Map(index, 1);
        foreach (string look in new[] { "areas", "hud/areas", "menus/save_map/areas" })
        {
            foreach (string area in index.Rooms.Select(room => layout.PlaceOf(room).Area).Where(area => area.Length > 0).Distinct())
                _ = Maps.AreaMaps.Of(play.Session, layout, look, area);
        }

        string moved = index.Rooms.Order(StringComparer.Ordinal)
            .First(room => index.ShapeOf(room).Count > 0 && layout.PlaceOf(room).Area != index.PlaceOf(room).Area);
        RoomPlace authored = index.PlaceOf(moved), placed = layout.PlaceOf(moved);
        Area own = Area.Read(play.Session.Content, $"areas/{authored.Area}.json");
        Area drawn = Maps.AreaMaps.Of(play.Session, layout, "areas", placed.Area);
        foreach (Vector2I cell in index.ShapeOf(moved, layout.Shapes).Where(cell => own.CellAt(authored.MapCell.X + cell.X, authored.MapCell.Y + cell.Y) is not null))
        {
            AreaCell from = own.CellAt(authored.MapCell.X + cell.X, authored.MapCell.Y + cell.Y)!;
            AreaCell now = drawn.CellAt(placed.MapCell.X + cell.X, placed.MapCell.Y + cell.Y) ?? throw new CheckFailedException($"{moved}'s cell {cell} is not drawn where it now lies.");
            Expect.Equal(from.Shows, now.Shows);
            Expect.Equal(from.Sheet, now.Sheet);
        }
    }

    /// <summary>
    /// A door stands in its room as the world's layout says (#4956): the Landing Site's green door to the Crateria Tube,
    /// dealt red, is one red cap that missiles open; the Pit Room's grey one, dealt blue, is blue and held shut by nothing;
    /// and one opened from its other side is set up plain.
    /// </summary>
    [Check]
    public void ADoorStandsInItsRoomInTheColourItWasDealt()
    {
        const string site = "rooms/crateria/landing_site.room";
        var door = new ExitRef(site, "ToCrateriaTube");
        using var play = new Glitches.GlitchPlay(site, PixelPosition.FromWhole(1152, 1160), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        foreach (string colour in new[] { "red", "yellow", "blue" })
        {
            string file = $"objects/door_cap_{colour}_left.json", remembered = colour == "blue" ? "" : "door opened: a pair";
            play.Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>(), null,
                new Dictionary<ExitRef, ExitHead> { [door] = new(file, remembered, "") }));
            play.Restart(PixelPosition.FromWhole(1152, 1160), Facing.Right);
            List<Engine.World.Objects.Barrier> caps = [.. play.Room.GetChildren().OfType<Engine.World.Objects.Barrier>().Where(cap => cap.ClosesBehindEntry == door.Exit)];
            Expect.Equal(1, caps.Count);
            Expect.Equal(file, caps[0].DataFile);
            Expect.Equal(remembered, caps[0].RememberedAs);
            Expect.False(caps[0].IsSealed);
        }
    }

    /// <summary>
    /// The door from Green Brinstar's main shaft to its own right half, dealt green, shows in each half that half's cap
    /// alone, though the two are one pair in one room; and the Crocomire Speedway's door to the save room, whose cap the
    /// cartridge has only as Samus comes in by it and two screens short of the door, stands beside the door (#4956).
    /// </summary>
    [Check]
    public void ADealtDoorsCapStandsAtItsDoorAndInItsOwnHalfOfTheRoom()
    {
        const string shaft = "rooms/brinstar/green_brinstar_main_shaft.room", speedway = "rooms/norfair/crocomire_speedway.room";
        var left = new ExitRef(shaft, "ToItsRightSide");
        var right = new ExitRef(shaft, "ToItsLeftSide");
        var save = new ExitRef(speedway, "ToCrocomireSave");
        using var play = new Glitches.GlitchPlay(shaft, PixelPosition.FromWhole(128, 1900), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        play.Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>(), null, new Dictionary<ExitRef, ExitHead>
        {
            [left] = new("objects/door_cap_green_left.json", "door opened: halves", ""),
            [right] = new("objects/door_cap_green_right.json", "door opened: halves", ""),
            [save] = new("objects/door_cap_red_left.json", "door opened: save", ""),
        }));
        play.Restart(PixelPosition.FromWhole(128, 1900), Facing.Right);
        Expect.Equal("objects/door_cap_green_left.json at 224, 1888", CapsIn(play.Room, "green"));

        using var norfair = new Glitches.GlitchPlay(speedway, PixelPosition.FromWhole(3200, 390), Facing.Right, null);
        norfair.Session.UseLayout(play.Session.Layout);
        norfair.Restart(PixelPosition.FromWhole(3200, 390), Facing.Right);
        Expect.Equal("objects/door_cap_red_left.json at 3296, 352", CapsIn(norfair.Room, "red_left"));

        static string CapsIn(Room room, string kind) => string.Join("; ", room.GetChildren().OfType<Engine.World.Objects.Barrier>()
            .Where(cap => cap.DataFile.StartsWith($"objects/door_cap_{kind}", StringComparison.Ordinal))
            .Select(cap => $"{cap.DataFile} at {cap.Position.X.Whole}, {cap.Position.Y.Whole}"));
    }
}
