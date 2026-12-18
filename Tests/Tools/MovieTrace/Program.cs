using System.Runtime.InteropServices;

namespace MovieTrace;

/// <summary>
/// The movie tests' tools, one a run:
/// <code>dotnet run --project Tests/Tools/MovieTrace -- trace-layouts|cartridge-rooms|cartridge-progress|decode-trace &lt;trace folder&gt; [first update] [count]</code>
/// </summary>
internal static partial class Program
{
    /// <summary>Win32 SetErrorMode: keeps Windows from putting up a dialog over a failure.</summary>
    [LibraryImport("kernel32.dll")]
    private static partial uint SetErrorMode(uint errorMode);

    private static int Main(string[] args)
    {
        try
        {
            if (OperatingSystem.IsWindows())
                _ = SetErrorMode(0x0001 | 0x0002 | 0x8000);
            return args switch
            {
                ["trace-layouts"] => TraceLayouts.Run(),
                ["cartridge-rooms"] => CartridgeRooms.Run(),
                ["cartridge-progress"] => CartridgeProgress.Run(),
                ["decode-trace", .. string[] rest] => DecodeTrace.Run(rest),
                _ => Usage(),
            };
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    private static int Usage()
    {
        Console.Error.WriteLine("usage: dotnet run --project Tests/Tools/MovieTrace -- trace-layouts|cartridge-rooms|cartridge-progress|decode-trace <trace folder> [first update] [count]");
        return 2;
    }
}
