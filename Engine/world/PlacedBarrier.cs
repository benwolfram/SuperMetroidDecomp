using Godot;

namespace Engine.World;

/// <summary>What of a barrier in a room says which exit it stands at (<see cref="RoomExit.HeadsOf(IEnumerable{Objects.Barrier}, int)"/>).</summary>
/// <param name="DataFile">The file it is defined by.</param>
/// <param name="Corner">Where its corner stands in the room, in its pixels.</param>
/// <param name="ClosesBehindEntry">The name of the exit it closes behind whoever comes in by; empty for none.</param>
public readonly record struct PlacedBarrier(string DataFile, Vector2 Corner, string ClosesBehindEntry)
{
    /// <summary><paramref name="barrier"/> as it stands in its room.</summary>
    public static PlacedBarrier Of(Objects.Barrier barrier)
    {
        ArgumentNullException.ThrowIfNull(barrier);
        return new(barrier.DataFile, ((Node2D)barrier).Position, barrier.ClosesBehindEntry);
    }
}
