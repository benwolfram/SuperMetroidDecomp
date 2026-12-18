using SuperMetroid.AssetExtraction.Frontend.Map;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Extracted HUD atlas identity and geometry.</summary>
public static partial class HudTileAtlasFormat
{
    /// <summary>$1000 bytes: 256 8-by-8 2-bpp characters, sixteen planar bytes each.</summary>
    public const int CharacterByteCount = MapTileAtlasFormat.Width * MapTileAtlasFormat.Height / 4;
    /// <summary>$2000 bytes: the character data plus the equal-sized all-zero half that clears BG2's words.</summary>
    public const int ByteCount = CharacterByteCount * 2;
}
