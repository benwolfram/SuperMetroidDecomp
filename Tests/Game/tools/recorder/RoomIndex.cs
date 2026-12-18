using System.Text.Json;
using Engine.Core;

namespace Game.Tools;

/// <summary>
/// The recording's index of where the game was (#4110): each stretch of the video's frames spent in one room, in order,
/// with the frames and the seconds of the video it covers, so that whoever looks into the recording can find a room's
/// part of it and cut it out. Where no room is in play (the title, the menus, the ending), the stretch names the mode in
/// control instead. Written as JSON beside the video once the recording ends.
/// </summary>
public sealed class RoomIndex
{
    private readonly List<Stretch> _stretches = [];
    private string? _room;
    private string? _scene;
    private string? _mode;
    private long _first;
    private long _last = -1;

    /// <summary>Notes where <paramref name="session"/> is on the video's frame <paramref name="frame"/>, the frame after the last noted.</summary>
    public void Note(long frame, GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (frame != _last + 1)
            throw new ArgumentOutOfRangeException(nameof(frame), frame, $"The index was given frame {frame} after frame {_last}.");
        string? scene = session.RoomInPlay is { } room ? (room.SceneFilePath.Length > 0 ? room.SceneFilePath : room.Name.ToString()) : null;
        string? mode = scene is null ? session.Mode.GetType().Name : null;
        if (_last >= 0 && (scene != _scene || mode != _mode))
            Close();
        if (_last < 0 || scene != _scene || mode != _mode)
        {
            (_scene, _mode, _first) = (scene, mode, frame);
            _room = scene is null ? null : Path.GetFileNameWithoutExtension(scene);
        }

        _last = frame;
    }

    /// <summary>Writes the index, every stretch to the last frame noted, to <paramref name="path"/>.</summary>
    public void Write(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (_last >= 0)
            Close();
        var index = new
        {
            framesPerSecond = Recording.FramesPerSecond,
            frames = _last + 1,
            stretches = _stretches,
        };
        File.WriteAllText(path, JsonSerializer.Serialize(index, new JsonSerializerOptions { WriteIndented = true }));
        _last = -1;
    }

    private void Close() => _stretches.Add(new Stretch(
        _room, _scene, _mode, _first, _last, _last - _first + 1,
        Math.Round((double)_first / Recording.FramesPerSecond, 3), Math.Round((double)(_last + 1) / Recording.FramesPerSecond, 3)));

    /// <summary>
    /// One stretch of the video in one room (<paramref name="room"/>, its scene <paramref name="scene"/>), or with none in
    /// play under <paramref name="mode"/>: its frames from <paramref name="firstFrame"/> to <paramref name="lastFrame"/>,
    /// and the seconds of the video from <paramref name="startSeconds"/> to just before <paramref name="endSeconds"/>.
    /// </summary>
    private sealed record Stretch(string? room, string? scene, string? mode, long firstFrame, long lastFrame, long frames, double startSeconds, double endSeconds);
}
