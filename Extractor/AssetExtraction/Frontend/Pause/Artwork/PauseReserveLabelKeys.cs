using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The written key of each <see cref="PauseReserveLabel"/> (#2548): the name the extracted pause reserve UI document
/// keys the label by, written out so renaming a member never changes it.
/// </summary>
internal static partial class PauseReserveLabelKeys
{
    /// <summary>Each PauseReserveLabel member's written key.</summary>
    internal static WrittenKeys<PauseReserveLabel> Written { get; } = new(new Dictionary<PauseReserveLabel, string>
    {
        [PauseReserveLabel.Mode] = "Mode",
        [PauseReserveLabel.ReserveTank] = "ReserveTank",
        [PauseReserveLabel.Manual] = "Manual",
        [PauseReserveLabel.Auto] = "Auto",
    });
}
