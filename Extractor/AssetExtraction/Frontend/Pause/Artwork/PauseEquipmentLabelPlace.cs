using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>Where an equipment label sits on the equipment page, and its tiles.</summary>
/// <param name="Column">The page column of the label's first tile.</param>
/// <param name="Row">The page row of the label.</param>
/// <param name="Tiles">The label's tiles, first to last.</param>
internal sealed partial record PauseEquipmentLabelPlace(int Column, int Row, BackgroundTile[] Tiles);
