using Engine.Actors;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>Checks of what goes as a game ends (#4821).</summary>
public sealed class GameSessionEndChecks
{
    /// <summary>
    /// A player in no room, as after the ending takes them out of the last one, is freed with the game loop. Left alive,
    /// their 3D scenes outlived the meshes they draw, and Godot's engine freed memory twice as the program quit.
    /// </summary>
    [Check]
    public void APlayerInNoRoomGoesWithTheLoop()
    {
        string saves = Path.Combine(Path.GetTempPath(), "session-end-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(saves);
        GameDefinition definition = ProjectDefinition.Loaded;
        Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
        var loop = new GameLoop { Name = "SessionEndLoop" };
        loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(loop);
        loop.SetPhysicsProcess(false);
        Player player;
        try
        {
            player = loop.Session.Player;
            Expect.True(player.GetParent() is null, "the player is in no room before the loop goes");
        }
        finally
        {
            TestRunner.Stage.RemoveChild(loop);
            loop.Free();
            Directory.Delete(saves, recursive: true);
        }

        Expect.False(GodotObject.IsInstanceValid(player));
    }
}
