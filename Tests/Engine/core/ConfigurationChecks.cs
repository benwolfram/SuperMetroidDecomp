using Engine.Configuration;
using Engine.Core;
using Engine.Tests.Content;
using Engine.World;

namespace Engine.Tests.Core;

/// <summary>
/// Checks of the player's configuration (#5253): a group of settings read as its section, each setting its default where
/// none is held; written with only what it changes; a value that cannot be one of its setting's said so; a group read
/// kept until a value is set; the names kept before moved once; and the configuration kept with the options, which
/// neither beginning a game nor loading one changes.
/// </summary>
public sealed class ConfigurationChecks
{
    /// <summary>A choice of <see cref="Sample"/>'s.</summary>
    public enum Shade
    {
        /// <summary>The first, its default.</summary>
        Light,

        /// <summary>The other.</summary>
        Dark,
    }

    /// <summary>A group of settings of each kind the configuration holds.</summary>
    public sealed record Sample
    {
        /// <summary>On by default.</summary>
        public bool Flag { get; init; } = true;

        /// <summary>A whole number, none by default.</summary>
        public int Number { get; init; }

        /// <summary>Text, none by default.</summary>
        public string? Text { get; init; }

        /// <summary>A choice.</summary>
        public Shade Shade { get; init; }

        /// <summary>Values by their paths beneath it.</summary>
        public IReadOnlyDictionary<string, string> Places { get; init; } = new Dictionary<string, string>();
    }

    private static ConfigurationRoot Root(Dictionary<string, string> values) => new(values, static (key, value) => (key, value));

    [Check]
    public void AGroupIsItsSectionWithEachSettingsDefaultWhereNoneIsHeld()
    {
        Sample read = Root(new() { ["Sample:Number"] = "7", ["Sample:Shade"] = "Dark", ["Sample:Places:a:b"] = "1", ["Other:Number"] = "9" }).Get<Sample>();
        Expect.True(read.Flag, "the flag is its default");
        Expect.Equal(7, read.Number);
        Expect.True(read.Text is null, "no text");
        Expect.Equal(Shade.Dark, read.Shade);
        Expect.Equal("1", read.Places["a:b"]);
        Expect.Equal(9, Root(new() { ["Other:Number"] = "9" }).GetValue("Other:Number", 0));
    }

    [Check]
    public void AGroupIsWrittenWithOnlyWhatItChanges()
    {
        var values = new Dictionary<string, string>();
        ConfigurationRoot configuration = Root(values);
        configuration.Update<Sample>(sample => sample with { Number = 3, Places = new Dictionary<string, string> { ["x"] = "y" } });
        Expect.Equal(2, values.Count);
        Expect.Equal("3", values["Sample:Number"]);
        Expect.Equal("y", values["Sample:Places:x"]);
        Expect.False(values.ContainsKey("Sample:Flag"), "a setting left as its default is not written");
        configuration.Update<Sample>(sample => sample with { Places = new Dictionary<string, string>() });
        Expect.False(values.ContainsKey("Sample:Places:x"), "a value taken from a dictionary is taken from the configuration");
    }

    [Check]
    public void AValueThatCannotBeReadSaysSo()
    {
        foreach ((string key, string value) in new[] { ("Sample:Flag", "maybe"), ("Sample:Number", "seven"), ("Sample:Shade", "Grey") })
        {
            try
            {
                _ = Root(new() { [key] = value }).Get<Sample>();
            }
            catch (InvalidDataException wrong)
            {
                Expect.True(wrong.Message.Contains(key, StringComparison.Ordinal), wrong.Message);
                continue;
            }

            throw new CheckFailedException($"\"{value}\" is read as {key}");
        }
    }

    [Check]
    public void AGroupReadIsKeptUntilAValueIsSet()
    {
        ConfigurationRoot configuration = Root([]);
        Sample first = configuration.Get<Sample>();
        Expect.True(ReferenceEquals(first, configuration.Get<Sample>()), "read again, it is the same");
        configuration["Sample:Number"] = "4";
        Expect.Equal(4, configuration.Get<Sample>().Number);
    }

    [Check]
    public void AValueKeptByAFormerNameIsMovedOnce()
    {
        var values = new Dictionary<string, string> { ["old"] = "5", ["gone"] = "off", ["Sample:Text"] = "kept" };
        var configuration = new ConfigurationRoot(values, static (key, value) => key switch
        {
            "old" => ("Sample:Number", value),
            "gone" => null,
            _ => (key, value),
        });
        Expect.Equal(5, configuration.Get<Sample>().Number);
        Expect.Equal("kept", configuration.Get<Sample>().Text);
        Expect.False(values.ContainsKey("old") || values.ContainsKey("gone"), "the former names are gone");
    }

    [Check]
    public void NeitherBeginningAGameNorLoadingASaveChangesTheConfiguration()
    {
        using var game = new StandInGame();
        GameSession session = game.Session;
        session.Configuration["Sample:Flag"] = "false";
        SaveData save = SaveData.Capture(session, "b", "West");

        session.Configuration["Sample:Flag"] = "true";
        session.BeginAgain();
        Expect.True(session.Configuration.Get<Sample>().Flag, "beginning again");
        save.ApplyTo(session);
        Expect.True(session.Configuration.Get<Sample>().Flag, "loading a save");
        session.Player.Free();
    }

    [Check]
    public void TheConfigurationIsKeptInTheOptionsFile()
    {
        using var assets = new TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        Options options = Options.Load(file, new Dictionary<string, List<string>>());
        options.ConfigurationOf(static (key, value) => (key, value)).Update<Sample>(sample => sample with { Number = 30 });
        options.Save();

        Options read = Options.Load(file, new Dictionary<string, List<string>>());
        Expect.Equal(30, read.ConfigurationOf(static (key, value) => (key, value)).Get<Sample>().Number);
    }
}
