using Godot;

namespace Engine.Core;

/// <summary>
/// Shows a chooser of a file or a folder (#5228): the system's own, and wherever the system refuses to show it, whatever
/// the error, Godot's own (<see cref="FileDialog"/>) in its place, in Godot's look and Godot's words. A system that says
/// it has a chooser can still fail to show one, as a Linux desktop without the desktop portal's FileChooser does, so the
/// refusal itself is what is asked, not whether the system says it has one. Godot's chooser is moved through with
/// Godot's own actions (<c>ui_</c>), which the project leaves as Godot has them; while it is up the game reads no input
/// (<see cref="Input.DeviceInputSource"/>), so that nothing under it acts on the same presses.
/// </summary>
public static class FileChooser
{
    /// <summary>How many of Godot's own choosers are up.</summary>
    private static int _godotsUp;

    /// <summary>Whether one of Godot's own choosers is up: while it is the game reads no input.</summary>
    public static bool GodotsIsUp => _godotsUp > 0;

    /// <summary>
    /// Shows a chooser titled <paramref name="title"/>, beginning in <paramref name="folder"/>, or where the chooser begins
    /// where it is empty, for a file of <paramref name="filters"/> or a folder, as <paramref name="mode"/> says; its answer
    /// is given to <paramref name="chosen"/>: whether something was chosen, and what.
    /// </summary>
    /// <param name="over">A node of the game's: Godot's chooser, where it is shown, is shown in its window.</param>
    /// <param name="title">The chooser's title.</param>
    /// <param name="folder">The folder it begins in; empty for wherever the chooser begins.</param>
    /// <param name="mode">A file to open or a folder: nothing of the game asks for any other.</param>
    /// <param name="filters">The files it offers, as Godot writes filters.</param>
    /// <param name="chosen">What is done with the answer.</param>
    public static void Show(Node over, string title, string folder, DisplayServer.FileDialogMode mode, string[] filters, Action<bool, string[]> chosen)
    {
        ArgumentNullException.ThrowIfNull(over);
        ArgumentNullException.ThrowIfNull(filters);
        ArgumentNullException.ThrowIfNull(chosen);
        FileDialog.FileModeEnum asked = mode switch
        {
            DisplayServer.FileDialogMode.OpenFile => FileDialog.FileModeEnum.OpenFile,
            DisplayServer.FileDialogMode.OpenDir => FileDialog.FileModeEnum.OpenDir,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "A chooser opens a file or a folder."),
        };

        Error shown = DisplayServer.FileDialogShow(title, folder, "", false, mode, filters,
            Callable.From<bool, string[], int>((chose, paths, _) => chosen(chose, paths)));
        if (shown == Error.Ok)
            return;

        GD.Print($"The system's chooser could not be shown ({shown}): Godot's own is shown in its place.");
        var dialog = new FileDialog
        {
            Name = "GodotsChooser",
            Title = title,
            Access = FileDialog.AccessEnum.Filesystem,
            FileMode = asked,
            Filters = filters,
            UseNativeDialog = false,
        };
        if (folder.Length > 0)
            dialog.CurrentDir = folder;

        bool answered = false;
        void Answer(bool chose, string[] paths)
        {
            if (answered)
                return;
            answered = true;
            _godotsUp--;
            dialog.QueueFree();
            chosen(chose, paths);
        }

        dialog.FileSelected += path => Answer(true, [path]);
        dialog.DirSelected += path => Answer(true, [path]);
        dialog.Canceled += () => Answer(false, []);
        _godotsUp++;
        over.GetTree().Root.AddChild(dialog);
        dialog.PopupCenteredRatio();
    }
}
