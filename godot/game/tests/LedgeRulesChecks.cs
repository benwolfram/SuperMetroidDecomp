using System;
using System.Linq;
using Engine.Actors;
using Engine.Shared;
using Engine.Tests;

namespace Game.Tests;

/// <summary>Where the ledge grab finds a ledge and puts Samus on it (<see cref="LedgeRules"/>), in rooms of solid rectangles.</summary>
public sealed class LedgeRulesChecks
{
    /// <summary>A wall right of her from x 32 to 48, its top at 64.</summary>
    private static readonly PixelRect RightWall = new(32, 64, 16, 64);

    /// <summary>A wall left of her from x 0 to 16, its top at 64.</summary>
    private static readonly PixelRect LeftWall = new(0, 64, 16, 64);

    private static Func<PixelRect, bool> Room(params PixelRect[] solids) =>
        rect => !solids.Any(solid => rect.Left < solid.Right && solid.Left < rect.Right && rect.Top < solid.Bottom && solid.Top < rect.Bottom);

    /// <summary>Her standing body, ten wide and 42 tall, its top at <paramref name="top"/>, touching x 32 on the right.</summary>
    private static PixelRect BodyTouchingRight(int top) => new(22, top, 10, 42);

    [Check]
    public void ALipWithinTheWindowBelowHerTopIsALedge()
    {
        Expect.Equal(new LedgeRules.Ledge(32, 64), LedgeRules.Find(BodyTouchingRight(58), Facing.Right, Room(RightWall)));
        Expect.Equal(new LedgeRules.Ledge(32, 64), LedgeRules.Find(BodyTouchingRight(52), Facing.Right, Room(RightWall)));
        Expect.Equal(new LedgeRules.Ledge(32, 64), LedgeRules.Find(BodyTouchingRight(64), Facing.Right, Room(RightWall)));
    }

    [Check]
    public void ALipTooFarBelowOrAWallAtHerHeadIsNone()
    {
        Expect.Equal(null, LedgeRules.Find(BodyTouchingRight(51), Facing.Right, Room(RightWall)));
        Expect.Equal(null, LedgeRules.Find(BodyTouchingRight(66), Facing.Right, Room(RightWall)));
    }

    [Check]
    public void AWallWithNoRoomAboveItsTopIsNoLedge()
    {
        var above = new PixelRect(32, 40, 16, 16);
        Expect.Equal(null, LedgeRules.Find(BodyTouchingRight(58), Facing.Right, Room(RightWall, above)));
    }

    [Check]
    public void AGapBesideHerIsNoLedge() =>
        Expect.Equal(null, LedgeRules.Find(new PixelRect(20, 58, 10, 42), Facing.Right, Room(RightWall)));

    [Check]
    public void ALedgeIsFoundOnTheLeftByTheWallsRightFace() =>
        Expect.Equal(new LedgeRules.Ledge(16, 64), LedgeRules.Find(new PixelRect(16, 58, 10, 42), Facing.Left, Room(LeftWall)));

    [Check]
    public void SheHangsWithHerArmOverTheLipAndClimbsOntoTheTop()
    {
        var ledge = new LedgeRules.Ledge(32, 64);
        Expect.Equal(PixelPosition.FromWhole(23, 87), LedgeRules.HangAt(ledge, Facing.Right));
        Expect.Equal(PixelPosition.FromWhole(37, 43), LedgeRules.TopAt(ledge, Facing.Right, 5, 21));

        var left = new LedgeRules.Ledge(16, 64);
        Expect.Equal(PixelPosition.FromWhole(25, 87), LedgeRules.HangAt(left, Facing.Left));
        Expect.Equal(PixelPosition.FromWhole(11, 43), LedgeRules.TopAt(left, Facing.Left, 5, 21));
    }

    [Check]
    public void TheClimbHaulsUpBesideTheWallThenKneelsOnTheTopAndStands()
    {
        var ledge = new LedgeRules.Ledge(32, 64);
        var hang = LedgeRules.HangAt(ledge, Facing.Right);
        var top = LedgeRules.TopAt(ledge, Facing.Right, 5, 21);

        // The dip and the haul stay beside the wall: the haul is in the pictures, her middle stays at the hang's.
        Expect.True(LedgeRules.ClimbAt(ledge, Facing.Right, 1).Y > hang.Y, "the climb starts with a dip");
        for (int update = 1; update <= LedgeRules.ClamberedUpdates; update++)
        {
            PixelPosition at = LedgeRules.ClimbAt(ledge, Facing.Right, update);
            Expect.Equal(hang.X, at.X);
            Expect.True(Math.Abs(at.Y.Whole - hang.Y.Whole) <= 1, $"update {update} hauls in place");
        }

        // Each pose is held a few updates, as the cartridge's are, and none slides: it moves only between poses.
        int held = 1;
        for (int update = 2; update <= LedgeRules.ClimbUpdates + 1; update++)
        {
            bool moved = update > LedgeRules.ClimbUpdates
                || LedgeRules.ClimbAt(ledge, Facing.Right, update) != LedgeRules.ClimbAt(ledge, Facing.Right, update - 1);
            if (!moved)
            {
                held++;
                continue;
            }

            Expect.True(held >= 3, $"the pose before update {update} is held {held} updates");
            held = 1;
        }

        // After the haul she is on the top, moving only away from the wall.
        for (int update = LedgeRules.ClamberedUpdates + 1; update <= LedgeRules.ClimbUpdates; update++)
        {
            PixelPosition at = LedgeRules.ClimbAt(ledge, Facing.Right, update);
            Expect.True(at.Y.Whole < ledge.Lip && at.X.Whole > ledge.Face - 5, $"update {update} is on the top");
            if (update > LedgeRules.ClamberedUpdates + 1)
                Expect.True(at.X >= LedgeRules.ClimbAt(ledge, Facing.Right, update - 1).X, $"update {update} moves only onto the top");
        }

        // Crouched on the top at the crouch's place, and at the stand's place on the last update.
        Expect.Equal(LedgeRules.TopAt(ledge, Facing.Right, 5, 16), LedgeRules.ClimbAt(ledge, Facing.Right, LedgeRules.CrouchedUpdates));
        Expect.Equal(top.X, LedgeRules.ClimbAt(ledge, Facing.Right, LedgeRules.ClimbUpdates).X);

        // A ledge on her left is the mirror.
        var left = new LedgeRules.Ledge(16, 64);
        for (int update = 1; update <= LedgeRules.ClimbUpdates; update++)
        {
            Expect.Equal(32 - LedgeRules.ClimbAt(ledge, Facing.Right, update).X.Whole, LedgeRules.ClimbAt(left, Facing.Left, update).X.Whole - 16);
            Expect.Equal(LedgeRules.ClimbAt(ledge, Facing.Right, update).Y, LedgeRules.ClimbAt(left, Facing.Left, update).Y);
        }
    }

    [Check]
    public void SheHoldsOnWhileTheWallUnderTheLipStands()
    {
        var ledge = new LedgeRules.Ledge(32, 64);
        Expect.True(LedgeRules.Holds(ledge, Facing.Right, Room(RightWall)));
        Expect.False(LedgeRules.Holds(ledge, Facing.Right, Room()));
    }

    [Check]
    public void TheClimbPassesThroughTheRoomBetweenTheHangAndTheTop()
    {
        var hang = new PixelRect(22, 60, 10, 32);
        var top = new PixelRect(32, 22, 10, 42);
        Expect.True(Room(RightWall)(LedgeRules.ClimbsThrough(hang, top)), "the climb's way over the wall's top is free");
    }

    [Check]
    public void TheClimbEndsByItsForm()
    {
        Expect.Equal(LedgeRules.ClamberedUpdates, LedgeRules.ClimbUpdatesFor(Player.Crawling));
        Expect.Equal(LedgeRules.CrouchedUpdates, LedgeRules.ClimbUpdatesFor(Player.Crouching));
        Expect.Equal(LedgeRules.ClimbUpdates, LedgeRules.ClimbUpdatesFor(Player.Standing));
        Expect.True(LedgeRules.ClamberedUpdates < LedgeRules.CrouchedUpdates && LedgeRules.CrouchedUpdates < LedgeRules.ClimbUpdates, "each ends further on");
    }

    [Check]
    public void TheClimbsRoomIsBetweenTheHangAndTheTop()
    {
        var hang = new PixelRect(22, 60, 10, 42);
        var top = new PixelRect(32, 22, 10, 42);
        Expect.Equal(new PixelRect(22, 22, 20, 42), LedgeRules.ClimbsThrough(hang, top));
        var leftHang = new PixelRect(16, 60, 10, 42);
        var leftTop = new PixelRect(6, 22, 10, 42);
        Expect.Equal(new PixelRect(6, 22, 20, 42), LedgeRules.ClimbsThrough(leftHang, leftTop));
    }
}
