using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>File identities and exact ending/credits artwork dimensions.</summary>
public static partial class EndingObjectArtworkFormat
{
    /// <summary>Exact compiled cloud-sheet length, 16384 bytes or 512 4-bpp 8-by-8 characters.</summary>
    public const int CloudByteCount = 512 * 32;
    /// <summary>Exact compiled explosion-sheet length, 24576 bytes or 768 4-bpp 8-by-8 characters.</summary>
    public const int ExplosionByteCount = 768 * 32;
    /// <summary>Exact compiled length of each waiting, shooting, or suitless sheet, 16384 bytes or 512 4-bpp characters.</summary>
    public const int RewardByteCount = 512 * 32;
    /// <summary>Cells in each extracted ending tilemap: one ordered 32-by-32 page.</summary>
    public const int MapCellCount = 1024;
    /// <summary>Exact waiting-map length, 2048 bytes containing 1024 sixteen-bit cells in one ordered 32-by-32 page.</summary>
    public const int WaitingTilemapByteCount = MapCellCount * sizeof(ushort);
    /// <summary>Exact BG3 transformation-character length, 256 bytes, retained without format conversion when loaded.</summary>
    public const int TransformationCharactersByteCount = 256;
    /// <summary>Exact BG3 transformation tilemap length, 2048 bytes containing 1024 tilemap words.</summary>
    public const int TransformationMapByteCount = MapCellCount * sizeof(ushort);
    /// <summary>Exact final-logo character length, 8192 bytes or 256 4-bpp characters, divided among four 2048-byte loads.</summary>
    public const int PostShotLogoTileByteCount = 256 * 32;
    /// <summary>Exact final-logo map length, 2048 bytes containing one 32-by-32 page of sixteen-bit tilemap cells.</summary>
    public const int PostShotLogoMapByteCount = MapCellCount * sizeof(ushort);
    /// <summary>Exact explosion-fragment length, 2048 bytes containing one 32-by-32 page of sixteen-bit tilemap cells.</summary>
    public const int FragmentByteCount = MapCellCount * sizeof(ushort);
    /// <summary>Exact byte length of <paramref name="transfer"/>.</summary>
    /// <param name="transfer">Transfer whose length is required.</param>
    /// <returns>The byte count the game loads for that artwork.</returns>
    public static int ByteCount(EndingObjectTransfer transfer) => transfer switch
    {
        EndingObjectTransfer.Clouds => CloudByteCount,
        EndingObjectTransfer.Explosion => ExplosionByteCount,
        EndingObjectTransfer.WaitingSamus or EndingObjectTransfer.ShootingScreen or
            EndingObjectTransfer.SuitlessSamus => RewardByteCount,
        EndingObjectTransfer.WaitingTilemap => WaitingTilemapByteCount,
        EndingObjectTransfer.TransformationCharacters => TransformationCharactersByteCount,
        EndingObjectTransfer.TransformationMap => TransformationMapByteCount,
        EndingObjectTransfer.PostShotLogoTiles => PostShotLogoTileByteCount,
        EndingObjectTransfer.PostShotLogoMap => PostShotLogoMapByteCount,
        EndingObjectTransfer.ExplosionFragment => FragmentByteCount,
        _ => throw new InvalidOperationException($"Undefined {nameof(EndingObjectTransfer)} {transfer}."),
    };
    /// <summary>Number of required explosion fragments, ordered by the four map pages they fill.</summary>
    public const int FragmentCount = 4;
    /// <summary>
    /// The explosion pictures in the assets' order (#2567): the order the fragments are exported in and the sheets
    /// hold their pictures in.
    /// </summary>
    internal static IReadOnlyList<EndingExplosionPicture> ExplosionPictures { get; } =
        [EndingExplosionPicture.WideExplosion, EndingExplosionPicture.ConcentricExplosion, EndingExplosionPicture.Eclipse, EndingExplosionPicture.BurstGlow];
}
