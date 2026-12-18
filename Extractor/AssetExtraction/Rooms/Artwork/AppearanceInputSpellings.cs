using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms.Artwork;

/// <summary>
/// Reads back the appearance inputs the extracted records spell (#1466, #1502), so the records of which inputs each
/// picture depends on load as the inputs the room reads.
/// </summary>
internal static partial class AppearanceInputSpellings
{
    /// <summary>The one Kraid backdrop input.</summary>
    internal static KraidBackdropAppearance KraidBackdrop { get; } = new();
}
