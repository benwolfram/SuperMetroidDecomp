using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>A sonic boom a Torizo throws: it flies level, faster and faster, and breaks on the first wall.</summary>
/// <remarks>Its timeline is "wall_impact".</remarks>
public partial class TorizoSonicBoom : CuedProjectile
{
    /// <inheritdoc/>
    public override TorizoSonicBoomValues Values => (TorizoSonicBoomValues)base.Values;

    /// <inheritdoc/>
    protected override TorizoSonicBoomValues NewValues() => new();

    /// <inheritdoc/>
    protected override void Move(Room room)
    {
        if (MoveAcrossMeetingTerrain(room, Speed.X))
        {
            Origin = Position;
            Burst("wall_impact");
            return;
        }

        Pixels gain = Pixels.FromNumber(Values.Quickening);
        Speed = Speed.WithX(Speed.X.IsNegative ? Speed.X - gain : Speed.X + gain);
        if (IsRunaway(Speed.X))
            Leave(room);
    }
}
