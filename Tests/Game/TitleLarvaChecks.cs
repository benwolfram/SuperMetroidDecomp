using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;

namespace Game.Tests;

/// <summary>Checks of the larva in its tube on the title's backdrop (#5118).</summary>
public sealed class TitleLarvaChecks
{
    /// <summary>
    /// The larva cries as the cartridge's does, its three cries in turn, each after its pulses: from the opening's first
    /// update, two pulses of 40 updates, four and three, a squirm of 62 after each cry, and round again. With the lighting
    /// off, where the opening is the cartridge's.
    /// </summary>
    [Check]
    public void TheLarvaCriesBetweenItsPulses() => OnTitle(lights: false, session =>
        Expect.Equal(
            "81 room_baby_metroid_high_cry, 303 room_baby_metroid_hitched_cry, 485 room_baby_metroid_low_cry, 627 room_baby_metroid_high_cry",
            string.Join(", ", Cries(session, 640))));

    /// <summary>
    /// Through the title's own opening and lit entrance the larva only pulses, and at rest it cries as the cartridge's does
    /// (#5140).
    /// </summary>
    [Check]
    public void TheLarvaCriesOnceTheLitTitleIsUp() => OnTitle(lights: true, session =>
    {
        Expect.Equal("", string.Join(", ", Cries(session, 300)), "through the opening");
        session.Step(new GameInput([GameAction.Confirm], [GameAction.Confirm]));
        var entering = new List<string>();
        for (int update = 0; session.Mode is not Menus.TitleMode { IsAtRest: true }; update++)
        {
            Expect.True(update < 2000, "the title comes to its rest");
            entering.AddRange(Cries(session, 1));
        }

        Expect.Equal("", string.Join(", ", entering), "through the entrance");
        Expect.Equal(
            "room_baby_metroid_high_cry room_baby_metroid_hitched_cry room_baby_metroid_low_cry",
            string.Join(" ", Cries(session, 620).Select(cry => cry.Split(' ')[1]).Take(3)), "at rest");
    });

    /// <summary>The larva's cries asked for over the next <paramref name="updates"/> updates with nothing pressed, each with the update it was asked for on.</summary>
    private static List<string> Cries(GameSession session, int updates)
    {
        var cries = new List<string>();
        for (int update = 1; update <= updates; update++)
        {
            session.Step(new GameInput([], []));
            cries.AddRange(session.Sounds.TakeAccepted().Where(sound => sound.Sound.Contains("baby_metroid", StringComparison.Ordinal))
                .Select(sound => $"{update} {sound.Sound}"));
        }

        return cries;
    }

    private static void OnTitle(bool lights, Action<GameSession> check)
    {
        string saves = Path.Combine(Path.GetTempPath(), "title-larva-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(saves);
        GameDefinition definition = ProjectDefinition.Loaded;
        Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
        options.ConfigurationOf(Game.Settings.SettingNames.Now).Update<Game.Settings.DisplaySettings>(display => display with { Lights = lights });
        var loop = new GameLoop { Name = "TitleLarvaLoop" };
        loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(loop);
        loop.SetPhysicsProcess(false);
        // The title's start is an update by itself, before the larva's first.
        loop.Session.Step(new GameInput([], []));
        loop.Session.Sounds.TakeAccepted();
        check(loop.Session);
        TestRunner.Stage.RemoveChild(loop);
        loop.Free();
        Directory.Delete(saves, recursive: true);
    }
}
