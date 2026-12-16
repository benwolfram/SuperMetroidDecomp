using Godot;
using Rebirth.Scripting;

namespace Engine.Mods;

/// <summary>
/// What the player does about a mod's code that goes on without end (#4973). Nothing stops code but the player: while a
/// call of it goes on, Godot's own turns wait on it, so the code is watched from within (<see cref="LuauMod"/> calls here
/// now and then as it runs). Once it has gone on long enough to be noticed, a notice over the picture names the mod and
/// says what stops it, and the player's presses are taken in from here: Escape, a controller's Start, or a touch held on
/// the screen. Stopped, it fails where it was, and play stops on the screen of a mod's failure, which names the line.
/// </summary>
internal static class HungScript
{
    /// <summary>How long a call goes on before the notice is shown, in milliseconds. It only says when to tell the player: the call goes on as long as it will.</summary>
    private const long Noticed = 1000;

    private static CanvasLayer? _notice;

    /// <summary>The words of the notice, from the game's own in the player's language; the session gives them as it lays the mods.</summary>
    public static string Words { get; set; } = "";

    /// <summary>The code of the mod <paramref name="code"/> goes on, <paramref name="milliseconds"/> after it was called; or is over, where that is null.</summary>
    public static void Watch(LuauMod code, long? milliseconds)
    {
        if (milliseconds is null)
        {
            _notice?.QueueFree();
            _notice = null;
            return;
        }

        if (milliseconds < Noticed || Godot.Engine.GetMainLoop() is not SceneTree tree)
            return;
        if (_notice is null)
            Show(tree, code);
        DisplayServer.ProcessEvents();
        RenderingServer.ForceDraw();
        if (Godot.Input.IsKeyPressed(Key.Escape) || Godot.Input.IsMouseButtonPressed(MouseButton.Left)
            || Godot.Input.GetConnectedJoypads().Any(pad => Godot.Input.IsJoyButtonPressed(pad, JoyButton.Start)))
            code.Stop();
    }

    private static void Show(SceneTree tree, LuauMod code)
    {
        _notice = new CanvasLayer { Name = "HungScript", Layer = 100 };
        var ground = new ColorRect { Color = new Color(0, 0, 0, 0.8f), AnchorRight = 1, AnchorTop = 0.35f, AnchorBottom = 0.65f };
        _notice.AddChild(ground);
        var words = new Label
        {
            Text = $"{Path.GetFileName(Path.GetDirectoryName(code.Mod))}\n{Words}", AnchorRight = 1, AnchorTop = 0.35f, AnchorBottom = 0.65f, AutowrapMode = TextServer.AutowrapMode.WordSmart,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
        };
        words.AddThemeFontSizeOverride("font_size", 8);
        _notice.AddChild(words);
        tree.Root.AddChild(_notice);
    }
}
