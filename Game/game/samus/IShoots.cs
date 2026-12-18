using Engine.Shared;

namespace Game;

/// <summary>One whose shots are watched for: where those of them that are out stand, by the places they hold.</summary>
public interface IShoots
{
    /// <summary>Where what holds the first of their shots' places stands; the room's corner when nothing holds it.</summary>
    PixelPosition FirstShotStands { get; }

    /// <summary>Where the shot in the highest of their shots' places that holds one stands, of those still flying or of all; null for none.</summary>
    PixelPosition? HighestShotStands(bool flyingOnly);
}
