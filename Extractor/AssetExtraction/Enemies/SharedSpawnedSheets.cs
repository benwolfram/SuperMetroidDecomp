namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The extracted spawned-object sheets with their common art held once (#1513).</summary>
/// <param name="Shares">Where each laid-out spawned-object sheet's pictures are extracted, in the order the layouts were given.</param>
internal sealed partial record SharedSpawnedSheets(SpawnedSheetShare[] Shares);
