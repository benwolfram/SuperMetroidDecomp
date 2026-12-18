using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Bosses.Draygon.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Phantoon.Artwork;
using SuperMetroid.Core.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Every room PLM visual catalog whose contents form the PLM presentation identity (#633).</summary>
public sealed partial record RoomObjectVisualCatalogSet
{
    /// <summary>Shot block.</summary>
    public required RoomObjectFamilyPictures ShotBlock { get; init; }

    /// <summary>Grapple block.</summary>
    public required RoomObjectFamilyPictures GrappleBlock { get; init; }

    /// <summary>Station.</summary>
    public required RoomObjectFamilyPictures Station { get; init; }

    /// <summary>Blue door.</summary>
    public required RoomObjectFamilyPictures BlueDoor { get; init; }

    /// <summary>Colored door.</summary>
    public required RoomObjectFamilyPictures ColoredDoor { get; init; }

    /// <summary>Grey door.</summary>
    public required RoomObjectFamilyPictures GreyDoor { get; init; }

    /// <summary>Eye door.</summary>
    public required RoomObjectFamilyPictures EyeDoor { get; init; }

    /// <summary>Mother brain glass.</summary>
    public required MotherBrainGlassFrames MotherBrainGlass { get; init; }

    /// <summary>Noob tube.</summary>
    public required RoomObjectFamilyPictures NoobTube { get; init; }

    /// <summary>Downward gate.</summary>
    public required RoomObjectFamilyPictures DownwardGate { get; init; }

    /// <summary>Elevator platform.</summary>
    public required RoomObjectFamilyPictures ElevatorPlatform { get; init; }

    /// <summary>Escape gate.</summary>
    public required RoomObjectFamilyPictures EscapeGate { get; init; }

    /// <summary>Bomb torizo hand.</summary>
    public required RoomObjectFamilyPictures BombTorizoHand { get; init; }

    /// <summary>Draygon cannon.</summary>
    public required DraygonCannonFrames DraygonCannon { get; init; }

    /// <summary>Phantoon door.</summary>
    public required PhantoonDoorFrames PhantoonDoor { get; init; }

    /// <summary>Chozo statue.</summary>
    public required RoomObjectFamilyPictures ChozoStatue { get; init; }

    /// <summary>Linked restore.</summary>
    public required RoomObjectFamilyPictures LinkedRestore { get; init; }

    /// <summary>Tourian access.</summary>
    public required RoomObjectTourianAccessVisuals TourianAccess { get; init; }

    /// <summary>Speed booster.</summary>
    public required RoomObjectFamilyPictures SpeedBooster { get; init; }

    /// <summary>Maridia elevatube.</summary>
    public required RoomObjectFamilyPictures MaridiaElevatube { get; init; }

    /// <summary>Spore spawn ceiling.</summary>
    public required RoomObjectFamilyPictures SporeSpawnCeiling { get; init; }

    /// <summary>Samus eater.</summary>
    public required RoomObjectFamilyPictures SamusEater { get; init; }

    /// <summary>Botwoon wall.</summary>
    public required RoomObjectFamilyPictures BotwoonWall { get; init; }

    /// <summary>Kraid.</summary>
    public required RoomObjectFamilyPictures Kraid { get; init; }

    /// <summary>Crocomire.</summary>
    public required RoomObjectFamilyPictures Crocomire { get; init; }

    /// <summary>Mother brain fake death.</summary>
    public required MotherBrainFakeDeathFrames MotherBrainFakeDeath { get; init; }

    /// <summary>Collectible.</summary>
    public required RoomObjectFamilyPictures Collectible { get; init; }

    /// <summary>Bombed reveals, escape passage, escape shaft wall and rescue wall.</summary>
    public required RoomObjectFamilyPictures RevealAndWall { get; init; }

    /// <summary>The blocks room-object setups and block reactions write of their own accord.</summary>
    public required RoomObjectSetupBlocks SetupBlocks { get; init; }

    /// <summary>
    /// Every catalog, decoded from the cartridge as the assets hold it, from which the extractor learns the blocks the
    /// room objects write (#1636).
    /// </summary>
    /// <exception cref="InvalidDataException">A draw list or a setup's level word differs from what the game draws.</exception>
    internal static RoomObjectVisualCatalogSet Decode(SuperMetroid.AssetExtraction.Cartridge.ISnesAddressSpace bus, RoomObjectFramePictures frames)
    {
        Ensure.NotNull(bus);
        Ensure.NotNull(frames);
        return new RoomObjectVisualCatalogSet
        {
            ShotBlock = RoomObjectShotBlockFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectShotBlockVisualDirectoryName)),
            GrappleBlock = RoomObjectGrappleBlockFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectGrappleBlockVisualDirectoryName)),
            Station = RoomObjectStationFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectStationVisualDirectoryName)),
            BlueDoor = RoomObjectBlueDoorFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectBlueDoorVisualDirectoryName)),
            ColoredDoor = RoomObjectColoredDoorFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectColoredDoorVisualDirectoryName)),
            GreyDoor = RoomObjectGreyDoorFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectGreyDoorVisualDirectoryName)),
            EyeDoor = RoomObjectEyeDoorFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectEyeDoorVisualDirectoryName)),
            MotherBrainGlass = RoomObjectMotherBrainGlassFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectMotherBrainGlassVisualDirectoryName)),
            NoobTube = RoomObjectNoobTubeFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectNoobTubeVisualDirectoryName)),
            DownwardGate = RoomObjectDownwardGateFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectDownwardGateVisualDirectoryName)),
            ElevatorPlatform = RoomObjectElevatorPlatformFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectElevatorPlatformVisualDirectoryName)),
            EscapeGate = RoomObjectEscapeGateFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectEscapeGateVisualDirectoryName)),
            BombTorizoHand = RoomObjectBombTorizoHandFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectBombTorizoHandVisualDirectoryName)),
            DraygonCannon = RoomObjectDraygonCannonFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectDraygonCannonVisualDirectoryName)),
            PhantoonDoor = RoomObjectPhantoonDoorFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectPhantoonDoorVisualDirectoryName)),
            ChozoStatue = RoomObjectChozoStatueFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectChozoStatueVisualDirectoryName)),
            LinkedRestore = RoomObjectLinkedRestoreFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectLinkedRestoreVisualDirectoryName)),
            TourianAccess = RoomObjectTourianAccessFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectTourianAccessVisualDirectoryName)),
            SpeedBooster = RoomObjectSpeedBoosterFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectSpeedBoosterVisualDirectoryName)),
            MaridiaElevatube = RoomObjectMaridiaElevatubeFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectMaridiaElevatubeVisualDirectoryName)),
            SporeSpawnCeiling = RoomObjectSporeSpawnCeilingFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectSporeSpawnCeilingVisualDirectoryName)),
            SamusEater = RoomObjectSamusEaterFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectSamusEaterVisualDirectoryName)),
            BotwoonWall = RoomObjectBotwoonWallFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectBotwoonWallVisualDirectoryName)),
            Kraid = RoomObjectKraidFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectKraidVisualDirectoryName)),
            Crocomire = RoomObjectCrocomireFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectCrocomireVisualDirectoryName)),
            MotherBrainFakeDeath = RoomObjectMotherBrainFakeDeathFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectMotherBrainFakeDeathVisualDirectoryName)),
            Collectible = RoomObjectCollectibleFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectCollectibleVisualDirectoryName)),
            RevealAndWall = RoomObjectRevealAndWallFrames.Compile(frames.Of(AssetFamilyNames.RoomObjectRevealAndWallVisualDirectoryName)),
            SetupBlocks = RoomObjectSetupBlockExtractor.Decode(bus),
        };
    }
}
