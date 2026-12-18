using System.Globalization;
using Engine.Audio;
using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// Screenshots of a recorded movie played through the game, at frames of the recorder's video of it: the scene
/// <c>movie_shots.tscn</c>, which shows a reported look again at the very update it was seen on, before a change and
/// after it. The movie is played as the recorder plays it (<see cref="MoviePlayback"/>), one update of the game for
/// each frame of the video, so the video's frame F is the game's update F + 1; it is played undrawn, many updates a
/// frame, up to a little before each frame asked for, drawn one update a frame from there so what is drawn has
/// settled, and the frame is saved as it is drawn.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: the trace's folder, <c>--out &lt;folder&gt;</c>, <c>--frames F,F,...</c> (the
/// video's frames), and optionally <c>--name &lt;prefix&gt;</c> for the files, each <c>&lt;prefix&gt;f&lt;F&gt;.png</c>.
/// Run at 1920 by 1080 with Godot's <c>--audio-driver Dummy</c>, through <c>Agents/Tools/on-hidden-desktop.cs</c>. Each shot
/// carries the recorder's line over the picture, so it reads as the video's frame does. It ends with 0 once every
/// frame is saved, and 1 on an error, which it prints in full.
/// </remarks>
public partial class MovieShots : Node
{
    /// <summary>How many updates are played in one undrawn frame.</summary>
    private const int UpdatesPerUndrawnFrame = 200;

    /// <summary>How many updates before a shot are drawn one a frame, so what is drawn has settled as in the video.</summary>
    private const int DrawnBefore = 30;

    private MoviePlayback? _movie;
    private IEnumerator<MovieStep>? _steps;
    private MovieUpdate? _update;
    private readonly Queue<int> _frames = new();
    private string _out = "", _name = "";
    private int _played;
    private int? _shotDue;
    private Label? _overlay;
    private bool _done;

    /// <inheritdoc/>
    public override void _Ready()
    {
        try
        {
            string[] arguments = OS.GetCmdlineUserArgs();
            if (arguments.Length == 0)
                throw new ArgumentException("Give the folder of the movie's trace.");
            for (int index = 1; index < arguments.Length; index++)
            {
                string value = index + 1 < arguments.Length ? arguments[index + 1] : throw new ArgumentException($"\"{arguments[index]}\" needs a value.");
                switch (arguments[index++])
                {
                    case "--out": _out = value; break;
                    case "--name": _name = value; break;
                    case "--frames":
                        foreach (int frame in value.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(part => int.Parse(part, CultureInfo.InvariantCulture)).Order())
                            _frames.Enqueue(frame);
                        break;
                    default: throw new ArgumentException($"The argument \"{arguments[index - 1]}\" is not known.");
                }
            }

            if (_out.Length == 0)
                throw new ArgumentException("Give --out <folder>.");
            if (_frames.Count == 0)
                throw new ArgumentException("Give --frames F,F,...");
            Directory.CreateDirectory(_out);

            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
            DisplayServer.WindowSetSize(new Vector2I(1920, 1080));
            Godot.Engine.MaxFps = 0;
            ProcessPriority = int.MinValue;
            _overlay = AddOverlay();
            _movie = new MoviePlayback(this, arguments[0], MovieFolders.OfProject(), session => new AudioDirector(session), loop => loop.FitToWindow(), new Game.Tools.RecordedLook(Lights: true, Effects3D: true));
            _steps = _movie.Play().GetEnumerator();
            RenderingServer.RenderLoopEnabled = false;
            RenderingServer.FramePostDraw += Drawn;
            GD.Print($"[shots] {_movie.Trace.Name}: frames {string.Join(",", _frames)}");
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_movie is null || _steps is null || _done || _shotDue is not null)
            return;
        try
        {
            // The game's update that frame F of the video shows.
            int target = _frames.Peek() + 1;
            if (_played < target - DrawnBefore)
            {
                RenderingServer.RenderLoopEnabled = false;
                for (int count = 0; count < UpdatesPerUndrawnFrame && _played < target - DrawnBefore; count++)
                    Step();
                return;
            }

            RenderingServer.RenderLoopEnabled = true;
            Step();
            if (_overlay is not null)
                _overlay.Text = $"frame {_played - 1}  update {_movie.Session.UpdateNumber}  movie update {_update?.Number}  {Where(_movie.Session)}";
            if (_played == target)
                _shotDue = _frames.Peek();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Saves the frame just drawn where it is the one asked for; after the last, ends the program.</summary>
    private void Drawn()
    {
        if (_shotDue is not { } frame || _movie is null)
            return;
        try
        {
            Image image = GetViewport().GetTexture().GetImage();
            string path = Path.Combine(_out, $"{_name}f{frame}.png");
            image.SavePng(path);
            GD.Print($"[shot] {path} {image.GetWidth()}x{image.GetHeight()}");
            _frames.Dequeue();
            _shotDue = null;
            if (_frames.Count > 0)
                return;
            _done = true;
            RenderingServer.FramePostDraw -= Drawn;
            _steps!.Dispose();
            _movie.Dispose();
            _movie = null;
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Plays one update of the game; a movie that ends before the last frame asked for is an error.</summary>
    private void Step()
    {
        if (!_steps!.MoveNext())
            throw new InvalidOperationException($"The movie ended after {_played} updates, before frame {_frames.Peek()}.");
        _update = _steps.Current.Update;
        _played++;
    }

    /// <summary>The recorder's line over the picture, at its top left, light on a dark edge.</summary>
    private Label AddOverlay()
    {
        var layer = new CanvasLayer { Name = "Overlay", Layer = 128 };
        var label = new Label
        {
            Position = new Vector2(2, 1),
            LabelSettings = new LabelSettings { FontSize = 8, FontColor = Colors.White, OutlineSize = 2, OutlineColor = Colors.Black },
        };
        layer.AddChild(label);
        AddChild(layer);
        return label;
    }

    /// <summary>Where the game is: the room in play, or the mode in control where there is none.</summary>
    private static string Where(Engine.Core.GameSession session) => session.RoomInPlay is { } room
        ? "room " + (room.SceneFilePath.Length > 0 ? Path.GetFileNameWithoutExtension(room.SceneFilePath) : room.Name.ToString())
        : "mode " + session.Mode.GetType().Name;

    /// <summary>The process boundary: the error is printed in full and it ends with a failing exit code.</summary>
    private void Fail(Exception exception)
    {
        GD.PrintErr(exception.ToString());
        RenderingServer.FramePostDraw -= Drawn;
        _done = true;
        GetTree().Quit(1);
    }
}
