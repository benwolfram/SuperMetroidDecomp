using Engine.Core;
using Engine.Tests;
using Game.Settings;

namespace Game.Tests;

/// <summary>Checks of the game's own settings: their defaults, the bounds they are kept in, and how the darkness follows the lights.</summary>
public sealed class PlayerSettingsChecks
{
    [Check]
    public void WithNothingSetTheLightsAndEffectsAreOnAtTheDefaultDarknessAndTheEndingTakesTheTimePlayed()
    {
        var settings = new SettingValues(new Dictionary<string, string>());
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
        var settings = new SettingValues(layer);
        Expect.True(PlayerSettings.Haptics.In(settings));
        PlayerSettings.Haptics.Set(layer, false);
        Expect.False(PlayerSettings.Haptics.In(settings));
    }

    [Check]
    public void TheDarknessIsNoneWhileTheLightsAreOffAndItsShareOtherwise()
    {
        var layer = new Dictionary<string, string>();
        var settings = new SettingValues(layer);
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
        var settings = new SettingValues(layer);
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
        var settings = new SettingValues(layer);
        PlayerSettings.Darkness.Set(layer, PlayerSettings.FullLevel + PlayerSettings.LevelStep);
        Expect.Equal(PlayerSettings.FullLevel, PlayerSettings.Darkness.In(settings));
        PlayerSettings.Darkness.Set(layer, -PlayerSettings.LevelStep);
        Expect.Equal(0, PlayerSettings.Darkness.In(settings));

        // A level written beyond its bounds by hand is read within them.
        layer[PlayerSettings.Darkness.Name] = "250";
        Expect.Equal(PlayerSettings.FullLevel, PlayerSettings.Darkness.In(settings));
    }

    [Check]
    public void TheEndingTimeIsSetInMinutesOrOff()
    {
        var values = new Dictionary<string, string>();
        var settings = new SettingValues(values);
        PlayerSettings.EndingTime.Set(values, 90);
        Expect.Equal(90, PlayerSettings.EndingTime.In(settings));
        PlayerSettings.EndingTime.Set(values, null);
        Expect.True(PlayerSettings.EndingTime.In(settings) is null);
    }

    [Check]
    public void TheHudIsClassicUntilSetAndAVisorStaticSavedBeforeIsReadAsVisor()
    {
        var values = new Dictionary<string, string>();
        var settings = new SettingValues(values);
        Expect.Equal(PlayerSettings.ClassicHud, PlayerSettings.HudStyle.In(settings));
        Expect.True(PlayerSettings.HudStyle.Choices.SequenceEqual([PlayerSettings.ClassicHud, PlayerSettings.FloatingHud, PlayerSettings.VisorHud]),
            $"the HUD's choices are {string.Join(", ", PlayerSettings.HudStyle.Choices)}");

        // A settings file written while VISOR STATIC was offered holds it under the setting's name.
        values["hud_style"] = "VISOR_STATIC";
        Expect.Equal(PlayerSettings.VisorHud, PlayerSettings.HudStyle.In(settings));
        PlayerSettings.HudStyle.Step(settings, values, 1);
        Expect.Equal(PlayerSettings.ClassicHud, PlayerSettings.HudStyle.In(settings));
    }

    [Check]
    public void TheWeaponReadoutIsSmallUntilSetAndEachChoiceIsKeptInTheOptionsFile()
    {
        Expect.Equal(PlayerSettings.SmallReadout, PlayerSettings.Weapon.In(new SettingValues(new Dictionary<string, string>())));
        Expect.True(PlayerSettings.Weapon.Choices.Order(StringComparer.Ordinal).SequenceEqual([PlayerSettings.LargeReadout, PlayerSettings.NoReadout, PlayerSettings.SmallReadout]),
            $"WEAPON's choices are {string.Join(", ", PlayerSettings.Weapon.Choices)}");

        using var assets = new Engine.Tests.Content.TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        foreach (string choice in new[] { PlayerSettings.NoReadout, PlayerSettings.LargeReadout, PlayerSettings.SmallReadout })
        {
            Options options = Options.Load(file, new Dictionary<string, List<string>>());
            PlayerSettings.Weapon.Set(options.Settings, choice);
            options.Save();
            Options read = Options.Load(file, new Dictionary<string, List<string>>());
            Expect.Equal(choice, PlayerSettings.Weapon.In(new SettingValues(read.Settings)));
        }
    }

    /// <summary>
    /// The item messages are in the cartridge's box with the CLASSIC and FLOATING HUDs and on Samus's visor with VISOR's,
    /// and an options file holding MESSAGE BOX, no longer offered, loads with its value unread.
    /// </summary>
    [Check]
    public void MessagesAreOnTheVisorOnlyWithTheVisorHudWhateverAnOldMessageBoxHolds()
    {
        var layer = new Dictionary<string, string>();
        var settings = new SettingValues(layer);
        Expect.False(PlayerSettings.MessagesOnVisor(settings), "in the cartridge's box by default");
        foreach ((string style, bool onVisor) in new[] { (PlayerSettings.ClassicHud, false), (PlayerSettings.FloatingHud, false), (PlayerSettings.VisorHud, true) })
        {
            PlayerSettings.HudStyle.Set(layer, style);
            Expect.Equal(onVisor, PlayerSettings.MessagesOnVisor(settings), $"with the {style} HUD");
        }

        using var assets = new Engine.Tests.Content.TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        // As an options file written while MESSAGE BOX was offered holds it under its name.
        foreach ((string held, string style, bool onVisor) in new[] { ("VISOR", PlayerSettings.ClassicHud, false), ("DEFAULT", PlayerSettings.VisorHud, true) })
        {
            Options options = Options.Load(file, new Dictionary<string, List<string>>());
            options.Settings["message_box"] = held;
            PlayerSettings.HudStyle.Set(options.Settings, style);
            options.Save();
            Options read = Options.Load(file, new Dictionary<string, List<string>>());
            Expect.Equal(onVisor, PlayerSettings.MessagesOnVisor(new SettingValues(read.Settings)), $"MESSAGE BOX of {held} is unread with the {style} HUD");
        }
    }
}
