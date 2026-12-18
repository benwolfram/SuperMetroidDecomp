using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Engine.Actors;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's Power Bomb against hidden blocks, as an option of the project's mod <c>redux</c>, POWER BOMB
/// REVEAL. The cartridge's reactions to a blast show a block for what it is to a bomb's ($0500) and leave it to a
/// Power Bomb's ($0300): a Super Missile block's ($84:CF67) and a crumble or Speed Booster block's ($84:CFA0).
/// Redux's shows a Super Missile block to both ($84:CF70, $84:FFB0), and its change to the other setup ($84:CFA9)
/// returns from it before it can delete the reaction, so those blocks are shown to both too. The option gives the
/// block types' <c>hidden_until</c> as bomb and power_bomb.
/// </summary>
public sealed class ReduxPowerBombRevealChecks
{
    /// <summary>
    /// The project's mod of Super Metroid Redux, with its Power Bomb Reveal on and its other options off.
    /// </summary>
    private static readonly ProjectMod Reveal = new("redux", "power_bomb_reveal");

    /// <summary>The project's mod of Super Metroid Redux, with its Power Bomb Reveal off.</summary>
    private static readonly ProjectMod Without = new("redux", "weapon_cooldown");

    /// <summary>
    /// A Power Bomb laid among hidden blocks: a Speed Booster block, Super Missile blocks, one that grows back and one
    /// that does not, and a crumble block. With the option its blast shows all four and breaks none; without it, as
    /// the cartridge, all four stay hidden.
    /// </summary>
    [Check]
    public void ReduxsPowerBombShowsHiddenBlocks()
    {
        Expect.Equal(Shown, Blast(Reveal));
        Expect.Equal(Hidden, Blast(Without));
    }

    /// <summary>
    /// A bomb shows the hidden Super Missile block beside it with the option and without it, as the cartridge's does.
    /// </summary>
    [Check]
    public void ABombShowsAHiddenSuperMissileBlockEitherWay()
    {
        const string bombed = "speed hidden, respawning shown, permanent hidden, crumble hidden, broken none";
        Expect.Equal(bombed, Bombed(Reveal));
        Expect.Equal(bombed, Bombed(Without));
    }

    /// <summary>The blocks, each hidden and none broken.</summary>
    private const string Hidden = "speed hidden, respawning hidden, permanent hidden, crumble hidden, broken none";

    /// <summary>The blocks, each shown and none broken.</summary>
    private const string Shown = "speed shown, respawning shown, permanent shown, crumble shown, broken none";

    /// <summary>
    /// A plain room in the graphics of Green Brinstar, its floor at row 12, with a respawning Speed Booster block, a
    /// respawning and a permanent Super Missile block and a crumble block standing on it.
    /// </summary>
    private static GlitchRoom Room() =>
        new("redux_power_bomb_reveal", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            11 => "....S.R.....P.C.",
            >= 12 => "################",
            _ => "................",
        })])
        {
            // Graphics that hold the pictures of all four blocks shown.
            Graphics = "green_blue_brinstar",
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['S'] = Block("special_respawning_speed_block"),
                ['R'] = Block("shot_block_respawning_super_missile_block"),
                ['P'] = Block("shot_block_permanent_super_missile_block"),
                ['C'] = Block("special_permanent_crumble1x1"),
            },
        };

    /// <summary>A tile of the block type <paramref name="type"/>, by its file's name.</summary>
    private static Dictionary<string, object> Block(string type) =>
        new() { ["kind"] = "block", ["block"] = $"blocks/{type}.json" };

    /// <summary>
    /// Lays a Power Bomb at her feet, between the blocks, with <paramref name="mod"/> laid, and tells the blocks once
    /// the blast is over.
    /// </summary>
    private static string Blast(ProjectMod mod)
    {
        using var play = ReduxPhysicsChecks.Play(Room(), PixelPosition.FromWhole(152, 171), mod);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 1);
        samus.Inventory.Fill(Amounts.PowerBombs);
        play.Step();
        Expect.Equal(Hidden, Blocks(play), "before the blast");
        PowerBomb bomb = Captures.LayPowerBomb(samus, PixelPosition.FromWhole(152, 184));
        for (int update = 0; update < 400 && play.Room.Projectiles.Contains(bomb); update++)
            play.Step();
        Expect.False(play.Room.Projectiles.Contains(bomb), "the blast ends within 400 updates");
        return Blocks(play);
    }

    /// <summary>
    /// Lays a bomb beside the respawning block alone, with <paramref name="mod"/> laid, and tells the blocks once it
    /// has gone off.
    /// </summary>
    private static string Bombed(ProjectMod mod)
    {
        using var play = ReduxPhysicsChecks.Play(Room(), PixelPosition.FromWhole(40, 171), mod);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.Grant(Equipment.Bombs);
        play.Step();
        WeaponStats stats = samus.Weapons.Named(Arsenal.Bomb);
        Projectile laid = samus.Weapons.Launch(samus, stats, PixelPosition.FromWhole(112, 184), PixelVelocity.Zero,
                stats.ShotsFor(samus.Inventory, charged: false)[0].Projectile)
            ?? throw new CheckFailedException("No bomb was laid.");
        for (int update = 0; update < 200 && play.Room.Projectiles.Contains(laid); update++)
            play.Step();
        Expect.False(play.Room.Projectiles.Contains(laid), "the bomb goes off within 200 updates");
        return Blocks(play);
    }

    /// <summary>Whether each block stands hidden or shown, and which are broken.</summary>
    private static string Blocks(GlitchPlay play)
    {
        Terrain terrain = play.Room.Terrain;
        (string Name, int Column)[] blocks = [("speed", 4), ("respawning", 6), ("permanent", 12), ("crumble", 14)];
        var states = new List<string>();
        var broken = new List<string>();
        foreach ((string name, int column) in blocks)
        {
            var square = new PixelRect(column * 16, 11 * 16, 16, 16);
            Block? block = terrain.BlocksIn(square).SingleOrDefault();
            if (block is null)
            {
                broken.Add(name);
                states.Add($"{name} gone");
                continue;
            }

            states.Add($"{name} {(block.Hidden ? "hidden" : "shown")}");
        }

        return $"{string.Join(", ", states)}, broken {(broken.Count == 0 ? "none" : string.Join(" ", broken))}";
    }
}
