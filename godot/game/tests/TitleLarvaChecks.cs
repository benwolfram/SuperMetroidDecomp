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
    /// update, two pulses of 40 updates, four and three, a squirm of 62 after each cry, and round again.
    /// </summary>
    [Check]
    public void TheLarvaCriesBetweenItsPulses()
    {
        string saves = Path.Combine(Path.GetTempPath(), "title-larva-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(saves);
        GameDefinition definition = ProjectDefinition.Loaded;
        Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
        var loop = new GameLoop { Name = "TitleLarvaLoop" };
        loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(loop);
        loop.SetPhysicsProcess(false);
        GameSession session = loop.Session;

        // The title's start is an update by itself, before the larva's first.
        session.Step(new GameInput([], []));
        session.Sounds.TakeAccepted();
        var cries = new List<string>();
        for (int update = 1; update <= 640; update++)
        {
            session.Step(new GameInput([], []));
            cries.AddRange(session.Sounds.TakeAccepted().Where(sound => sound.Sound.Contains("baby_metroid", StringComparison.Ordinal))
                .Select(sound => $"{update} {sound.Sound}"));
        }

        TestRunner.Stage.RemoveChild(loop);
        loop.Free();
        Directory.Delete(saves, recursive: true);
        Expect.Equal(
            "81 room_baby_metroid_high_cry, 303 room_baby_metroid_hitched_cry, 485 room_baby_metroid_low_cry, 627 room_baby_metroid_high_cry",
            string.Join(", ", cries));
    }
}
