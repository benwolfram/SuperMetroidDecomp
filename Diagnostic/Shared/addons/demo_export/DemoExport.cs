using Engine.Core;
using Godot;

namespace Addons.DemoExport;

/// <summary>
/// The Windows diagnostic's export (#4907) carries of the game's things' scenes only those of the title's demos, which is
/// all a run plays: the folders of the enemies, bosses and objects the demos' rooms name (<see cref="DemoExportPlugin"/>).
/// Every room and every definition is carried, as the world's rooms are fitted together as a session begins, each door to
/// the room it leads to and each thing to its scene.
/// </summary>
[Tool]
public partial class DemoExport : EditorPlugin
{
    private DemoExportPlugin? _export;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        // The editor, which makes every import and export too, would crash now and then as it closes without this.
        GodotValuesLetGo.KeepUntilShutdown();
        _export = new DemoExportPlugin();
        AddExportPlugin(_export);
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (_export is not null)
            RemoveExportPlugin(_export);
        _export = null;
    }
}
