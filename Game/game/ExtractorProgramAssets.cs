#if !GODOT_ANDROID
using System.Diagnostics;
using Rebirth.Json;
using Engine.Content;
using Godot;

namespace Game;

/// <summary>
/// Makes this game's assets from the player's own ROM on a computer, by running the asset extractor's program that
/// ships beside the game (<c>SuperMetroidRebirthAssets</c>). The game carries nothing of the extractor: it starts the
/// program, reads its reports line by line and shows them on the setup screen. The program ends itself if the game
/// goes away while it works.
/// </summary>
public sealed class ExtractorProgramAssets : ExtractorAssets
{
    /// <summary>
    /// The exit code by which the program says the file it was given is not the supported ROM (#4672), its error the
    /// name among the setup's words of those that say why (#4834).
    /// </summary>
    private const int NotTheRom = 4;

    /// <summary>The program's version, asked of it once.</summary>
    private readonly Lazy<string> _version = new(() => Ask("--version", "its version"));

    /// <inheritdoc/>
    public override string Version => _version.Value;

    /// <summary>The extractor's program, beside the game's executable.</summary>
    private static string Program
    {
        get
        {
            string folder = Path.GetDirectoryName(OS.GetExecutablePath())
                ?? throw new InvalidOperationException("The game's executable has no folder.");
            string program = Path.Combine(folder, OperatingSystem.IsWindows() ? "SuperMetroidRebirthAssets.exe" : "SuperMetroidRebirthAssets");
            if (!File.Exists(program))
                throw new FileNotFoundException($"The program that makes the game's assets is not beside the game: {program}", program);
            return program;
        }
    }

    /// <inheritdoc/>
    /// <remarks>The program prints them as one object of JSON, each language's words by name under its name.</remarks>
    /// <exception cref="JsonReadException">What it prints is not that, or gives a name twice.</exception>
    protected override IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> SetupWords()
    {
        var reader = new JsonReader(Ask("--setup-words", "the setup's words"));
        var languages = new SortedDictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        reader.BeginObject();
        while (reader.NextProperty(out string language))
        {
            var words = new Dictionary<string, string>(StringComparer.Ordinal);
            reader.BeginObject();
            while (reader.NextProperty(out string name))
            {
                if (!words.TryAdd(name, reader.ReadString()))
                    throw reader.Twice();
            }

            if (!languages.TryAdd(language, words))
                throw reader.Twice();
        }

        reader.End();
        return languages;
    }

    /// <inheritdoc/>
    public override void Make(string source, string folder, Engine.Shared.GameText words, IProgress<MakingProgress> steps)
    {
        var bar = new Bar(words, steps);
        using Process program = Start(source, folder);
        System.Threading.Tasks.Task<string> errors = program.StandardError.ReadToEndAsync();
        while (program.StandardOutput.ReadLine() is { } line)
        {
            var report = new RebirthAssetsProgress();
            try
            {
                report.Deserialize(line);
            }
            catch (JsonReadException failure)
            {
                throw new InvalidDataException($"The asset program printed a line that is no report: {line}", failure);
            }

            bar.Report(report.Doing, report.Part, report.Parts, report.Files);
        }

        program.WaitForExit();
        if (program.ExitCode == NotTheRom)
            throw new WrongSourceException(words.Get(errors.Result.Trim()));
        if (program.ExitCode != 0)
            throw new InvalidOperationException($"The asset program failed (exit code {program.ExitCode}).\n{errors.Result}");
    }

    /// <summary>Asks the program for what <paramref name="argument"/> asks it, which <paramref name="what"/> says, and gives its answer.</summary>
    private static string Ask(string argument, string what)
    {
        using Process program = Start(argument);
        System.Threading.Tasks.Task<string> errors = program.StandardError.ReadToEndAsync();
        string answer = program.StandardOutput.ReadToEnd().Trim();
        program.WaitForExit();
        if (program.ExitCode != 0 || answer.Length == 0)
            throw new InvalidOperationException($"The asset program did not say {what} (exit code {program.ExitCode}).\n{errors.Result}");
        return answer;
    }

    /// <summary>
    /// Starts the program with <paramref name="arguments"/>, its output read by the game as UTF-8, as the program writes it, and its input held open for
    /// as long as the game keeps it: the program ends itself when that closes.
    /// </summary>
    private static Process Start(params string[] arguments)
    {
        var start = new ProcessStartInfo(Program)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8,
        };
        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);
        return Process.Start(start) ?? throw new InvalidOperationException($"The asset program could not be started: {start.FileName}");
    }
}
#endif
