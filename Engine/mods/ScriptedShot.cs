using Engine.Actors;

namespace Engine.Mods;

/// <summary>
/// A shot whose behaviour is a mod's code, the file <paramref name="file"/> (#4979): what a shot is, what it meets and how it
/// looks are its data's, as any shot's are, and each thing a particular one adds is asked of the code.
/// </summary>
[ModStandIn]
public sealed partial class ScriptedShot(string file) : Projectile
{
    private ModPart? _code;

    private ModPart Code => _code ??= new ModPart(Room.Content, file, this);

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }
}
