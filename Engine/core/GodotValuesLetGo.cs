using Godot;

namespace Engine.Core;

/// <summary>
/// Has Godot's values the program has let go of (arrays, dictionaries, names and paths, whose memory is Godot's) let go
/// of in Godot while Godot still stands. As Godot shuts down it lets go of every such value still held, but one already
/// dropped is left to the runtime's finalizer, which runs on a thread of its own whenever a collection has found it: after
/// Godot has gone, letting go of it reads freed memory and the program crashes on its way out (an array of a node's
/// children, read and dropped, did so at the end of capture runs). Kept until Godot shuts down, it is let go of there
/// with every object of Godot's still held, before the values are and while Godot still stands, and finishes every
/// value dropped by then first.
/// </summary>
internal sealed partial class GodotValuesLetGo : RefCounted
{
    /// <summary>The one kept, from the first game loop started, or from the editor's opening the project, until Godot shuts down.</summary>
    private static GodotValuesLetGo? _kept;

    /// <summary>Keeps it until Godot shuts down, if it is not kept already.</summary>
    internal static void KeepUntilShutdown() => _kept ??= new GodotValuesLetGo();

    /// <summary>
    /// Let go of as Godot shuts down: every value of Godot's dropped by now is found and finished, in Godot, before it
    /// goes on. A finalizer running this (<paramref name="disposing"/> false) finishes nothing.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        base.Dispose(disposing);
    }
}
