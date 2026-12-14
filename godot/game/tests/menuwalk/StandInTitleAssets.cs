using Engine.Tests.Content;
using Rebirth.Shared;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The assets the title reads, written by the check itself beside <see cref="StandInMenuAssets"/> in place of those
/// extracted from the cartridge: blank pictures, an opening of one card that holds until a press cuts it short, and no
/// demos; and as little of the choice of saved game as it needs to be shown. With these the real title runs with no ROM.
/// </summary>
public static class StandInTitleAssets
{
    /// <summary>How many updates the opening's fades take, as it is cut short and as the title is left, and how many levels the latter goes through.</summary>
    public const int SkipFadeUpdates = 4, LeaveFadeUpdates = 20, LeaveFadeLevels = 2;

    /// <summary>The look of the haze over the lab's floor.</summary>
    private const string Haze = "menus/haze.json";

    /// <summary>Writes the assets into <paramref name="assets"/>: the title's, and the choice of saved game's.</summary>
    public static void Write(TempAssets assets)
    {
        WriteTitle(assets);
        assets.With(new Game.Menus.FileSelectMode().DataFile, FileSelect().Serialize());
    }

    /// <summary>Writes the title's own assets into <paramref name="assets"/>, for any walk that comes to the title.</summary>
    public static TempAssets WriteTitle(TempAssets assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        assets.With(Haze, new OverlayLookData().Serialize());
        // The opening's music is of a set of its own.
        assets.With("audio/music_sets.json", new MusicSetsData { Themes = new() { ["title_sequence"] = "title_sequence" } }.Serialize());
        assets.With(Game.Menus.TitleMode.StandardDataFile, new TitleData
        {
            Backdrop = "#000000",
            Floor = StandInMenuAssets.Blank,
            FloorPerPixel = Pixels.FromWhole(1),
            Baby = new TitleBabyData { Timeline = Still() },
            // With 3D effects on, as they are at first, the lab's low haze lies over a floor.
            Haze = new TitleHazeData { Look = Haze, Floors = [new HazeFloorData { Right = 256, Y = 200 }] },
            Opening = new TitleOpeningData
            {
                LetterUpdates = 1,
                // One card, whose last letter holds far longer than a check waits: only a press ends the opening.
                Steps = [new TitleStepData { Card = new TitleCardData { HoldUpdates = 1_000_000, Words = new PlacedWordsData { Words = "title_menu_play", Lettering = StandInMenuAssets.Lettering } } }],
                Logo = Fading(),
                Copyright = Fading(),
                LogoHold = 1,
                CopyrightHold = 1,
                SkipFadeUpdates = SkipFadeUpdates,
                LeaveFadeUpdates = LeaveFadeUpdates,
                LeaveFadeLevels = LeaveFadeLevels,
            },
        }.Serialize());
        return assets;
    }

    /// <summary>The choice of saved game, as little of it as is shown: blank pictures, three empty saved games.</summary>
    private static FileSelectData FileSelect() => new()
    {
        Backdrop = "#000000",
        Background = StandInMenuAssets.Blank,
        BackgroundStarsWidth = 8,
        Pages = new() { ["main_empty"] = new WordedPictureData { Picture = StandInMenuAssets.Blank } },
        Borders = new() { ["main"] = new PlacedPictureData { Picture = StandInMenuAssets.Blank } },
        Lettering = StandInMenuAssets.Lettering,
        FieldWords = new() { ["no_data"] = new PlacedWordsData { Words = "title_menu_play", Lettering = StandInMenuAssets.Lettering } },
        Places = new() { ["cursor_copy"] = new(), ["cursor_clear"] = new(), ["cursor_exit"] = new() },
        SlotNames = ["title_menu_play", "title_menu_play", "title_menu_play"],
        MainSlots = [.. Enumerable.Range(0, 3).Select(_ => new FileSlotData { Helmet = new PlaceData() })],
        Timelines = new() { ["helmet_away"] = Still(), ["cursor"] = Still() },
        FadeLevels = 1,
        FadeUpdatesPerLevel = 1,
    };

    /// <summary>A timeline of the blank picture alone.</summary>
    private static TimelineData Still() => new() { Steps = [new TimelineStepData { Picture = StandInMenuAssets.Blank, Updates = 1 }], LoopsTo = 0 };

    /// <summary>The blank picture, fading in at once with no change of colour.</summary>
    private static TitleFadingData Fading() => new() { Picture = StandInMenuAssets.Blank, Fade = new ColourStepsData { Steps = [new ColourStepData { Updates = 1 }] } };
}
