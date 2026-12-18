namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>Shared on-disk layout used by the desktop host and the assets CLI.</summary>
public static partial class AssetFamilyNames
{
    /// <summary>Pre-coloured sprite sheets and their frame manifests.</summary>
    public const string SpriteSheetDirectoryName = "sprite-sheets";
    /// <summary>Pre-coloured enemy sheets and the manifest naming each graphics set's sheet for each enemy.</summary>
    public const string EnemySheetDirectoryName = EnemySheetFamily.DirectoryName;
    /// <summary>Pre-coloured room block sheets, one per tileset (#1392).</summary>
    public const string RoomBlockSheetDirectoryName = "room-block-sheets";
    /// <summary>Pre-assembled boss body sheets, one per boss (#1466).</summary>
    public const string BossBodySheetDirectoryName = "boss-body-sheets";
    /// <summary>Content child directory for shootable block appearances.</summary>
    public const string RoomObjectShotBlockVisualDirectoryName = "room-object-shot-blocks";
    /// <summary>Content child directory for Grapple-reactive block appearances.</summary>
    public const string RoomObjectGrappleBlockVisualDirectoryName = "room-object-grapple-blocks";
    /// <summary>Content child directory for station appearances; activation and rewards remain compiled.</summary>
    public const string RoomObjectStationVisualDirectoryName = "room-object-stations";
    /// <summary>Content child directory for blue-door cap artwork.</summary>
    public const string RoomObjectBlueDoorVisualDirectoryName = "room-object-blue-doors";
    /// <summary>Content child directory for colored-door cap artwork.</summary>
    public const string RoomObjectColoredDoorVisualDirectoryName = "room-object-colored-doors";
    /// <summary>Content child directory for grey-door caps and shared clear frames.</summary>
    public const string RoomObjectGreyDoorVisualDirectoryName = "room-object-grey-doors";
    /// <summary>Content child directory for the three eye-door components' artwork.</summary>
    public const string RoomObjectEyeDoorVisualDirectoryName = "room-object-eye-doors";
    /// <summary>Content child directory for Mother Brain glass appearances.</summary>
    public const string RoomObjectMotherBrainGlassVisualDirectoryName = "room-object-mother-brain-glass";
    /// <summary>Content child directory for n00b-tube appearances.</summary>
    public const string RoomObjectNoobTubeVisualDirectoryName = "room-object-noob-tube";
    /// <summary>Content child directory for downward gate-block artwork.</summary>
    public const string RoomObjectDownwardGateVisualDirectoryName = "room-object-downward-gates";
    /// <summary>Content child directory for elevator-platform frames.</summary>
    public const string RoomObjectElevatorPlatformVisualDirectoryName = "room-object-elevator-platforms";
    /// <summary>Content child directory for closing escape-gate appearances.</summary>
    public const string RoomObjectEscapeGateVisualDirectoryName = "room-object-escape-gate";
    /// <summary>Content child directory for Bomb Torizo hand artwork.</summary>
    public const string RoomObjectBombTorizoHandVisualDirectoryName = "room-object-bomb-torizo-hand";
    /// <summary>Content child directory for reachable Draygon cannon artwork.</summary>
    public const string RoomObjectDraygonCannonVisualDirectoryName = "room-object-draygon-cannons";
    /// <summary>Content child directory for Phantoon's fight and restored door artwork.</summary>
    public const string RoomObjectPhantoonDoorVisualDirectoryName = "room-object-phantoon-door";
    /// <summary>Content child directory for Chozo hand and slope-access artwork.</summary>
    public const string RoomObjectChozoStatueVisualDirectoryName = "room-object-chozo-statues";
    /// <summary>Content child directory for linked-block restoration appearances.</summary>
    public const string RoomObjectLinkedRestoreVisualDirectoryName = "room-object-linked-restores";
    /// <summary>Content child directory for Tourian access-floor artwork.</summary>
    public const string RoomObjectTourianAccessVisualDirectoryName = "room-object-tourian-access";
    /// <summary>Content child directory for the bomb-revealed Speed Booster tile.</summary>
    public const string RoomObjectSpeedBoosterVisualDirectoryName = "room-object-speed-booster";
    /// <summary>Content child directory for the Maridia elevatube room object's tile.</summary>
    public const string RoomObjectMaridiaElevatubeVisualDirectoryName = "room-object-maridia-elevatube";
    /// <summary>Content child directory for Spore Spawn ceiling tiles.</summary>
    public const string RoomObjectSporeSpawnCeilingVisualDirectoryName = "room-object-spore-spawn-ceiling";
    /// <summary>Content child directory for floor and ceiling plant tiles.</summary>
    public const string RoomObjectSamusEaterVisualDirectoryName = "room-object-samus-eater";
    /// <summary>Content child directory for Botwoon wall-clear tiles.</summary>
    public const string RoomObjectBotwoonWallVisualDirectoryName = "room-object-botwoon-wall";
    /// <summary>Content child directory for Kraid ceiling and spike artwork.</summary>
    public const string RoomObjectKraidVisualDirectoryName = "room-object-kraid";
    /// <summary>Content child directory for Crocomire bridge and wall artwork.</summary>
    public const string RoomObjectCrocomireVisualDirectoryName = "room-object-crocomire";
    /// <summary>Content child directory for Mother Brain fake-death terrain artwork.</summary>
    public const string RoomObjectMotherBrainFakeDeathVisualDirectoryName = "room-object-mother-brain-fake-death";
    /// <summary>Content child directory for item, orb, and reveal appearances.</summary>
    public const string RoomObjectCollectibleVisualDirectoryName = "room-object-collectibles";
    /// <summary>Content child directory for the bombed reveals', escape passage's, escape shaft wall's and rescue wall's pictures (#1557).</summary>
    public const string RoomObjectRevealAndWallVisualDirectoryName = "room-object-reveals-and-walls";
}
