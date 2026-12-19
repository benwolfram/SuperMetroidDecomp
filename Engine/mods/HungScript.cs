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

    /// <summary>How large the notice's words are, and how far they stand from the window's sides and the notice's edges.</summary>
    private const int FontSize = 8, Margin = 8;

    /// <summary>The canvas the notice is drawn on and the one thing on it; none while none is shown.</summary>
    private static (Rid Canvas, Rid Item)? _notice;

    /// <summary>The words of the notice, from the game's own in the player's language; the session gives them as it lays the mods.</summary>
    public static string Words { get; set; } = "";

    /// <summary>What the mod laid from a folder is called, to the player; the session gives it with the words.</summary>
    public static Func<string, string> NameOf { get; set; } = static folder => folder;

    /// <summary>The code of the mod <paramref name="code"/> goes on, <paramref name="milliseconds"/> after it was called; or is over, where that is null.</summary>
    public static void Watch(LuauMod code, long? milliseconds) => Watch(code, milliseconds, waited: true);

    /// <summary>
    /// The code of the mod <paramref name="code"/>, run off the game's own thread as a job is (#5242), has gone on
    /// <paramref name="milliseconds"/>, or is over where that is null; asked on the game's own thread, whose turns go on.
    /// </summary>
    public static void WatchApart(LuauMod code, long? milliseconds) => Watch(code, milliseconds, waited: false);

    /// <summary>The notice and the player's presses, for code Godot's own turns wait on (<paramref name="waited"/>), whose picture is drawn here, or not.</summary>
    private static void Watch(LuauMod code, long? milliseconds, bool waited)
    {
        if (milliseconds is null)
        {
            if (_notice is { } shown)
            {
                RenderingServer.FreeRid(shown.Item);
                RenderingServer.FreeRid(shown.Canvas);
            }

            _notice = null;
            return;
        }

        if (milliseconds < Noticed || Godot.Engine.GetMainLoop() is not SceneTree tree)
            return;
        if (_notice is null)
            Show(tree, code);
        if (waited)
        {
            DisplayServer.ProcessEvents();
            RenderingServer.ForceDraw();
        }

        if (Godot.Input.IsKeyPressed(Key.Escape) || Godot.Input.IsMouseButtonPressed(MouseButton.Left)
            || Godot.Input.GetConnectedJoypads().Any(pad => Godot.Input.IsJoyButtonPressed(pad, JoyButton.Start)))
            code.Stop();
    }

    /// <summary>
    /// Draws the notice over the window's picture: by the rendering server itself, as a node added now is drawn only once
    /// Godot's own turn comes, which waits on the code.
    /// </summary>
    private static void Show(SceneTree tree, LuauMod code)
    {
        Rid canvas = RenderingServer.CanvasCreate(), item = RenderingServer.CanvasItemCreate();
        _notice = (canvas, item);
        RenderingServer.CanvasItemSetParent(item, canvas);
        RenderingServer.ViewportAttachCanvas(tree.Root.GetViewportRid(), canvas);
        RenderingServer.ViewportSetCanvasStacking(tree.Root.GetViewportRid(), canvas, 100, 0);
        Vector2 size = tree.Root.GetVisibleRect().Size;
        Font font = ThemeDB.FallbackFont;
        string words = $"{NameOf(code.Mod)}\n{Words}";
        float height = font.GetMultilineStringSize(words, HorizontalAlignment.Center, size.X - 2 * Margin, FontSize).Y, top = (size.Y - height) / 2;
        RenderingServer.CanvasItemAddRect(item, new Rect2(0, top - Margin, size.X, height + 2 * Margin), new Color(0, 0, 0, 0.85f));
        font.DrawMultilineString(item, new Vector2(Margin, top + font.GetAscent(FontSize)), words, HorizontalAlignment.Center, size.X - 2 * Margin, FontSize);
    }
}
