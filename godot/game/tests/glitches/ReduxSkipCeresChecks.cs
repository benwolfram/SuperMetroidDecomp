using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Skip Ceres (#4806) as an option of the project's mod <c>redux</c>, SKIP CERES: a new game has
/// no opening and no Ceres, but is saved in the gunship on Zebes at once and shown on its map, nothing of it but the
/// new game's data.
/// </summary>
public sealed class ReduxSkipCeresChecks
{
    /// <summary>The most updates any one step of a check may take before it is taken to have failed.</summary>
    private const int Most = 1200;

    /// <summary>
    /// With Skip Ceres on, HARD chosen on the page of difficulties leads to a new game saved in the gunship before
    /// anything is played, as Redux's START GAME (<c>$82:EEB7</c>) sets Crateria's first load station and saves by the
    /// cartridge's debug path, and on to the map of where it was saved; the game remembers its difficulty and being
    /// saved there. Confirmed on the map, it is taken up from the slot as any game saved in the gunship is: Samus
    /// appears on the ship, where its load station puts her (1152,1088), and stands there. Without it, the choice leads
    /// to the opening, which leads to Ceres, and nothing is saved.
    /// </summary>
    [Check]
    public void ANewGameBeginsSavedInTheGunshipWithSkipCeresOn()
    {
        using (GlitchPlay off = Play(new ProjectMod("redux", "physics")))
        {
            GameMode begun = ChooseHard(off);
            Expect.True(begun is Cinematics.Intro,
                $"with Skip Ceres off a new game opens on the opening, not {begun.GetType().Name}");
            Expect.False(off.Session.Saves.Has(off.Session.Slot),
                "with Skip Ceres off nothing is saved before the opening");
        }

        using GlitchPlay on = Play(new ProjectMod("redux", "skip_ceres"));
        GameSession session = on.Session;
        GameMode next = ChooseHard(on);
        Expect.True(next is Menus.SaveMapMode,
            $"with Skip Ceres on the new game shows the map of where it was saved, not {next.GetType().Name}");

        Expect.True(session.Saves.Has(session.Slot), "the new game is saved as it is begun");
        SaveData save = session.Saves.Read(session.Slot);
        Expect.Equal(Data.Gunship.Room, save.Room, "the room it is saved in");
        Expect.Equal(Data.Gunship.EntryPoint, save.EntryPoint, "where in the room it is saved");
        Expect.True(save.Facts.Contains(SaveData.SavedAtFact(Data.Gunship.EntryPoint)),
            "it remembers being saved in the gunship");
        Expect.True(HardModeRules.IsOn(save), "it is on the difficulty it was begun on");
        Expect.False(save.Facts.Contains(Data.StoryEvents.AllItemsSpawn),
            "its items lie as in a game begun with the opening");

        // Confirm opens the window onto the area's map, and confirm there takes the game up. The map reads its buttons
        // only every few updates: Confirm is held for eight and let go for eight.
        bool appeared = false;
        for (int update = 1; update <= Most && !(session.Mode is PlayingMode && Arrived(on, ref appeared)); update++)
            on.Step(session.Mode is Menus.SaveMapMode && update / 8 % 2 == 1 ? [GameAction.Confirm] : []);
        Expect.True(session.Mode is PlayingMode,
            $"the game is taken up from the map, not {session.Mode.GetType().Name}");
        Expect.True(appeared, "she appears as the game is taken up");
        Expect.Equal(Data.Gunship.Room, on.Room.SceneFilePath, "the room the game is taken up in");
        on.Steps(30);
        Expect.Equal("1152,1088", $"{on.Samus.Position.X.Whole},{on.Samus.Position.Y.Whole}", "where she stands");
        Expect.True(on.Samus.IsOnGround, "she stands on the ship");
    }

    /// <summary>Whether Samus has appeared and finished appearing, <paramref name="appeared"/> noting that she has been
    /// seen appearing.</summary>
    private static bool Arrived(GlitchPlay play, ref bool appeared)
    {
        if (play.Samus.State is AppearingState)
            appeared = true;
        return appeared && play.Samus.State is not AppearingState;
    }

    /// <summary>
    /// Lets the page of difficulties fade in, moves down onto HARD and confirms it, then plays on until the page has
    /// faded out and what it led to has loaded; gives the mode the game is then in.
    /// </summary>
    private static GameMode ChooseHard(GlitchPlay play)
    {
        GameSession session = play.Session;
        Expect.True(session.Mode is Menus.DifficultyMode,
            $"play begins on the difficulties, not {session.Mode.GetType().Name}");
        play.Steps(60);
        play.Step(GameAction.MenuDown);
        play.Steps(2);
        play.Step(GameAction.Confirm);
        for (int update = 1; update <= Most; update++)
        {
            if (session.Mode is not (Menus.DifficultyMode or Menus.GameLoad))
                return session.Mode;
            play.Step();
        }

        throw new CheckFailedException($"The difficulty chosen led nowhere within {Most} updates.");
    }

    /// <summary>The game begun on the page of difficulties with <paramref name="mod"/> laid, out of TAS SYNC, where a
    /// mod is set aside.</summary>
    private static GlitchPlay Play(ProjectMod mod) =>
        new("res://game/rooms/crateria/landing_site.tscn", PixelPosition.FromWhole(1152, 900), Facing.Right,
            projectMods: [mod], tasSync: false, first: static () => new Menus.DifficultyMode());
}
