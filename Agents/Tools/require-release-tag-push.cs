// Claude Code PreToolUse hook: refuses a shell command that makes a tag on GitHub without pushing it: `gh release
// create`, which makes the release's tag on GitHub when it does not exist, and `gh api` on the repository's tags
// (`git/refs` with `refs/tags`, or `git/tags`).
//
// The owner's rule (2026-12-10): a release is tagged on its release branch, never on main. In the owner's words: "I want
// to start blocking pushing version tags to main because in every instance I said to push from the branch", and "-test
// tags on main should still be allowed" (a test tag is an unstable build's now, vX.Y.Z-unstable.N: the owner's word,
// 2026-12-14). The push hook (.githooks/pre-push) refuses a release tag on a commit of main; a tag made on GitHub is never
// pushed and so is never checked. A tag is pushed with git, and the push of a release tag makes the release
// (.github/workflows/release.yml), so nothing needs these commands.
//
// It is a rule of this repository alone, private and public (the owner, 2026-12-20: "It does apply to SuperMetroidDecomp alone, it
// shouldn't fire on anything else"): a release made in another, as our fork of SMEDIT, is let be. Which repository a command is
// for is the one it names (-R, --repo, or `gh api repos/OWNER/NAME`), and else that of the folder it is in by then: the shell's,
// moved by each `cd` before it. One that cannot be told is taken as this one.
//
// Reads the hook payload on stdin; prints a deny decision for a refused command and nothing otherwise.
//
//   dotnet run Agents/Tools/require-release-tag-push.cs
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return RequireReleaseTagPush.Start();

internal static class RequireReleaseTagPush
{
    /// <summary>`gh release create`, as a command line or as a list of arguments in a script.</summary>
    private static readonly Regex ReleaseCreate = new(@"\bgh(?:\.exe)?[""']?\s+release\s+create\b[^\n|;&]*|[""']release[""']\s*,\s*[""']create[""']");

    /// <summary>`gh api` on the repository's tags.</summary>
    private static readonly Regex TagApi = new(@"\bgh(?:\.exe)?[""']?\s+api\b[^\n|;&]*(?:git/refs[^\n|;&]*refs/tags|git/tags)[^\n|;&]*");

    /// <summary>The repository a command names, OWNER/NAME.</summary>
    private static readonly Regex Named = new(@"(?:\s-R[\s=]*|\s--repo[\s=]+)[""']?(?:[\w.-]+/)?[\w.-]+/(?<name>[\w.-]+)|\brepos/[\w.-]+/(?<name>[\w.-]+)");

    /// <summary>`cd FOLDER` where a command begins.</summary>
    private static readonly Regex ChangeFolder = new(@"(?:^|[;&|(\n])\s*cd\s+(?<folder>""[^""]*""|'[^']*'|[^\s;&|]+)");

    private static readonly Regex GitBashDrive = new(@"^/([A-Za-z])(?=/|$)");

    /// <summary>This repository, by the names it has on GitHub: the private one, and the public one made of it.</summary>
    private static readonly string[] Repository = ["SuperMetroidDecomp-Private", "SuperMetroidDecomp"];

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start()
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            JsonNode? payload = JsonNode.Parse(Console.In.ReadToEnd());
            string command = payload?["tool_input"]?["command"]?.ToString() ?? "";
            string folder = payload?["cwd"]?.ToString() ?? "";
            if (ReleaseCreate.Matches(command).Concat(TagApi.Matches(command)).Any(made => IsHere(made, command, folder)))
                Deny("Refused: a tag is not made on GitHub (`gh release create`, `gh api` on tags). Push it with git, where "
                     + ".githooks/pre-push checks it: a release tag (vX.Y.Z) is pushed from its release branch, never on a "
                     + "commit of main; an unstable build's tag (vX.Y.Z-unstable.N) may be on main. The pushed tag makes the release "
                     + "(.github/workflows/release.yml). The owner's rule, 2026-12-10 (Agents/Tools/require-release-tag-push.cs).");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Whether the command <paramref name="made"/> of <paramref name="command"/>, begun in <paramref name="folder"/>, is for this repository.</summary>
    private static bool IsHere(Match made, string command, string folder)
    {
        if (Named.Match(made.Value) is { Success: true } named)
            return Repository.Contains(named.Groups["name"].Value, StringComparer.OrdinalIgnoreCase);
        foreach (Match change in ChangeFolder.Matches(command).Where(change => change.Index < made.Index))
            folder = Path.Combine(folder, GitBashDrive.Replace(change.Groups["folder"].Value.Trim('"', '\''), "$1:"));
        if (!Directory.Exists(folder))
            return true;
        var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (string argument in new[] { "-C", folder, "remote", "get-url", "origin" })
            start.ArgumentList.Add(argument);
        using Process git = Process.Start(start) ?? throw new InvalidOperationException("git could not be started.");
        Task<string> error = git.StandardError.ReadToEndAsync();
        string remote = git.StandardOutput.ReadToEnd().Trim();
        git.WaitForExit();
        _ = error.Result;
        if (git.ExitCode != 0)
            return true;
        if (remote.EndsWith(".git", StringComparison.Ordinal))
            remote = remote[..^4];
        return Repository.Contains(Regex.Split(remote, @"[/:\\]")[^1], StringComparer.OrdinalIgnoreCase);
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
