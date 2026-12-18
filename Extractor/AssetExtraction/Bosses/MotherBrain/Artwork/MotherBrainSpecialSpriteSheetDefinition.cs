namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>
/// One contiguous extracted sheet whose pages Mother Brain's encounter shows its sprites one at a time. Which sheet it is,
/// where its pages show and their byte geometry are the extractor's (#1502, #1527).
/// </summary>
/// <param name="FileName">The extracted sheet's file name.</param>
/// <param name="PageCount">The sheet's pages.</param>
public readonly partial record struct MotherBrainSpecialSpriteSheetDefinition(string FileName, int PageCount);
