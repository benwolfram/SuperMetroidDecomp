// Prints GitHub tickets whole: for each number given, its title, state, labels and milestone, its whole body, and every
// comment on it in order, each with who wrote it and when. Nothing is cut short.
//
// The owner's rule (2026-12-03): a ticket is read whole, comments and all, before any work on it. In the owner's words:
// "you ALWAYS write shit in the fucking comments of tickets, and then you NEVER read it. Which means a ton of work YOU LOG,
// doesn't get done correctly". The hook Agents/Tools/require-whole-ticket.cs refuses every other way of reading one.
//
//   dotnet run Agents/Tools/read-ticket.cs -- 4378 [4380 ...]
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

return ReadTicket.Start(args);

internal static class ReadTicket
{
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        if (args.Length < 1)
        {
            Console.Error.WriteLine("Usage: dotnet run Agents/Tools/read-ticket.cs -- NUMBER [NUMBER ...]");
            return 2;
        }
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            foreach (string number in args)
            {
                Console.WriteLine(Read(number.TrimStart('#')));
                Console.WriteLine();
            }
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    private static string Read(string number)
    {
        JsonNode ticket = JsonNode.Parse(Gh("issue", "view", number, "--json", "number,title,state,labels,milestone,body,comments"))
            ?? throw new InvalidOperationException($"gh issue view {number} printed no ticket.");
        string labels = string.Join(", ", ticket["labels"]!.AsArray().Select(label => label!["name"]!.ToString()));
        string milestone = ticket["milestone"] is { } given ? given["title"]!.ToString() : "none";
        string body = ticket["body"]?.ToString() is { Length: > 0 } text ? text : "(no body)";
        var lines = new List<string>
        {
            $"==== #{ticket["number"]} {ticket["title"]}",
            $"state: {ticket["state"]}   labels: {(labels.Length > 0 ? labels : "none")}   milestone: {milestone}",
            "",
            body,
        };
        JsonArray comments = ticket["comments"]!.AsArray();
        lines.Add("");
        lines.Add($"---- {comments.Count} comment(s)");
        for (int index = 0; index < comments.Count; index++)
        {
            JsonNode comment = comments[index]!;
            lines.Add("");
            lines.Add($"---- comment {index + 1} of {comments.Count}: {comment["author"]!["login"]}, {comment["createdAt"]}");
            lines.Add(comment["body"]!.ToString());
        }
        lines.Add($"==== end of #{ticket["number"]}");
        return string.Join("\n", lines);
    }

    /// <summary>Runs gh with <paramref name="arguments"/> and gives what it printed; it throws with gh's error when gh fails.</summary>
    private static string Gh(params string[] arguments)
    {
        var start = new ProcessStartInfo("gh")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);
        using Process gh = Process.Start(start) ?? throw new InvalidOperationException("gh could not be started.");
        Task<string> error = gh.StandardError.ReadToEndAsync();
        string output = gh.StandardOutput.ReadToEnd();
        gh.WaitForExit();
        if (gh.ExitCode != 0)
            throw new InvalidOperationException($"gh {string.Join(' ', arguments)} failed ({gh.ExitCode}): {error.Result.Trim()}");
        return output;
    }
}
