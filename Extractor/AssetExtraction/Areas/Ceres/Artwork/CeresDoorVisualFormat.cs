using SuperMetroid.AssetExtraction.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;

/// <summary>Stable host filenames for Ceres-door graphics and palettes, and the size of the door's extracted character sheet.</summary>
public static partial class CeresDoorVisualFormat
{
    /// <summary>The door's characters, which its second variant shows over the sprite characters.</summary>
    public const int CharacterCount = 32;

    /// <summary>The bytes of the door's four-bit characters.</summary>
    public const int CharacterBytes = CharacterCount * RoomCharacterAtlasFormat.BytesPerTile;
}
