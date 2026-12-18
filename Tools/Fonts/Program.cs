using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Fonts;

/// <summary>
/// The tools of the game's lettering, one command a run, from anywhere in the working tree:
/// <code>dotnet run --project Tools/Fonts -- add-accents|write-styles</code>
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
            string root = Path.GetFullPath(Path.Combine(Here(), "..", ".."));
            switch (args)
            {
                case ["add-accents"]:
                    AddAccents.Run(root);
                    return 0;
                case ["write-styles"]:
                    WriteStyles.Run(root);
                    return 0;
                default:
                    Console.Error.WriteLine("usage: dotnet run --project Tools/Fonts -- add-accents|write-styles");
                    return 2;
            }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>The folder of this program's source, Tools/Fonts.</summary>
    private static string Here([CallerFilePath] string file = "") =>
        Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The program's own folder is unknown.");
}
