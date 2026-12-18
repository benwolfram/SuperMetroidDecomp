// Claude Code PreToolUse hook: refuses a shell command that reads a GitHub ticket's text by any route but
// Agents/Tools/read-ticket.cs, and refuses one that cuts that tool's output short.
//
// The owner's rule (2026-12-03): a ticket is read whole, comments and all, before any work on it. In the owner's words:
// "you ALWAYS write shit in the fucking comments of tickets, and then you NEVER read it. Which means a ton of work YOU LOG,
// doesn't get done correctly". Tickets had been read through filters that kept the body up to a heading, its first
// hundreds of characters, or its first lines, and never the comments.
//
// Reading only a ticket's title, state, labels or milestone (`gh issue view N --json title,labels`) is not reading its
// text, and is let through. Reads the hook payload on stdin; prints a deny decision for a refused command and nothing
// otherwise.
//
//   dotnet run Agents/Tools/require-whole-ticket.cs
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return RequireWholeTicket.Start();

internal static class RequireWholeTicket
{
    /// <summary>`gh issue view` as a command line or as a list of arguments in a script.</summary>
    private static readonly Regex View = new(@"\bgh(?:\.exe)?[""']?\s+issue\s+view\b[^\n|;&]*");
    private static readonly Regex ViewArguments = new(@"[""']issue[""']\s*,\s*[""']view[""']");

    /// <summary>A ticket's text read through the API: an issue itself, or its comments.</summary>
    private static readonly Regex ByApi = new(@"\bgh(?:\.exe)?[""']?\s+api\b[^\n|;&]*/issues/\d+(?:/comments)?(?![/\w])");

    /// <summary>The fields of `--json` that hold a ticket's text.</summary>
    private static readonly HashSet<string> TextFields = ["body", "comments"];

    /// <summary>The tool that reads a ticket whole, and what would cut its output short.</summary>
    private static readonly Regex Tool = new(@"[Tt]ools[\\/]read-ticket\.cs");
    private static readonly Regex Cut = new(@"\|\s*(?:head|tail|cut|grep|sed|awk|less|more|Select-Object|Select-String|findstr)\b");

    private static readonly Regex JsonFields = new(@"--json[=\s]+[""']?([\w,]+)");
    private static readonly Regex Writes = new(@"(?:-X|--method)\s+(?:PATCH|POST|PUT|DELETE)");

    private const string Whole = "Read a ticket whole, its body and every comment, with `dotnet run Agents/Tools/read-ticket.cs -- N [N ...]`, never cut short (the owner's rule of 2026-12-03, Agents/Tools/require-whole-ticket.cs).";

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start()
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (Refusal(Console.In.ReadToEnd()) is { } reason)
                Deny(reason);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"require-whole-ticket.cs failed: {exception}");
            return 2;
        }
    }

    private static string? Refusal(string input)
    {
        JsonNode? payload = JsonNode.Parse(input);
        string command = payload?["tool_input"]?["command"]?.GetValue<string>() ?? "";
        if (command.Length == 0)
            return null;
        foreach (Match view in View.Matches(command))
        {
            if (ReadsText(view.Value))
                return $"Refused: `gh issue view` reads a ticket's text by another route. {Whole}";
        }
        if (ViewArguments.IsMatch(command))
            return $"Refused: a script reads a ticket with `gh issue view`. {Whole}";
        foreach (Match api in ByApi.Matches(command))
        {
            if (!Writes.IsMatch(api.Value))
                return $"Refused: `gh api` reads a ticket's text. {Whole}";
        }
        foreach (string line in command.Split('\n'))
        {
            if (Tool.IsMatch(line) && Cut.IsMatch(line))
                return $"Refused: the output of Agents/Tools/read-ticket.cs is cut short. {Whole}";
        }
        return null;
    }

    /// <summary>
    /// Whether a `gh issue view` command line reads the ticket's text: with no --json it prints the body, and with
    /// --json it does when the fields asked for include the body or the comments.
    /// </summary>
    private static bool ReadsText(string view)
    {
        Match fields = JsonFields.Match(view);
        return !fields.Success || fields.Groups[1].Value.Split(',').Any(TextFields.Contains);
    }

    private static void Deny(string reason) => Console.WriteLine(new JsonObject
    {
        ["hookSpecificOutput"] = new JsonObject
        {
            ["hookEventName"] = "PreToolUse",
            ["permissionDecision"] = "deny",
            ["permissionDecisionReason"] = reason,
        },
    }.ToJsonString());
}
