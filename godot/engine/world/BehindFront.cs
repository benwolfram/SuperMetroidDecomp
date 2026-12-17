using Godot;

namespace Engine.World;

/// <summary>
/// Light thrown from among the room's things, behind the room's front: the player's own, from inside her helmet. It
/// falls on everything lit that stands behind the front (the room's tiles, its things at their own depths) and on the
/// face of the rock drawn in front, the room's walls (#4465), and shows in the room's air there, and never on the rest
/// of what is drawn in front of the player (the open tiles drawn in front of what stands in the room, a tube she passes
/// inside, the air over them, a thing that stands in front of her): those stand between her and whoever looks on, out
/// of the way she throws it. Every other light falls on them as on the rest.
/// Presentation alone: nothing of play reads it.
/// </summary>
public static class BehindFront
{
    /// <summary>The light mask a light thrown from behind the front reaches: none of what is drawn in front of the player has it.</summary>
    public const int Mask = 32;

    /// <summary>
    /// The light mask of what is lit and drawn behind the front: lit by every light, those thrown from behind the front
    /// and glows' too (<see cref="GlowLight"/>).
    /// </summary>
    public const int Lit = 1 | Mask | GlowLight.Mask;

    /// <summary>
    /// The light mask that stands for <see cref="Mask"/> on whoever throws the light: her beam, thrown out from her
    /// helmet, does not fall on her own body, as a lamp worn does not light its wearer; the glint on her glass, and her
    /// glow facing the screen, reach it too, and do.
    /// </summary>
    public const int Thrower = 512;

    /// <summary><see cref="Lit"/> for whoever throws the light from behind the front: lit by every light but her beam.</summary>
    public const int ThrowerLit = (Lit & ~Mask) | Thrower;

    /// <summary>
    /// Has <paramref name="lamp"/> light only what stands behind the front, and show only in the air there
    /// (<see cref="AirLight"/>), not over the pieces of the room's tiles drawn in front.
    /// </summary>
    public static void Throw(PointLight2D lamp)
    {
        ArgumentNullException.ThrowIfNull(lamp);
        lamp.RangeItemCullMask = Mask;
        ShowInAir(lamp);
    }

    /// <summary>
    /// Has <paramref name="lamp"/>, thrown from behind the front, show in the air there (<see cref="AirLight"/>), its
    /// shadows falling there: an item takes a light's shadows only where its own light mask is among those the light
    /// casts shadows for, and her visor's cone in the air, lighting the air without casting its shadows on it, went on
    /// through every wall, pillar and block (#4558).
    /// </summary>
    public static void ShowInAir(PointLight2D lamp)
    {
        ArgumentNullException.ThrowIfNull(lamp);
        lamp.RangeItemCullMask |= AirLight.Mask;
        lamp.ShadowItemCullMask |= AirLight.Mask;
    }
}
