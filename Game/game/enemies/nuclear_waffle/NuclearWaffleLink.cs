using Engine.Shared;

namespace Game.Enemies;

/// <summary>
/// One of the four burning links of a Nuclear Waffle's chain: one of its shots, as the cartridge's is, holding one of
/// the room's places for what enemies launch, and one her shots cannot destroy (<see cref="DudShot"/>). The Waffle puts
/// it where its sweep has it, each update, and shows it itself.
/// </summary>
public partial class NuclearWaffleLink : DudShot
{
    /// <summary>Puts it at <paramref name="at"/>.</summary>
    public void Place(PixelPosition at) => Position = at;
}
