namespace Game.Settings;

/// <summary>
/// The options that change what happens in play (#5253): the comforts and VARIA's tweaks, the cartridge's special settings
/// kept with each file, and TAS SYNC, which sets the rest aside (<see cref="CartridgePlay"/>). The section of the
/// configuration named for it; each setting's default is its own.
/// </summary>
public sealed record PlaySettings
{
    /// <summary>
    /// The player's choice of play held to the cartridge's frame for frame (#4375): play goes by the cartridge's own view,
    /// and the options that change what happens in play are set aside (<see cref="CartridgePlay"/>). Off by default.
    /// </summary>
    public bool TasSync { get; init; }

    /// <summary>
    /// The cartridge's ICON CANCEL, a special setting it keeps with each file (#4460): on, a new room finds Samus with the
    /// beam alone selected; off, an item chosen stays chosen through a door. Off by default, as on a new file.
    /// </summary>
    public bool IconCancel { get; init; }

    /// <summary>ACCURATE TIME (#3035): the ending's clear time shows every update the game was under way, to the second. Off by default.</summary>
    public bool AccurateTime { get; init; }

    /// <summary>VARIA's fast doors (#3025): a door's view squared and its scroll taken twice as fast. Off by default.</summary>
    public bool FastDoors { get; init; }

    /// <summary>Fast elevators (#3027), as Super Metroid Redux's are (the class ElevatorPace). Off by default.</summary>
    public bool FastElevators { get; init; }

    /// <summary>FAST SAVES: a save station works for one second in place of the cartridge's 2.8. Off by default.</summary>
    public bool FastSaves { get; init; }

    /// <summary>NO SAVE PROMPT: a save station asks nothing and saves as its work ends. Off by default.</summary>
    public bool NoSavePrompt { get; init; }

    /// <summary>NO SAVE PAUSE: that a save is done shows in a notice play goes on under, which closes by itself. On by default.</summary>
    public bool NoSavePause { get; init; } = true;

    /// <summary>VARIA's no item fanfare (#3026): a short sound in place of an item's fanfare (the class NoItemFanfare). Off by default.</summary>
    public bool NoItemFanfare { get; init; }

    /// <summary>VARIA's respin (#3028): a fresh press of jump in a plain jump or a fall starts a spin. Off by default.</summary>
    public bool Respin { get; init; }

    /// <summary>VARIA's speedkeep (#3029): a landing with speed across runs on at that speed. Off by default.</summary>
    public bool Speedkeep { get; init; }

    /// <summary>VARIA's infinite Space Jump (#3030): no window of falling speed for the Space Jump. Off by default.</summary>
    public bool InfiniteSpaceJump { get; init; }

    /// <summary>The charge as a saw (#4687): while the charge's glow is shown at the end of the arm cannon, it strikes what it touches as the charged spin does. Off by default.</summary>
    public bool ChargeSaw { get; init; }

    /// <summary>The time, in minutes, the ending takes the game to have been cleared in, in place of the time played; none for the time played.</summary>
    public int? EndingTime { get; init; }
}
