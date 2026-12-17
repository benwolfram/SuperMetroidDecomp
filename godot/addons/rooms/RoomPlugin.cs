using Engine.Core;
using Engine.Editor;
using Godot;

namespace Addons.Rooms;

/// <summary>
/// The editor's part in rooms (#4976): Godot opens a room's file as a scene and saves the scene as its file
/// (<see cref="RoomFormatLoader"/>, <see cref="RoomFormatSaver"/>), and the Project menu's Tools choose a mod to edit the
/// rooms of, or the game's own.
/// </summary>
[Tool]
public partial class RoomPlugin : EditorPlugin
{
    private const string ChooseMod = "Rooms: edit a mod's...", OwnRooms = "Rooms: edit the game's", OpenRoom = "Rooms: open by name...";

    private EditorFileDialog? _folder;
    private AcceptDialog? _name;
    private LineEdit? _path;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        // The editor, which makes every import and export too, would crash now and then as it closes without this.
        GodotValuesLetGo.KeepUntilShutdown();
        _folder = new EditorFileDialog { FileMode = FileDialog.FileModeEnum.OpenDir, Access = FileDialog.AccessEnum.Filesystem };
        _folder.DirSelected += Edit;
        _path = new LineEdit { PlaceholderText = "rooms/crateria/landing_site.room", CustomMinimumSize = new Vector2(480, 0) };
        _name = new AcceptDialog { Title = "Open a room" };
        _name.AddChild(_path);
        _name.RegisterTextEnter(_path);
        _name.Confirmed += () => Open(_path.Text);
        EditorInterface.Singleton.GetBaseControl().AddChild(_folder);
        EditorInterface.Singleton.GetBaseControl().AddChild(_name);

        AddToolMenuItem(ChooseMod, Callable.From(() => _folder.PopupFileDialog()));
        AddToolMenuItem(OwnRooms, Callable.From(() => Edit("")));
        AddToolMenuItem(OpenRoom, Callable.From(() => _name.PopupCentered()));
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        RemoveToolMenuItem(ChooseMod);
        RemoveToolMenuItem(OwnRooms);
        RemoveToolMenuItem(OpenRoom);
        _folder?.QueueFree();
        _name?.QueueFree();
    }

    /// <summary>Edits the rooms as the mod in <paramref name="folder"/> has them, or the game's own for none. The rooms open are opened again so.</summary>
    private static void Edit(string folder)
    {
        RoomEditing.UseMod(folder.Length == 0 ? null : folder);
        foreach (string scene in EditorInterface.Singleton.GetOpenScenes())
        {
            if (RoomEditing.PathOf(scene) is not null)
                EditorInterface.Singleton.ReloadSceneFromPath(scene);
        }
    }

    private static void Open(string path) => EditorInterface.Singleton.OpenSceneFromPath(RoomEditing.SceneOf(path.Trim()));
}
