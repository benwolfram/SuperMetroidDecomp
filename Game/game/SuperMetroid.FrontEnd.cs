using Engine.Core;
using Game.Cinematics;

namespace Game;

/// <summary>
/// What the game shows around play, its title, its pause screen, a new game's beginning, death and a mod that fails;
/// and how it makes its assets as it starts.
/// </summary>
public partial class SuperMetroid
{
#if GODOT_ANDROID
    /// <summary>On a handheld the game makes its own assets, from the ROM the player chooses.</summary>
    public override Engine.Content.AssetsMaker AssetsMaker => new RomAssets();
#else
    /// <summary>On a computer the program shipped beside the game makes its assets, from the ROM the player chooses.</summary>
    public override Engine.Content.AssetsMaker AssetsMaker => new ExtractorProgramAssets();
#endif

    /// <summary>The game starts on its title screen.</summary>
    public override GameMode CreateFirstMode() => new Menus.TitleMode();

    /// <inheritdoc/>
    public override GameMode CreateModFailureMode(Engine.Content.ModFailure failure) => new Menus.ModFailureMode(failure);

    /// <summary>Pausing brings up the map and equipment screens.</summary>
    /// <remarks>The player's pause asked for by the HUD's energy opens on the equipment page (#4627).</remarks>
    public override GameMode CreatePauseMode(PlayingMode playing, PauseAsker askedBy) =>
        new PauseScreen(playing, askedBy, onEquipment: askedBy == PauseAsker.Player && playing.UpdateInput.WasPressed(Game.Data.Actions.PauseOnEquipment));

    /// <summary>
    /// A new game begins with its page of difficulties and then the opening; under TAS SYNC with the opening alone, on
    /// Normal, as on the cartridge (#3038).
    /// </summary>
    public override GameMode CreateModeForNewGame(GameSession session) =>
        Settings.CartridgePlay.Holds(session) ? new Intro([]) : new Menus.DifficultyMode();

    /// <summary>Samus's death is played by its own mode, and the game over screen comes after it.</summary>
    public override GameMode CreateDeathMode(PlayingMode playing) => new DeathMode(playing);

    /// <summary>Which of the title's demos is due, whether a newer release is out, and what was held on the pause screen from one pause to the next.</summary>
    private partial IEnumerable<ISessionService> ServicesAroundPlay() => [CreateDemoSchedule(), new Menus.ReleaseCheck(), new PauseHeldButtons()];

    /// <summary>Makes the schedule of the title's demos for a session: the title's own, a set each time it is left alone.</summary>
    protected virtual Menus.DemoSchedule CreateDemoSchedule() => new();
}
