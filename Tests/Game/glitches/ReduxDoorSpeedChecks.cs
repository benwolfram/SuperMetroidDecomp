using Game.Settings;
using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Door Speed: the passage through a door at Redux's pace, the scroll eight pixels an
/// update where the cartridge's moves four, and the fades out and in in six parts where the cartridge's take twelve,
/// with Samus carried through the doorway twice as far an update; nothing of it but the passage's data.
/// </summary>
public sealed class ReduxDoorSpeedChecks
{
    private const string MainHall = "rooms/norfair/main_hall.room";

    private const string AcidStatue = "rooms/norfair/acid_statue.room";

    /// <summary>
    /// Through Main Hall's door left into Acid Statue, Door Speed takes the scroll in 29 updates of eight pixels after
    /// the update that loads the room, where the cartridge's takes 61 of four, and each fade in seven steps, where the
    /// cartridge's takes thirteen: 44 updates fewer in all. She is carried 1.5625 pixels an update where the
    /// cartridge carries her 0.78125, the same 50 pixels in all, from a place within her screen taken after the scroll's
    /// first step, eight pixels long: so she ends four pixels farther left than without it, and the doorway's half block
    /// takes her to 456, where without it she comes to 464. Carried at the cartridge's step she would come no farther
    /// than 480.
    /// </summary>
    [Check]
    public void DoorSpeedScrollsAndFadesAtReduxsPace()
    {
        Passage cartridge = Through([new ProjectMod("redux")], fast: false);
        Passage redux = Through([new ProjectMod("redux", "door_speed")], fast: false);
        Expect.Equal("4x61", cartridge.Moves, "the cartridge's scroll");
        Expect.Equal("8x29", redux.Moves, "Redux's scroll");
        Expect.Equal("13/13/13", cartridge.Fades, "the cartridge's fades: their steps, out and in");
        Expect.Equal("7/7/7", redux.Fades, "Redux's fades: their steps, out and in");
        Expect.Equal(cartridge.Updates - 44, redux.Updates, "the passage's updates");
        Expect.Equal(464, cartridge.At.X.Whole, "where she comes out without Door Speed");
        Expect.Equal(new PixelPosition(cartridge.At.X.WithWhole(456), cartridge.At.Y), redux.At, "where she comes out");
    }

    /// <summary>
    /// VARIA's fast doors (#3025) double the cartridge's scroll alone: over Door Speed, whose eight pixels are their
    /// doubled four, the passage is Door Speed's, not a scroll of sixteen.
    /// </summary>
    [Check]
    public void FastDoorsDoNotDoubleDoorSpeedsScroll()
    {
        Passage varia = Through([new ProjectMod("redux")], fast: true);
        Passage redux = Through([new ProjectMod("redux", "door_speed")], fast: false);
        Passage both = Through([new ProjectMod("redux", "door_speed")], fast: true);
        Expect.Equal("8x30,4x1", varia.Moves, "VARIA's scroll over the cartridge's");
        Expect.Equal("13/13/13", varia.Fades, "VARIA's fades");
        Expect.Equal(redux.Moves, both.Moves, "the scroll with both");
        Expect.Equal(redux.Fades, both.Fades, "the fades with both");
        Expect.Equal(redux.At, both.At, "where she comes out with both");
    }

    /// <summary>
    /// What a passage from Main Hall into Acid Statue is, with <paramref name="mods"/> laid and VARIA's fast doors
    /// <paramref name="fast"/>: how far the view moves on each update of the scroll after the update that loads the
    /// room, counted by the move; the fade's steps and the updates its cover rises and falls; the updates it takes in
    /// all; and where she is as play takes her again.
    /// </summary>
    private static Passage Through(IReadOnlyList<ProjectMod> mods, bool fast)
    {
        using var play = new GlitchPlay(MainHall, PixelPosition.FromWhole(8, 648), Facing.Right, (0, 512), mods);
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        play.Session.Configuration.Update<PlaySettings>(group => group with { FastDoors = fast });
        play.Samus.ChangeState(new RunningState());
        GameAction[] held = [GameAction.Left, GameAction.Right];
        play.Step(held);
        DoorTransitionMode door = play.Session.Mode as DoorTransitionMode
            ?? throw new CheckFailedException("She did not enter Main Hall's door.");
        var moves = new List<int>();
        int updates = 1, steps = 0, rises = 0, falls = 0, covered = 0, left = play.Session.Camera.Left;
        bool loaded = false;
        while (play.Session.Mode is not PlayingMode)
        {
            if (++updates > 500)
                throw new CheckFailedException("The passage did not end in 500 updates.");
            play.Step(held);
            if (play.Session.Mode is not DoorTransitionMode)
                continue;
            if (door.GetNodeOrNull<ScreenFade>("Fade") is { } fade)
            {
                steps = fade.Steps;
                rises += fade.Covered > covered ? 1 : 0;
                falls += fade.Covered < covered ? 1 : 0;
                covered = fade.Covered;
            }

            int now = play.Session.Camera.Left;
            if (loaded && now != left)
                moves.Add(Math.Abs(now - left));
            loaded |= (door.Keeps as PlayingMode)?.Room.SceneFilePath == AcidStatue;
            left = now;
        }

        Expect.Equal(AcidStatue, play.Room.SceneFilePath);
        string counted = string.Join(",", moves.GroupBy(move => move).Select(group => $"{group.Key}x{group.Count()}"));
        return new Passage(counted, $"{steps}/{rises}/{falls}", updates, play.Samus.Position);
    }

    /// <summary>What a passage through a door is, as <see cref="Through"/> measures it.</summary>
    private sealed record Passage(string Moves, string Fades, int Updates, PixelPosition At);
}
