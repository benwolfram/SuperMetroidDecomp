using System.IO;
using Godot;

namespace Game.Menus;

/// <summary>
/// TEST BRANCH ONLY (t3/update-desktop-test): started with <c>-- --update-now</c>, the game asks its feed for a newer
/// release, downloads it and takes RESTART TO UPDATE, as a player would, with no window and no assets; each step is
/// written to update-now.log beside the game. The game started again is given the same arguments, finds itself up to
/// date, and ends. Without the switch, nothing.
/// </summary>
public partial class UpdateNowTest : Node
{
    private string _log = "";

    public override async void _Ready()
    {
        if (System.Array.IndexOf(OS.GetCmdlineUserArgs(), "--update-now") < 0)
            return;
        _log = Path.Combine(OS.GetExecutablePath().GetBaseDir(), "update-now.log");
        Say($"start version={ProjectSettings.GetSetting(ReleaseCheck.VersionSetting, "")} exe={OS.GetExecutablePath()} pid={OS.GetProcessId()}");
        try
        {
            var check = new ReleaseCheck();
            while (check.State == ReleaseCheck.CheckState.Checking)
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Say($"state={check.State} newer={check.NewerVersion} notes={check.NewerNotes.Count}");
            if (check.State != ReleaseCheck.CheckState.Found)
            {
                End(check.State == ReleaseCheck.CheckState.UpToDate ? 0 : 1);
                return;
            }

            check.Take();
            while (!check.Ready && !check.Failed)
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            if (check.Failed)
            {
                Say("download failed");
                End(2);
                return;
            }

            Say("downloaded; restarting to update");
            check.Take();
            while (true)
            {
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                if (check.InstallFailed)
                {
                    Say("install failed");
                    End(3);
                    return;
                }
            }
        }
        catch (System.Exception exception)
        {
            Say($"error {exception}");
            End(4);
        }
    }

    private void Say(string line)
    {
        GD.Print($"[update-now] {line}");
        File.AppendAllText(_log, $"{System.DateTime.UtcNow:HH:mm:ss.fff} {line}\n");
    }

    private void End(int code)
    {
        Say($"end {code}");
        GetTree().Quit(code);
    }
}
