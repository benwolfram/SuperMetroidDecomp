using Engine.Actors;
using Game.Data;

namespace Game.Assists;

/// <summary>
/// The glitch beams, a tester's tool on the debug page (#4585): the spazer and the plasma beam switched on together,
/// which the pause screen keeps apart, alone (the VAR Beam), with the wave beam (the Chainsaw), with the ice beam (the
/// Spacetime Beam) or with both (the Murder Beam). A glitch beam is on while its beams are the ones switched on of those
/// four, so no more than one is on at a time: switching one on switches whichever was on off. It changes only what her
/// weapon fires: its beams are held on and the others of the four off over her own switches, and nothing of what she
/// owns or has switched changes, so nothing of it is in a save, and switching it off leaves her beams as they were
/// (#5327). None of it is the cartridge's.
/// </summary>
public static class GlitchBeams
{
    /// <summary>The beams that make up the glitch beams, which of them are switched on telling which one is.</summary>
    private static readonly string[] Beams = [Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam];

    /// <summary>Each glitch beam: the name of its words on the debug page and the beams switched on for it.</summary>
    public static IReadOnlyList<(string Words, string[] Beams)> All { get; } =
    [
        ("glitch_var_beam", [Equipment.Spazer, Equipment.PlasmaBeam]),
        ("glitch_chainsaw", [Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam]),
        ("glitch_spacetime_beam", [Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam]),
        ("glitch_murder_beam", [Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam]),
    ];

    /// <summary>Whether the glitch beam of <paramref name="beams"/> is on: those beams switched on of the four, and no other.</summary>
    public static bool IsOn(Inventory inventory, string[] beams)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return Beams.All(beam => inventory.IsOn(beam) == beams.Contains(beam));
    }

    /// <summary>
    /// Switches the glitch beam of <paramref name="beams"/> on, holding its beams on and the others of the four off over
    /// her own switches, which takes the place of whichever glitch beam was on; or off, letting her own switches of them
    /// be what is on again.
    /// </summary>
    public static void Switch(Inventory inventory, string[] beams, bool on)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        inventory.HoldSwitches(on ? Beams.ToDictionary(beam => beam, beams.Contains, StringComparer.Ordinal) : new Dictionary<string, bool>());
    }
}
