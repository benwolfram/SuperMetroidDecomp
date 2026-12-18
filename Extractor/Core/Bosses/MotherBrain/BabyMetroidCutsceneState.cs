using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Corpses;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The Baby Metroid cutscene entrance, Mother Brain drain,
/// release, ceiling retreat, route to Samus, latch, and healing, and the movement they share.
/// </summary>
/// <remarks>
/// The entrance moves by a velocity, its speed and position carrying their fractions of a pixel in their types, and the
/// curved entrance follows the shared trigonometry (<c>SpeedAlongAngle.Along</c>). Those steps decide the update
/// on which the Baby's hit area reaches Mother Brain's brain, so a smooth curve that looks the same would change it.
/// </remarks>
public sealed partial class BabyMetroidCutsceneState
{
    /// <summary>How far the Baby's hit area reaches to either side of its center: 36 room pixels.</summary>
    public const int XHitboxRadius = 36;
    /// <summary>How far the Baby's hit area reaches above and below its center: 36 room pixels.</summary>
    public const int YHitboxRadius = 36;
}
