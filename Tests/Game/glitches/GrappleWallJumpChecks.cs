using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Schemes;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>The jump off a wall the grapple beam holds Samus against (#5387).</summary>
public sealed class GrappleWallJumpChecks
{
    /// <summary>
    /// Drawn in to a wall of grapple blocks, she faces it; let go, a press of the jump within the window jumps her off it,
    /// up and away, on either side, by CLASSIC's shot and by MODERN's own grapple button. The cartridge's wall poses face
    /// the wall they hold her against (<c>$9B:C43E</c>, <c>$91:B629</c>), and the wall is felt for the way she faces.
    /// </summary>
    [Check]
    public void LetGoOfAWallOfGrappleBlocksSheJumpsOffIt()
    {
        foreach (Facing side in new[] { Facing.Left, Facing.Right })
        {
            foreach (bool modern in new[] { false, true })
            {
                using GlitchPlay play = HeldAgainstTheWall(side, modern);
                Samus samus = play.Samus;
                string where = $"{side} wall, {(modern ? "MODERN" : "CLASSIC")}";
                Expect.True(samus.Facing == side, $"{where}: she faces the wall, as she faces {samus.Facing}");

                int from = samus.Position.Y.Whole, across = samus.Position.X.Whole;
                play.StepInputs();
                for (int update = 0; update < 20; update++)
                    play.StepInputs("jump");
                Expect.True(samus.State is WallJumpingState, $"{where}: she jumps off the wall, as she is {samus.State.GetType().Name}");
                Expect.True(samus.Position.Y.Whole < from, $"{where}: the jump takes her up");
                Expect.True(side == Facing.Left ? samus.Position.X.Whole > across : samus.Position.X.Whole < across, $"{where}: and away from the wall");
            }
        }
    }

    /// <summary>A press that comes only after the window has run out finds her dropped: she does not jump.</summary>
    [Check]
    public void AfterTheWindowSheIsDropped()
    {
        using GlitchPlay play = HeldAgainstTheWall(Facing.Left, modern: false);
        int from = play.Samus.Position.Y.Whole;
        for (int update = 0; update < 40; update++)
            play.StepInputs();
        play.StepInputs("jump");
        Expect.True(play.Samus.State is not WallJumpingState, "the window over, she does not jump off the wall");
        Expect.True(play.Samus.Position.Y.Whole >= from, "she falls");
    }

    /// <summary>A play with her drawn in to a wall of grapple blocks on <paramref name="side"/>, the line still held.</summary>
    private static GlitchPlay HeldAgainstTheWall(Facing side, bool modern)
    {
        const int columns = 32, floor = 44, startsFromWall = 40, standsAt = 683;
        var rows = new string[floor + 4];
        for (int row = 0; row < rows.Length; row++)
            rows[row] = row >= floor ? new string('#', columns) : $"##g{new string('.', columns - 6)}g##";
        var room = new GlitchRoom("grapple_wall_jump", rows)
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['g'] = new() { ["kind"] = "block", ["picture"] = "", ["block"] = "blocks/grapple_anchor.json" },
            },
        };

        int wall = side == Facing.Left ? 3 * 16 : (columns - 3) * 16;
        var play = new GlitchPlay(room, PixelPosition.FromWhole(side == Facing.Left ? wall + startsFromWall : wall - startsFromWall, standsAt), side, tasSync: false);
        if (modern)
            play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = ModernScheme.Called });
        play.Samus.Inventory.Grant(Equipment.GrappleBeam);
        if (!modern)
            play.Samus.Select(Equipment.GrappleBeam);

        string grapples = modern ? PlayInputs.Grapple : GameAction.Attack.Name;
        for (int update = 0; update < 20; update++)
            play.StepInputs();
        for (int update = 0; update < 14; update++)
            play.StepInputs("jump", Actions.AngleUp.Name);
        for (int update = 0; update < 60 && play.Samus.State is not GrappleWallGrabState; update++)
            play.StepInputs(Actions.AngleUp.Name, grapples);
        Expect.True(play.Samus.State is GrappleWallGrabState, $"the line draws her in to the wall, as she is {play.Samus.State.GetType().Name}");
        return play;
    }
}
