using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>One of the two shipped Chozo statues' sites (<see cref="ChozoStatueSiteDefinitions.Sites"/>).</summary>
/// <param name="Shade">The statue's own colours, which no other enemy shows (#1512).</param>
/// <param name="Idle">The segment the statue waits in.</param>
/// <param name="Activated">The segment its activation starts at once Samus has triggered its hand.</param>
/// <param name="HandBlock">The block its hand is placed at.</param>
internal sealed partial record ChozoStatueSiteDefinition(
    PictureShade Shade,
    ChozoStatueSegment Idle,
    ChozoStatueSegment Activated,
    Position16<RoomBlocks> HandBlock);
