using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Gameplay;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Frontend.Artwork;

/// <summary>
/// The content of the game's screens, scenes and HUD, as one immutable snapshot (#2203): the area maps and the
/// map screens' own content, the pause, file-select, options and game-over screens, the HUD, the escape timer and
/// typewriter, the title, the opening narration, the ending's text, and the colours and delays the gameplay scenes read.
/// Edits in place never alter exploration rules. It holds only what the game reads: the extractor keeps the source artwork,
/// pages and compositions those screens are pictured from to itself and never hands them to the game (#1466, #1583,
/// #1616). Each screen binds its own part. The extractor builds it member by member; it is the snapshot itself, not a copy of
/// a separate parts record (#2557). The extractor decodes it from the cartridge.
/// </summary>
public partial record ScreenContent : IGameplayPresentationContent
{
    /// <summary>The area maps with their exploration rules, and the content the map screens draw them with.</summary>
    public required AreaMapPresentation Maps { get; init; }

    /// <summary>The solid colour the pause, menu and world-map screens show where nothing is drawn (#1512).</summary>
    public required MenuBackdrops Backdrops { get; init; }

    /// <summary>Pause selection-indicator artwork and presentation parameters; what is selected and owned is the game's, not the artwork's.</summary>
    public required PauseSelectorPresentation PauseSelectors { get; init; }

    /// <summary>Reserve-strip artwork and drawing origins, independent of reserve energy and fill selection.</summary>
    public required PauseReserveTankPresentation PauseReserveTanks { get; init; }

    /// <summary>Escape countdown visual layout and digit presentation.</summary>
    public required EscapeTimerPresentation EscapeTimer { get; init; }

    /// <summary>Gameplay HUD picture and display presentation, separate from the HUD sheet's pictures.</summary>
    public required GameplayHudPresentation GameplayHud { get; init; }

    /// <summary>Selected game-over screen presentation resources.</summary>
    public required GameOverPresentation GameOver { get; init; }

    /// <summary>Selected options-menu artwork and display presentation; option values remain runtime state.</summary>
    public required GameOptionsPresentation GameOptions { get; init; }

    /// <summary>Selected file-select screen presentation, separate from per-area maps and save-marker coordinates.</summary>
    public required FileSelectPresentation FileSelect { get; init; }

    /// <summary>Selected escape-sequence typewriter text and visual presentation.</summary>
    public required EscapeTypewriterPresentation EscapeTypewriter { get; init; }

    /// <summary>Opening narration text and presentation, separate from its selected font characters.</summary>
    public required IntroNarrationPresentation IntroNarration { get; init; }

    /// <summary>The characters the ending's typewriter types, which the extractor builds from the extracted ending text (#1467).</summary>
    public required EndingTypewriterText EndingText { get; init; }

    /// <summary>The colour the title shows behind its floor and objects (#1512).</summary>
    public required RgbColor TitleBackdrop { get; init; }

    /// <summary>Title-screen gradient presentation, separate from its static colours and pictures.</summary>
    public required TitleGradientPresentation TitleGradient { get; init; }

    /// <summary>Mother Brain's rainbow beam backdrop colours.</summary>
    public required MotherBrainRainbowBeamColours MotherBrainRainbowBeamColours { get; init; }

    /// <summary>The Ceres haze's extracted tints.</summary>
    public required CeresHazeTints CeresHaze { get; init; }

    /// <summary>The glow colours Power Bomb, Crystal Flash, and Ceres explosions add to the scene, separate from Samus's suit colours.</summary>
    public required PowerBombGlowColorSet PowerBombGlowColors { get; init; }

    /// <summary>The Speed Booster delays the getaway's wing frames leave behind for the unauthored cadence.</summary>
    public required CeresRidleyGetawayBoostDelays CeresRidleyGetawayBoostDelays { get; init; }

    /// <summary>Returns an area's map with its stock exploration and station-reveal rules (<see cref="Maps"/>).</summary>
    /// <param name="area">One of the seven areas, including Ceres.</param>
    /// <returns>The immutable view built when this content was loaded.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not an area.</exception>
    public IAreaMapView Get(AreaId area) => Maps.Get(area);
}
