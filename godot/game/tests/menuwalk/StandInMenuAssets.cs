using Engine.Tests.Content;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The assets the options menu reads, written by the check itself in place of those extracted from the cartridge: the
/// game's own words, which are the project's (<see cref="Rebirth.Shared.OwnWords"/>), blank and solid pictures, no
/// sounds, and data with what the menu needs to be shown and nothing of the cartridge's. With these the real menu runs
/// with no ROM.
/// </summary>
public static class StandInMenuAssets
{
    /// <summary>A blank picture, and one solid all over, for the pictures whose pixels are read.</summary>
    public const string Blank = "menus/blank.png", Solid = "menus/solid.png";

    /// <summary>A lettering of capitals, the hyphen and the full stop, as the pause screen's are.</summary>
    public const string Lettering = "menus/lettering.json";

    /// <summary>The characters of <see cref="Lettering"/>.</summary>
    private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ-.";

    /// <summary>A sound of each of the menu's: the cartridge's libraries are named by their sounds' first word.</summary>
    private const string MoveSound = "samus_menu_move", SelectSound = "samus_menu_select";

    /// <summary>The pictures the pause screen's CONFIGURATION page is drawn from (<see cref="Game.Menus.IPageRing.OptionsPictures"/>).</summary>
    public static OptionsPageData PausePage => new()
    {
        Frame = Blank, Title = Blank, Letters = "#ffffff", Box = Solid, Heading = "#ffffff", Knob = Solid, Selector = Solid,
        Label = new OptionsLabelsData
        {
            Lit = new OptionsLabelData { Bullet = Solid, Letters = "#ffffff", Field = "#ff0000" },
            Dim = new OptionsLabelData { Bullet = Solid, Letters = "#808080", Field = "#400000" },
        },
        Brackets = new OptionsBracketsData { Open = Solid, Close = Solid },
    };

    /// <summary>Writes the assets into <paramref name="assets"/>.</summary>
    public static TempAssets Write(TempAssets assets)
    {
        assets.With("languages/english.json", System.Text.Json.JsonSerializer.Serialize(Rebirth.Shared.OwnWords.English));
        assets.WithBytes(Blank, Picture(8, 8, Godot.Colors.Transparent));
        assets.WithBytes(Solid, Picture(8, 8, Godot.Colors.White));
        assets.WithBytes("menus/lettering.png", Picture(8 * Characters.Length, 8, Godot.Colors.White));
        assets.With(Lettering, new PixelFontData { Cell = new CellSizeData { Width = 8, Height = 8 }, Characters = Characters, Picture = "menus/lettering.png" }.Serialize());
        assets.With("audio/music_sets.json", new MusicSetsData().Serialize());
        assets.With("audio/sound_versions.json", new SoundVersionsData().Serialize());
        assets.With("audio/music_versions.json", new MusicVersionsData().Serialize());
        assets.With("audio/music_sound_effects.json", new MusicSoundEffectsData().Serialize());
        assets.With("audio/music_loops.json", new MusicLoopsData().Serialize());
        assets.With("audio/sound_hearing.json", new SoundHearingData().Serialize());
        assets.With("menus/options.json", new OptionsMenuData
        {
            Backdrop = "#000000",
            Background = Blank,
            HeadingFrame = Blank,
            FadeLevels = 15,
            MoveSound = MoveSound,
            SelectSound = SelectSound,
            Timelines = new() { ["cursor"] = new TimelineData { Steps = [new TimelineStepData { Picture = Blank, Updates = 1 }], LoopsTo = 0 } },
        }.Serialize());
        return assets;
    }

    private static byte[] Picture(int width, int height, Godot.Color colour)
    {
        Godot.Image image = Godot.Image.CreateEmpty(width, height, false, Godot.Image.Format.Rgba8);
        image.Fill(colour);
        return image.SavePngToBuffer();
    }
}
