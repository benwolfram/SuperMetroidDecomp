using Engine.Actors;
using Engine.Shared;
using Engine.World.Objects;
using Godot;
using Engine.Input;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The places the room's objects share (#4108), which fill under G-Mode: what the speedrun wiki says players see
/// (https://wiki.supermetroid.run/G-Mode) and Classic's G-Mode pool checks (<c>VerifyGModeDefaultBlockCollision</c>).
/// </summary>
public sealed class RoomObjectPlaceChecks
{
    /// <summary>
    /// A crumble or Speed Booster block comes back from breaking looking like the block it is, not hidden as the level's
    /// tile again: the cartridge's setup of one restores it as its parent's picture (#4526; #4739, Aqueduct's speed
    /// blocks came back as its pipe).
    /// </summary>
    [Check]
    public void CrumbleAndSpeedBlocksComeBackLookingLikeThemselves()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        foreach (string block in new[] { "special_respawning_speed_block", "special_brinstar_respawning_speed_block", "special_permanent_speed_block", "special_respawning_crumble1x1" })
            Expect.False(BlockType.Read(content, $"blocks/{block}.json").HidesAgain, $"{block} hides again as it comes back");
    }

    /// <summary>
    /// Samus falls from rest onto a block of one kind laid on row 10 of column 8, a floor along row 14 below it. With
    /// places free she lands on every kind (a crumble then gives way under her). With every place held by something
    /// else, crumble, Speed Booster and bomb blocks are as air, "only if they haven't been stepped on before", and she
    /// falls through to the floor; a shot block "always acts solid" and holds her. Classic's default collision with a
    /// full pool (#4108), and the wiki's.
    /// </summary>
    [Check]
    public void BlocksHeldByRoomObjectsAreAirWithEveryPlaceHeld()
    {
        var kinds = new (string Block, bool AirWhenFull)[]
        {
            ("special_respawning_crumble1x1", true),
            ("special_permanent_speed_block", true),
            ("bomb_block_respawning_break1x1", true),
            ("shot_block_respawning_break1x1", false),
        };
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        foreach ((string block, bool airWhenFull) in kinds)
        {
            var tiles = new Dictionary<char, Dictionary<string, object>> { ['B'] = new() { ["kind"] = "block", ["block"] = $"blocks/{block}.json" } };
            string[] rows = [.. Enumerable.Range(0, 16).Select(row => string.Concat(Enumerable.Range(0, 16).Select(column =>
                row == 10 && column == 8 ? 'B' : row >= 14 || column is 0 or 15 ? '#' : '.')))];
            var room = new GlitchRoom("room_object_places", rows) { Tiles = tiles };
            foreach (bool full in new[] { false, true })
            {
                using var play = new GlitchPlay(room, PixelPosition.FromWhole(136, 96), Facing.Right, assets: assets);
                Samus samus = play.Samus;
                if (full)
                {
                    for (int place = 0; place < play.Room.ObjectPlaces.Count; place++)
                        Expect.True(play.Room.ObjectPlaces.TakeFor(new object()), "a place is free to take");
                }

                // Whether she ever stood on the block: a crumble she stands on gives way under her a moment later.
                bool onBlock = false;
                for (int update = 0; update < 60; update++)
                {
                    play.Step();
                    onBlock |= samus.IsOnGround && samus.Position.Y.Whole < 160;
                }

                bool expected = !(full && airWhenFull);
                if (onBlock != expected)
                    failures.Add($"{block} with the pool {(full ? "full" : "free")}: {(onBlock ? "stood on it" : "fell through")}, at y {samus.Position.Y.Whole} at the end");
            }
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// Sand under G-Mode (Classic's <c>VerifyGModeSandOverload</c>; the wiki: "Touching sand spawns PLMs every frame",
    /// and "Sand is a PLM, so it does not affect Samus in G-mode"): Samus in submerging quicksand from rows 2 to 11,
    /// a floor below, the room's objects suspended by the X-ray scope's beam opened over her. Each update the three
    /// points of her in the sand each take a place, so that the room's 40 are all held on the 14th update, by 13 of
    /// three and one more; until then the sand takes her down at its own pace, and from then it does nothing, and she
    /// falls faster than it would take her.
    /// </summary>
    [Check]
    public void SandUnderGModeFillsThePlacesAndThenActsNoMore()
    {
        var tiles = new Dictionary<char, Dictionary<string, object>> { ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/air_submerging_quicksand.json" } };
        string[] rows = [.. Enumerable.Range(0, 32).Select(row => string.Concat(Enumerable.Range(0, 16).Select(column =>
            row >= 28 || column is 0 or 15 ? '#' : row is >= 2 and < 28 ? 'S' : '.')))];
        var room = new GlitchRoom("sand_overload", rows) { Tiles = tiles };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 80), Facing.Right);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Xray!.Open(samus);
        var taken = new List<int>();
        var down = new List<Pixels>();
        for (int update = 0; update < 30; update++)
        {
            Pixels before = samus.Position.Y;
            play.Step();
            taken.Add(play.Room.ObjectPlaces.Taken);
            down.Add(samus.Position.Y - before);
        }

        int full = taken.IndexOf(40);
        Expect.Equal(13, full, $"the places are all held on the 14th update: {string.Join(",", taken)}");
        Expect.True(taken.Take(full).Select((count, at) => count - (at == 0 ? 0 : taken[at - 1])).All(step => step is > 0 and <= 3), $"each update takes a place for each point of her in the sand, three at most: {string.Join(",", taken)}");
        Pixels sinking = Pixels.FromNumber(1.125);
        // The first update is her arrival's, which also settles her: from the next the sand's pace is hers.
        Expect.True(down.Skip(1).Take(full - 1).All(step => step == sinking), $"the sand takes her down at its own pace until then: {string.Join(",", down.Take(full))}");
        Expect.True(down.Skip(full + 1).Any(step => step > sinking), $"then it does nothing, and she falls faster: {string.Join(",", down.Skip(full + 1))}");
    }

    /// <summary>
    /// A blue door under G-Mode (Classic's <c>VerifyGModeBlueDoorAllocation</c>; the wiki: "Doors and gates cannot be
    /// opened"): Samus facing a blue door's cap, the room's objects suspended by the X-ray scope's beam opened over her,
    /// a shot let go at it. With a place free the shot's strike takes it and waits: the door stays shut while the room
    /// is held and opens once the scope is put away. With every place held the strike is lost, and the door stays
    /// shut after the scope is put away too.
    /// </summary>
    [Check]
    public void ABlueDoorStruckUnderGModeOpensOnlyWithAPlaceFree()
    {
        foreach (bool full in new[] { false, true })
        {
            string label = full ? "every place held" : "a place free";
            GlitchRoom room = GlitchRoom.Open("gmode_blue_door", 16, 16, (_, row) => row >= 12) with
            {
                Furnishing = () =>
                {
                    var cap = ResourceLoader.Load<PackedScene>("res://game/objects/door_cap/door_cap.tscn").Instantiate<Barrier>();
                    cap.Name = "Cap";
                    cap.Set("DataFile", "objects/door_cap_blue_right.json");
                    cap.Position = PixelPosition.FromWhole(144, 128);
                    return [cap];
                },
            };
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(96, 160), Facing.Right);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Xray!.Open(samus);
            play.Step();
            if (full)
            {
                while (play.Room.ObjectPlaces.TakeForOneTurn())
                {
                }
            }

            int taken = play.Room.ObjectPlaces.Taken;
            Barrier door = play.Room.Objects.OfType<Barrier>().Single();
            play.Step(GameAction.Attack);
            for (int update = 0; update < 30; update++)
                play.Step();
            Expect.False(door.IsOpen, $"{label}: the door stays shut while the room is held");
            Expect.Equal(full ? 40 : taken + 1, play.Room.ObjectPlaces.Taken, $"{label}: the places held once the shot has struck");
            samus.Xray.Finish(samus);
            for (int update = 0; update < 10; update++)
                play.Step();
            Expect.Equal(!full, door.IsOpen, $"{label}: the door is open once the scope is put away");
        }
    }

    /// <summary>
    /// A scroll trigger under G-Mode (the wiki: "Passing through a Scroll PLM (every frame)" spawns one, and "Scroll
    /// PLMs will not work"): Samus standing in a region whose two triggers close the room's second screen and open its
    /// first, the room's objects suspended by the X-ray scope's beam opened over her. Each update she is in it the
    /// region takes one place between its two triggers; the second screen stays open while the room is held, she
    /// leaves the region, and it is closed once the scope is put away. With every place held her touches are lost,
    /// and the screen stays open after the scope is put away too (#4108).
    /// </summary>
    [Check]
    public void AScrollTriggerUnderGModeActsOnlyWithAPlaceFreeAndOnceTheRoomIsLetGo()
    {
        foreach (bool full in new[] { false, true })
        {
            string label = full ? "every place held" : "a place free";
            GlitchRoom room = GlitchRoom.Open("gmode_scroll", 32, 16, (_, row) => row >= 12) with
            {
                Furnishing = () =>
                {
                    var first = new CameraZone { Name = "Screen0x0", Position = Vector2.Zero };
                    var second = new CameraZone { Name = "Screen1x0", Position = new Vector2(256, 0) };
                    Trigger Region(string name, string target, string what) => new()
                    {
                        Name = name,
                        Position = new Vector2(64, 128),
                        Size = new Vector2I(64, 64),
                        Target = new NodePath($"../{target}"),
                        What = what,
                        WhileTouched = true,
                        ActsByRoomObject = true,
                    };
                    return [first, second, Region("Closing", "Screen1x0", "close"), Region("Opening", "Screen0x0", "open_fully")];
                },
            };
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(96, 160), Facing.Right);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Xray!.Open(samus);
            if (full)
            {
                while (play.Room.ObjectPlaces.TakeForOneTurn())
                {
                }
            }

            play.Step();

            var second = play.Room.GetNode<CameraZone>("Screen1x0");
            int before = play.Room.ObjectPlaces.Taken;
            for (int update = 0; update < 5; update++)
                play.Step();
            Expect.Equal(full ? 40 : before + 5, play.Room.ObjectPlaces.Taken, $"{label}: one place an update for the region's two triggers");
            // She leaves the region while the room is still held, and the scope is then put away.
            samus.Position = PixelPosition.FromWhole(200, 160);
            for (int update = 0; update < 3; update++)
                play.Step();
            Expect.True(second.IsOpen, $"{label}: the second screen stays open while the room is held");
            samus.Xray.Finish(samus);
            for (int update = 0; update < 3; update++)
                play.Step();
            Expect.Equal(full, second.IsOpen, $"{label}: the second screen is open once the scope is put away");
        }
    }

    /// <summary>
    /// A bombed item under G-Mode (the wiki: "Bombing or power bombing an item" spawns a PLM): a Missile tank lying on
    /// the floor, the room's objects suspended by the X-ray scope's beam, and a bomb, and then a Power Bomb, laid on it
    /// by hand. The bomb's burst, whose cross strikes the item's block once, takes one place; the Power Bomb's blast
    /// takes more as its border passes the item's block. The tank is not hers by any of it (#4108).
    /// </summary>
    [Check]
    public void ABombedItemUnderGModeTakesPlaces()
    {
        GlitchRoom room = GlitchRoom.Open("gmode_bombed_item", 32, 16, (_, row) => row >= 12) with
        {
            Furnishing = () =>
            {
                var tank = ResourceLoader.Load<PackedScene>("res://game/objects/item/item.tscn").Instantiate<Item>();
                (tank.Name, tank.Position, tank.TypeFile, tank.RememberedAs) = ("MissileTank", PixelPosition.FromWhole(152, 184), "items/missile_tank.json", "gmode_bombed_item_missile_tank");
                return [tank];
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(40, 160), Facing.Right);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.Bombs);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        int missiles = samus.Inventory.Capacity(Amounts.Missiles);
        samus.Xray!.Open(samus);
        play.Step();

        int before = play.Room.ObjectPlaces.Taken;
        WeaponStats bomb = samus.Weapons.Named(Arsenal.Bomb);
        Projectile laid = samus.Weapons.Launch(samus, bomb, PixelPosition.FromWhole(152, 184), PixelVelocity.Zero, bomb.ShotsFor(samus.Inventory, charged: false)[0].Projectile)
            ?? throw new CheckFailedException("No bomb was laid.");
        for (int update = 0; update < 200 && play.Room.Projectiles.Contains(laid); update++)
            play.Step();
        Expect.Equal(before + 1, play.Room.ObjectPlaces.Taken, "the bomb's burst takes one place on the item's block");

        before = play.Room.ObjectPlaces.Taken;
        PowerBomb power = Captures.LayPowerBomb(samus, PixelPosition.FromWhole(152, 184));
        for (int update = 0; update < 400 && play.Room.Projectiles.Contains(power); update++)
            play.Step();
        Expect.True(play.Room.ObjectPlaces.Taken > before, $"the Power Bomb's blast takes places on the item's block: {before} then {play.Room.ObjectPlaces.Taken}");
        Expect.Equal(missiles, samus.Inventory.Capacity(Amounts.Missiles), "the tank is not hers");
    }
}
