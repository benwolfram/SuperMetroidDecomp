// Claude Code PreToolUse hook: refuses a shell command that opens a GitHub ticket by any route but
// Agents/Tools/new-ticket.cs, and refuses a call of that tool that lacks the ticket's design declaration.
//
// The owner's rule (2026-11-26): no ticket is opened without a boolean saying whether its change is exclusively
// presentation; one that is says, by a boolean, whether the change is idiomatic; one that is exclusively presentation and
// not idiomatic gives a justification for its design pattern, in words. A ticket that is not exclusively presentation, or
// that is idiomatic, needs nothing further.
//
// Reads the hook payload on stdin; prints a deny decision for a refused command and nothing otherwise.
//
//   dotnet run Agents/Tools/require-ticket-declaration.cs
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return RequireTicketDeclaration.Start();

internal static class RequireTicketDeclaration
{
    /// <summary>The one way a ticket is opened.</summary>
    private static readonly Regex Tool = new(@"[Tt]ools[\\/]new-ticket\.cs");

    /// <summary>The tool being run, by dotnet: a command that only names its file, as one that commits it does, is not a call of it.</summary>
    private static readonly Regex RunsTool = new(@"\bdotnet(?:\.exe)?[""']?\s+(?:run\s+)?(?:-\S+\s+)*[""']?[^\s""']*[Tt]ools[\\/]new-ticket\.cs");

    /// <summary>This hook's own file.</summary>
    private static readonly Regex Own = new(@"[Tt]ools[\\/]require-ticket-declaration\.cs");

    /// <summary>`gh issue create` as a command line, as a list of arguments in a script, and as a post to the issues of a repository.</summary>
    private static readonly Regex Direct = new(@"\bgh(?:\.exe)?[""']?\s+issue\s+create\b");
    private static readonly Regex AsArguments = new(@"[""']issue[""']\s*,\s*[""']create[""']");
    private static readonly Regex ByApi = new(@"\bgh(?:\.exe)?[""']?\s+api\b[^\n|;&]*/issues(?![/\w])");

    /// <summary>A script named in a command: its text is read for the same.</summary>
    private static readonly Regex Script = new(@"[""']?((?:[A-Za-z]:)?[^\s""'|;&<>]+\.(?:cs|py|sh|ps1|cmd|bat))[""']?");

    private static readonly Regex Presentation = new(@"--presentation-only[=\s]+[""']?(true|false)\b");
    private static readonly Regex Idiomatic = new(@"--idiomatic[=\s]+[""']?(true|false)\b");
    private static readonly Regex Justification = new(@"--design-justification[=\s]+[""']?[^\s""'-]");
    private static readonly Regex WhyNot = new(@"--why-not-idiomatic[=\s]+[""']?[^\s""'-]");

    private const string How =
        "Open a ticket with `dotnet run Agents/Tools/new-ticket.cs -- --title ... --body-file ... --milestone ... --label ... "
        + "--presentation-only true|false [--idiomatic true|false] [--design-justification \"...\" --why-not-idiomatic \"...\"]`: "
        + "every ticket says whether its change is exclusively presentation; one that is says whether it is idiomatic; one that is "
        + "exclusively presentation and not idiomatic gives the justification for its design pattern and why the same effect "
        + "cannot be produced idiomatically (the owner's rule, 2026-11-26).";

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
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    private static bool OpensATicket(string text) => Direct.IsMatch(text) || AsArguments.IsMatch(text) || ByApi.IsMatch(text);

    private static string? Refusal(string input)
    {
        JsonNode? payload = JsonNode.Parse(input);
        string command = payload?["tool_input"]?["command"]?.GetValue<string>() ?? "";
        string cwd = payload?["cwd"]?.GetValue<string>() is { Length: > 0 } given ? given : Directory.GetCurrentDirectory();

        if (OpensATicket(command))
            return "This command opens a GitHub ticket directly. " + How;

        foreach (Match match in Script.Matches(command))
        {
            string path = match.Groups[1].Value;
            // The tool is the sanctioned way, and this hook only names the command it refuses: neither is read.
            if (Tool.IsMatch(path) || Own.IsMatch(path))
                continue;
            string full = Path.IsPathRooted(path) ? path : Path.Combine(cwd, path);
            if (!File.Exists(full))
                continue;
            if (OpensATicket(File.ReadAllText(full)))
                return $"The script {path} opens a GitHub ticket directly. " + How;
        }

        if (!RunsTool.IsMatch(command))
            return null;
        Match presentation = Presentation.Match(command);
        if (!presentation.Success)
            return "Agents/Tools/new-ticket.cs is called without --presentation-only true|false. " + How;
        if (presentation.Groups[1].Value != "true")
            return null;
        Match idiomatic = Idiomatic.Match(command);
        if (!idiomatic.Success)
            return "A ticket that is exclusively presentation says whether its change is idiomatic: --idiomatic true|false. " + How;
        if (idiomatic.Groups[1].Value == "false" && !Justification.IsMatch(command))
            return "A ticket that is exclusively presentation and not idiomatic gives the justification for its design pattern: "
                   + "--design-justification \"...\". " + How;
        if (idiomatic.Groups[1].Value == "false" && !WhyNot.IsMatch(command))
            return "A ticket that is exclusively presentation and not idiomatic also says why the same effect cannot be produced "
                   + "idiomatically: --why-not-idiomatic \"...\". If it can be, that is the route to take. " + How;
        return null;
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
