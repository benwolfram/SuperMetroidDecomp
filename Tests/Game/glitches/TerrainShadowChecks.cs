using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>Checks of a room's shadows as its rock changes (#4443).</summary>
public sealed class TerrainShadowChecks
{
    /// <summary>
    /// The shadows a change of the rock replaces are freed on the update they are replaced, not at the end of a frame: the
    /// movie runner plays a whole movie in one, and every occluder Worst Room in the Game's tiles replaced stayed held
    /// until Godot had none left to give (#4443).
    /// </summary>
    [Check]
    public void ShadowsReplacedAsTheRockChangesAreFreedOnTheUpdateTheyAreReplaced()
    {
        const string Opened = "hole";
        // Rock drawn as a real room's rock is: a glitch room's own solid tiles show nothing, and cast no shadows.
        var room = new GlitchRoom("shadow_hole", [.. Enumerable.Range(0, 16).Select(row => new string(row >= 12 ? 'r' : '.', 32))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['r'] = new() { ["kind"] = "solid", ["picture"] = "tiles/lower_crateria/128.png" } },
            Patches = new Dictionary<string, (int Column, int Row, IReadOnlyList<string> Rows)> { [Opened] = (8, 12, ["....", "...."]) },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        TerrainShadows shadows = play.Room.Terrain.GetChildren(includeInternal: true).OfType<TerrainShadows>().Single();
        LightOccluder2D[] before = [.. shadows.GetChildren().OfType<LightOccluder2D>()];
        Expect.True(before.Length > 0, "the room's rock casts no shadows to replace");

        play.Room.Terrain.ApplyPatch(Opened);
        play.Step();

        int freed = 0;
        foreach (LightOccluder2D occluder in before)
        {
            if (!GodotObject.IsInstanceValid(occluder))
                freed++;
            else
                Expect.True(occluder.GetParent() == shadows, "an occluder let go of is still held");
        }

        Expect.True(freed > 0, "the hole replaced none of the shadows");
    }

    /// <summary>
    /// An open tile showing a picture the room shows mostly on its rock is a false wall, rock as light meets it, unless the
    /// room says that picture is not rock on an open tile: the Warehouse Entrance's statue bricks (#5326).
    /// </summary>
    [Check]
    public void AnOpenTileWhosePictureIsNotRockWhenOpenIsNoFalseWall()
    {
        const string Brick = "tiles/lower_crateria/128.png";
        var room = new GlitchRoom("not_rock_when_open", [.. Enumerable.Range(0, 16).Select(row => row == 8 ? new string('.', 5) + "f" + new string('.', 26) : new string(row >= 12 ? 'r' : '.', 32))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Brick },
                ['f'] = new() { ["kind"] = "empty", ["picture"] = Brick },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        Terrain terrain = play.Room.Terrain;
        Expect.True(terrain.CastsShadow(8, 5), "the open tile drawn as rock is no false wall");

        terrain.NotRockWhenOpen = [Brick];

        Expect.True(!terrain.CastsShadow(8, 5), "the open tile whose picture is not rock when open is still a false wall");
        Expect.True(terrain.CastsShadow(12, 5), "the solid tile showing the same picture is no longer rock");
    }

    /// <summary>
    /// An unseen wall a patch raises over the open, drawn as the open, stops no light going on past it, as Crocomire's
    /// room's wall that holds Samus while his skeleton rises (#5340): showing the open's picture, or what the open tile
    /// showed there. A solid tile of the layout showing the open's picture is lit as the open but stops light going on past
    /// it, as anything that stops Samus does; and the wall taken back, its tiles are open again.
    /// </summary>
    [Check]
    public void AnUnseenWallAPatchRaisesStopsNoLightGoingOnPastIt()
    {
        const string Open = "tiles/lower_crateria/128.png";
        const string OtherOpen = "tiles/lower_crateria/129.png";
        var room = new GlitchRoom("unseen_wall", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            >= 12 => new string('r', 32),
            8 => "eeeeh" + new string('e', 27),
            10 => new string('o', 32),
            _ => new string('e', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
                ['e'] = new() { ["kind"] = "empty", ["picture"] = Open },
                ['o'] = new() { ["kind"] = "empty", ["picture"] = OtherOpen },
                ['h'] = new() { ["kind"] = "solid", ["picture"] = Open },
                ['w'] = new() { ["kind"] = "solid", ["picture"] = Open },
                ['s'] = new() { ["kind"] = "solid", ["picture"] = OtherOpen },
            },
            Patches = new Dictionary<string, (int Column, int Row, IReadOnlyList<string> Rows)>
            {
                ["wall"] = (20, 9, ["ws"]),
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(100, 150), Facing.Right);
        play.Step();
        Terrain terrain = play.Room.Terrain;
        Expect.True(terrain.BlocksLight(8, 4) && !terrain.CastsShadow(8, 4), "the layout's solid tile showing the open's picture is lit as the open and stops light going on past it");

        terrain.ApplyPatch("wall");
        Expect.True(!terrain.BlocksLight(9, 20) && !terrain.CastsShadow(9, 20), "the raised wall showing what the open tile showed there stops no light");
        Expect.True(!terrain.BlocksLight(9, 21) && !terrain.CastsShadow(9, 21), "the raised wall showing another of the open's pictures stops no light");
        Expect.True(terrain.BlocksLight(12, 20) && terrain.CastsShadow(12, 20), "the rock stops light");

        terrain.RevertPatch("wall");
        Expect.True(!terrain.BlocksLight(9, 20) && !terrain.BlocksLight(9, 21), "the wall taken back, its tiles are open");
    }

    /// <summary>
    /// Shadows followed as a block breaks, only its tiles and those beside them worked out again on each step that changes
    /// them, are the shadows built whole from the rock as it is then: the same rock stops light, and the same outlines
    /// cast (#4439).
    /// </summary>
    [Check]
    public void ShadowsFollowedAsABlockBreaksAreTheShadowsBuiltWhole()
    {
        var room = new GlitchRoom("shadow_block", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            < 12 => new string('.', 32),
            12 => new string('r', 10) + "SSS" + new string('r', 19),
            _ => new string('r', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
                ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/shot_block_permanent_break1x1.json" },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        Terrain terrain = play.Room.Terrain;
        Expect.True(terrain.CastsShadow(12, 11), "the block casts no shadow before it is broken");
        terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("beam")), new PixelRect(10 * 16, 12 * 16, 48, 16));
        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.True(!terrain.CastsShadow(12, 11), "the block shot casts a shadow still");

        TerrainShadows followed = terrain.GetChildren(includeInternal: true).OfType<TerrainShadows>().Single();
        var whole = new TerrainShadows { Of = terrain };
        try
        {
            whole.Follow();
            for (int y = 0; y < terrain.HeightInPixels; y++)
            {
                for (int x = 0; x < terrain.WidthInPixels; x++)
                {
                    // The shadows built whole stand nowhere in the room: they are asked in the room's own pixels.
                    var pixel = new Vector2(x + 0.5f, y + 0.5f);
                    Expect.Equal(whole.StopsLightAt(pixel), followed.StopsLightAt(followed.ToGlobal(pixel)), $"whether light is stopped at ({x}, {y})");
                }
            }

            Expect.Equal(Outlines(whole), Outlines(followed));
        }
        finally
        {
            whole.Free();
        }
    }

    /// <summary>
    /// A room of moving tiles, the spikes along Speed Booster Hall's floor, turning every 8th update over the rock they
    /// stand on: the terrain is drawn again only on the updates their pictures turn, not on every update (#4577).
    /// </summary>
    [Check]
    public void MovingTilesAreDrawnAgainOnlyAsTheirPicturesTurn()
    {
        using var play = new GlitchPlay(SpikeRow(), PixelPosition.FromWhole(400, 100), Facing.Right);
        play.Step();
        int drawn = 0;
        void Count() => drawn++;
        play.Room.Terrain.TilesChanged += Count;
        try
        {
            for (int update = 0; update < 4 * SpikeUpdates; update++)
                play.Step();
        }
        finally
        {
            play.Room.Terrain.TilesChanged -= Count;
        }

        Expect.Equal(4, drawn, "times the terrain was drawn again over 4 turns of its moving tiles");
    }

    /// <summary>
    /// Moving tiles are lit as their first picture as they turn (<see cref="Terrain.PictureLitAt"/>, #4590): their shadows,
    /// followed through turns whose pictures cover the open differently, keep the depth to the byte and the outlines they
    /// had before the first turn, and are the shadows built whole from the room then, to every pixel that stops light.
    /// </summary>
    [Check]
    public void MovingTilesKeepTheShadowsOfTheirFirstPicture()
    {
        using var play = new GlitchPlay(SpikeRow(), PixelPosition.FromWhole(400, 100), Facing.Right);
        Terrain terrain = play.Room.Terrain;
        TerrainShadows followed = terrain.GetChildren(includeInternal: true).OfType<TerrainShadows>().Single();
        byte[] depthBefore = [.. followed.DepthBytes];
        var outlinesBefore = Outlines(followed);
        for (int turn = 0; turn < 3; turn++)
        {
            for (int update = 0; update < SpikeUpdates; update++)
                play.Step();
            Expect.True(depthBefore.AsSpan().SequenceEqual(followed.DepthBytes), $"the depth, after turn {turn}, is the depth before the first");
            Expect.Equal(outlinesBefore, Outlines(followed));
            var whole = new TerrainShadows { Of = terrain };
            try
            {
                whole.Follow();
                Expect.True(whole.DepthBytes.AsSpan().SequenceEqual(followed.DepthBytes), $"the depth, after turn {turn}, is the depth built whole");
                for (int y = 0; y < terrain.HeightInPixels; y++)
                {
                    for (int x = 0; x < terrain.WidthInPixels; x++)
                    {
                        var pixel = new Vector2(x + 0.5f, y + 0.5f);
                        Expect.Equal(whole.StopsLightAt(pixel), followed.StopsLightAt(followed.ToGlobal(pixel)), $"whether light is stopped at ({x}, {y}) after turn {turn}");
                    }
                }

                Expect.Equal(Outlines(whole), Outlines(followed));
            }
            finally
            {
                whole.Free();
            }
        }
    }

    /// <summary>How many updates each of the spikes' pictures shows.</summary>
    private const int SpikeUpdates = 8;

    /// <summary>A row of Speed Booster Hall's moving spikes, open tiles, on a floor of rock, with rock above.</summary>
    private static GlitchRoom SpikeRow() => new("spike_row", [.. Enumerable.Range(0, 16).Select(row => row switch
    {
        < 3 or >= 12 => new string('r', 32),
        11 => "rrrr" + new string('p', 9) + "...." + new string('p', 6) + "rrrrrrrrr",
        _ => new string('.', 32),
    })])
    {
        Tiles = new Dictionary<char, Dictionary<string, object>>
        {
            ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
            ['p'] = new()
            {
                ["kind"] = "empty", ["updates"] = SpikeUpdates,
                ["pictures"] = new[]
                {
                    "tiles/heated_norfair/86_v_vertical_spikes_idle_0.png", "tiles/heated_norfair/86_v_vertical_spikes_idle_1.png",
                    "tiles/heated_norfair/86_v_vertical_spikes_idle_2.png", "tiles/heated_norfair/86_v_vertical_spikes_idle_3.png",
                },
            },
        },
    };

    /// <summary>Every outline the shadows cast, its corners and the side it casts on, in a fixed order.</summary>
    private static string Outlines(TerrainShadows shadows) =>
        string.Join('\n', shadows.GetChildren().OfType<LightOccluder2D>()
            .Select(occluder => $"{occluder.Occluder.CullMode}: {string.Join(" ", occluder.Occluder.Polygon)}")
            .Order(StringComparer.Ordinal));

    /// <summary>A picture of Crateria's rock, drawn on 147 of its 256 pixels.</summary>
    private const string Rock = "tiles/lower_crateria/100_h.png";

    /// <summary>
    /// A half-tile slope of the Kronic Boost Room's small platforms (#4574) and a spike block of the Spiky Platforms
    /// Tunnel (#4575), each alone in the open, are lit as rock exactly where the picture each shows is drawn: their clear
    /// pixels, every one reaching the open through clear pixels, are lit as the open room, though the slope's half and
    /// the block's whole stop Samus. Lit as rock to their squares, they showed dark squares about their points in her
    /// light.
    /// </summary>
    [Check]
    public void ClearPixelsOfSlopesAndBlocksReachingTheOpenAreLitAsTheOpen()
    {
        var room = new GlitchRoom("open_clear_pixels", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            5 => ".....s....k" + new string('.', 21),
            15 => new string('r', 32),
            _ => new string('.', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
                ['s'] = new()
                {
                    ["kind"] = "slope", ["picture"] = "tiles/heated_norfair/594.png", ["from"] = "top", ["step"] = 8,
                    ["solid"] = new[] { 8, 8, 8, 8, 8, 8, 8, 8, 16, 16, 16, 16, 16, 16, 16, 16 },
                },
                ['k'] = new()
                {
                    ["kind"] = "block", ["block"] = "blocks/spike_block_heavy_spike.json", ["updates"] = 8,
                    ["pictures"] = new[] { "tiles/heated_norfair/86_vertical_spikes_idle_0.png", "tiles/heated_norfair/86_vertical_spikes_idle_1.png" },
                },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        Terrain terrain = play.Room.Terrain;
        int size = terrain.TileSize, width = terrain.WidthInPixels;
        bool[] solid = terrain.SolidPixels();
        foreach (int column in (int[])[5, 10])
        {
            Image picture = play.Room.Content.ReadPicture(terrain.PictureShownAt(5, column));
            int clear = 0;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool drawn = picture.GetPixel(x, y).A >= 0.5f;
                    clear += drawn ? 0 : 1;
                    Expect.Equal(drawn, solid[(5 * size + y) * width + column * size + x], $"whether the tile in column {column} is lit as rock at ({x}, {y})");
                }
            }

            Expect.True(clear > 0, $"the picture of the tile in column {column} has no clear pixels, which tells nothing");
        }
    }

    /// <summary>
    /// A picture shown on more open tiles than solid ones is the room's wall, every piece of it: where a solid tile shows
    /// it, light is stopped nowhere (#4334), its pieces read from the picture's bytes, turned each way (#4439).
    /// </summary>
    [Check]
    public void APictureShownMostlyOnOpenTilesStopsNoLightOnRock()
    {
        string[] rows = [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            15 => new string('f', 32),
            14 => new string('.', 32),
            13 => "rr" + new string('.', 30),
            _ => new string(row == 4 ? 'w' : '.', 5) + new string('.', 27),
        })];
        var room = new GlitchRoom("wall_pieces", rows)
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
                ['w'] = new() { ["kind"] = "empty", ["picture"] = Rock },
                // The room's own rock, so the wall's picture is told from it: a room with no picture of rock tells its rock
                // by its solid tiles alone (Ceres Ridley's).
                ['f'] = new() { ["kind"] = "solid", ["picture"] = "tiles/lower_crateria/128.png" },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        bool[] solid = play.Room.Terrain.SolidPixels();
        int width = play.Room.Terrain.WidthInPixels;
        Expect.Equal(0, solid.Take(15 * 16 * width).Count(stops => stops), "pixels of the wall's picture that stop light");
        Expect.True(solid.Skip(15 * 16 * width).Any(stops => stops), "the room's floor of rock is lit as rock nowhere, so the wall's picture is told from no rock");
    }
}
