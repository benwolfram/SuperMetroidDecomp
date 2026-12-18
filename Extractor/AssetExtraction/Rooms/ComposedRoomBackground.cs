using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// A composed library background image (#1392, #1466): its sheet, and the cells whose pictures change with the
/// room's appearance inputs.
/// </summary>
/// <param name="Sheet">The image's sheet, one frame of what it shows.</param>
/// <param name="Cells">The cells the block sheet pictures for their inputs' values.</param>
internal sealed partial record ComposedRoomBackground(ComposedSpriteSheet Sheet, IReadOnlyList<RoomBackgroundCell> Cells);
