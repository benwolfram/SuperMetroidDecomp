// Installs the reviewed read-only observation hook in a pinned private Snes9x clone.
//
//   dotnet run Tests/Tools/SmvNativeCapture/Instrument.cs -- <Snes9x source folder>
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

return Instrument.Start(args);

internal static class Instrument
{
    private const string BoundaryHookV1 =
        "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||\n"
        + "            (Registers.PB == 0x80 && (Registers.PCw == 0x9496 || Registers.PCw == 0x9459 || Registers.PCw == 0x8338)))\n"
        + "            RidleyObserveBoundary(Registers.PBPC);\n";
    private const string MessageBoxCondition = "(Registers.PB == 0x85 && Registers.PCw == 0x8080)";
    private const string BoundaryHookV2 =
        "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||\n"
        + "            (Registers.PB == 0x80 && (Registers.PCw == 0x9496 || Registers.PCw == 0x9459 || Registers.PCw == 0x8338)) ||\n"
        + "            " + MessageBoxCondition + ")\n"
        + "            RidleyObserveBoundary(Registers.PBPC);\n";
    private const string MessageBoxReturnCondition = "(Registers.PB == 0x85 && Registers.PCw == 0x80ba)";
    private const string BoundaryHook =
        "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||\n"
        + "            (Registers.PB == 0x80 && (Registers.PCw == 0x9496 || Registers.PCw == 0x9459 || Registers.PCw == 0x8338)) ||\n"
        + "            " + MessageBoxCondition + " ||\n"
        + "            " + MessageBoxReturnCondition + ")\n"
        + "            RidleyObserveBoundary(Registers.PBPC);\n";

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (args.Length != 1)
                throw new ArgumentException("usage: dotnet run Tests/Tools/SmvNativeCapture/Instrument.cs -- <Snes9x source folder>");
            Install(args[0]);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>A source file's text, every end of line "\n"; its bytes kept as they are.</summary>
    private static string Read(string path) => File.ReadAllText(path, Encoding.Latin1).Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');

    /// <summary>A source file written with the system's own ends of line.</summary>
    private static void Write(string path, string text) => File.WriteAllText(path, text.Replace("\n", Environment.NewLine, StringComparison.Ordinal), Encoding.Latin1);

    private static int Count(string text, string part)
    {
        int count = 0;
        for (int at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    private static void Install(string source)
    {
        var start = new ProcessStartInfo("git") { UseShellExecute = false, RedirectStandardOutput = true };
        foreach (string argument in new[] { "-C", source, "rev-parse", "HEAD" })
            start.ArgumentList.Add(argument);
        using (Process git = Process.Start(start) ?? throw new InvalidOperationException("git could not be started."))
        {
            string sha = git.StandardOutput.ReadToEnd().Trim();
            git.WaitForExit();
            if (git.ExitCode != 0)
                throw new InvalidOperationException($"git rev-parse failed ({git.ExitCode}).");
            if (sha != "913b75d07c6e8d54e966e2c4a79d7c55428007df")
                throw new InvalidOperationException("Use the pinned Snes9x 1.60 source revision");
        }
        string path = Path.Combine(source, "cpuexec.cpp");
        string text = Read(path);
        if (!text.Contains("RidleyObserveBoundary", StringComparison.Ordinal))
        {
            const string declaration = "static inline void S9xReschedule (void);";
            const string instruction = "\t\tuint8\t\t\t\tOp;";
            if (Count(text, declaration) != 1 || Count(text, instruction) != 1)
                throw new InvalidDataException("Unexpected CPU execution source layout");
            text = text.Replace(declaration, declaration + "\nextern void RidleyObserveBoundary(unsigned pc);", StringComparison.Ordinal);
            text = text.Replace(instruction, BoundaryHook + instruction, StringComparison.Ordinal);
            Write(path, text);
        }
        if (!text.Contains(MessageBoxCondition, StringComparison.Ordinal))
        {
            // Revision two also observes MessageBox_Routine entry ($85:8080). Its frame proves how many lag frames the
            // dispatch spent before the box's own controller reads.
            if (Count(text, BoundaryHookV1) != 1)
                throw new InvalidDataException("Unexpected instrumented boundary hook");
            text = text.Replace(BoundaryHookV1, BoundaryHookV2, StringComparison.Ordinal);
            Write(path, text);
        }
        if (!text.Contains(MessageBoxReturnCondition, StringComparison.Ordinal))
        {
            // Revision three also observes MessageBox_Routine's common return ($85:80BA). A dispatch can keep running after
            // the box closes (a save writes SRAM), so only this frame separates the box's own frames from the dispatch's
            // later lag frames.
            if (Count(text, BoundaryHookV2) != 1)
                throw new InvalidDataException("Unexpected revision-two boundary hook");
            text = text.Replace(BoundaryHookV2, BoundaryHook, StringComparison.Ordinal);
            Write(path, text);
        }
        if (!text.Contains("RidleyObserveInstruction", StringComparison.Ordinal))
        {
            // Optional execution trace: a single flag test per instruction when inactive.
            const string declaration = "extern void RidleyObserveBoundary(unsigned pc);";
            const string boundary = "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||";
            if (Count(text, declaration) != 1 || Count(text, boundary) != 1)
                throw new InvalidDataException("Unexpected instrumented CPU execution source layout");
            text = text.Replace(declaration, declaration + "\nextern bool RidleyTraceActive;\nextern void RidleyObserveInstruction(unsigned pc);", StringComparison.Ordinal);
            text = text.Replace(boundary, "        if (RidleyTraceActive)\n            RidleyObserveInstruction(Registers.PBPC);\n" + boundary, StringComparison.Ordinal);
            Write(path, text);
        }
        // Current MSVC requires associative-container comparators to be const.
        (string File, string Original, string Replacement)[] changes =
        [
            ("conffile.cpp", "section_then_key_less::operator()(const ConfigEntry &a, const ConfigEntry &b) {", "section_then_key_less::operator()(const ConfigEntry &a, const ConfigEntry &b) const {"),
            ("conffile.h", "bool operator()(const ConfigEntry &a, const ConfigEntry &b);", "bool operator()(const ConfigEntry &a, const ConfigEntry &b) const;"),
            ("conffile.h", "bool operator()(const ConfigEntry &a, const ConfigEntry &b){", "bool operator()(const ConfigEntry &a, const ConfigEntry &b) const{"),
        ];
        foreach ((string file, string original, string replacement) in changes)
        {
            string changed = Path.Combine(source, file);
            string content = Read(changed);
            if (content.Contains(original, StringComparison.Ordinal))
            {
                if (Count(content, original) != 1)
                    throw new InvalidDataException("Ambiguous compiler compatibility patch");
                Write(changed, content.Replace(original, replacement, StringComparison.Ordinal));
            }
            else if (!content.Contains(replacement, StringComparison.Ordinal))
                throw new InvalidDataException("Unexpected configuration comparator source");
        }
    }
}
