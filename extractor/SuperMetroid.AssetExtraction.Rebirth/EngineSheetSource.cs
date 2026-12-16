using System.Diagnostics.CodeAnalysis;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The sheets the Godot game's pictures are cut from, as the cartridge's decoded parts compose them: every family of
/// sheets, composed before anything is written from them, each sheet its frames, each with its own picture.
/// </summary>
internal sealed partial class EngineSheetSource
{
    /// <summary>Each family's sheets by name.</summary>
    private readonly Dictionary<string, Dictionary<string, ConvertedSheetDocument>> _families;

    /// <summary>The sheets of <paramref name="families"/>.</summary>
    internal EngineSheetSource(ComposedSheetFamilies families)
    {
        _families = new(StringComparer.Ordinal)
        {
            [AssetFamilyNames.SpriteSheetDirectoryName] = Family(families.Sprites),
            [AssetFamilyNames.RoomBlockSheetDirectoryName] = Family(families.RoomBlocks.Sheets),
            [AssetFamilyNames.BossBodySheetDirectoryName] = Family(families.BossBodies.Sheets),
            [AssetFamilyNames.EnemySheetDirectoryName] = new Dictionary<string, ConvertedSheetDocument>(families.Enemies.Sheets, StringComparer.Ordinal),
        };
    }

    /// <summary>A family's sheets by name.</summary>
    private static Dictionary<string, ConvertedSheetDocument> Family(IReadOnlyList<NamedConvertedSheet> sheets) =>
        sheets.ToDictionary(sheet => sheet.Name, sheet => sheet.Sheet, StringComparer.Ordinal);

    /// <summary>The sheets of <paramref name="family"/>.</summary>
    /// <exception cref="InvalidDataException">There is no such family.</exception>
    private Dictionary<string, ConvertedSheetDocument> SheetsOf(string family) => _families.TryGetValue(family, out Dictionary<string, ConvertedSheetDocument>? sheets)
        ? sheets
        : throw new InvalidDataException($"There is no family of sheets {family}.");

    /// <summary>A sheet, where the family has one of that name.</summary>
    internal bool TryGetValue((string Family, string Sheet) key, [NotNullWhen(true)] out ConvertedSheetDocument? document)
    {
        return SheetsOf(key.Family).TryGetValue(key.Sheet, out document);
    }

    /// <summary>The sheet of a family named as the key names it.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal ConvertedSheetDocument this[(string Family, string Sheet) key] => TryGetValue(key, out ConvertedSheetDocument? found)
        ? found
        : throw new InvalidDataException($"The installation has no sheet {key.Sheet} in {key.Family}.");

    /// <summary>Whether a family has a sheet of that name.</summary>
    internal bool ContainsKey((string Family, string Sheet) key) => SheetsOf(key.Family).ContainsKey(key.Sheet);

    /// <summary>The names of a family's sheets.</summary>
    internal IEnumerable<string> Names(string family) => SheetsOf(family).Keys;
}
