using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace MovieTrace;

/// <summary>
/// Writes Tests/Game/movies/TraceLayouts.Generated.cs: the layouts the committed movie traces are kept in.
/// </summary>
/// <remarks>
/// A layout is the runs of the cartridge's memory a trace keeps for every record, in ascending order of address. They are
/// listed in Tests/Tools/ReplayTraceCompactor/layouts.json, which the compactor packs the traces by; this checks each
/// against the size every trace kept in it gives in its manifest, so the Godot movie tests read the traces by the same
/// layouts.
/// </remarks>
internal static class TraceLayouts
{
    private static string PropertyName(string name) =>
        string.Concat(name.Split('-').Select(part => part.Length == 0 ? "" : char.ToUpperInvariant(part[0]) + part[1..].ToLowerInvariant()));

    public static int Run()
    {
        string layoutsFile = Path.Combine(Paths.Tests, "Tools", "ReplayTraceCompactor", "layouts.json");
        string tracesFolder = Path.Combine(Paths.Tests, "TestFixtures", "replay-traces");
        string output = Path.Combine(Paths.Tests, "Game", "movies", "TraceLayouts.Generated.cs");
        JsonArray layouts = JsonNode.Parse(File.ReadAllText(layoutsFile))!["layouts"]!.AsArray();
        List<(string Trace, JsonNode Manifest)> traces = [];
        foreach (string trace in Directory.EnumerateDirectories(tracesFolder).Select(Path.GetFileName).Order(StringComparer.Ordinal)!)
        {
            string path = Path.Combine(tracesFolder, trace!, "compact-manifest.json");
            if (File.Exists(path))
                traces.Add((trace!, JsonNode.Parse(File.ReadAllText(path))!));
        }
        var lines = new List<string>
        {
            "// Written by dotnet run --project Tests/Tools/MovieTrace -- trace-layouts from Tests/Tools/ReplayTraceCompactor/layouts.json.",
            "// Do not edit: run the tool again.",
            "namespace Game.Tests.Movies;",
            "",
            "/// <summary>The layouts the committed movie traces are kept in: the runs of the cartridge's memory each record holds, in ascending order of address.</summary>",
            "public static class TraceLayouts",
            "{",
            "    /// <summary>The runs of the layout named <paramref name=\"layout\"/>: where each starts and how long it is.</summary>",
            "    public static (int Start, int Length)[] Of(string layout) => layout switch",
            "    {",
        };
        var bodies = new List<string>();
        foreach (JsonNode? entry in layouts)
        {
            string name = entry!["name"]!.ToString();
            string field = PropertyName(name);
            List<(int Start, int Length)> ranges = [.. entry["ranges"]!.AsArray()
                .Select(range => (range![0]!.GetValue<int>(), range[1]!.GetValue<int>())).OrderBy(range => range.Item1).ThenBy(range => range.Item2)];
            for (int at = 0; at + 1 < ranges.Count; at++)
            {
                if (ranges[at].Start + ranges[at].Length > ranges[at + 1].Start)
                    throw new InvalidDataException($"the layout {name} keeps ${ranges[at].Start:X4}+{ranges[at].Length} and ${ranges[at + 1].Start:X4}, which overlap");
            }
            int total = ranges.Sum(range => range.Length);
            List<(string Trace, JsonNode Manifest)> kept = [.. traces.Where(trace => trace.Manifest["layout"]!.ToString() == name)];
            if (kept.Count == 0)
                throw new InvalidDataException($"no committed trace is kept in the layout {name}");
            foreach ((string trace, JsonNode manifest) in kept)
            {
                if (manifest["payloadBytes"]!.GetValue<int>() != total)
                    throw new InvalidDataException($"{name} comes to {total} bytes; the trace {trace} is kept in it at {manifest["payloadBytes"]}");
            }
            lines.Add($"        \"{name}\" => {field},");
            bodies.Add($"    /// <summary>The layout \"{name}\": {ranges.Count} runs, {total} bytes a record.</summary>");
            bodies.Add($"    private static readonly (int Start, int Length)[] {field} =");
            bodies.Add("    [");
            for (int at = 0; at < ranges.Count; at += 6)
                bodies.Add("        " + string.Join(" ", ranges.Skip(at).Take(6).Select(range => $"(0x{range.Start.ToString("X4", CultureInfo.InvariantCulture)}, {range.Length}),")));
            bodies.Add("    ];");
            bodies.Add("");
            Console.WriteLine($"{name}: {ranges.Count} runs, {total} bytes a record");
        }
        lines.Add("        _ => throw new System.IO.InvalidDataException($\"No movie trace layout is named \\\"{layout}\\\".\"),");
        lines.Add("    };");
        lines.Add("");
        lines.AddRange(bodies.Take(bodies.Count - 1));
        lines.Add("}");
        File.WriteAllText(output, string.Join("\n", lines) + "\n", new UTF8Encoding(false));
        return 0;
    }
}
