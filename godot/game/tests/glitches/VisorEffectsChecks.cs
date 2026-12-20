using Engine.Core;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The visor's own effects (PlayerSettings.ShowsVisorEffects): when they show and their timings (<see cref="VisorCues"/>).
/// </summary>
public sealed class VisorEffectsChecks
{
    private static SettingValues Settings(params (string Name, string Value)[] set)
    {
        var home = new Dictionary<string, string>();
        foreach ((string name, string value) in set)
            home[name] = value;
        return new SettingValues(home);
    }

    [Check]
    public void TheEffectsShowWithTheHudOnTheVisorAlone()
    {
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings()));
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.FloatingHud))));
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.ClassicHud))));
        Expect.True(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.VisorHud))));
    }
    [Check]
    public void TheVisorNamesPlacesWithTheVisorHudUntilVisorNamesIsTurnedOff()
    {
        Expect.True(PlayerSettings.VisorNames.In(Settings()));
        Expect.True(PlayerSettings.ShowsVisorNames(Settings(("hud_style", PlayerSettings.VisorHud))));
        Expect.False(PlayerSettings.ShowsVisorNames(Settings(("hud_style", PlayerSettings.VisorHud), ("visor_names", "false"))));
        Expect.False(PlayerSettings.ShowsVisorNames(Settings(("hud_style", PlayerSettings.FloatingHud))));
    }

    [Check]
    public void TheAreaBannerShortensItsRulesThenDropsThemThenLeavesTheTopForALongName()
    {
        Expect.Equal(VisorCues.RuleMost, VisorCues.BannerRule(40, 200));
        Expect.Equal(10, VisorCues.BannerRule(100, 140));
        Expect.Equal(0, VisorCues.BannerRule(100, 120));
        Expect.Equal(-1, VisorCues.BannerRule(120, 120));
    }

    [Check]
    public void AnAreaNameTooLongToCentreMovesIntoTheRoomThenTakesTwoLinesThenLeavesTheTop()
    {
        // Room from 30 to 190 round a middle at 128: 124 centred, 160 in all.
        Expect.Equal(new VisorCues.BannerPlace(128, 0, false), VisorCues.FitBanner(110, 60, 30, 190, 128));
        Expect.Equal(new VisorCues.BannerPlace(110, 0, false), VisorCues.FitBanner(140, 70, 30, 190, 128));
        Expect.Equal(new VisorCues.BannerPlace(128, 0, true), VisorCues.FitBanner(200, 100, 30, 190, 128));
        Expect.Equal(new VisorCues.BannerPlace(110, 0, true), VisorCues.FitBanner(260, 130, 30, 190, 128));
        // A single word, or two lines no narrower, does not break; nor do lines wider than the room fit.
        Expect.Equal(null, VisorCues.FitBanner(200, 200, 30, 190, 128));
        Expect.Equal(null, VisorCues.FitBanner(400, 160, 30, 190, 128));
    }

    [Check]
    public void TheBannerNamesANewAreaAStationAsSheEntersItsRoomAndABossAsItShowsItself()
    {
        Expect.Equal(new VisorCues.BannerWords("pause_area_crateria", ""), VisorCues.BannerFor("crateria", null, true, "", ""));
        Expect.Equal(null, VisorCues.BannerFor("crateria", "crateria", true, "", ""));
        Expect.Equal(new VisorCues.BannerWords("visor_save_station", "pause_area_crateria"), VisorCues.BannerFor("crateria", "crateria", true, "visor_save_station", ""));
        Expect.Equal(null, VisorCues.BannerFor("crateria", "crateria", false, "visor_save_station", ""));
        Expect.Equal(new VisorCues.BannerWords("boss_kraid", ""), VisorCues.BannerFor("brinstar", "brinstar", false, "", "boss_kraid"));
        Expect.Equal(null, VisorCues.BannerFor("", null, true, "visor_save_station", ""));
    }

    [Check]
    public void ANameMovesOnEachUpdateAndGoesAtOnceAsSheLeavesItsRoom()
    {
        Expect.Equal(11, VisorCues.NameStep(10, false, 180));
        Expect.Equal(180, VisorCues.NameStep(179, false, 180));
        Expect.Equal(180, VisorCues.NameStep(180, false, 180));
        Expect.Equal(180, VisorCues.NameStep(10, true, 180));
    }

    [Check]
    public void AWordHasDecodedOnceItsLastLetterShowsItself()
    {
        Expect.Equal(31, VisorCues.Decoded("BRINSTAR", 6, 3));
        Expect.Equal("BRINSTAR", VisorCues.Decoding("BRINSTAR", 31, 6, 3, "XZ"));
        Expect.True(VisorCues.Decoding("BRINSTAR", 30, 6, 3, "XZ") != "BRINSTAR");
        Expect.Equal(10, VisorCues.Decoded("A ", 6, 3));
        Expect.Equal(0, VisorCues.Decoded("", 6, 3));
    }

    [Check]
    public void ABossShowsOnceHalfItsPictureIsInViewAndItCanBeShotThereOrHasNothingToShoot()
    {
        var view = new Engine.Shared.PixelRect(0, 0, 256, 224);
        var below = new Engine.Shared.PixelRect(0, 224, 64, 64);
        var inView = new Engine.Shared.PixelRect(100, 100, 64, 64);
        // Shootable, in view, and seen.
        Expect.True(VisorCues.BossShows(true, true, [below, inView], [inView], view));
        // Seen but not yet shootable, as Ridley in the dark.
        Expect.False(VisorCues.BossShows(false, true, [inView], [inView], view));
        // Shootable but its shootable parts out of view, as Kraid under the floor with his picture in view.
        Expect.False(VisorCues.BossShows(true, true, [below], [inView], view));
        // Shootable in view but no picture in view.
        Expect.False(VisorCues.BossShows(true, true, [inView], [below], view));
        // Nothing to shoot or touch, as Phantoon fading in: seen is enough.
        Expect.True(VisorCues.BossShows(false, false, [], [inView], view));
        Expect.False(VisorCues.BossShows(false, false, [], [below], view));
        // Only an edge of its picture in view, as Draygon's frame before he swims in: a quarter of it is not enough.
        var edge = new Engine.Shared.PixelRect(240, 100, 64, 64);
        Expect.False(VisorCues.BossShows(true, true, [inView], [edge], view));
        Expect.True(VisorCues.BossShows(true, true, [inView], [edge.MovedBy(-16, 0)], view));
        // A boss bigger than the view, as Kraid, shows once it fills a quarter of the view.
        var giant = new Engine.Shared.PixelRect(0, 112, 512, 512);
        Expect.True(VisorCues.BossShows(true, true, [inView], [giant], view));
        Expect.False(VisorCues.BossShows(true, true, [inView], [giant.MovedBy(0, 60)], view));
    }

    [Check]
    public void ABossesWordsAreNamedFromItsNameInItsRoom()
    {
        Expect.Equal("boss_kraid", VisorCues.BossWords("Kraid"));
        Expect.Equal("boss_golden_torizo", VisorCues.BossWords("GoldenTorizo"));
        Expect.Equal("boss_mother_brain", VisorCues.BossWords("MotherBrain"));
    }

    [Check]
    public void AStationRoomIsNamedByWhatItsStationsDoWithBothRefillsTogether()
    {
        Expect.Equal("visor_save_station", VisorCues.StationWords(true, false, false, false));
        Expect.Equal("visor_map_station", VisorCues.StationWords(false, true, false, false));
        Expect.Equal("visor_energy_station", VisorCues.StationWords(false, false, true, false));
        Expect.Equal("visor_missile_station", VisorCues.StationWords(false, false, false, true));
        Expect.Equal("visor_refill_station", VisorCues.StationWords(false, false, true, true));
        Expect.Equal("", VisorCues.StationWords(false, false, false, false));
    }

    [Check]
    public void AnAreaNameBreaksAtTheSpaceThatLeavesItsLongerLineShortest()
    {
        Expect.Equal("TOURIAN UNDERGROUND\nSTATION", VisorCues.TwoLines("TOURIAN UNDERGROUND STATION"));
        Expect.Equal("WRECKED\nSHIP", VisorCues.TwoLines("WRECKED SHIP"));
        Expect.Equal("CRATERIA", VisorCues.TwoLines("CRATERIA"));
    }

    [Check]
    public void HerEnergyReachesAsFarAsItsFiguresTanksAndReservesAreDrawn()
    {
        Expect.Equal(19, EnergyReadout.Reach(0, 0, 0));
        Expect.Equal(49, EnergyReadout.Reach(14, 0, 0));
        Expect.Equal(48, EnergyReadout.Reach(0, 4, 0));
        Expect.Equal(65, EnergyReadout.Reach(14, 4, 15));
        Expect.Equal(19, EnergyReadout.Reach(0, 0, 15));
    }

    [Check]
    public void TheAlarmBeatsStrongThenWeakOncePerBeat()
    {
        float strong = VisorCues.Beat(0), weak = VisorCues.Beat((long)(VisorCues.BeatUpdates * 0.2f)), rest = VisorCues.Beat(VisorCues.BeatUpdates / 2);
        Expect.True(strong > 0.99f && weak > 0.5f && weak < 0.65f && rest < 0.01f);
        Expect.Equal(VisorCues.Beat(5), VisorCues.Beat(5 + VisorCues.BeatUpdates));
    }

    [Check]
    public void AWordDecodesLetterByLetterFromTheLeft()
    {
        const string glyphs = "XZ";
        Expect.Equal("    ", VisorCues.Decoding("NORF", 0, 6, 3, glyphs));
        string mid = VisorCues.Decoding("NORF", 6 + 3 + 4, 6, 3, glyphs);
        Expect.Equal("NO", mid[..2]);
        Expect.True(mid[2] is 'X' or 'Z' && mid[3] is 'X' or 'Z' or ' ');
        Expect.Equal("NORF", VisorCues.Decoding("NORF", 60, 6, 3, glyphs));
        Expect.Equal("MAP DATA", VisorCues.Decoding("MAP DATA", 60, 6, 3, glyphs));
        Expect.Equal(' ', VisorCues.Decoding("MAP DATA", 0, 6, 3, glyphs)[3]);
    }

    /// <summary>
    /// In every language the banner's words are written in its letters: each title, an area's, a station's or a boss's,
    /// in the title's, and an area's name, which stands under a station's words, in the line under's too.
    /// </summary>
    [Check]
    public void EveryLanguagesBannerWordsAreInItsLetters()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        StationBarLook look = StationBarLook.Read(content, Hud.StylesOf(content).Station);
        Engine.Ui.PixelFont title = look.Large, under = look.Figures;
        foreach (string language in new[] { "english", "spanish", "brazilian_portuguese", "french", "italian" })
        {
            Engine.Shared.GameText text = Engine.Shared.GameText.Read(content, $"{ProjectDefinition.Loaded.LanguagesFolder}/{language}.json");
            string[] areas = [.. text.Names.Where(name => name.StartsWith("pause_area_", StringComparison.Ordinal))];
            Expect.True(areas.Length > 0, $"{language} names its areas");
            foreach (string name in text.Names.Where(name => name.StartsWith("visor_", StringComparison.Ordinal) || name.StartsWith("boss_", StringComparison.Ordinal)).Concat(areas))
            {
                string said = text.Get(name);
                Expect.True(said.All(title.Has), $"{language} \"{said}\" is written in the banner's title letters");
            }
            foreach (string name in areas)
            {
                string said = text.Get(name);
                Expect.True(said.All(under.Has), $"{language} \"{said}\" is written in the letters of the line under the banner");
            }
        }
    }
}
