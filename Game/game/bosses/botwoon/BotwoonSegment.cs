using Engine.Shared;

namespace Game.Enemies;

/// <summary>
/// One segment of Botwoon's body: one of his shots, as the cartridge's is, holding one of the room's places for what
/// enemies launch, and one her shots cannot destroy (<see cref="DudShot"/>). Botwoon puts it where his trail has it,
/// each update he moves, and shows it himself. Out of his wall it touches Samus and stops her shots; inside the wall
/// it meets neither, as it does not while it starts there.
/// </summary>
public partial class BotwoonSegment : DudShot
{
    /// <summary>Whether it is out of his wall, where it meets Samus and her shots.</summary>
    private bool _outOfWall;

    /// <summary>Puts it at <paramref name="at"/>, in his wall or out of it.</summary>
    public void Place(PixelPosition at, bool outOfWall) => (Position, _outOfWall) = (at, outOfWall);

    /// <inheritdoc/>
    protected override bool Meets => _outOfWall;
}
