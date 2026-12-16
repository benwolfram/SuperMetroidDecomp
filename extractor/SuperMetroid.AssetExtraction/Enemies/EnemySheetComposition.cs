using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The converted enemy sheets by written name, and the manifest naming each set's sheet for each enemy.</summary>
/// <param name="Sheets">Each distinct sheet by name, in the order they were named.</param>
/// <param name="Manifest">Each graphics set's sheet name for each of its enemies.</param>
internal sealed partial record EnemySheetComposition(IReadOnlyDictionary<string, ConvertedSheetDocument> Sheets, EnemySheetManifestDocument Manifest);
