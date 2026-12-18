using Godot;

namespace Engine.World;

/// <summary>
/// A turning floor drawn again over all that lies in front of it, its colour added (<see cref="TurningFloor.AddsOverFront"/>):
/// as the old game's floor over the escape's clouds adds its own colour over itself and over the clouds' sprites.
/// </summary>
internal sealed partial class FloorAddedOver : Node2D
{
    /// <summary>What draws the floor's picture on it as the floor lies.</summary>
    internal Action<CanvasItem>? Draws { get; init; }

    /// <inheritdoc/>
    public override void _Draw() =>
        (Draws ?? throw new InvalidOperationException($"The floor added over \"{GetParent()?.Name}\" is given nothing to draw."))(this);
}
