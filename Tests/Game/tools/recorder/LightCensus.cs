using System.Diagnostics;
using System.Globalization;
using System.Text;
using Engine.Core;
using Godot;

namespace Game.Tools;

/// <summary>
/// A diagnostic timeline of a recording (the lights' cost, #4081): once a second of the game, a row of how long its
/// frames took, what Godot drew in the last of them, and the lights in the scene: how many there are, how many are on,
/// how many cast shadows, the light occluders, and the owners with the most lights, so a cost that follows a room or
/// one that grows from room to room shows where it comes from; and the graphics memory and Godot objects held then,
/// so what a long session gathers and never lets go shows too (#4103).
/// </summary>
public sealed class LightCensus
{
    private readonly Node _scene;
    private readonly StreamWriter _rows;
    private readonly Stopwatch _second = Stopwatch.StartNew();
    private int _frames;

    /// <summary>A timeline of the scene under <paramref name="scene"/>, written as CSV to <paramref name="path"/>.</summary>
    public LightCensus(Node scene, string path)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _scene = scene;
        _rows = new StreamWriter(path, false, new UTF8Encoding(false));
        _rows.WriteLine("update,where,ms_per_frame,draw_calls,objects_drawn,lights,lights_on,lights_on_casting_shadows,occluders,video_mb,texture_mb,buffer_mb,objects,resources,nodes,orphan_nodes,most_lights_by_owner");
    }

    /// <summary>Counts a frame; once a second of the game's frames, writes a row for the update just shown.</summary>
    public void Frame(GameSession session, string where)
    {
        if (++_frames < Recording.FramesPerSecond)
            return;
        double perFrame = _second.Elapsed.TotalMilliseconds / _frames;
        _frames = 0;
        _second.Restart();

        int lights = 0, on = 0, shadowed = 0, occluders = 0;
        var owners = new Dictionary<string, int>(StringComparer.Ordinal);
        var pending = new Stack<Node>();
        pending.Push(_scene);
        while (pending.Count > 0)
        {
            Node node = pending.Pop();
            foreach (Node child in node.GetChildren())
                pending.Push(child);
            if (node is LightOccluder2D)
                occluders++;
            if (node is not Light2D light)
                continue;
            lights++;
            if (!light.Enabled || !light.IsVisibleInTree())
                continue;
            on++;
            if (light.ShadowEnabled)
                shadowed++;
            string owner = OwnerOf(light);
            owners[owner] = owners.GetValueOrDefault(owner) + 1;
        }

        string most = string.Join(" ", owners.OrderByDescending(pair => pair.Value).Take(5).Select(pair => $"{pair.Key}={pair.Value}"));
        _rows.WriteLine(string.Join(',',
            session.UpdateNumber.ToString(CultureInfo.InvariantCulture), where,
            perFrame.ToString("F2", CultureInfo.InvariantCulture),
            Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame).ToString(CultureInfo.InvariantCulture),
            Performance.GetMonitor(Performance.Monitor.RenderTotalObjectsInFrame).ToString(CultureInfo.InvariantCulture),
            lights.ToString(CultureInfo.InvariantCulture), on.ToString(CultureInfo.InvariantCulture),
            shadowed.ToString(CultureInfo.InvariantCulture), occluders.ToString(CultureInfo.InvariantCulture),
            Megabytes(Performance.Monitor.RenderVideoMemUsed), Megabytes(Performance.Monitor.RenderTextureMemUsed),
            Megabytes(Performance.Monitor.RenderBufferMemUsed), Count(Performance.Monitor.ObjectCount),
            Count(Performance.Monitor.ObjectResourceCount), Count(Performance.Monitor.ObjectNodeCount),
            Count(Performance.Monitor.ObjectOrphanNodeCount), most));
    }

    /// <summary>A monitor of bytes, in megabytes to one place.</summary>
    private static string Megabytes(Performance.Monitor monitor)
        => (Performance.GetMonitor(monitor) / (1024 * 1024)).ToString("F1", CultureInfo.InvariantCulture);

    /// <summary>A monitor of a count.</summary>
    private static string Count(Performance.Monitor monitor)
        => ((long)Performance.GetMonitor(monitor)).ToString(CultureInfo.InvariantCulture);

    /// <summary>Writes out the rows kept.</summary>
    public void Close() => _rows.Dispose();

    /// <summary>What a light belongs to: the nearest node above it with a script of the game's or the engine's, by its type, and the light's own name, its numbers left out.</summary>
    private static string OwnerOf(Light2D light)
    {
        Node? owner = light.GetParent();
        while (owner is not null && owner.GetType().Namespace is not ("Game" or "Engine") && owner.GetType().Namespace?.StartsWith("Game.", StringComparison.Ordinal) != true
            && owner.GetType().Namespace?.StartsWith("Engine.", StringComparison.Ordinal) != true)
        {
            owner = owner.GetParent();
        }

        string name = new([.. light.Name.ToString().Where(c => !char.IsDigit(c))]);
        return $"{owner?.GetType().Name ?? "none"}.{name}";
    }
}
