using System.Text.RegularExpressions;

namespace MovieTrace;

/// <summary>The names the Godot game gives what the old room definitions (<see cref="Legacy"/>) name, where a tool has to say one for the other.</summary>
internal static class Names
{
    /// <summary>The fact recorded when the acid of Lower Norfair's Chozo room is lowered.</summary>
    public const string ChozoAcidLowered = "lower_norfair_acid_lowered";

    /// <summary>The bosses of each area, by the kind the old progression keeps each as.</summary>
    public static readonly Dictionary<(string Area, string Kind), string> AreaBosses = new()
    {
        [("Crateria", "AreaTorizo")] = "bomb_torizo",
        [("Brinstar", "AreaBoss")] = "kraid", [("Brinstar", "AreaMiniBoss")] = "spore_spawn",
        [("Norfair", "AreaBoss")] = "ridley", [("Norfair", "AreaMiniBoss")] = "crocomire", [("Norfair", "AreaTorizo")] = "golden_torizo",
        [("WreckedShip", "AreaBoss")] = "phantoon",
        [("Maridia", "AreaBoss")] = "draygon", [("Maridia", "AreaMiniBoss")] = "botwoon",
        [("Tourian", "AreaBoss")] = "mother_brain",
        [("Ceres", "AreaBoss")] = "ceres_ridley",
    };

    /// <summary>The story events whose names changed on the way over.</summary>
    public static readonly Dictionary<string, string> EventNames = new(StringComparer.Ordinal)
    {
        ["ZebesTimebombSet"] = "escape_started",
        ["BabyMetroidEncounterMusicSkipped"] = "baby_metroid_music_skipped",
        ["MaridiaNoobTubeBroken"] = "maridia_tube_broken",
        ["CrittersEscaped"] = "animals_escaped",
    };

    /// <summary>The parts of rooms played as rooms of their own: the part's name, the ways into it, and its place in the room.</summary>
    public static readonly Dictionary<string, (string Part, string[] Ways, (int X, int Y, int Width, int Height) Place)> LayoutParts = new(StringComparer.Ordinal)
    {
        ["GreenBrinstarMainShaft"] = ("way_down", ["ToItsLeftSide", "ToEtecoonEnergyTank"], (256, 0, 768, 3072)),
    };

    /// <summary>CamelCase as lower-case words joined by underscores.</summary>
    public static string Snake(string name) => Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", "_").ToLowerInvariant();

    /// <summary>The room's file, by its path in the assets tree (Game/game/world).</summary>
    public static string RoomFile(Room room) => $"rooms/{Snake(room.Area)}/{Snake(room.Name)}.room";
}
