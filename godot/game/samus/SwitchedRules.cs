using Engine.Actors;
using Engine.Collision;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// What the rules a physics profile may switch on do (#4859, <see cref="Rebirth.Values.SamusRulesData"/>), each the
/// game's own and the same whichever profile switches it on: the numbers each rule is made of, with the address Super
/// Metroid Redux's patch (ShadowOne333/Super-Metroid-Redux, its <c>code/main.asm</c>) writes it at, which every rule here
/// comes from (#4291). A value the cartridge has too is not one of these: it is the profile's, in its data.
/// </summary>
public static class SwitchedRules
{
    /// <summary>
    /// How far a damage boost lifts her on the update she goes into it by her input: six pixels ($A0:FF00, the call of
    /// $90:F780 with -6).
    /// </summary>
    public const int BackflipFirstLift = 6;

    /// <summary>
    /// How far she is lifted on an update of a damage boost after its first, by the count of its updates, which the
    /// patch keeps at $05D5 ($A0:FF00): five pixels on the first four, three on each up to the 36th, and none after.
    /// </summary>
    public static int BackflipLift(int count) => count switch
    {
        <= 0 => 0,
        >= 0x25 => 0,
        >= 5 => 3,
        _ => 5,
    };

    /// <summary>The run's speed a horizontal shinespark leaves her with when a slope turns it into a run ($94:B1F0).</summary>
    public const int SparkRestartDash = 9;

    /// <summary>How far up a horizontal shinespark that turns into a run is put ($94:B1F0, a move of -2).</summary>
    public const int SparkRestartLift = 2;

    /// <summary>The fuse of a bomb laid on the ground with down held: it goes off on the next update ($90:F750).</summary>
    public const int InstantBombFuse = 1;

    /// <summary>The whole pixels of upward speed a Super Missile fired straight down in the air gives her ($90:FAA0).</summary>
    public const int SuperMissileRecoil = 3;

    /// <summary>How long each picture of a spring ball's roll on the ground is held, out of liquid ($90:F6DA).</summary>
    private const int RollPictureUpdates = 3;

    /// <summary>How long each picture of the roll is held under water without the gravity suit ($90:F6DA).</summary>
    private const int SubmergedRollPictureUpdates = 7;

    /// <summary>How many pictures a ball's roll on the ground has before it starts again (the cartridge's $91:B378, eight and then its end).</summary>
    public const int RollPictures = 8;

    /// <summary>
    /// How long a picture of the spring ball's roll on the ground is held at <paramref name="runWhole"/> whole pixels of
    /// the run's speed: three updates less that speed, or seven under water without the gravity suit, at least one.
    /// </summary>
    public static int RollPictureLength(int runWhole, bool submerged) =>
        Math.Max(1, (submerged ? SubmergedRollPictureUpdates : RollPictureUpdates) - runWhole);

    /// <summary>
    /// Whether her move passes through <paramref name="solid"/> where she passes frozen enemies ($A0:FFD0): a frozen
    /// enemy, one solid only while frozen, met by a move that does not go down while her body attacks as the speed
    /// booster's boost, the shinespark or the screw attack. Its freeze runs out as she passes. A platform, and a frozen
    /// enemy landed on from above, stop her as on the cartridge.
    /// </summary>
    public static bool PassesFrozenEnemy(Collider solid, bool downward)
    {
        if (downward || solid.CollisionOwner is not Enemy enemy || !enemy.IsFrozen || enemy.IsSolidWhenNotFrozen
            || enemy.Room.Player is not Samus samus || !samus.Decides(Decisions.PassesFrozenEnemies))
            return false;
        if (!new[] { HitKinds.SpeedBoost, HitKinds.Shinespark, HitKinds.ScrewAttack }.Any(kind => samus.Power(kind) is { IsActive: true }))
            return false;
        enemy.Thaw();
        return true;
    }
}
