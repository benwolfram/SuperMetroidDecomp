using System.Globalization;
using Engine.Content;
using Engine.Ui;
using Godot;

namespace Engine.Core;

/// <summary>
/// The Windows build's run, worked around by the launcher that records the CPU (<see cref="DiagnosticHost"/>): it shows
/// on a screen of words what the launcher is doing (<see cref="StatusScreen"/>): before its play, that the recording is
/// starting, and it plays nothing until the launcher says it has begun; after it, the launcher's steps as it saves, cuts
/// down and packs what it recorded, with how far each has come. Once the launcher is done the folder to send is shown and
/// the program ends; a launcher that fails, or goes away first, is said on the screen, which stays until the window is
/// closed. A run started without the launcher, as from the editor, shows its summary once it is written, and ends.
/// </summary>
public sealed partial class FrameTimes
{
    /// <summary>The launcher of the run, none for a run of its own.</summary>
    private DiagnosticHost? _host;

    /// <summary>What a launcher's run shows before and after its play, over everything; none for a run of its own.</summary>
    private CanvasLayer? _status;
    private StatusScreen? _screen;

    partial void Begun()
    {
        if (!DiagnosticHost.IsAsked([.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()]))
            return;
        _host = new DiagnosticHost();
        _playing = false;
        Waits = true;
        _screen = new StatusScreen("Screen");
        _status = new CanvasLayer { Name = "DiagnosticStatus", Layer = 128 };
        _status.AddChild(_screen);
        AddChild(_status);
        _screen.Say(Words(DiagnosticWords.Starting));
    }

    partial void Heard()
    {
        if (_host is not null)
            Listen(_host);
    }

    /// <summary>Takes in turn everything the host has said, and does as it says.</summary>
    private void Listen(DiagnosticHost host)
    {
        StatusScreen screen = _screen ?? throw new InvalidOperationException("A host's run has no screen.");
        while (host.TryTake(out DiagnosticHost.Message message))
        {
            switch (message.Kind)
            {
                case DiagnosticHost.Kind.Begin:
                    Waits = false;
                    _playing = true;
                    (_gcPaused, _gcs) = (GC.GetTotalPauseDuration(), GC.CollectionCount(0));
                    _status!.Visible = false;
                    GD.Print("[diagnostic] the host has begun the run");
                    break;
                case DiagnosticHost.Kind.Step:
                    _status!.Visible = true;
                    screen.Say(message.Done is { } done
                        ? Words(message.Words, ("percent", ((int)Math.Round(done * 100)).ToString(CultureInfo.InvariantCulture)))
                        : Words(message.Words));
                    screen.Measure(message.Done);
                    break;
                case DiagnosticHost.Kind.Done:
                    screen.Measure(null);
                    screen.Say(Words(DiagnosticWords.Done));
                    GD.Print($"[diagnostic] the host is done: {message.Text}");
                    OS.ShellShowInFileManager(message.Text);
                    GetTree().Quit(0);
                    return;
                case DiagnosticHost.Kind.Failed:
                    screen.Measure(null);
                    screen.Say(Words(DiagnosticWords.Failed, ("reason", message.Text)));
                    GD.PrintErr($"[diagnostic] the host failed: {message.Text}");
                    break;
                default:
                    screen.Measure(null);
                    screen.Say(Words(DiagnosticWords.Lost));
                    GD.PrintErr("[diagnostic] the host went away before it was done");
                    return;
            }
        }
    }

    private partial void Finished(string folder)
    {
        if (_host is null)
        {
            ShowWritten(folder);
            GetTree().Quit(0);
            return;
        }

        _status!.Visible = true;
        _screen!.Say(Words(DiagnosticWords.Saving));
        DiagnosticHost.Played(folder);
    }

    private partial void Left(string folder)
    {
        if (_host is null)
            ShowWritten(folder);
    }

    /// <summary>Shows the summary in <paramref name="folder"/> to the player who watched it; a run where nothing is drawn has no one watching.</summary>
    private static void ShowWritten(string folder)
    {
        if (DisplayServer.GetName() != "headless")
            OS.ShellShowInFileManager(Path.Combine(folder, SummaryFile));
    }
}
