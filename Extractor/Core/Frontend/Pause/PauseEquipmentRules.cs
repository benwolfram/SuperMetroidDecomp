using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>The pause inventory and transfer rules, independent of authored menu visuals.</summary>
internal static partial class PauseEquipmentRules
{
    /// <summary>A reserve tank's manual transfer: one energy per selected manual-transfer tick.</summary>
    public const int ReserveEnergyPerFrame = 1;
}
