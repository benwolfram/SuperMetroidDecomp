using SuperMetroid.Core.Enemies;


namespace SuperMetroid.AssetExtraction.Enemies.Artwork;

/// <summary>One ordinary enemy's required extraction identity and the bytes of its tile set.</summary>
/// <param name="DefinitionId">The enemy whose tile set the assets hold.</param>
/// <param name="ByteCount">The bytes of its tile set.</param>
public readonly partial record struct EnemyTileSourceDefinition(EnemyDefinitionId DefinitionId, int ByteCount);
