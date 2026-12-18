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
// Reads the hook payload on stdin; prints a deny decision for a refused command and nothing otherwise.
//
//   dotnet run Agents/Tools/require-release-tag-push.cs
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return RequireReleaseTagPush.Start();

internal static class RequireReleaseTagPush
{
    /// <summary>`gh release create`, as a command line or as a list of arguments in a script.</summary>
    private static readonly Regex ReleaseCreate = new(@"\bgh(?:\.exe)?[""']?\s+release\s+create\b|[""']release[""']\s*,\s*[""']create[""']");

    /// <summary>`gh api` on the repository's tags.</summary>
    private static readonly Regex TagApi = new(@"\bgh(?:\.exe)?[""']?\s+api\b[^\n|;&]*(?:git/refs[^\n|;&]*refs/tags|git/tags)");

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
            if (ReleaseCreate.IsMatch(command) || TagApi.IsMatch(command))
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
