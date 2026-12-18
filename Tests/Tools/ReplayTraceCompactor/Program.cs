using System.Runtime.InteropServices;

namespace SuperMetroid.ReplayTraceCompactor;

/// <summary>
/// Compacts a movie's full native capture into the committed replay trace (<c>csharp/test-fixtures/replay-traces</c>)
/// the Godot movie tests read, in the layout <c>layouts.json</c> keeps that movie in; and checks the committed traces
/// against <c>layouts.json</c>.
/// </summary>
/// <remarks>
/// Usage: <c>ReplayTraceCompactor --compact SOURCE_DIR DEST_DIR</c> writes the compact trace of the full capture in
/// SOURCE_DIR into DEST_DIR (absent or empty) and verifies it record by record against the capture.
/// <c>ReplayTraceCompactor --check-layouts TRACES_DIR</c> checks that every trace in TRACES_DIR was packed with the
/// layout <c>layouts.json</c> gives, by hash and size. <c>Tests/Tools/MovieTrace</c> (trace-layouts) writes the Godot
/// tests' copy of the layouts from the same file.
/// </remarks>
internal static partial class Program
{
    /// <summary>The command line this tool accepts.</summary>
    private const string Usage =
        "Usage: ReplayTraceCompactor --compact SOURCE_DIR DEST_DIR | ReplayTraceCompactor --check-layouts TRACES_DIR";

    /// <summary>Win32 SetErrorMode: keeps Windows from putting up a dialog over a failure.</summary>
    [LibraryImport("kernel32.dll")]
    private static partial uint SetErrorMode(uint errorMode);

    /// <summary>Runs one command behind the no-dialog process boundary and returns a failing exit code on error.</summary>
    private static int Main(string[] args)
    {
        if (OperatingSystem.IsWindows())
            _ = SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            IReadOnlyList<TraceLayout> layouts = TraceLayout.Load(Path.Combine(AppContext.BaseDirectory, "layouts.json"));
            switch (args)
            {
                case ["--compact", string source, string destination]:
                {
                    CompactManifest manifest = Compactor.Compact(source, destination, layouts);
                    long bytes = Directory.EnumerateFiles(destination).Sum(path => new FileInfo(path).Length);
                    Console.WriteLine($"Compacted {manifest.RecordCount} checkpoints with layout {manifest.Layout} " +
                        $"({manifest.PayloadBytes} WRAM bytes per record) into {destination}: {bytes} bytes; round trip verified.");
                    return 0;
                }
                case ["--check-layouts", string traces]:
                    Console.WriteLine($"{Compactor.CheckLayouts(traces, layouts)} traces agree with layouts.json.");
                    return 0;
                default:
                    Console.Error.WriteLine(Usage);
                    return 2;
            }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }
}
