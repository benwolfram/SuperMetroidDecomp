// Runs a program on a desktop of its own, which is never shown, and waits for it to end.
//
// A Godot capture run started through it draws there, without taking the focus or showing over the owner's windows:
//
//   dotnet run Agents/Tools/on-hidden-desktop.cs -- <godot> --path Tests/Windows res://game_tests/fx_shots.tscn --windowed --resolution 1920x1080 -- --out=<dir>
//
// The desktop is a Windows desktop object named "HiddenShots" in the caller's window station, made the first time and
// kept for the session. The program's output goes where this tool's goes; its exit code is this tool's.
//
// Nobody plays a program on a desktop that is never shown, so it reads no controller: it is started with the SDL hints
// of Tools/no-controllers.json in its environment, which the SDL Godot reads controllers through takes over its own, and
// SDL opens none and runs no thread for them. A controller dropping off USB froze every Godot run that read controllers
// (#4754); one that reads none goes on.
#:property AllowUnsafeBlocks=true
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

return OnHiddenDesktop.Start(args);

internal static class OnHiddenDesktop
{
    private const string Desktop = "HiddenShots";
    private const uint DesktopAllAccess = 0x01FF;
    private const int StartfUseStdHandles = 0x00000100;
    private const uint Infinite = 0xFFFFFFFF;
    private const uint HandleFlagInherit = 1;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StartupInfo
    {
        public int Cb;
        public string? Reserved;
        public string? DesktopName;
        public string? Title;
        public int X, Y, XSize, YSize, XCountChars, YCountChars, FillAttribute, Flags;
        public short ShowWindow, Reserved2Size;
        public IntPtr Reserved2, StdInput, StdOutput, StdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInformation
    {
        public IntPtr Process, Thread;
        public int ProcessId, ThreadId;
    }

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateDesktopW(string name, IntPtr device, IntPtr devMode, uint flags, uint access, IntPtr attributes);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int which);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetHandleInformation(IntPtr handle, uint mask, uint flags);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateProcessW(string? application, StringBuilder commandLine, IntPtr processAttributes, IntPtr threadAttributes,
        bool inheritHandles, uint creationFlags, IntPtr environment, string? currentDirectory, ref StartupInfo startup, out ProcessInformation information);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetExitCodeProcess(IntPtr process, out uint code);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr handle);

    public static int Start(string[] args)
    {
        SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (args.Length < 1)
                throw new ArgumentException("usage: dotnet run Agents/Tools/on-hidden-desktop.cs -- <program> [arguments...]");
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
        if (CreateDesktopW(Desktop, IntPtr.Zero, IntPtr.Zero, 0, DesktopAllAccess, IntPtr.Zero) == IntPtr.Zero)
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"The hidden desktop \"{Desktop}\" could not be made or opened.");

        IntPtr[] handles = [GetStdHandle(-10), GetStdHandle(-11), GetStdHandle(-12)];
        foreach (IntPtr handle in handles)
        {
            // The program writes where this tool writes: its standard handles are handed down.
            if (handle != IntPtr.Zero && handle != new IntPtr(-1) && !SetHandleInformation(handle, HandleFlagInherit, HandleFlagInherit))
                throw new Win32Exception(Marshal.GetLastWin32Error(), "A standard handle could not be handed down.");
        }
        var startup = new StartupInfo
        {
            Cb = Marshal.SizeOf<StartupInfo>(),
            DesktopName = Desktop,
            Flags = StartfUseStdHandles,
            StdInput = handles[0],
            StdOutput = handles[1],
            StdError = handles[2],
        };

        // The program is handed this tool's environment, with the hints that keep it from reading controllers.
        string hints = Path.Combine(ToolsFolder(), "..", "..", "Tools", "no-controllers.json");
        using (JsonDocument read = JsonDocument.Parse(File.ReadAllText(hints, Encoding.UTF8)))
        {
            if (read.RootElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"{hints} holds no hints.");
            foreach (JsonProperty hint in read.RootElement.EnumerateObject())
                Environment.SetEnvironmentVariable(hint.Name, hint.Value.GetString());
        }

        var command = new StringBuilder(CommandLine(args));
        string shown = command.ToString();
        if (!CreateProcessW(null, command, IntPtr.Zero, IntPtr.Zero, true, 0, IntPtr.Zero, null, ref startup, out ProcessInformation information))
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"The program could not be started on the hidden desktop: {shown}");
        try
        {
            if (WaitForSingleObject(information.Process, Infinite) != 0)
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Waiting for the program on the hidden desktop failed.");
            if (!GetExitCodeProcess(information.Process, out uint code))
                throw new Win32Exception(Marshal.GetLastWin32Error(), "The program's exit code could not be read.");
            return unchecked((int)code);
        }
        finally
        {
            CloseHandle(information.Thread);
            CloseHandle(information.Process);
        }
    }

    /// <summary>The folder this tool's file is in, Agents/Tools: the hints are in the repository's Tools.</summary>
    private static string ToolsFolder([System.Runtime.CompilerServices.CallerFilePath] string file = "") =>
        Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The tool's own folder is unknown.");

    /// <summary>
    /// The arguments as one Windows command line, each quoted as the C runtime reads it back: in quotes where it holds a
    /// space or a tab or is empty, its backslashes doubled before a quote.
    /// </summary>
    private static string CommandLine(IEnumerable<string> arguments)
    {
        var line = new StringBuilder();
        foreach (string argument in arguments)
        {
            if (line.Length > 0)
                line.Append(' ');
            bool quoted = argument.Length == 0 || argument.Contains(' ') || argument.Contains('\t');
            if (quoted)
                line.Append('"');
            int backslashes = 0;
            foreach (char c in argument)
            {
                if (c == '\\')
                {
                    backslashes++;
                    continue;
                }
                if (c == '"')
                {
                    line.Append('\\', backslashes * 2 + 1).Append('"');
                    backslashes = 0;
                    continue;
                }
                line.Append('\\', backslashes).Append(c);
                backslashes = 0;
            }
            line.Append('\\', quoted ? backslashes * 2 : backslashes);
            if (quoted)
                line.Append('"');
        }
        return line.ToString();
    }
}
