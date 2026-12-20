using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World;

namespace Game.Tests.Glitches;

/// <summary>Checks of the condition on a broken block (#5355).</summary>
public sealed class BlockConditionChecks
{
    /// <summary>
    /// A condition on the block at a place is false while the block stands and true once it is broken: the Early Supers
    /// Room's top is revealed as the block that opens the way to it breaks (#5355).
    /// </summary>
    [Check]
    public void ABlockBrokenIsTrueOnceTheBlockIsBroken()
    {
        var room = new GlitchRoom("block_condition", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            < 12 => new string('.', 32),
            12 => new string('r', 10) + "SSS" + new string('r', 19),
            _ => new string('r', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = "tiles/lower_crateria/100_h.png" },
                ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/shot_block_permanent_break1x1.json" },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        var broken = new Condition { Kind = ConditionKind.BlockBroken, About = "168,196" };
        var rock = new Condition { Kind = ConditionKind.BlockBroken, About = "40,196" };
        Expect.True(!broken.IsTrue(play.Room), "the block is broken before it is shot");

        play.Room.Terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("beam")), new PixelRect(10 * 16, 12 * 16, 48, 16));
        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.True(broken.IsTrue(play.Room), "the block shot is not broken");
        Expect.True(!rock.IsTrue(play.Room), "the rock beside it is broken");
    }
}
