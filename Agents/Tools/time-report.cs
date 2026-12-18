// Reports, for every commit in a window, how the agent's time between commits split between working and waiting.
//
// Reads the Claude Code session transcripts (one JSON record per line, each timestamped) and the repository's commit
// times. Every gap between consecutive transcript records is classified:
//
//   working    the agent was producing output: the gap ends at an assistant record and no tool call is in flight
//   tool       a foreground tool call was in flight (the gap lies between a tool call and its result)
//   idle       the agent's turn had ended and the gap ends at a task notification, wake-up, goal check-in or hook
//              prompt, i.e. the agent was sitting on background work or a timer
//   delegated  as idle, but a subagent the session launched or resumed was running (excluded: the subagents' own
//              time is counted instead)
//   user       the agent's turn had ended and the gap ends at a genuine human message (the user's time, excluded)
//   system     anything else, such as context compaction (excluded)
//
// "Waiting" is tool + idle. Tool and idle time are also broken down by what was running (verify-all, build, focused
// checks, audit, and so on), taken from the command text of the in-flight foreground call or the running background job.
//
// Subagents are part of the session's time, not a pass from it. Each subagent's own transcript (the session folder's
// `subagents/agent-*.jsonl`) is classified the same way and added to the session's totals: a subagent writing code is
// working, a subagent waiting on a tool is waiting, and subagents running at once each count. A subagent's time between
// finishing and being resumed is not counted; it was not running.
//
//   dotnet run Agents/Tools/time-report.cs -- [--hours 24]
//   dotnet run Agents/Tools/time-report.cs -- --head   (post-commit check of the latest commit)
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return TimeReport.Start(args);

/// <summary>A gap between two records of a timeline, what it was spent on and on what.</summary>
internal sealed record Gap(DateTimeOffset Start, DateTimeOffset End, string Kind, string Label);

/// <summary>A background job: when it began and ended, and what it ran.</summary>
internal sealed record Job(DateTimeOffset Started, DateTimeOffset Ended, string Label);

/// <summary>Seconds counted by name, in the order the names were first counted.</summary>
internal sealed class Counter
{
    private readonly List<string> _order = [];
    private readonly Dictionary<string, double> _values = new(StringComparer.Ordinal);

    public double this[string name] => _values.GetValueOrDefault(name);

    public void Add(string name, double seconds)
    {
        if (!_values.ContainsKey(name))
        {
            _order.Add(name);
            _values[name] = 0;
        }
        _values[name] += seconds;
    }

    public void Update(Counter other)
    {
        foreach (string name in other._order)
            Add(name, other._values[name]);
    }

    /// <summary>The names with the most seconds first; names with as many in the order they were first counted.</summary>
    public IEnumerable<(string Name, double Seconds)> MostCommon(int? count = null)
    {
        IEnumerable<(string Name, double Seconds)> sorted = _order.Select(name => (name, _values[name])).OrderByDescending(item => item.Item2);
        return count is { } taken ? sorted.Take(taken) : sorted;
    }
}

internal static class TimeReport
{
    /// <summary>A timestamp field, read from a record's raw line.</summary>
    private static readonly Regex Timestamp = new(@"""timestamp"":""([^""]+)""");

    /// <summary>The label of a background job that is a subagent the session launched or resumed.</summary>
    private const string AgentsLabel = "agents";

    private const int WarnPercent = 20;
    private const int AggressivePercent = 50;

    private static readonly JsonNodeOptions NodeOptions = new();
    private static readonly JsonDocumentOptions DocumentOptions = new() { MaxDepth = 4096 };

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            return Run(args);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    private static int Run(string[] args)
    {
        double hours = 24;
        string? head = null;
        for (int at = 0; at < args.Length; at++)
        {
            string argument = args[at];
            if (argument.StartsWith("--hours=", StringComparison.Ordinal))
                hours = double.Parse(argument["--hours=".Length..], CultureInfo.InvariantCulture);
            else if (argument == "--hours")
                hours = double.Parse(at + 1 < args.Length ? args[++at] : throw new ArgumentException("--hours is given no value."), CultureInfo.InvariantCulture);
            else if (argument.StartsWith("--head=", StringComparison.Ordinal))
                head = argument["--head=".Length..];
            else if (argument == "--head")
                head = at + 1 < args.Length && !args[at + 1].StartsWith('-') ? args[++at] : "HEAD";
            else
                throw new ArgumentException($"{argument} is no option: --hours and --head are.");
        }
        if (head is not null)
        {
            HeadCheck(head);
            return 0;
        }

        List<(DateTimeOffset When, string Short, string Subject)> edges = Commits(hours);
        List<string> directories = TranscriptDirectories();
        if (directories.Count == 0)
            throw new InvalidOperationException("No agent session transcripts for this repository on this machine.");
        Dictionary<string, List<(DateTimeOffset When, JsonNode Record)>> sessions = LoadSessions(directories, edges[0].When);
        Dictionary<string, List<Gap>> gapsBySession = sessions.ToDictionary(session => session.Key, session => GapsWithSubagents(session.Key, session.Value, edges[0].When));

        static string Minutes(double seconds) => (seconds / 60).ToString("0.0", CultureInfo.InvariantCulture).PadLeft(6);

        string header = $"{"commit",-9} {"subject",-46} {"span",6} {"work",6} {"tool",6} {"idle",6} {"user",6} {"wait%",6}  top waits (min)";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));
        var totals = new Counter();
        var waitTotals = new Counter();
        for (int at = 1; at < edges.Count; at++)
        {
            DateTimeOffset previous = edges[at - 1].When;
            (DateTimeOffset when, string shortHash, string subject) = edges[at];
            // Each commit is measured against the session that made it; a commit no session recorded shows no agent time.
            string? session = CommittingSession(sessions, previous, when);
            (Counter kinds, Counter waits) = SplitInterval(session is not null ? gapsBySession[session] : [], previous, when);
            totals.Update(kinds);
            waitTotals.Update(waits);
            double share = WaitingShare(kinds) ?? 0;
            string top = string.Join(", ", waits.MostCommon(3).Select(wait => $"{wait.Name} {(wait.Seconds / 60).ToString("0.0", CultureInfo.InvariantCulture)}"));
            double span = (when - previous).TotalSeconds;
            string cut = subject.Length > 46 ? subject[..46] : subject;
            Console.WriteLine($"{shortHash,-9} {cut,-46} {Minutes(span)} {Minutes(kinds["working"])} {Minutes(kinds["tool"])} "
                              + $"{Minutes(kinds["idle"])} {Minutes(kinds["user"])} {share.ToString("0", CultureInfo.InvariantCulture),5}%  {top}");
        }

        Console.WriteLine(new string('-', header.Length));
        Console.WriteLine($"Totals over {edges.Count - 1} commits, subagents included: working {Whole(totals["working"] / 60)} min, "
                          + $"waiting {Whole((totals["tool"] + totals["idle"]) / 60)} min "
                          + $"(foreground tools {Whole(totals["tool"] / 60)}, idle on background or timers {Whole(totals["idle"] / 60)}); "
                          + $"waiting is {Whole(WaitingShare(totals) ?? 0)}% of agent time. "
                          + $"Excluded: user {Whole(totals["user"] / 60)} min, system {Whole(totals["system"] / 60)} min.");
        Console.WriteLine("Waiting by cause (min): " + string.Join(", ", waitTotals.MostCommon().Select(wait => $"{wait.Name} {Whole(wait.Seconds / 60)}")));
        return 0;
    }

    private static string Whole(double value) => value.ToString("0", CultureInfo.InvariantCulture);

    private static string OneDecimal(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);

    private static DateTimeOffset ParseTime(string text) => DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    /// <summary>Names what a tool call ran, from its tool name and command text.</summary>
    private static string ClassifyCommand(string name, JsonNode? toolInput)
    {
        if (name is not ("Bash" or "PowerShell"))
            return name;
        string command = toolInput?["command"]?.ToString() ?? "";
        (string Marker, string Label)[] markers =
        [
            ("verify-all", "verify-all"), ("slice.ps1", "slice script"), ("bl.sh", "build"), ("dotnet build", "build"),
            ("runv.sh", "focused checks"), ("SuperMetroid.Verification.dll", "focused checks"),
            ("enemy_typed_gen.py", "generator"), ("_wire.py", "edit scripts"), ("_tests.py", "edit scripts"),
            ("_rest", "edit scripts"), ("git push", "git"), ("git commit", "git"),
        ];
        foreach ((string marker, string label) in markers)
        {
            if (command.Contains(marker, StringComparison.Ordinal))
                return label;
        }
        return name + " (other)";
    }

    /// <summary>The session-transcript folders for this repository: its main checkout and any worktrees inside it.</summary>
    private static List<string> TranscriptDirectories()
    {
        string common = Git("rev-parse", "--path-format=absolute", "--git-common-dir");
        string checkout = Path.GetDirectoryName(Path.GetFullPath(common).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            ?? throw new InvalidOperationException($"{common} has no folder above it.");
        // Session folders are named after the working directory with every ':', '\', '/', ' ' and '.' replaced by '-'.
        string prefix = Regex.Replace(checkout, @"[:\\/ .]", "-");
        string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude", "projects");
        if (!Directory.Exists(root))
            return [];
        return [.. Directory.EnumerateDirectories(root).Where(folder =>
        {
            string name = Path.GetFileName(folder);
            return name.Equals(prefix, StringComparison.OrdinalIgnoreCase) || name.StartsWith(prefix + "-", StringComparison.OrdinalIgnoreCase);
        })];
    }

    /// <summary>
    /// One transcript file's records from the start time on, in time order. A subagent's file holds only sidechain
    /// records, which a session's own file skips.
    /// </summary>
    private static List<(DateTimeOffset When, JsonNode Record)> ReadRecords(string path, DateTimeOffset start, bool subagent)
    {
        var records = new List<(DateTimeOffset When, JsonNode Record)>();
        DateTimeOffset earliest = start - TimeSpan.FromHours(6);
        // A transcript nothing wrote to since the window opened has no record in it; skipping it unread keeps the
        // post-commit check from parsing every old session on every commit.
        if (new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero) < earliest)
            return records;
        int number = 0;
        foreach (string line in File.ReadLines(path, Encoding.UTF8))
        {
            number++;
            // A line of nothing but zero bytes is a hole where writing the transcript was cut off: the file had grown
            // before its bytes were written, and no record was kept there.
            if (line.Length > 0 && line.Trim('\0').Length == 0)
                continue;
            // Timestamps are read from the raw line first, so lines before the window are never decoded. A line is
            // skipped only when every timestamp in it is old: a nested one in a tool result must not hide its record.
            MatchCollection stamps = Timestamp.Matches(line);
            if (stamps.Count > 0 && stamps.All(stamp => ParseTime(stamp.Groups[1].Value) < earliest))
                continue;
            JsonNode record;
            try
            {
                record = JsonNode.Parse(line, NodeOptions, DocumentOptions) ?? throw new JsonException("The line is null.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException($"{path}, line {number}, is not a transcript record: {error.Message}", error);
            }
            string? stamp = record["timestamp"]?.ToString();
            // Only conversation records bound a gap; housekeeping records (turn durations, queue operations,
            // attachments) sit inside gaps and would otherwise split an idle wait into "working". A queued task
            // notification is kept, but only to end the background job or subagent it reports (see SessionGaps).
            if (stamp is null || (Truthy(record["isSidechain"]) && !subagent))
                continue;
            if (Type(record) is not ("assistant" or "user") && !IsQueuedNotification(record))
                continue;
            DateTimeOffset when = ParseTime(stamp);
            if (when >= earliest)
                records.Add((when, record));
        }
        return [.. records.OrderBy(item => item.When)];
    }

    /// <summary>
    /// Each session file's transcript records from the start time on, in time order. Sessions stay separate: several
    /// agents can work in one repository at once, and merging their timelines would charge one agent with another's
    /// waits and let one session's pending tool swallow the other's gaps.
    /// </summary>
    private static Dictionary<string, List<(DateTimeOffset When, JsonNode Record)>> LoadSessions(List<string> directories, DateTimeOffset start)
    {
        var sessions = new Dictionary<string, List<(DateTimeOffset When, JsonNode Record)>>(StringComparer.Ordinal);
        foreach (string path in directories.SelectMany(directory => Directory.EnumerateFiles(directory, "*.jsonl")))
        {
            List<(DateTimeOffset When, JsonNode Record)> records = ReadRecords(path, start, subagent: false);
            if (records.Count > 0)
                sessions[path] = records;
        }
        return sessions;
    }

    /// <summary>The transcripts of the subagents a session ran, each in time order.</summary>
    private static IEnumerable<List<(DateTimeOffset When, JsonNode Record)>> SubagentRecords(string sessionPath, DateTimeOffset start)
    {
        string folder = Path.Combine(Path.ChangeExtension(sessionPath, null), "subagents");
        if (!Directory.Exists(folder))
            return [];
        return Directory.EnumerateFiles(folder, "agent-*.jsonl").Select(path => ReadRecords(path, start, subagent: true)).Where(records => records.Count > 0);
    }

    /// <summary>
    /// A session's gaps followed by every gap of the subagents it ran. A subagent's gaps while it was stopped (finished,
    /// waiting to be resumed) are excluded; its waits are labelled as the agents'.
    /// </summary>
    private static List<Gap> GapsWithSubagents(string sessionPath, List<(DateTimeOffset When, JsonNode Record)> records, DateTimeOffset start)
    {
        List<Gap> gaps = SessionGaps(records);
        foreach (List<(DateTimeOffset When, JsonNode Record)> agent in SubagentRecords(sessionPath, start))
        {
            foreach (Gap gap in SessionGaps(agent))
            {
                if (gap.Kind is "user" or "delegated" || (gap.Kind == "idle" && gap.Label == "timer or hook"))
                    gaps.Add(gap with { Kind = "stopped", Label = "stopped" });
                else if (gap.Kind is "tool" or "idle")
                    gaps.Add(gap with { Label = "agents: " + gap.Label });
                else
                    gaps.Add(gap);
            }
        }
        return gaps;
    }

    /// <summary>
    /// The session that made the commit at <paramref name="when"/>: the one whose latest `git commit` or `git merge` tool
    /// call between the previous commit and this one is closest before it, or none when no session recorded the commit.
    /// </summary>
    private static string? CommittingSession(Dictionary<string, List<(DateTimeOffset When, JsonNode Record)>> sessions, DateTimeOffset previous, DateTimeOffset when)
    {
        (DateTimeOffset Stamp, string Path)? best = null;
        // Git records commit times in whole seconds, so the tool call can carry a later fraction of the commit's second.
        DateTimeOffset latest = when + TimeSpan.FromSeconds(1);
        foreach ((string path, List<(DateTimeOffset When, JsonNode Record)> records) in sessions)
        {
            foreach ((DateTimeOffset stamp, JsonNode record) in records)
            {
                if (!(previous <= stamp && stamp < latest))
                    continue;
                foreach (JsonNode? part in ContentParts(record))
                {
                    if (part is JsonObject && part["type"]?.ToString() == "tool_use"
                        && Regex.IsMatch(part["input"]?["command"]?.ToString() ?? "", @"git (commit|merge)\b")
                        && (best is null || stamp > best.Value.Stamp))
                        best = (stamp, path);
                }
            }
        }
        return best?.Path;
    }

    /// <summary>Whether a record is the queue's enqueue of a task notification, which is how a subagent's completion arrives.</summary>
    private static bool IsQueuedNotification(JsonNode record) =>
        Type(record) == "queue-operation" && record["operation"]?.ToString() == "enqueue"
        && (record["content"]?.ToString() ?? "").Contains("<task-notification>", StringComparison.Ordinal);

    /// <summary>Every gap of one session's timeline. Queued notifications end jobs but do not bound gaps.</summary>
    private static List<Gap> SessionGaps(List<(DateTimeOffset When, JsonNode Record)> records)
    {
        List<(DateTimeOffset When, JsonNode Record)> conversation = [.. records.Where(item => Type(item.Record) is "assistant" or "user")];
        return [.. ClassifyGaps(conversation, BackgroundJobs(records))];
    }

    private static string? Type(JsonNode record) => record["type"]?.ToString();

    private static IEnumerable<JsonNode?> ContentParts(JsonNode record) =>
        record["message"]?["content"] is JsonArray parts ? parts : [];

    private static string TextOf(JsonNode record)
    {
        if (Type(record) == "queue-operation")
            return record["content"]?.ToString() ?? "";
        if (record["message"]?["content"] is JsonValue content && content.TryGetValue(out string? text))
            return text;
        return string.Join(" ", ContentParts(record).OfType<JsonObject>().Select(part => part["text"]?.ToString() ?? ""));
    }

    /// <summary>Whether a JSON value counts as set: true, a number not zero, a text, list or object not empty.</summary>
    private static bool Truthy(JsonNode? node) => node switch
    {
        null => false,
        JsonArray array => array.Count > 0,
        JsonObject obj => obj.Count > 0,
        JsonValue value when value.TryGetValue(out bool flag) => flag,
        JsonValue value when value.TryGetValue(out string? text) => text.Length > 0,
        JsonValue value when value.TryGetValue(out double number) => number != 0,
        _ => true,
    };

    /// <summary>
    /// Each background job's start, end and label, matching launches to their completion notifications. A subagent
    /// launched by the Agent tool or resumed by SendMessage is a job too: it runs until its task notification.
    /// </summary>
    private static List<Job> BackgroundJobs(List<(DateTimeOffset When, JsonNode Record)> records)
    {
        var launches = new Dictionary<string, (DateTimeOffset When, string Label)>(StringComparer.Ordinal);
        var byToolUse = new Dictionary<string, (DateTimeOffset When, string Label)>(StringComparer.Ordinal);
        foreach ((DateTimeOffset when, JsonNode record) in records)
        {
            foreach (JsonObject part in ContentParts(record).OfType<JsonObject>())
            {
                if (part["type"]?.ToString() != "tool_use")
                    continue;
                string id = part["id"]!.ToString();
                string? name = part["name"]?.ToString();
                if (name is "Agent" or "SendMessage")
                    byToolUse[id] = (when, AgentsLabel);
                else if (Truthy(part["input"]?["run_in_background"]))
                    byToolUse[id] = (when, ClassifyCommand(part["name"]!.ToString(), part["input"]));
            }
            foreach (JsonObject part in ContentParts(record).OfType<JsonObject>())
            {
                if (part["type"]?.ToString() != "tool_result" || part["tool_use_id"]?.ToString() is not { } toolUseId || !byToolUse.TryGetValue(toolUseId, out var launch))
                    continue;
                JsonNode? result = part["content"];
                string resultText = result is JsonValue value && value.TryGetValue(out string? text)
                    ? text
                    : result is JsonArray items
                        ? string.Join(" ", items.OfType<JsonObject>().Select(item => item["text"]?.ToString() ?? ""))
                        : "";
                Match match = Regex.Match(resultText, @"with ID: (\w+)");
                if (!match.Success)
                    match = Regex.Match(resultText, @"agentId: (\w+)");
                if (!match.Success)
                    match = Regex.Match(resultText, @"""resumedAgentId"":""(\w+)""");
                if (match.Success)
                    launches[match.Groups[1].Value] = launch;
            }
        }
        var jobs = new List<Job>();
        foreach ((DateTimeOffset when, JsonNode record) in records)
        {
            string text = TextOf(record);
            Match match = Regex.Match(text, @"<task-id>(\w+)</task-id>");
            if (match.Success && text.Contains("<task-notification>", StringComparison.Ordinal)
                && launches.Remove(match.Groups[1].Value, out (DateTimeOffset When, string Label) launch))
                jobs.Add(new Job(launch.When, when, launch.Label));
        }
        return jobs;
    }

    /// <summary>Every gap between consecutive records, classified.</summary>
    private static IEnumerable<Gap> ClassifyGaps(List<(DateTimeOffset When, JsonNode Record)> records, List<Job> jobs)
    {
        var pending = new OrderedDictionary<string, string>(StringComparer.Ordinal);
        bool turnEnded = false;
        for (int at = 0; at + 1 < records.Count; at++)
        {
            (DateTimeOffset start, JsonNode record) = records[at];
            (DateTimeOffset end, JsonNode following) = records[at + 1];
            foreach (JsonObject part in ContentParts(record).OfType<JsonObject>())
            {
                if (part["type"]?.ToString() == "tool_use" && !Truthy(part["input"]?["run_in_background"]))
                    pending[part["id"]!.ToString()] = ClassifyCommand(part["name"]!.ToString(), part["input"]);
                if (part["type"]?.ToString() == "tool_result" && part["tool_use_id"]?.ToString() is { } id)
                    pending.Remove(id);
            }
            if (Type(record) == "assistant")
                turnEnded = !ContentParts(record).OfType<JsonObject>().Any(part => part["type"]?.ToString() == "tool_use");
            else if (Type(record) == "user" && ContentParts(record).OfType<JsonObject>().Any(part => part["type"]?.ToString() == "tool_result"))
                turnEnded = false;

            string? origin = following["origin"]?["kind"]?.ToString();
            if (pending.Count > 0)
                yield return new Gap(start, end, "tool", pending.GetAt(0).Value);
            else if (Truthy(following["isCompactSummary"]))
                yield return new Gap(start, end, "system", "compaction");
            else if (turnEnded && Type(following) == "user" && origin == "human")
                yield return new Gap(start, end, "user", "user");
            else if (turnEnded && Type(following) == "user")
            {
                List<string> running = [.. jobs.Where(job => job.Started <= start && job.Ended >= end).Select(job => job.Label)];
                if (running.Contains(AgentsLabel))
                    yield return new Gap(start, end, "delegated", AgentsLabel);
                else
                    yield return new Gap(start, end, "idle", running.Count > 0 ? running[0] : "timer or hook");
            }
            else
                yield return new Gap(start, end, "working", "working");
        }
    }

    /// <summary>Commit time, short hash and subject for the window, after the commit just before it as a starting edge.</summary>
    private static List<(DateTimeOffset When, string Short, string Subject)> Commits(double hours)
    {
        string since = (DateTimeOffset.UtcNow - TimeSpan.FromHours(hours)).ToString("o", CultureInfo.InvariantCulture);
        List<(DateTimeOffset When, string Short, string Subject)> window =
        [
            .. Git("log", "--first-parent", "--format=%cI%x09%h%x09%s", $"--since={since}")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Split('\t'))
                .Select(fields => (ParseTime(fields[0]), fields[1], fields[2]))
                .OrderBy(edge => edge.Item1).ThenBy(edge => edge.Item2, StringComparer.Ordinal).ThenBy(edge => edge.Item3, StringComparer.Ordinal),
        ];
        if (window.Count == 0)
            throw new InvalidOperationException("No commits in the window.");
        string[] before = Git("log", "-1", "--format=%cI%x09%h%x09%s", $"{window[0].Short}^").Split('\t');
        return [(ParseTime(before[0]), before[1], before[2]), .. window];
    }

    private static double Overlap(DateTimeOffset aStart, DateTimeOffset aEnd, DateTimeOffset bStart, DateTimeOffset bEnd) =>
        Math.Max(0.0, ((aEnd < bEnd ? aEnd : bEnd) - (aStart > bStart ? aStart : bStart)).TotalSeconds);

    /// <summary>Seconds of each kind, and of waiting by cause, between two commit times.</summary>
    private static (Counter Kinds, Counter Waits) SplitInterval(List<Gap> gaps, DateTimeOffset previous, DateTimeOffset when)
    {
        var kinds = new Counter();
        var waits = new Counter();
        foreach (Gap gap in gaps)
        {
            double seconds = Overlap(gap.Start, gap.End, previous, when);
            if (seconds == 0)
                continue;
            kinds.Add(gap.Kind, seconds);
            if (gap.Kind is "tool" or "idle")
                waits.Add(gap.Label, seconds);
        }
        return (kinds, waits);
    }

    /// <summary>Waiting as a percentage of agent time (working + waiting, the subagents' included), or none when the agent did nothing.</summary>
    private static double? WaitingShare(Counter kinds)
    {
        double counted = kinds["working"] + kinds["tool"] + kinds["idle"];
        return counted != 0 ? 100 * (kinds["tool"] + kinds["idle"]) / counted : null;
    }

    /// <summary>Checks the interval from a commit's first parent to the commit and warns when the agent spent too much of it waiting.</summary>
    private static void HeadCheck(string revision)
    {
        string[] parents = Git("log", "-1", "--format=%P", revision).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parents.Length == 0)
            return;
        DateTimeOffset when = ParseTime(Git("log", "-1", "--format=%cI", revision));
        DateTimeOffset previous = ParseTime(Git("log", "-1", "--format=%cI", parents[0]));
        List<string> directories = TranscriptDirectories();
        if (directories.Count == 0)
        {
            Console.Error.WriteLine("agent time check: no agent session transcripts for this repository on this machine.");
            return;
        }
        Dictionary<string, List<(DateTimeOffset When, JsonNode Record)>> sessions = LoadSessions(directories, previous);
        string? session = CommittingSession(sessions, previous, when);
        if (session is null)
        {
            Console.Error.WriteLine("agent time check: no agent session recorded this commit.");
            return;
        }
        (Counter kinds, Counter waits) = SplitInterval(GapsWithSubagents(session, sessions[session], previous), previous, when);
        if (WaitingShare(kinds) is not { } share)
        {
            Console.Error.WriteLine("agent time check: no agent activity since the previous commit.");
            return;
        }
        string causes = string.Join(", ", waits.MostCommon(5).Select(wait => $"{wait.Name} {OneDecimal(wait.Seconds / 60)} min"));
        if (causes.Length == 0)
            causes = "none";
        string summary = $"agent time since the previous commit, subagents included: working {OneDecimal(kinds["working"] / 60)} min, waiting "
                         + $"{OneDecimal((kinds["tool"] + kinds["idle"]) / 60)} min ({Whole(share)}% waiting). Waiting by cause: {causes}.";
        if (share > AggressivePercent)
        {
            string bar = new('!', 100);
            Console.Error.WriteLine($"""

                {bar}
                STOP. {Whole(share)}% OF YOUR TIME SINCE THE LAST COMMIT WAS SPENT WAITING ON TOOLS, NOT WORKING.
                {summary}
                This is over {AggressivePercent}%. You are wasting the user's time. Before doing ANY more work, identify exactly which
                commands caused this waiting and why you ran them, tell the user, and resolve the waste: stop running slow steps you
                were not asked for, build once instead of repeatedly, run only the checks that cover the change, and never sit idle on
                background work. Do not continue the previous pattern. See "Agent turnaround time" in AGENTS.md.
                {bar}

                """);
        }
        else if (share > WarnPercent)
        {
            Console.Error.WriteLine($"""

                WARNING: {Whole(share)}% of your time since the last commit was spent waiting on tools (limit {WarnPercent}%).
                {summary}
                That is too high. Cut the waiting before the next commit; see "Agent turnaround time" in AGENTS.md.

                """);
        }
        else
            Console.Error.WriteLine(summary);
    }

    /// <summary>Runs git and gives what it printed, trimmed; it throws when git fails.</summary>
    private static string Git(params string[] arguments)
    {
        var start = new ProcessStartInfo("git")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
        };
        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);
        using Process git = Process.Start(start) ?? throw new InvalidOperationException("git could not be started.");
        Task<string> error = git.StandardError.ReadToEndAsync();
        string output = git.StandardOutput.ReadToEnd();
        git.WaitForExit();
        if (git.ExitCode != 0)
            throw new InvalidOperationException($"git {string.Join(' ', arguments)} failed ({git.ExitCode}): {error.Result.Trim()}");
        return output.Trim();
    }
}
