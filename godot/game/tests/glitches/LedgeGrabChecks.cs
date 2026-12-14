using System;
using System.IO;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The ledge grab (<see cref="LedgeRules"/>), played with the project's Ledge Grab mod: a ledge of three blocks' height
/// standing on the floor, its top at row 8 (y 128), its left face at column 9 (x 144); she falls beside it.
/// </summary>
public sealed class LedgeGrabChecks
{
    /// <summary>The project's Ledge Grab mod.</summary>
    private static readonly ProjectMod Mod = new("ledge_grab");

    private const int Lip = 128, Face = 144, Most = 120;

    /// <summary>A floor at row 12 and the ledge, columns 9 to 15 from row 8 down; and, with <paramref name="ceiling"/>, a ceiling over the ledge at that row.</summary>
    private static GlitchRoom Room(string name, int? ceiling = null) =>
        GlitchRoom.Open(name, 16, 16, (column, row) => row >= 12 || (column >= 9 && row >= 8) || (ceiling == row && column >= 9));

    /// <summary>Play with the mod or without it, Samus put falling beside the ledge's face, her top above the lip.</summary>
    /// <param name="inWindow">Whether her top is put just inside the window below which she grabs, so that she may grab at once.</param>
    /// <param name="adrift">Whether she is left adrift, neither rising nor falling, as something that puts her in the air without starting a fall leaves her.</param>
    private static GlitchPlay FallingBeside(string name, bool mod = true, int? ceiling = null, bool inWindow = false, bool adrift = false)
    {
        GlitchPlay play = mod ? ReduxPhysicsChecks.Play(Room(name, ceiling), PixelPosition.FromWhole(64, 171), Mod)
            : ReduxPhysicsChecks.Play(Room(name, ceiling), PixelPosition.FromWhole(64, 171));
        play.Samus.Position = PixelPosition.FromWhole(Face - 5, inWindow ? Lip - LedgeRules.GrabWindow + 21 : Lip - 10);
        play.Samus.Facing = Facing.Right;
        play.Samus.ChangeState(new FallingState());
        if (!adrift)
            play.Samus.FallFromRest();
        return play;
    }

    /// <summary>Steps with <paramref name="held"/> until <paramref name="done"/>, failing after <see cref="Most"/> updates.</summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, string what, params GameAction[] held)
    {
        for (int update = 0; update < Most; update++)
        {
            if (done())
                return;
            play.Step(held);
        }

        throw new InvalidOperationException($"{what} did not happen in {Most} updates; she is {play.Samus.State.GetType().Name} at {play.Samus.Position}.");
    }

    private static void Hang(GlitchPlay play) =>
        StepUntil(play, () => play.Samus.State is LedgeHangState, "the grab", GameAction.Right);

    [Check]
    public void FallingHoldingTowardTheWallSheHangsWithHerArmOverTheLip()
    {
        using var play = FallingBeside("ledge_hang");
        Hang(play);
        play.Step(GameAction.Right);
        Expect.True(play.Samus.State is LedgeHangState, "she hangs on");
        Expect.Equal(Face - LedgeRules.HangReach, play.Samus.Position.X.Whole);
        Expect.Equal(Lip + LedgeRules.HangDrop, play.Samus.Position.Y.Whole);
        Expect.True(play.Samus.BodyRect.Right <= Face, "her body is clear of the wall");
        Expect.Equal(LedgeRules.HangLook, ((ISamusLook)play.Samus.State).Look);
        Expect.Equal(Aim.Forward, play.Samus.Aim);
    }

    [Check]
    public void AdriftSheGrabsAsFalling()
    {
        using var play = FallingBeside("ledge_adrift", inWindow: true, adrift: true);
        Expect.False(play.Samus.IsFalling, "she is adrift");
        for (int update = 0; update < 3; update++)
            play.Step(GameAction.Right);
        Expect.True(play.Samus.State is LedgeHangState, "adrift, on her way down, she grabs");
    }

    [Check]
    public void WithoutTheModOrTheWayToTheWallSheFallsPast()
    {
        using (var play = FallingBeside("ledge_no_mod", mod: false))
        {
            for (int update = 0; update < 30; update++)
                play.Step(GameAction.Right);
            Expect.False(play.Samus.State is LedgeHangState, "the cartridge has no grab");
        }

        using (var play = FallingBeside("ledge_not_held"))
        {
            for (int update = 0; update < 30; update++)
                play.Step();
            Expect.False(play.Samus.State is LedgeHangState, "she grabs only holding toward the wall");
        }
    }

    [Check]
    public void UpClimbsHerOntoTheTopStanding()
    {
        using var play = FallingBeside("ledge_climb");
        Hang(play);
        play.Step(GameAction.Up);
        Expect.True(play.Samus.State is LedgeClimbState, "up climbs");
        Expect.Equal(LedgeRules.ClimbLookName, ((ISamusLook)play.Samus.State).Look);
        StepUntil(play, () => play.Samus.State is not LedgeClimbState, "the climb's end");
        Expect.True(play.Samus.State is StandingState, $"she stands on top, not {play.Samus.State.GetType().Name}");
        Expect.Equal(Lip - 1, play.Samus.Feet.Y.Whole);
        Expect.Equal(Face, play.Samus.BodyRect.Left);
        play.Steps(10);
        Expect.Equal(Lip - 1, play.Samus.Feet.Y.Whole);
    }

    [Check]
    public void UnderALowCeilingSheClimbsIntoTheBall()
    {
        using var play = FallingBeside("ledge_ball", ceiling: 6);
        play.Samus.Inventory.Grant(Equipment.MorphBall);
        Hang(play);
        play.Step(GameAction.Up);
        StepUntil(play, () => play.Samus.State is not LedgeClimbState, "the climb's end");
        Expect.True(play.Samus.State is CrawlingState, $"she is curled on top, not {play.Samus.State.GetType().Name}");
        Expect.Equal(Lip - 1, play.Samus.Feet.Y.Whole);
    }

    [Check]
    public void UnderALowCeilingWithoutTheBallSheFallsPast()
    {
        using var play = FallingBeside("ledge_no_ball", ceiling: 6);
        for (int update = 0; update < 30; update++)
            play.Step(GameAction.Right);
        Expect.False(play.Samus.State is LedgeHangState, "a ledge she could never climb onto is not grabbed");
    }

    [Check]
    public void TheJumpGoesUpTowardTheWallAndHoldingTowardItLandsHerOnTop()
    {
        using var play = FallingBeside("ledge_jump");
        Hang(play);
        play.Step(GameAction.Jump, GameAction.Right);
        Expect.True(play.Samus.State is JumpingState, $"a jump up, not {play.Samus.State.GetType().Name}");
        Expect.Equal(Facing.Right, play.Samus.Facing);
        StepUntil(play, () => play.Samus.State is StandingState, "the landing on top", GameAction.Jump, GameAction.Right);
        Expect.Equal(Lip - 1, play.Samus.Feet.Y.Whole);
    }

    [Check]
    public void HoldingAwaySheLooksBackHangingAndTheJumpKicksHerOffTheWall()
    {
        using var play = FallingBeside("ledge_look_back");
        Hang(play);
        for (int update = 0; update < 30; update++)
            play.Step(GameAction.Left);
        Expect.True(play.Samus.State is LedgeHangState, $"looking back she hangs on, not {play.Samus.State.GetType().Name}");
        Expect.Equal(LedgeRules.LookBackLook, ((ISamusLook)play.Samus.State).Look);
        play.Step();
        Expect.Equal(LedgeRules.HangLook, ((ISamusLook)play.Samus.State).Look);
        play.Step(GameAction.Left);
        play.Step(GameAction.Jump, GameAction.Left);
        Expect.True(play.Samus.State is WallJumpingState, $"a wall jump, not {play.Samus.State.GetType().Name}");
        Expect.Equal(Facing.Left, play.Samus.Facing);
    }

    [Check]
    public void DownLetsGoAndTheWaitToGrabAgainRunsOutOnTheGround()
    {
        using var play = FallingBeside("ledge_drop");
        Hang(play);
        play.Step(GameAction.Down);
        Expect.True(play.Samus.State is FallingState, $"down lets go, not {play.Samus.State.GetType().Name}");
        StepUntil(play, () => play.Samus.State is StandingState, "the landing");
        play.Steps(LedgeRules.RegrabWait);

        // Her top just inside the window, she grabs on the first update she may.
        play.Samus.Position = PixelPosition.FromWhole(Face - 5, Lip - LedgeRules.GrabWindow + 21);
        play.Samus.ChangeState(new FallingState());
        play.Samus.FallFromRest();
        for (int update = 0; update < 3; update++)
            play.Step(GameAction.Right);
        Expect.True(play.Samus.State is LedgeHangState, "the wait after letting go runs out on the ground too");
    }

    [Check]
    public void LeftAndRightHeldTogetherKeepHerHanging()
    {
        using var play = FallingBeside("ledge_both");
        Hang(play);
        play.Step(GameAction.Left, GameAction.Right);
        Expect.True(play.Samus.State is LedgeHangState, "both held ask no way");
    }

    [Check]
    public void AGrappleLineOutStopsTheGrab()
    {
        using var play = FallingBeside("ledge_grapple");

        // Her top a few pixels above the window, she reaches it while the line is still out.
        play.Samus.Position = PixelPosition.FromWhole(Face - 5, Lip - LedgeRules.GrabWindow - 4 + 21);
        play.Samus.Inventory.Grant(Equipment.GrappleBeam);
        play.Samus.Select(Equipment.GrappleBeam);

        // Fired diagonally up, over the ledge, the line flies free while she falls on.
        play.Step(GameAction.Right, GameAction.Up, GameAction.Attack);
        Expect.True(play.Samus.Grapple is { IsOut: true }, "the line is out");
        bool reached = false;
        int updates = 0;
        for (int update = 0; update < 40 && play.Samus.Grapple is { IsOut: true, IsLatched: false }; update++)
        {
            updates++;
            reached |= LedgeRules.Find(play.Samus.BodyRect, Facing.Right, play.Samus.IsFreeOfWalls) is not null;
            play.Step(GameAction.Right, GameAction.Up, GameAction.Attack);
            Expect.False(play.Samus.State is LedgeHangState && play.Samus.Grapple is { IsOut: true }, "she grabs no ledge with the line out");
        }

        Expect.True(reached, $"she fell past the ledge with the line out ({updates} updates, top {play.Samus.BodyRect.Top}, {play.Samus.State.GetType().Name})");
    }

    /// <summary>
    /// The pictures she hangs in lie as <see cref="LedgeRules.HangReach"/> and <see cref="LedgeRules.HangDrop"/> place
    /// them: nothing of her is drawn over the wall, her arm cannon's rim reaches over the lip, and the two pictures of
    /// a side differ, which is her sway.
    /// </summary>
    [Check]
    public void ThePicturesSheHangsInLieBesideTheWallWithTheRimOverTheLip()
    {
        using var assets = new GlitchAssets();
        var pictures = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(assets.Root, "pictures.json")))!["pictures"]!;
        var timelines = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(assets.Root, "samus", "samus.json")))!["timelines"]!;
        foreach (string look in new[] { LedgeRules.HangLook, LedgeRules.LookBackLook })
        foreach (Facing side in new[] { Facing.Right, Facing.Left })
        {
            var steps = timelines[$"{look}_{(side == Facing.Right ? "right" : "left")}"]!["steps"]!.AsArray();
            Expect.Equal(2, steps.Count);
            Expect.True((string)steps[0]!["picture"]! != (string)steps[1]!["picture"]!, "the two pictures differ");
            foreach (var step in steps)
            {
                var named = pictures[(string)step!["picture"]!]!;
                string id = (string)named["id"]!;
                using Godot.Image image = Godot.Image.LoadFromFile(Path.Combine(assets.Root, "pictures", id[..2], id + ".png"));
                if (((int)named["turn"]! & 1) != 0)
                    image.FlipX();

                // The wall's face and the lip, in the picture: her middle is the picture's.
                int middle = image.GetWidth() / 2, lip = image.GetHeight() / 2 - LedgeRules.HangDrop;
                int overWall = 0, overLip = 0;
                for (int y = 0; y < image.GetHeight(); y++)
                {
                    for (int x = 0; x < image.GetWidth(); x++)
                    {
                        bool pastFace = side == Facing.Right ? x >= middle + LedgeRules.HangReach : x < middle - LedgeRules.HangReach;
                        if (image.GetPixel(x, y).A == 0 || !pastFace)
                            continue;
                        if (y >= lip)
                            overWall++;
                        else
                            overLip++;
                    }
                }

                Expect.Equal(0, overWall, $"{look} {side}: nothing of her is drawn over the wall");
                Expect.True(overLip > 0, $"{look} {side}: her arm cannon's rim reaches over the lip");
            }
        }

        // The climb shows a picture for each of its poses, for as long as the game holds her there.
        foreach (string side in new[] { "right", "left" })
        {
            var climb = timelines[$"{LedgeRules.ClimbLookName}_{side}"]!["steps"]!.AsArray();
            Expect.Equal(LedgeRules.ClimbPoses.Length, climb.Count);
            for (int pose = 0; pose < climb.Count; pose++)
                Expect.Equal(LedgeRules.ClimbPoses[pose].Updates, (int)climb[pose]!["updates"]!);
        }
    }
}
