using System.Text.Json;
using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Super Metroid Redux mod's Enemy Drops: the drop chances Redux writes over the cartridge's in bank $B4
/// ($B4:F1F4 to $B4:F4B7), six bytes an enemy (small energy, big energy, Missile, nothing, Super Missile, Power Bomb),
/// laid as the enemies' own drop tables; nothing of it but their data.
/// </summary>
public sealed class ReduxEnemyDropsChecks
{
    /// <summary>
    /// Redux's six bytes for each data file the option lays, at the address its enemy header ($A0, +$3A) names, and
    /// where in the file the table lies.
    /// </summary>
    private static readonly (string File, string[] Path, int Address, int[] Chances)[] Tables =
    [
        ("enemies/geruta.json", ["drops"], 0xF1F4, [15, 60, 60, 0, 60, 60]),
        ("enemies/rio.json", ["drops"], 0xF1FA, [14, 64, 69, 8, 58, 42]),
        ("enemies/waver.json", ["drops"], 0xF200, [15, 60, 60, 0, 60, 60]),
        ("enemies/skree.json", ["drops"], 0xF206, [15, 60, 60, 0, 60, 60]),
        ("enemies/puyo.json", ["drops"], 0xF20C, [15, 60, 60, 0, 60, 60]),
        ("enemies/atomic.json", ["drops"], 0xF212, [0, 75, 60, 0, 60, 60]),
        ("enemies/mochtroid.json", ["drops"], 0xF218, [15, 60, 60, 0, 60, 60]),
        ("enemies/choot.json", ["drops"], 0xF21E, [15, 60, 60, 0, 60, 60]),
        ("enemies/zoomer.json", ["drops"], 0xF224, [15, 60, 60, 0, 60, 60]),
        ("enemies/zeela.json", ["drops"], 0xF22A, [15, 60, 60, 0, 60, 60]),
        ("enemies/sova.json", ["drops"], 0xF230, [15, 60, 60, 0, 60, 60]),
        ("enemies/mellow.json", ["drops"], 0xF236, [30, 70, 80, 6, 37, 32]),
        ("enemies/mella.json", ["drops"], 0xF23C, [30, 70, 80, 6, 37, 32]),
        ("enemies/maridia_fly.json", ["drops"], 0xF242, [30, 70, 80, 6, 37, 32]),
        ("enemies/zeb.json", ["drops"], 0xF248, [15, 60, 60, 0, 60, 60]),
        ("enemies/geega.json", ["drops"], 0xF24E, [15, 60, 60, 0, 60, 60]),
        ("enemies/zebbo.json", ["drops"], 0xF254, [15, 60, 60, 0, 60, 60]),
        ("enemies/gamet.json", ["drops"], 0xF25A, [15, 60, 60, 0, 60, 60]),
        ("enemies/zoa.json", ["drops"], 0xF260, [15, 60, 60, 0, 60, 60]),
        ("enemies/covern.json", ["drops"], 0xF266, [15, 60, 60, 0, 60, 60]),
        ("enemies/ki_hunter_green.json", ["drops"], 0xF272, [15, 60, 60, 0, 60, 60]),
        ("enemies/ki_hunter_yellow.json", ["drops"], 0xF278, [15, 60, 60, 0, 60, 60]),
        ("enemies/ki_hunter_red.json", ["drops"], 0xF27E, [15, 60, 60, 0, 60, 60]),
        ("enemies/ninja_pirate_gold.json", ["drops"], 0xF284, [15, 60, 60, 0, 60, 60]),
        ("enemies/dessgeega_large.json", ["drops"], 0xF28A, [15, 60, 60, 0, 60, 60]),
        ("enemies/walking_pirate_red.json", ["drops"], 0xF29C, [15, 60, 60, 0, 60, 60]),
        ("enemies/wall_pirate_gold.json", ["drops"], 0xF2A2, [15, 60, 60, 0, 60, 60]),
        ("enemies/wall_pirate_grey.json", ["drops"], 0xF2A8, [15, 60, 60, 0, 60, 60]),
        ("enemies/powamp.json", ["drops"], 0xF2B4, [1, 1, 1, 0, 251, 1]),
        ("enemies/cacatac.json", ["drops"], 0xF2BA, [1, 1, 1, 0, 155, 1]),
        ("enemies/grapple_ripper.json", ["drops"], 0xF2C6, [1, 1, 1, 0, 251, 1]),
        ("enemies/jet_ripper.json", ["drops"], 0xF2C6, [1, 1, 1, 0, 251, 1]),
        ("enemies/viola.json", ["drops"], 0xF2CC, [1, 1, 1, 0, 1, 155]),
        ("enemies/bull.json", ["drops"], 0xF2D2, [1, 1, 1, 0, 1, 251]),
        ("enemies/sciser.json", ["drops"], 0xF2D8, [1, 1, 1, 0, 1, 155]),
        ("enemies/dessgeega.json", ["drops"], 0xF2DE, [15, 28, 28, 0, 28, 156]),
        ("enemies/zero.json", ["drops"], 0xF2F0, [1, 1, 1, 0, 1, 155]),
        ("enemies/beetom.json", ["drops"], 0xF2F6, [1, 1, 1, 0, 1, 155]),
        ("enemies/orange_zoomer.json", ["drops"], 0xF2FC, [15, 60, 60, 0, 60, 60]),
        ("enemies/armored_zoomer.json", ["drops"], 0xF302, [15, 60, 60, 0, 60, 60]),
        ("enemies/ripper.json", ["drops"], 0xF308, [15, 60, 60, 0, 60, 60]),
        ("enemies/tripper.json", ["drops"], 0xF30E, [15, 60, 60, 0, 60, 60]),
        ("enemies/suspensor_platform.json", ["drops"], 0xF30E, [15, 60, 60, 0, 60, 60]),
        ("enemies/boyon.json", ["drops"], 0xF320, [20, 10, 85, 0, 70, 70]),
        ("enemies/sidehopper.json", ["drops"], 0xF326, [15, 60, 60, 0, 60, 60]),
        ("enemies/sidehopper_large.json", ["drops"], 0xF32C, [15, 60, 60, 0, 60, 60]),
        ("enemies/sidehopper_tourian.json", ["drops"], 0xF32C, [15, 60, 60, 0, 60, 60]),
        ("enemies/skultera.json", ["drops"], 0xF332, [15, 60, 60, 0, 60, 60]),
        ("enemies/yard.json", ["drops"], 0xF33E, [15, 60, 60, 0, 60, 60]),
        ("enemies/owtch.json", ["drops"], 0xF34A, [15, 60, 60, 0, 60, 60]),
        ("enemies/evir.json", ["drops"], 0xF350, [15, 60, 60, 0, 60, 60]),
        ("enemies/evir_spit.json", ["drops"], 0xF350, [15, 60, 60, 0, 60, 60]),
        ("enemies/holtz.json", ["drops"], 0xF356, [15, 60, 60, 0, 60, 60]),
        ("enemies/squeept.json", ["drops"], 0xF35C, [15, 60, 60, 0, 60, 60]),
        ("enemies/multiviola.json", ["drops"], 0xF362, [70, 30, 75, 6, 37, 37]),
        ("enemies/walking_pirate_grey.json", ["drops"], 0xF38C, [15, 60, 60, 0, 60, 60]),
        ("enemies/walking_pirate_green.json", ["drops"], 0xF398, [0, 28, 107, 0, 60, 60]),
        ("enemies/walking_pirate_gold.json", ["drops"], 0xF39E, [15, 60, 60, 0, 60, 60]),
        ("enemies/wall_pirate_magenta.json", ["drops"], 0xF3A4, [15, 60, 60, 0, 60, 60]),
        ("enemies/walking_pirate_magenta.json", ["drops"], 0xF3B0, [15, 60, 60, 0, 60, 60]),
        ("enemies/fune.json", ["drops"], 0xF3D4, [15, 60, 60, 0, 60, 60]),
        ("enemies/namihe.json", ["drops"], 0xF3DA, [15, 60, 60, 0, 60, 60]),
        ("enemies/yapping_maw.json", ["drops"], 0xF3E0, [15, 60, 60, 0, 60, 60]),
        ("enemies/magdollite.json", ["drops"], 0xF3E6, [15, 60, 60, 0, 60, 60]),
        ("enemies/magdollite.json", ["shots", "lava", "projectile", "drops"], 0xF3E6, [15, 60, 60, 0, 60, 60]),
        ("enemies/work_robot.json", ["drops"], 0xF3EC, [15, 60, 60, 0, 60, 60]),
        ("enemies/work_robot_unpowered.json", ["drops"], 0xF3F2, [15, 60, 60, 0, 60, 60]),
        ("bosses/spore_spawn.json", ["shots", "spore", "projectile", "drops"], 0xF416, [0, 32, 96, 0, 96, 31]),
        ("enemies/face_block.json", ["drops"], 0xF45E, [0, 75, 60, 0, 60, 60]),
        ("enemies/wall_pirate_silver.json", ["drops"], 0xF4A6, [15, 60, 60, 0, 60, 60]),
        ("enemies/ninja_pirate_silver.json", ["drops"], 0xF4AC, [15, 60, 60, 0, 60, 60]),
        ("enemies/walking_pirate_silver.json", ["drops"], 0xF4B2, [15, 60, 60, 0, 60, 60]),
    ];

    /// <summary>
    /// Each table the option lays holds Redux's six chances, out of the cartridge's 255, and still follows the energy
    /// need; without it, every one of them holds the cartridge's own chances, which differ.
    /// </summary>
    [Check]
    public void EveryEnemyHoldsReduxsDropChancesWithEnemyDropsOnAndTheCartridgesWithout()
    {
        using (var redux = new GlitchPlay(Open(), PixelPosition.FromWhole(40, 171), Facing.Right,
                   projectMods: [new ProjectMod("redux", "enemy_drops")], tasSync: false))
        {
            foreach ((string file, string[] path, int address, int[] chances) in Tables)
            {
                JsonElement table = TableIn(redux, file, path);
                Expect.Equal(string.Join(",", chances), string.Join(",", Chances(table)),
                    $"{file} {string.Join(".", path)} holds $B4:{address:X4}'s chances");
                Expect.Equal(255, table.GetProperty("out_of").GetInt32(), $"{file} is out of 255");
                Expect.Equal("energy", table.GetProperty("need").GetProperty("name").GetString(),
                    $"{file} still follows the energy need");
            }
        }

        using var cartridge = new GlitchPlay(Open(), PixelPosition.FromWhole(40, 171), Facing.Right,
            projectMods: [new ProjectMod("redux", "physics")], tasSync: false);
        foreach ((string file, string[] path, int address, int[] chances) in Tables)
            Expect.False(chances.SequenceEqual(Chances(TableIn(cartridge, file, path))),
                $"{file} {string.Join(".", path)} keeps the cartridge's chances, not $B4:{address:X4}'s, without it");
    }

    /// <summary>
    /// A silver Space Pirate that walks, killed while Samus is full of energy and short of Missiles, with no Super
    /// Missiles or Power Bombs to fill, leaves a Missile with Enemy Drops on: Redux's table offers nothing else she can
    /// use, and no nothing. Without it she gets nothing, as the cartridge's table ($B4:F4B2) is all nothing.
    /// </summary>
    [Check]
    public void ASilverPirateLeavesAMissileWithEnemyDropsOnAndNothingWithout()
    {
        Expect.Equal("missiles", DropOfASilverPirate(new ProjectMod("redux", "enemy_drops")), "Enemy Drops on");
        Expect.Equal("", DropOfASilverPirate(new ProjectMod("redux", "physics")), "Enemy Drops off");
    }

    /// <summary>
    /// What a silver walking Space Pirate leaves as it dies, with <paramref name="mod"/> laid: the amount its pickup
    /// adds to, or empty when it leaves nothing.
    /// </summary>
    private static string DropOfASilverPirate(ProjectMod mod)
    {
        GlitchRoom room = Open() with
        {
            Furnishing = () =>
            {
                var pirate = ResourceLoader.Load<PackedScene>("res://game/enemies/space_pirate/walking_pirate.tscn")
                    .Instantiate<Enemy>();
                pirate.Name = "Pirate";
                pirate.Set("DataFile", "enemies/walking_pirate_silver.json");
                pirate.Position = PixelPosition.FromWhole(400, 160);
                return [pirate];
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(40, 171), Facing.Right, projectMods: [mod],
            tasSync: false);
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        samus.Inventory.Fill(Amounts.Missiles);
        samus.Inventory.Spend(Amounts.Missiles, 5);
        Expect.True(samus.Inventory.IsFull(Amounts.Energy), "she is full of energy");
        play.Step();
        play.Room.GetNode<Enemy>("Pirate").Die();
        for (int update = 0; update < 120; update++)
        {
            play.Step();
            if (play.Room.Pickups.Count > 0)
                return play.Room.Pickups[0].Type.AddsTo;
        }

        return "";
    }

    /// <summary>An open room with a floor, wide enough that Samus stands well away from what dies.</summary>
    private static GlitchRoom Open() => GlitchRoom.Open("redux_enemy_drops", 32, 16, (_, row) => row >= 12);

    /// <summary>The drop table at <paramref name="path"/> in <paramref name="file"/>, as laid.</summary>
    private static JsonElement TableIn(GlitchPlay play, string file, string[] path)
    {
        string text = "";
        play.Session.Content.ReadData(file, read => text = read);
        JsonElement at = JsonDocument.Parse(text).RootElement;
        foreach (string key in path)
            at = at.GetProperty(key);
        return at;
    }

    /// <summary>
    /// A table's six chances in the cartridge's order: small energy, big energy, Missile, nothing, Super Missile, Power
    /// Bomb.
    /// </summary>
    private static int[] Chances(JsonElement table)
    {
        var byPickup = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (string group in (string[])["minor", "major"])
        {
            if (table.TryGetProperty(group, out JsonElement drops))
            {
                foreach (JsonElement drop in drops.EnumerateArray())
                    byPickup[drop.GetProperty("pickup").GetString()!] = drop.GetProperty("chance").GetInt32();
            }
        }

        int Of(string pickup) => byPickup.GetValueOrDefault($"pickups/{pickup}.json");
        return [Of("small_energy"), Of("big_energy"), Of("missile"), table.GetProperty("nothing").GetInt32(),
            Of("super_missile"), Of("power_bomb")];
    }
}
