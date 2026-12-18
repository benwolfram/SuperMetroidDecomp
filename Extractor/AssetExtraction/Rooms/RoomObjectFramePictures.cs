using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core;

using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The pictures of every room object's frames, pictured from the cartridge once, each family under its name: the room
/// objects' catalogs are built from them, and the Rebirth game's assets read their cells.
/// </summary>
internal sealed partial class RoomObjectFramePictures
{
    /// <summary>Each room object's family: its name and how its frames are pictured.</summary>
    internal static IReadOnlyList<RoomObjectFramePictureFamily> Families { get; } =
    [
        Of(AssetFamilyNames.RoomObjectShotBlockVisualDirectoryName, RoomObjectShotBlockFrames.Family),
        Of(AssetFamilyNames.RoomObjectGrappleBlockVisualDirectoryName, RoomObjectGrappleBlockFrames.Family),
        Of(AssetFamilyNames.RoomObjectStationVisualDirectoryName, RoomObjectStationFrames.Family),
        Of(AssetFamilyNames.RoomObjectBlueDoorVisualDirectoryName, RoomObjectBlueDoorFrames.Family),
        Of(AssetFamilyNames.RoomObjectColoredDoorVisualDirectoryName, RoomObjectColoredDoorFrames.Family),
        Of(AssetFamilyNames.RoomObjectGreyDoorVisualDirectoryName, RoomObjectGreyDoorFrames.Family),
        Of(AssetFamilyNames.RoomObjectEyeDoorVisualDirectoryName, RoomObjectEyeDoorFrames.Family),
        Of(AssetFamilyNames.RoomObjectMotherBrainGlassVisualDirectoryName, RoomObjectMotherBrainGlassFrames.Family),
        Of(AssetFamilyNames.RoomObjectNoobTubeVisualDirectoryName, RoomObjectNoobTubeFrames.Family),
        Of(AssetFamilyNames.RoomObjectDownwardGateVisualDirectoryName, RoomObjectDownwardGateFrames.Family),
        Of(AssetFamilyNames.RoomObjectElevatorPlatformVisualDirectoryName, RoomObjectElevatorPlatformFrames.Family),
        Of(AssetFamilyNames.RoomObjectEscapeGateVisualDirectoryName, RoomObjectEscapeGateFrames.Family),
        Of(AssetFamilyNames.RoomObjectBombTorizoHandVisualDirectoryName, RoomObjectBombTorizoHandFrames.Family),
        Of(AssetFamilyNames.RoomObjectDraygonCannonVisualDirectoryName, RoomObjectDraygonCannonFrames.Family),
        Of(AssetFamilyNames.RoomObjectPhantoonDoorVisualDirectoryName, RoomObjectPhantoonDoorFrames.Family),
        Of(AssetFamilyNames.RoomObjectChozoStatueVisualDirectoryName, RoomObjectChozoStatueFrames.Family),
        Of(AssetFamilyNames.RoomObjectLinkedRestoreVisualDirectoryName, RoomObjectLinkedRestoreFrames.Family),
        Of(AssetFamilyNames.RoomObjectTourianAccessVisualDirectoryName, RoomObjectTourianAccessFrames.Family),
        Of(AssetFamilyNames.RoomObjectSpeedBoosterVisualDirectoryName, RoomObjectSpeedBoosterFrames.Family),
        Of(AssetFamilyNames.RoomObjectMaridiaElevatubeVisualDirectoryName, RoomObjectMaridiaElevatubeFrames.Family),
        Of(AssetFamilyNames.RoomObjectSporeSpawnCeilingVisualDirectoryName, RoomObjectSporeSpawnCeilingFrames.Family),
        Of(AssetFamilyNames.RoomObjectSamusEaterVisualDirectoryName, RoomObjectSamusEaterFrames.Family),
        Of(AssetFamilyNames.RoomObjectBotwoonWallVisualDirectoryName, RoomObjectBotwoonWallFrames.Family),
        Of(AssetFamilyNames.RoomObjectKraidVisualDirectoryName, RoomObjectKraidFrames.Family),
        Of(AssetFamilyNames.RoomObjectCrocomireVisualDirectoryName, RoomObjectCrocomireFrames.Family),
        Of(AssetFamilyNames.RoomObjectMotherBrainFakeDeathVisualDirectoryName, RoomObjectMotherBrainFakeDeathFrames.Family),
        Checked(AssetFamilyNames.RoomObjectCollectibleVisualDirectoryName, RoomObjectCollectibleFrames.Family, RoomObjectCollectibleFrames.VerifyBlockPairs),
        Of(AssetFamilyNames.RoomObjectRevealAndWallVisualDirectoryName, RoomObjectRevealAndWallFrames.Family),
    ];

    /// <summary>Each family's frames' pictures, by family name and then by the frame's name.</summary>
    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, RoomObjectFrameImage>> _pictures;

    /// <summary>Keeps each family's pictures.</summary>
    private RoomObjectFramePictures(IReadOnlyDictionary<string, IReadOnlyDictionary<string, RoomObjectFrameImage>> pictures) => _pictures = pictures;

    /// <summary>Pictures every family's frames from the cartridge.</summary>
    /// <exception cref="InvalidDataException">A frame's draw list differs from what the game draws.</exception>
    internal static RoomObjectFramePictures Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(Families.ToDictionary(family => family.Name, family => family.Picture(bus), StringComparer.Ordinal));
    }

    /// <summary>The pictures of the frames of the family named <paramref name="family"/>, by frame name.</summary>
    /// <exception cref="ArgumentException">No room object's family has that name.</exception>
    internal IReadOnlyDictionary<string, RoomObjectFrameImage> Of(string family) =>
        _pictures.TryGetValue(family, out IReadOnlyDictionary<string, RoomObjectFrameImage>? pictures)
            ? pictures
            : throw new ArgumentException($"No room object's family is named {family}.", nameof(family));

    /// <summary>The picture of the frame named <paramref name="frame"/> of the family named <paramref name="family"/>.</summary>
    /// <exception cref="InvalidDataException">The family has no such frame.</exception>
    internal RoomObjectFrameImage Picture(string family, string frame) =>
        Of(family).TryGetValue(frame, out RoomObjectFrameImage? picture)
            ? picture
            : throw new InvalidDataException($"The room object family {family} has no frame {frame}.");

    /// <summary>A family whose frames are pictured from the cartridge.</summary>
    private static RoomObjectFramePictureFamily Of<TFrame>(string name, RoomObjectFrameFamily<TFrame> family)
        where TFrame : notnull => new(name, bus => RoomObjectFrameExtractor.Pictures(bus, family));
    /// <summary>A family whose cartridge is checked by <paramref name="check"/> before its frames are pictured.</summary>
    private static RoomObjectFramePictureFamily Checked<TFrame>(string name, RoomObjectFrameFamily<TFrame> family,
        Action<ISnesAddressSpace> check) where TFrame : notnull =>
        new(name, bus =>
        {
            check(bus);
            return RoomObjectFrameExtractor.Pictures(bus, family);
        });
}

/// <summary>One room object's family of frames.</summary>
/// <param name="Name">The family's name.</param>
/// <param name="Picture">Pictures the family's frames from the cartridge, by frame name.</param>
internal sealed partial record RoomObjectFramePictureFamily(string Name, Func<ISnesAddressSpace, IReadOnlyDictionary<string, RoomObjectFrameImage>> Picture);
