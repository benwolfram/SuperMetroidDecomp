namespace SuperMetroid.AssetExtraction.Bosses.Crocomire;

/// <summary>
/// The extracted skeleton characters Crocomire's death shows, chunk by chunk (#1463): the extractor's knowledge of
/// the bytes each skeleton chunk holds, which the skeleton look's finished pictures are composed from (#1538).
/// </summary>
internal static partial class CrocomireSkeletonCharacterDefinitions
{
    /// <summary>The skeleton character chunks Crocomire's death loads, in the order it loads them.</summary>
    internal const int ChunkCount = 6;

    /// <summary>The bytes of one skeleton character chunk.</summary>
    internal const int ChunkByteCount = 512;

    /// <summary>The bytes of all the skeleton's character chunks.</summary>
    internal const int TotalByteCount = ChunkByteCount * ChunkCount;
}
