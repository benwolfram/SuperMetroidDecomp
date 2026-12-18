// Claude Code PreToolUse hook: refuses a shell command that runs `dotnet build` directly, so every build goes through
// Tools/build.ps1, the one sanctioned build entry point, which builds once and prints the errors once (#1530).
//
// Reads the hook payload on stdin; prints a deny decision for a direct build and nothing otherwise.
//
//   dotnet run Agents/Tools/require-build-script.cs
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

return RequireBuildScript.Start();

internal static class RequireBuildScript
{
    private static readonly Regex Direct = new(@"\bdotnet(?:\.exe)?[""']?\s+build\b");
    private static readonly Regex ThroughScript = new(@"[Tt]ools[\\/]build\.ps1");

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start()
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            JsonNode? payload = JsonNode.Parse(Console.In.ReadToEnd());
            string command = payload?["tool_input"]?["command"]?.GetValue<string>() ?? "";
            if (Direct.IsMatch(command) && !ThroughScript.IsMatch(command))
                Deny("Build with `pwsh -File Tools/build.ps1 [project or solution] [dotnet build arguments...]` instead of "
                     + "`dotnet build`: it builds once, keeps the full output in a log and prints the errors once.");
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
