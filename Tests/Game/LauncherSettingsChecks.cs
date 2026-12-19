using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Engine.Configuration;
using Engine.Core;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests;

/// <summary>
/// Checks of the settings RecompLauncher shows on the game's page (#4672), as <c>recomplauncher.json</c> names them:
/// each writes one of the game's own settings into the options file, by its path in the configuration (#5253), as text
/// the game reads, with a value the game keeps as it is, and the launcher's default is the game's.
/// </summary>
public sealed class LauncherSettingsChecks
{
    /// <summary>The options file's layer the launcher writes into.</summary>
    private const string Layer = "Settings/";

    [Check]
    public void EverySettingTheLauncherShowsIsOneOfTheGamesWithItsChoicesAndDefault()
    {
        JsonElement settings = Manifest().GetProperty("settings");
        Expect.True(settings.GetArrayLength() > 0);
        foreach (JsonElement row in settings.EnumerateArray())
        {
            string id = row.GetProperty("id").GetString() ?? "";
            (string path, string fallback) = Default(row.GetProperty("defaults"));
            Expect.Equal(ReadAs(path, new Dictionary<string, string>()), fallback);
            foreach (JsonElement choice in row.GetProperty("choices").EnumerateArray())
            {
                (string chosenPath, string value) = Default(choice.GetProperty("set"));
                Expect.Equal(path, chosenPath);
                Expect.Equal(value, ReadAs(path, new Dictionary<string, string> { [path] = value }), $"{id}: \"{value}\" is not a value the game keeps as {path}.");
            }
        }
    }

    [Check]
    public void AnOptionsFileWrittenAsTheLauncherWritesItIsReadByTheGame()
    {
        string folder = Path.Combine(Path.GetTempPath(), "game-checks", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string file = Path.Combine(folder, "options.json");
            File.WriteAllText(file, """{ "Settings": { "DisplaySettings:Resolution": "1080", "DisplaySettings:FullScreen": "true", "DisplaySettings:Darkness": "35" } }""");
            Options options = Options.Load(file, new Dictionary<string, List<string>>());
            DisplaySettings display = options.ConfigurationOf(SettingNames.Now).Get<DisplaySettings>();
            Expect.Equal(1080, display.Resolution);
            Expect.True(display.FullScreen);
            Expect.Equal(35, display.Darkness);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>The game's <c>recomplauncher.json</c>.</summary>
    private static JsonElement Manifest()
    {
        string path = Engine.Tests.RepositoryFolder.Of("Game", "recomplauncher.json");
        return JsonDocument.Parse(File.ReadAllText(path)).RootElement.Clone();
    }

    /// <summary>
    /// The one key a setting's values name and the value given it, which is text in the options file: the launcher reads
    /// the value as JSON, so it is written quoted.
    /// </summary>
    private static (string Path, string Value) Default(JsonElement values)
    {
        JsonProperty only = values.EnumerateObject().Single();
        Expect.True(only.Name.StartsWith(Layer, StringComparison.Ordinal), $"{only.Name} is not in the options file's settings.");
        JsonElement written = JsonDocument.Parse(only.Value.GetString() ?? "").RootElement;
        Expect.Equal(JsonValueKind.String, written.ValueKind);
        return (only.Name[Layer.Length..], written.GetString() ?? "");
    }

    /// <summary>The setting at <paramref name="path"/>, a group and a setting of it, as the game reads it from <paramref name="kept"/>, written as text.</summary>
    private static string ReadAs(string path, Dictionary<string, string> kept)
    {
        var configuration = new ConfigurationRoot(kept, SettingNames.Now);
        string[] parts = path.Split(':');
        Expect.Equal(2, parts.Length);
        object group = parts[0] switch
        {
            nameof(DisplaySettings) => configuration.Get<DisplaySettings>(),
            nameof(AudioSettings) => configuration.Get<AudioSettings>(),
            nameof(ControlSettings) => configuration.Get<ControlSettings>(),
            nameof(PlaySettings) => configuration.Get<PlaySettings>(),
            nameof(TextSettings) => configuration.Get<TextSettings>(),
            _ => throw new CheckFailedException($"The game has no group of settings named {parts[0]}."),
        };
        PropertyInfo setting = group.GetType().GetProperty(parts[1], BindingFlags.Public | BindingFlags.Instance)
            ?? throw new CheckFailedException($"The game's {parts[0]} has no setting named {parts[1]}.");
        return setting.GetValue(group) switch
        {
            bool flag => flag ? "true" : "false",
            int whole => whole.ToString(CultureInfo.InvariantCulture),
            { } other => other.ToString() ?? "",
            null => "",
        };
    }
}
