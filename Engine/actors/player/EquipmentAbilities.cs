using Engine.Content;

namespace Engine.Actors;

/// <summary>
/// What each piece of equipment lets the player do: the abilities it grants, by name (#4977), as the game's data file has
/// it (<see cref="Core.GameDefinition.EquipmentFile"/>):
/// <code>
/// { "equipment": { "gravity_suit": { "grants": { "heat_protection": true, "free_in_liquid": true } } } }
/// </code>
/// A piece the file says nothing of grants the one ability of its own name.
/// </summary>
public sealed class EquipmentAbilities
{
    private readonly Dictionary<string, HashSet<string>> _granted = new(StringComparer.Ordinal);

    private EquipmentAbilities()
    {
    }

    /// <summary>Each piece grants the one ability of its own name.</summary>
    public static EquipmentAbilities ByName { get; } = new();

    /// <summary>What the file at <paramref name="path"/> says each piece grants.</summary>
    /// <exception cref="ContentException">The file cannot be read.</exception>
    public static EquipmentAbilities Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new EquipmentListData();
        content.ReadData(path, data.Deserialize);
        var abilities = new EquipmentAbilities();
        foreach ((string equipment, EquipmentData given) in data.Equipment)
            abilities._granted[equipment] = [.. given.Grants.Where(ability => ability.Value).Select(ability => ability.Key)];
        return abilities;
    }

    /// <summary>The abilities <paramref name="equipment"/> grants.</summary>
    public IReadOnlyCollection<string> Of(string equipment) => _granted.TryGetValue(equipment, out HashSet<string>? granted) ? granted : [equipment];
}
