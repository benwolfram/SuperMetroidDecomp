using SuperMetroid.Core;
using SuperMetroid.Core.Fx;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>
/// The BG3 tiles of the six room-FX pages. Only the extractor reads them: it pictures each page once into the BG3 sheets
/// (#1466), and the game names the page an effect shows (#1467).
/// </summary>
public sealed partial class RoomFxLayer3Pages
{
    /// <summary>Each page's tiles, row-major, by the effect that shows it.</summary>
    private readonly Dictionary<RoomFxType, BackgroundTile[]> pages;

    /// <summary>Keeps every page.</summary>
    internal RoomFxLayer3Pages(Dictionary<RoomFxType, BackgroundTile[]> pages) => this.pages = pages;

    /// <summary>The tiles of the page <paramref name="type"/> shows; the Tourian entrance statue room shows water's.</summary>
    /// <exception cref="InvalidDataException">The effect shows no page.</exception>
    public ReadOnlyMemory<BackgroundTile> Resolve(RoomFxType type) => type switch
    {
        RoomFxType.Lava or RoomFxType.Acid or RoomFxType.Water or RoomFxType.Spores or RoomFxType.Rain or RoomFxType.Fog => pages[type],
        RoomFxType.TourianEntranceStatue => pages[RoomFxType.Water],
        RoomFxType.None or
            RoomFxType.ScrollingSky or
            RoomFxType.Fireflea or
            RoomFxType.CeresRidley or
            RoomFxType.CeresElevator or
            RoomFxType.CeresHaze => throw new InvalidDataException($"Room-FX BG3 tilemap {type} is not a page."),
        _ => throw new InvalidDataException($"Room-FX BG3 tilemap {type} is not a page."),
    };
}
