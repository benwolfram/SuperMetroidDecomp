using Godot;

namespace Game.Filters;

/// <summary>A mode that may be shown on a television's tube of old (<see cref="CrtFilter"/>) in place of the player's filter.</summary>
public interface IShownOnCrt
{
    /// <summary>Whether it is shown on the tube now.</summary>
    bool ShownOnCrt { get; }

    /// <summary>What is reflected on the tube's glass now, over all the tube shows; null for nothing.</summary>
    GlassReflection? Reflection { get; }
}

/// <summary>
/// A picture reflected on the tube's glass (#4679): laid over what the tube shows, not drawn by it, at
/// <paramref name="At"/> in the game's picture, in its pixels, adding its light at <paramref name="Strength"/>
/// (none to all of it).
/// </summary>
public sealed record GlassReflection(Texture2D Picture, Rect2 At, float Strength);
