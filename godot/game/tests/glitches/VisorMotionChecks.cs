using Engine.Tests;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// How the visor's HUD moves with Samus (<see cref="VisorMotion"/>): still while she keeps on as she is, nudged by a
/// change in her movement and settled after it, sunk by a landing, shaken by a hit, and not moved by a door.
/// </summary>
public sealed class VisorMotionChecks
{
    private const int Energy = 99;

    [Check]
    public void StandingStillLeavesTheHudAtRest()
    {
        var motion = new VisorMotion();
        for (int update = 0; update < 120; update++)
            Expect.Equal(Vector2I.Zero, motion.Step(new Vector2(100, 100), true, Energy));
    }

    [Check]
    public void SettingOffNudgesTheHudBackAndItSettlesWhileSheRunsOn()
    {
        var motion = new VisorMotion();
        motion.Step(new Vector2(100, 100), true, Energy);
        var offsets = new List<Vector2I>();
        for (int update = 1; update <= 90; update++)
            offsets.Add(motion.Step(new Vector2(100 + update * 3, 100), true, Energy));
        Expect.True(offsets.Take(20).Any(offset => offset.X < 0));
        Expect.True(offsets.All(offset => Math.Abs(offset.X) <= 2 && Math.Abs(offset.Y) <= 2));
        Expect.Equal(Vector2I.Zero, offsets[^1]);
    }

    [Check]
    public void LandingSinksTheHudAndItSettles()
    {
        var motion = new VisorMotion();
        motion.Step(new Vector2(100, 100), true, Energy);
        for (int update = 1; update <= 60; update++)
            motion.Step(new Vector2(100, 100), true, Energy);
        // She falls for a while, fast, and lands.
        float y = 100;
        for (int update = 0; update < 30; update++)
            motion.Step(new Vector2(100, y += 5), false, Energy);
        var after = new List<Vector2I>();
        for (int update = 0; update < 60; update++)
            after.Add(motion.Step(new Vector2(100, y), true, Energy));
        Expect.True(after.Take(10).Any(offset => offset.Y > 0));
        Expect.Equal(Vector2I.Zero, after[^1]);
    }

    [Check]
    public void AHitShakesTheHudAndItSettles()
    {
        var motion = new VisorMotion();
        for (int update = 0; update < 30; update++)
            motion.Step(new Vector2(100, 100), true, Energy);
        var after = new List<Vector2I>();
        for (int update = 0; update < 40; update++)
            after.Add(motion.Step(new Vector2(100, 100), true, Energy - 10));
        Expect.True(after.Take(12).Any(offset => offset.X > 0) && after.Take(12).Any(offset => offset.X < 0));
        Expect.Equal(Vector2I.Zero, after[^1]);
    }

    [Check]
    public void ADoorsJumpDoesNotMoveTheHud()
    {
        var motion = new VisorMotion();
        for (int update = 0; update < 30; update++)
            motion.Step(new Vector2(100, 100), true, Energy);
        Expect.Equal(Vector2I.Zero, motion.Step(new Vector2(900, 400), true, Energy));
        for (int update = 0; update < 30; update++)
            Expect.Equal(Vector2I.Zero, motion.Step(new Vector2(900, 400), true, Energy));
    }
}
