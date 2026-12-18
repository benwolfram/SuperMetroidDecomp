namespace SuperMetroid.AssetExtraction.Bosses.Torizo;

/// <summary>One page of extracted Torizo characters, copied from the cartridge as one file.</summary>
/// <param name="Page">The page.</param>
/// <param name="ByteCount">The page's length in bytes.</param>
/// <param name="FileName">The extracted file that holds the page.</param>
internal readonly partial record struct TorizoTileSheet(TorizoTilePage Page, int ByteCount, string FileName);
