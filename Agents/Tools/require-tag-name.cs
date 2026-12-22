// Claude Code PreToolUse hook: refuses a shell command that makes a tag whose name is neither a full version nor an
// unstable build's: `git tag NAME`, with or without -a/-s/-m and the like.
//
// The owner's rule (2026-12-14): a tag is a full version (vX.Y.Z) or an unstable build of one (vX.Y.Z-unstable.N), and
// nothing else; the word for a test build is now "unstable". In the owner's words: "Add a hook to force us to only tag with
// full versions or test tags, but the new test word is "unstable" and not test, so like "*-unstable.1" or whatever". The
// push hook (.githooks/pre-push) refuses pushing such a tag; this refuses making one.
//
// A name that is no version at all (not v and a number) may be made: the owner's rule, 2026-12-21, "Then allow non version tags
// from branches that arent release or main". Which branch it is on is judged by the push hook, as it is pushed.
//
// It is a rule of this repository alone (the owner, 2026-12-15: "The hook is only supposed to apply to the SuperMetroidDecomp
// repo", the private one, named SuperMetroidDecomp-Private since 2026-12-18): a tag made in another, as our fork of Godot,
// whose engine builds have names of their own (docs/releases.md), is let be. Which repository a `git tag` is run in is the
// folder the command is in by then: the shell's, moved by each `cd` before it and by its own -C. A folder that cannot be told
// from the command's text, as one in a variable, is taken as this one.
//
// Reads the hook payload on stdin; prints a deny decision for a refused command and nothing otherwise.
//
//   dotnet run Agents/Tools/require-tag-name.cs
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return RequireTagName.Start();

internal static class RequireTagName
{
    /// <summary>The names a tag may have: vX.Y.Z, or vX.Y.Z-unstable.N with N from 1.</summary>
    private static readonly Regex Name = new(@"^v(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(-unstable\.[1-9]\d*)?\z");

    /// <summary>What a name that is a version, or is meant as one, begins with; any other is no version, and allowed.</summary>
    private static readonly Regex VersionLike = new(@"^v\d");

    /// <summary>A folder as a command names it: quoted, or a run of characters up to the end of the command.</summary>
    private const string PathPattern = @"(?:""[^""]*""|'[^']*'|[^\s;&|]+)";

    /// <summary>
    /// `git tag` where a command begins (the line's start, or after ;, &amp;, | or an opening bracket), and what follows it up
    /// to the end of the command: the words "git tag" within a message or a string are no command.
    /// </summary>
    private static readonly Regex GitTag = new(@"(?:^|[;&|(\n])\s*git(?:\.exe)?\s+(?<options>(?:-C\s+" + PathPattern + @"\s+|-c\s+" + PathPattern + @"\s+)*)tag\b(?<arguments>[^\n|;&]*)");

    /// <summary>`cd FOLDER` where a command begins, and the folder a `git` option -C names.</summary>
    private static readonly Regex ChangeFolder = new(@"(?:^|[;&|(\n])\s*cd\s+(?<folder>" + PathPattern + ")");
    private static readonly Regex GitFolder = new(@"-C\s+(" + PathPattern + ")");

    private static readonly Regex GitBashDrive = new(@"^/([A-Za-z])(?=/|$)");

    /// <summary>This repository, by the name its remote ends in.</summary>
    private const string Repository = "SuperMetroidDecomp-Private";

    /// <summary>Options of `git tag` that take a value, written apart from it.</summary>
    private static readonly HashSet<string> WithValue =
    [
        "-m", "--message", "-F", "--file", "-u", "--local-user", "--cleanup", "--sort", "--format", "--contains",
        "--no-contains", "--merged", "--no-merged", "--points-at", "--color", "--column", "-n",
    ];

    /// <summary>Options of `git tag` that list, check or delete tags rather than make one.</summary>
    private static readonly HashSet<string> NotMaking =
    [
        "-l", "--list", "-d", "--delete", "-v", "--verify", "-n", "--contains", "--no-contains", "--merged",
        "--no-merged", "--points-at", "--sort", "--format",
    ];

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

    private static string? Refusal(string input)
    {
        JsonNode? payload = JsonNode.Parse(input);
        string command = payload?["tool_input"]?["command"]?.ToString() ?? "";
        Match[] changes = ChangeFolder.Matches(command).ToArray();
        foreach (Match match in GitTag.Matches(command))
        {
            string? name = Made(match.Groups["arguments"].Value);
            string folder = payload?["cwd"]?.ToString() ?? "";
            IEnumerable<string> moves = changes.Where(change => change.Index < match.Index).Select(change => change.Groups["folder"].Value)
                .Concat(GitFolder.Matches(match.Groups["options"].Value).Select(option => option.Groups[1].Value));
            foreach (string to in moves)
                folder = Moved(folder, to);
            if (name is not null && VersionLike.IsMatch(name) && !Name.IsMatch(name) && IsHere(folder))
                return $"Refused: the tag \"{name}\" is neither a full version (vX.Y.Z) nor an unstable build of one "
                       + "(vX.Y.Z-unstable.N); the word for a test build is \"unstable\", not \"test\". The owner's rule, "
                       + "2026-12-14 (Agents/Tools/require-tag-name.cs; .githooks/pre-push refuses pushing one).";
        }
        return null;
    }

    /// <summary>The name of the tag `git tag` makes with these arguments, or none when it makes none.</summary>
    private static string? Made(string arguments)
    {
        string? name = null;
        bool skip = false;
        foreach (string word in Words(arguments))
        {
            if (skip)
            {
                skip = false;
                continue;
            }
            if (NotMaking.Contains(word))
                return null;
            if (WithValue.Contains(word))
            {
                skip = true;
                continue;
            }
            if (word.StartsWith('-'))
                continue;
            name ??= word;
        }
        return name;
    }

    /// <summary>
    /// The words of <paramref name="text"/> as a POSIX shell splits them: quotes kept together and taken away, a backslash
    /// escaping the next character outside single quotes. Text whose quote is never closed is split at its spaces instead.
    /// </summary>
    private static List<string> Words(string text)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        bool inWord = false;
        char quote = '\0';
        for (int at = 0; at < text.Length; at++)
        {
            char c = text[at];
            if (quote == '\'')
            {
                if (c == '\'')
                    quote = '\0';
                else
                    word.Append(c);
            }
            else if (quote == '"')
            {
                if (c == '"')
                    quote = '\0';
                else if (c == '\\' && at + 1 < text.Length && text[at + 1] is '"' or '\\' or '$' or '`')
                    word.Append(text[++at]);
                else
                    word.Append(c);
            }
            else if (char.IsWhiteSpace(c))
            {
                if (inWord)
                    words.Add(word.ToString());
                word.Clear();
                inWord = false;
            }
            else
            {
                inWord = true;
                if (c is '\'' or '"')
                    quote = c;
                else if (c == '\\' && at + 1 < text.Length)
                    word.Append(text[++at]);
                else
                    word.Append(c);
            }
        }
        if (quote != '\0')
            return [.. text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)];
        if (inWord)
            words.Add(word.ToString());
        return words;
    }

    /// <summary>The folder <paramref name="to"/>, as a shell in <paramref name="folder"/> names it: quoted or not, and /c/... as Git Bash writes C:/...</summary>
    private static string Moved(string folder, string to) =>
        Path.Combine(folder, GitBashDrive.Replace(to.Trim('"', '\''), "$1:"));

    /// <summary>Whether a tag made in <paramref name="folder"/> is this repository's: it is, unless the folder is in a repository of another name.</summary>
    private static bool IsHere(string folder)
    {
        if (!Directory.Exists(folder))
            return true;
        var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (string argument in new[] { "-C", folder, "remote", "get-url", "origin" })
            start.ArgumentList.Add(argument);
        using Process git = Process.Start(start) ?? throw new InvalidOperationException("git could not be started.");
        Task<string> error = git.StandardError.ReadToEndAsync();
        string output = git.StandardOutput.ReadToEnd();
        git.WaitForExit();
        _ = error.Result;
        if (git.ExitCode != 0)
            return true;
        string remote = output.Trim();
        if (remote.EndsWith(".git", StringComparison.Ordinal))
            remote = remote[..^4];
        return Regex.Split(remote, @"[/:\\]")[^1] == Repository;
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
