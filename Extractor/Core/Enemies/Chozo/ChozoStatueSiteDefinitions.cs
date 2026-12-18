using SuperMetroid.Core.Enemies.Chozo.Artwork;

namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>The two shipped Chozo statues' sites.</summary>
internal static partial class ChozoStatueSiteDefinitions
{
    /// <summary>Each site: the Wrecked Ship's statue and Lower Norfair's.</summary>
    internal static readonly IdentityTable<ChozoStatueSite, ChozoStatueSiteDefinition> Sites = new(new Dictionary<ChozoStatueSite, ChozoStatueSiteDefinition>
    {
        [ChozoStatueSite.WreckedShip] = new(ChozoAndTubeShades.WreckedShipStatue, ChozoStatueSegment.WreckedShipIdle, ChozoStatueSegment.WreckedShipActivated,
            ChozoStatueRoomDefinitions.WreckedShipHandBlock),
        [ChozoStatueSite.LowerNorfair] = new(ChozoAndTubeShades.LowerNorfairStatue, ChozoStatueSegment.LowerNorfairIdle, ChozoStatueSegment.LowerNorfairActivated,
            ChozoStatueRoomDefinitions.LowerNorfairHandBlock),
    });
}
