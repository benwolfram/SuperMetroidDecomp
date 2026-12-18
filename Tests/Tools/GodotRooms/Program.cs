using System.Runtime.InteropServices;

namespace GodotRooms;

/// <summary>
/// The Godot project's text checks, which read its sources and the extractor's and run nothing, one a run:
/// <code>dotnet run --project Tests/Tools/GodotRooms -- asset-manifest|check-named-files|check-types-fed|check-audio|check-languages [assets folder]|check-scenes|check-translations|check-value-kinds|check-words</code>
/// A check prints "0 problems" and ends with 0 when it finds none; asset-manifest writes Engine/content/asset-manifest.md.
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
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
            return args switch
            {
                ["asset-manifest"] => AssetManifest.Run(),
                ["check-named-files"] => NamedFiles.Run(),
                ["check-types-fed"] => TypesFed.Run(),
                ["check-audio"] => Audio.Run(),
                ["check-languages", .. string[] rest] when rest.Length <= 1 => Languages.Run(rest),
                ["check-scenes"] => Scenes.Run(),
                ["check-translations"] => Translations.Run(),
                ["check-value-kinds"] => ValueKinds.Run(),
                ["check-words"] => Words.Run(),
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
        Console.Error.WriteLine("usage: dotnet run --project Tests/Tools/GodotRooms -- asset-manifest|check-named-files|check-types-fed|check-audio|"
                                + "check-languages [assets folder]|check-scenes|check-translations|check-value-kinds|check-words");
        return 2;
    }
}
