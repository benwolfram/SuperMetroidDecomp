namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// A sheet as it is composed: the pictures of one thing, or of one room's blocks, that are coloured from one list of colours,
/// and the frames that show them. Each picture is held by itself; the sheet has no image of its own.
/// </summary>
/// <param name="Pictures">
/// Every picture in the order it was composed, those that show nothing too: the order a colour's regions are numbered in
/// (<see cref="SheetConversion"/>).
/// </param>
/// <param name="Manifest">The frames, each with its picture, and the colours and shades the pictures are drawn in.</param>
internal sealed partial record ComposedSpriteSheet(IReadOnlyList<InkedPicture> Pictures, SpriteSheetDocument Manifest);
