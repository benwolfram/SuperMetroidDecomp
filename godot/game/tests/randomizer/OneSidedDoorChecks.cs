using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;
using Game.Randomizer;

namespace Game.Tests.Randomizer;

/// <summary>
/// Checks of the doors nobody comes in by on the cartridge, which a randomizer's world may lead in by, and of its escape,
/// which may lead through any room: each is as Map Rando's patches have it.
/// </summary>
public sealed class OneSidedDoorChecks
{
    private const string MotherBrainsRoom = "res://game/rooms/tourian/mother_brain.tscn", WayOut = "ToTourianEscape1";

    /// <summary>
    /// Come in by Mother Brain's way out while she lives, Samus goes back out by it, whether the glass of her tank stands
    /// or not (#5058, Map Rando's <c>mb_left_entrance.asm</c>); without the randomizer the wall is there.
    /// </summary>
    [Check]
    public void SamusComesInByMotherBrainsWayOutAndGoesBackOut()
    {
        foreach (string? fact in new[] { null, StoryEvents.MotherBrainGlassDestroyed, "mother_brain_defeated" })
        {
            using Glitches.GlitchPlay play = Begun(MotherBrainsRoom, randomized: true);
            if (fact is not null)
                play.Session.Progress.Record(fact);
            play.RestartThrough(WayOut, Facing.Right);
            play.Steps(30);
            Expect.True(GoesOut(play, GameAction.Left), $"with {fact ?? "nothing done"} she goes back out, not held at {play.Samus.Position}");
        }

        using Glitches.GlitchPlay plain = Begun(MotherBrainsRoom, randomized: false);
        plain.Restart(PixelPosition.FromWhole(48, 180), Facing.Left);
        Expect.True(plain.Room.Terrain.IsSolidIn(new PixelRect(0, 96, 32, 64), Engine.Collision.SlopeTreatment.Ignore), "without the randomizer the way out is walled up");
    }

    /// <summary>Mother Brain's first form beaten, her way out is walled up again, for her death to open (Map Rando's <c>fix_mb_escape_door</c>).</summary>
    [Check]
    public void MotherBrainsWayOutIsWalledUpAgainAsHerFirstFormFalls()
    {
        using Glitches.GlitchPlay play = Begun(MotherBrainsRoom, randomized: true);
        play.Session.Progress.Record(StoryEvents.MotherBrainGlassDestroyed);
        play.RestartThrough(WayOut, Facing.Right);
        play.Steps(5);
        Expect.True(play.Room.Terrain.IsPatchApplied("escape_door"), "it stands open behind her");
        play.Room.Enemies.OfType<MotherBrain>().Single().HeadHealth = 0;
        play.Steps(5);
        Expect.False(play.Room.Terrain.IsPatchApplied("escape_door"), "it is walled up");
        Expect.True(play.Room.Terrain.IsSolidIn(new PixelRect(0, 96, 32, 64), Engine.Collision.SlopeTreatment.Ignore), "it is rock");
    }

    /// <summary>Samus goes back out by the first escape room's door to Mother Brain's, which the cartridge's gate shuts (#5062); without the randomizer it is shut.</summary>
    [Check]
    public void TheFirstEscapeRoomsGateIsNotThereInARandomizerGame()
    {
        const string room = "res://game/rooms/tourian/tourian_escape1.tscn";
        using Glitches.GlitchPlay play = Begun(room, randomized: true);
        play.RestartThrough("ToMotherBrain", Facing.Left);
        play.Steps(30);
        Expect.Equal(0, play.Room.ShakeStrength);
        Expect.True(GoesOut(play, GameAction.Right), $"she goes back out, not held at {play.Samus.Position}");
        using Glitches.GlitchPlay plain = Begun(room, randomized: false);
        plain.RestartThrough("ToMotherBrain", Facing.Left);
        plain.Steps(30);
        Expect.True(plain.Room.ShakeStrength > 0, "without the randomizer it shakes as ever");
        Expect.False(GoesOut(plain, GameAction.Right), "without the randomizer the gate holds her");
    }

    /// <summary>
    /// Come in on foot at either end of the ball tunnel between Main Street and Mt. Everest, Samus stands in the open and
    /// goes back out (#5065); come into Kraid's room by its right door while he lives, she goes back out too (#5066).
    /// </summary>
    [Check]
    public void SamusComesInOnFootAndGoesBackOutWhereTheCartridgeHasHerNot()
    {
        foreach ((string room, string entry, bool right) in new[]
        {
            ("maridia/main_street", "ToMtEverestLower", true), ("maridia/mt_everest", "ToMainStreetLower", false), ("brinstar/kraid", "ToVariaSuit", true),
        })
        {
            using Glitches.GlitchPlay play = Begun(PoolMap.SceneOf(room), randomized: true);
            play.RestartThrough(entry, right ? Facing.Left : Facing.Right);
            play.Steps(5);
            Expect.False(play.Room.Terrain.IsSolidIn(play.Samus.BodyRect, Engine.Collision.SlopeTreatment.Ignore), $"{room}: she stands in the open, at {play.Samus.Position}");
            play.Steps(30);
            Expect.True(GoesOut(play, right ? GameAction.Right : GameAction.Left), $"{room}: she goes back out, not held at {play.Samus.Position}");
        }
    }

    /// <summary>
    /// In a randomizer game the way through the Tourian statues' room is open from the start, to one who comes up into it and
    /// to the logic (#5067).
    /// </summary>
    [Check]
    public void TheStatuesRoomIsOpenFromBelowInARandomizerGame()
    {
        const string room = "res://game/rooms/crateria/statues.tscn";
        foreach (bool open in new[] { true, false })
        {
            using Glitches.GlitchPlay play = Begun(room, randomized: true);
            if (open)
                play.Session.Progress.Record(StoryEvents.TourianUnlocked);
            // On the elevator she comes up by.
            play.Restart(PixelPosition.FromWhole(128, 408), Facing.Right);
            play.Steps(10);
            // The floor beneath the statue, which is what holds the way shut.
            var floor = new PixelRect(96, 192, 64, 96);
            Expect.Equal(open, !play.Room.Terrain.IsSolidIn(floor, Engine.Collision.SlopeTreatment.Ignore), $"open {open}: the floor beneath the statue is gone");
            Expect.True(play.Session.Camera.View.Overlaps(play.Samus.BodyRect), "she is in view");
        }

        Expect.True(LogicWorld.RaisedFromTheStart.Contains("f_TourianOpen"), "the logic has it open");
    }

    /// <summary>Come into Shaktool's room at his path's far end, Samus is in view and the path is not dug yet (#5064).</summary>
    [Check]
    public void ShaktoolsPathIsNotDugByComingInAtItsFarEnd()
    {
        using Glitches.GlitchPlay play = Begun("res://game/rooms/maridia/shaktool.tscn", randomized: true);
        play.RestartThrough("ToSpringball", Facing.Left);
        play.Steps(60);
        Expect.True(play.Session.Camera.View.Overlaps(play.Samus.BodyRect), $"she is in view: at {play.Samus.Position}, the view {play.Session.Camera.View}");
        Expect.False(play.Session.Progress.Has(StoryEvents.ShaktoolClearedPath), "nothing is dug");
    }

    /// <summary>
    /// As a randomizer game's escape begins every boss is beaten and every way open, as each room names it; the hyper beam
    /// carries what opens a super missile's, a power bomb's and a bomb's blocks; and in any other game neither is so (#5063).
    /// </summary>
    [Check]
    public void TheEscapeOfARandomizerGameCannotBeShutOff()
    {
        foreach (bool randomized in new[] { true, false })
        {
            using Glitches.GlitchPlay play = Begun("res://game/rooms/crateria/parlor.tscn", randomized);
            HashSet<string> before = [.. play.Session.Progress.Facts];
            play.Session.Progress.Record(StoryEvents.EscapeStarted);
            RandomizerEscape.Begin(play.Session);
            string[] so = [.. play.Session.Progress.Facts.Where(fact => !before.Contains(fact) && fact != StoryEvents.EscapeStarted)];
            Expect.Equal(randomized ? 15 : 0, so.Length);
            if (randomized)
                EachIsAskedAfter(so);
            DrainedState.GiveHyperBeam(play.Samus);
            play.Steps(5);
            play.Step(GameAction.Attack);
            Projectile shot = play.Room.Projectiles.First(shot => shot.Hit.Carries(new HitKind(HitKinds.Beam)));
            Expect.Equal(randomized, shot.Hit.Carries(new HitKind(HitKinds.EscapeBeam)));
        }

        foreach (string file in new[] { "shot_block_permanent_super_missile_block", "shot_block_permanent_power_bomb_block", "bomb_block_permanent_break1x1" })
            Expect.True(BlockType.Read(Engine.Content.ContentLibrary.ForProject(), $"blocks/{file}.json").BrokenBy.Contains(new HitKind(HitKinds.EscapeBeam)), file);
    }

    /// <summary>Each of <paramref name="facts"/> is one that some room of the game, or the game itself, knows by that name.</summary>
    private static void EachIsAskedAfter(string[] facts)
    {
        string root = Godot.ProjectSettings.GlobalizePath("res://game/rooms");
        string scenes = string.Concat(Directory.GetFiles(root, "*.tscn", SearchOption.AllDirectories).Select(File.ReadAllText));
        Expect.Equal("", string.Join(", ", facts.Where(fact => !StoryEvents.All.Contains(fact) && !scenes.Contains($"\"{fact}\"", StringComparison.Ordinal))));
    }

    private static Glitches.GlitchPlay Begun(string room, bool randomized)
    {
        var play = new Glitches.GlitchPlay(room, PixelPosition.FromWhole(128, 128), Facing.Right);
        if (randomized)
            play.Session.Progress.Record(StoryEvents.AllItemsSpawn);
        return play;
    }

    /// <summary>Whether Samus, running <paramref name="way"/>, shooting and jumping now and then, leaves the room.</summary>
    private static bool GoesOut(Glitches.GlitchPlay play, GameAction way)
    {
        Room room = play.Room;
        for (int update = 0; update < 300; update++)
        {
            play.Step(update % 20 == 0 ? [way, GameAction.Attack] : update % 100 > 60 ? [way, GameAction.Jump] : [way]);
            if (play.Session.Mode is not Engine.Core.PlayingMode playing || playing.Room != room)
                return true;
        }

        return false;
    }
}
