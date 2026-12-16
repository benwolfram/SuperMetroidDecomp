using Engine.Content;
using Engine.World;
using Engine.World.Objects;

namespace Engine.Mods;

/// <summary>
/// A thing in a room whose behaviour is a mod's code (#4979): it moves and shows its timelines as any creature of a room
/// does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as
/// anything that can be told is.
/// </summary>
[ModKind("scripted_object")]
[ModStandIn]
public sealed partial class ScriptedObject : Creature, ITriggerTarget
{
    private ModPart? _code;

    private ModPart Code => _code ??= new ModPart(Room.Content, Values.Code, this);

    /// <inheritdoc/>
    public override ScriptedObjectValues Values => (ScriptedObjectValues)base.Values;

    /// <inheritdoc/>
    protected override ScriptedObjectValues NewValues() => new();

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        EntityNode.AddColliders(this, Values.Colliders);
        base.ReadValues(content);
    }

    /// <summary>The number its data file gives under <paramref name="name"/> in its <c>numbers</c>.</summary>
    /// <param name="name">The number's name among the definition's <c>numbers</c>.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentException">It gives none.</exception>
    [ForMods]
    private double Number(string name) => ModData.Number(Values.Numbers, name, DataFile);

    /// <summary>It is told <paramref name="what"/> by a trigger of the room, a rule, or other code.</summary>
    /// <param name="what">The word it is told.</param>
    [AsksMods("on_told")]
    private partial void Told(string what);

    /// <inheritdoc/>
    public void Triggered(string what) => Told(what);

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        _code?.LetGo();
        _code = null;
    }
}
