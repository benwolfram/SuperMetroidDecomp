namespace Rebirth.Values;

/// <summary>The map a saved game shows before it starts: the world, then the area saved in.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapData
{
    /// <summary>How many levels of darkness it fades through.</summary>
    public int FadeLevels { get; set; }

    /// <summary>How its first reveal opens.</summary>
    public SaveMapEntryData Entry { get; set; } = new();

    /// <summary>The world's map.</summary>
    public SaveMapWorldData World { get; set; } = new();

    /// <summary>The map of the area saved in.</summary>
    public SaveMapRoomData Room { get; set; } = new();

    /// <summary>How it closes back onto the world.</summary>
    public SaveMapReturnData Return { get; set; } = new();

    /// <summary>How the game is loaded from it.</summary>
    public SaveMapLoadData Load { get; set; } = new();

    /// <summary>The places the game is saved at, by their way in.</summary>
    public Dictionary<string, SaveStationData> Stations { get; set; } = [];

    /// <summary>Its sounds.</summary>
    public SaveMapSoundsData Sounds { get; set; } = new();
}
