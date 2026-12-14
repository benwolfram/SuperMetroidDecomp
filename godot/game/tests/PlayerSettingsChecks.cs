using System.Reflection;
using Engine.Core;
using Engine.Tests;
using Engine.Tests.Content;
using Game.Settings;

namespace Game.Tests;

/// <summary>Checks of the game's own settings: their defaults, the bounds they are kept in, and how the darkness follows the lights.</summary>
public sealed class PlayerSettingsChecks
{
    [Check]
    public void WithNothingSetTheLightsAndEffectsAreOnAtTheDefaultDarknessAndTheEndingTakesTheTimePlayed()
    {
        var settings = new LayeredSettings(new Dictionary<string, string>());
        Expect.True(PlayerSettings.Lights.In(settings));
        Expect.True(PlayerSettings.Effects3D.In(settings));
        Expect.Equal(40, PlayerSettings.Darkness.In(settings));
        Expect.Equal(0.8f, PlayerSettings.DarknessShare(settings));
        Expect.True(PlayerSettings.EndingTime.In(settings) is null);
    }

    [Check]
    public void WithNothingSetHapticsAreOnUntilTurnedOff()
    {
        var layer = new Dictionary<string, string>();
        var settings = new LayeredSettings(layer);
        Expect.True(PlayerSettings.Haptics.In(settings));
        PlayerSettings.Haptics.Set(layer, false);
        Expect.False(PlayerSettings.Haptics.In(settings));
    }

    [Check]
    public void TheDarknessIsNoneWhileTheLightsAreOffAndItsShareOtherwise()
    {
        var layer = new Dictionary<string, string>();
        var settings = new LayeredSettings(layer);
        PlayerSettings.Darkness.Set(layer, 20);
        Expect.Equal(0.4f, PlayerSettings.DarknessShare(settings));
        PlayerSettings.Darkness.Set(layer, 100);
        Expect.Equal(2f, PlayerSettings.DarknessShare(settings));
        PlayerSettings.Lights.Set(layer, false);
        Expect.Equal(0f, PlayerSettings.DarknessShare(settings));
        Expect.Equal(100, PlayerSettings.Darkness.In(settings));
    }

    [Check]
    public void TheRendererIsTheComputersOwnUntilChosenAndStepsThroughAutoAndTheRenderersOffered()
    {
        var layer = new Dictionary<string, string>();
        var settings = new LayeredSettings(layer);
        Expect.True(PlayerSettings.ChosenRenderer(settings) is null);

        // Stepped on from AUTO, each renderer this computer's game offers is chosen in turn, and then AUTO again.
        foreach (Renderer offered in Renderer.Offered)
        {
            PlayerSettings.StepRenderer(settings, layer, 1);
            Expect.Equal(offered, PlayerSettings.ChosenRenderer(settings));
        }

        PlayerSettings.StepRenderer(settings, layer, 1);
        Expect.True(PlayerSettings.ChosenRenderer(settings) is null);
        PlayerSettings.StepRenderer(settings, layer, -1);
        Expect.Equal(Renderer.Offered[^1], PlayerSettings.ChosenRenderer(settings));
    }

    [Check]
    public void ALevelIsKeptBetweenNoneAndTheMost()
    {
        var layer = new Dictionary<string, string>();
        var settings = new LayeredSettings(layer);
        PlayerSettings.Darkness.Set(layer, PlayerSettings.FullLevel + PlayerSettings.LevelStep);
        Expect.Equal(PlayerSettings.FullLevel, PlayerSettings.Darkness.In(settings));
        PlayerSettings.Darkness.Set(layer, -PlayerSettings.LevelStep);
        Expect.Equal(0, PlayerSettings.Darkness.In(settings));

        // A level written beyond its bounds by hand is read within them.
        layer[PlayerSettings.Darkness.Name] = "250";
        Expect.Equal(PlayerSettings.FullLevel, PlayerSettings.Darkness.In(settings));
    }

    [Check]
    public void TheEndingTimeIsSetInMinutesOrOffAndTheGameLayerOverridesTheHomeLayer()
    {
        var home = new Dictionary<string, string>();
        var game = new Dictionary<string, string>();
        var settings = new LayeredSettings(home, game);
        PlayerSettings.EndingTime.Set(home, 90);
        Expect.Equal(90, PlayerSettings.EndingTime.In(settings));
        PlayerSettings.EndingTime.Set(game, null);
        Expect.True(PlayerSettings.EndingTime.In(settings) is null);
        game.Clear();
        Expect.Equal(90, PlayerSettings.EndingTime.In(settings));
    }

    /// <summary>
    /// Every one of the game's own settings, set to each of its values, reads back the same from the options file read
    /// again and from a save read again: what the player sets on the options menu is what the game has after it
    /// restarts, and what a game kept with its save is what it has when the save is loaded (#4707, #4908). A setting of
    /// a kind this check does not know the values of fails it, so a new kind is given its values here.
    /// </summary>
    [Check]
    public void EverySettingAtEachOfItsValuesIsReadTheSameFromTheOptionsFileAndFromASave()
    {
        using var assets = new TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        var saves = new SaveFile(Path.Combine(assets.Folder, "saves"), 1);
        var settings = typeof(PlayerSettings).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => typeof(Setting).IsAssignableFrom(field.FieldType))
            .Select(field => (Setting)field.GetValue(null)!)
            .ToList();
        Expect.True(settings.Count > 30, $"only {settings.Count} settings were found on PlayerSettings");

        foreach (Setting setting in settings)
        {
            foreach ((Action<Dictionary<string, string>> set, Func<LayeredSettings, object?> read, object? value) in ValuesOf(setting))
            {
                Options options = Options.Load(file, new Dictionary<string, List<string>>());
                set(options.Settings);
                options.Save();
                Options again = Options.Load(file, new Dictionary<string, List<string>>());
                Expect.Equal(value, read(new LayeredSettings(again.Settings)), $"{setting.Name} at {value ?? "null"} from the options file");

                var kept = new SaveData { Settings = [] };
                set(kept.Settings);
                saves.Write(1, kept);
                Expect.Equal(value, read(new LayeredSettings(saves.Read(1).Settings)), $"{setting.Name} at {value ?? "null"} from a save");
            }
        }
    }

    /// <summary>How <paramref name="setting"/> is set to each of its values, how it is read, and the value it should read.</summary>
    private static IEnumerable<(Action<Dictionary<string, string>> Set, Func<LayeredSettings, object?> Read, object? Value)> ValuesOf(Setting setting) => setting switch
    {
        FlagSetting flag => new[] { true, false }.Select(on => Case(layer => flag.Set(layer, on), read => flag.In(read), on)),
        LevelSetting level => Enumerable.Range(0, (level.Most / level.Step) + 1).Select(at => at * level.Step)
            .Select(amount => Case(layer => level.Set(layer, amount), read => level.In(read), amount)),
        ChoiceSetting choice => choice.Choices.Select(chosen => Case(layer => choice.Set(layer, chosen), read => choice.In(read), chosen)),
        MinutesSetting minutes => new int?[] { null, 1, 90 }.Select(time => Case(layer => minutes.Set(layer, time), read => minutes.In(read), time)),
        PresetSetting preset => new[] { null, "filters/crt.slangp" }.Select(place => Case(layer => preset.Set(layer, place), read => preset.In(read), place)),
        LanguageSetting language => new[] { LanguageSetting.Default, "spanish" }.Select(chosen => Case(layer => language.Set(layer, chosen), read => language.In(read), chosen)),
        _ => throw new CheckFailedException($"{setting.Name} is a {setting.GetType().Name}, whose values this check does not know"),
    };

    private static (Action<Dictionary<string, string>>, Func<LayeredSettings, object?>, object?) Case<T>(
        Action<Dictionary<string, string>> set, Func<LayeredSettings, T> read, T value) => (set, settings => read(settings), value);
}
