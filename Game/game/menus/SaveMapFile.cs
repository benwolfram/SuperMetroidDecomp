using Engine.Content;

namespace Game.Menus;

/// <summary>The save map's data file (<see cref="SaveMapMode"/>), and what play reads of it: the places games are saved at.</summary>
public static class SaveMapFile
{
    /// <summary>The data file of what the save map shows.</summary>
    public const string Name = "menus/save_map.json";

    /// <summary>The map's data, read from its file.</summary>
    public static SaveMapData Read(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new SaveMapData();
        content.ReadData(Name, data.Deserialize);
        return data;
    }

    /// <summary>Whether the map marks <paramref name="entryPoint"/> as a place games are saved at.</summary>
    public static bool Marks(ContentLibrary content, string entryPoint) => Read(content).Stations.ContainsKey(entryPoint);
}
