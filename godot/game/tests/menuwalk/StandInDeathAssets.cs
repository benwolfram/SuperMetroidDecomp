using Engine.Tests.Content;
using Engine.World;
using Godot;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The assets Samus's death reads, written by the check itself in place of those extracted from the cartridge, over
/// those of the pause screen and the screens a game is continued from (<see cref="StandInPauseAssets"/>,
/// <see cref="StandInContinueAssets"/>): a room of one screen whose floor is spikes, Samus's own data with what her
/// parts need to be read and solid pictures for her death's poses, and her death's data, each stage of it short.
/// </summary>
public static class StandInDeathAssets
{
    /// <summary>Where play is begun: the stand-in room, built by the game (<see cref="DeathGame"/>) rather than loaded.</summary>
    public const string RoomScene = "death_walk:room";

    /// <summary>The place in the room Samus arrives at.</summary>
    public const string Start = "Start";

    private const string Layout = "death_walk/room.json", Spikes = "death_walk/spikes.json", Beam = "death_walk/beam.json";

    /// <summary>The set of music her death asks for.</summary>
    private const string DeathMusic = "death_walk";

    /// <summary>The energy a touch of the spikes takes, more than she begins with.</summary>
    private const int SpikeHit = 60;

    /// <summary>The energy she begins with: less than a touch of the spikes takes.</summary>
    private const int StartingEnergy = 30;

    /// <summary>Writes the assets into <paramref name="assets"/>, over those of the pause screen and the screens a game is continued from.</summary>
    public static TempAssets Write(TempAssets assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        // The pause screen's, which her death must not open, and the game over screen's and the map's, with the words of both.
        StandInPauseAssets.Write(assets);
        string language = System.IO.Path.Combine(assets.Folder, "languages", "english.json");
        var words = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(System.IO.File.ReadAllText(language))!;
        StandInContinueAssets.Write(assets);
        foreach ((string name, string written) in StandInContinueAssets.Words)
            words[name] = written;
        assets.With("languages/english.json", System.Text.Json.JsonSerializer.Serialize(words));
        assets.With(Layout, RoomLayout());
        assets.With(Spikes, $$"""{ "solid": true, "contact": "hurts", "contact_hit": {{SpikeHit}} }""");
        assets.With("samus/samus.json", Samus().Serialize());
        assets.With("samus/colours.json", Colours().Serialize());
        assets.With("samus/death.json", Death().Serialize());
        assets.With(Beam, new WeaponStatsData { Name = Data.Arsenal.Beam, Kinds = [Data.HitKinds.Beam] }.Serialize());
        // The sets of music her death and the game over screen ask for, which play nothing: the walk has no music.
        assets.With("audio/music_sets.json", new MusicSetsData { Themes = new() { [DeathMusic] = "", ["title_sequence"] = "" } }.Serialize());
        return assets;
    }

    /// <summary>The room play is begun in: one screen, open, its floor spikes.</summary>
    public static Room Room()
    {
        var room = new Room
        {
            Name = "DeathWalkRoom", SceneFilePath = RoomScene, Area = StandInContinueAssets.StationArea, MapCell = Vector2I.Zero,
            Versions = [new RoomVersion { LayoutFile = Layout, KeepsMusic = true }],
        };
        room.AddChild(new Terrain { Name = "Terrain", LayoutFile = Layout });
        room.AddChild(new Marker2D { Name = Start, Position = new Vector2(64, 160) });
        return room;
    }

    private static string RoomLayout()
    {
        IEnumerable<string> rows = Enumerable.Range(0, 16).Select(row => new string(row == 12 ? '^' : row > 12 ? '#' : '.', 16));
        return $$"""
            {
              "tile_size": 16,
              "tiles": { ".": { "kind": "empty" }, "#": { "kind": "solid" }, "^": { "kind": "block", "block": "{{Spikes}}" } },
              "rows": [{{string.Join(", ", rows.Select(row => $"\"{row}\""))}}],
              "backdrop": "000000"
            }
            """;
    }

    /// <summary>Samus: what her own parts need to be read, and nothing more.</summary>
    private static SamusValues Samus() => new()
    {
        SuitLight = new SuitLightData { White = [0, 0, 0] },
        StartingEnergy = StartingEnergy,
        WeaponFiles = [Beam],
        Timelines = new()
        {
            ["dying_right"] = Pose(), ["dying_left"] = Pose(), ["death_explosion_right"] = BreakingUp(), ["death_explosion_left"] = BreakingUp(),
        },
        Forms = new() { ["standing"] = 21, ["crouching"] = 16, ["crawling"] = 7, ["jumping"] = 16, ["falling"] = 21, ["aiming_down"] = 16 },
    };

    /// <summary>Her death's pose: a ball's picture, then the upright one.</summary>
    private static TimelineData Pose() => new()
    {
        Steps = [new TimelineStepData { Picture = StandInMenuAssets.Solid, Updates = 2 }, new TimelineStepData { Picture = StandInMenuAssets.Solid, Updates = 2 }],
    };

    /// <summary>Her suit breaking up, three pictures, each in a step of her death's colours.</summary>
    private static TimelineData BreakingUp() => new()
    {
        Steps = [.. Enumerable.Range(0, 3).Select(step => new TimelineStepData { Picture = StandInMenuAssets.Solid, Updates = 3, Cues = [$"shade:{step % 2}"] })],
    };

    /// <summary>Her colourings: one, which changes nothing, for all she shows.</summary>
    private static SamusColoursData Colours()
    {
        const string plain = "plain";
        return new SamusColoursData
        {
            Starting = plain, StartingBeams = plain, Hurt = plain,
            Suits = new() { ["power"] = plain },
            Beams = new() { ["power"] = plain },
            Death = new SamusDeathColoursData { Suits = new() { ["power"] = [plain, plain] }, Suitless = [plain, plain], Whiteout = [plain, plain, plain] },
            Shades = new() { [plain] = [] },
        };
    }

    /// <summary>Her death, each stage of it a few updates long.</summary>
    private static DeathData Death() => new()
    {
        FadeParts = 4,
        MusicSet = DeathMusic,
        PoseFirstUpdates = 2,
        BeforeFlashUpdates = 8,
        FlashUpdates = 8,
        FlashFirstWait = 1,
        Flash = [new DeathFlashStepData { Shade = 0, Updates = 2 }, new DeathFlashStepData { Shade = 1, Updates = 2 }],
        FlashLastShade = 0,
        Whiteout = ["#808080", "#c0c0c0", "#ffffff"],
        WhiteoutResting = 1,
        WhiteoutLast = 2,
        FinalFadeWait = 1,
    };
}
