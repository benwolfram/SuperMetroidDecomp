using Engine.World;
using Godot;

namespace Engine.Mods;

/// <summary>
/// A sequence of a room that is a mod's code (#4979), which the room's file places as <c>scripted_sequence</c>: it starts
/// as any sequence does, and is played by the code it names.
/// </summary>
[ModStandIn]
[Tool]
public sealed partial class ScriptedSequence : RoomSequence
{
    /// <summary>The file of code that plays it, by its path in the mod.</summary>
    [Export]
    public string CodeFile { get; set; } = "";

    private ModPart? _code;

    private ModPart Code => _code ??= new ModPart(Room.Content, CodeFile, this);

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }
}
