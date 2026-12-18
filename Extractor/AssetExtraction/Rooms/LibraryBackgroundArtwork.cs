using SuperMetroid.AssetExtraction.Hud;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The extracted artwork a library background's command list is replayed over (#1406): the tilemaps it decompresses, the
/// sky pages it copies, and the character artwork it brings.
/// </summary>
internal sealed partial record LibraryBackgroundArtwork
{
    /// <summary>The extracted decompressed tilemaps, by the compressed stream each stands for.</summary>
    public required RoomBackgroundTilemaps TilemapArt { get; init; }

    /// <summary>The extracted scrolling-sky tilemap pages.</summary>
    public required RoomSkyTilemaps SkyArt { get; init; }

    /// <summary>The extracted HUD characters, which Kraid's list moves.</summary>
    public required HudTileAtlas HudArt { get; init; }

    /// <summary>The extracted room characters, which hold the Tourian statue ghost's.</summary>
    public required RoomCharacterAtlases CharacterArt { get; init; }
}
