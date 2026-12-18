using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Boulder;
using SuperMetroid.Core.Enemies.Boyon;
using SuperMetroid.Core.Enemies.Bull;
using SuperMetroid.Core.Enemies.Cacatac;
using SuperMetroid.Core.Enemies.Choot;
using SuperMetroid.Core.Enemies.Crawlers;
using SuperMetroid.Core.Enemies.Elevator;
using SuperMetroid.Core.Enemies.Evir;
using SuperMetroid.Core.Enemies.MamaTurtles;
using SuperMetroid.Core.Enemies.Owtch;
using SuperMetroid.Core.Enemies.PipeBugs;
using SuperMetroid.Core.Enemies.Powamp;
using SuperMetroid.Core.Enemies.Puyo;
using SuperMetroid.Core.Enemies.Ripper;
using SuperMetroid.Core.Enemies.Shaktool;
using SuperMetroid.Core.Enemies.Skultera;
using SuperMetroid.Core.Enemies.SpacePirates;
using SuperMetroid.Core.Enemies.YappingMaws;
using SuperMetroid.Core.Enemies.Yard;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>The enemy placement lists of the Maridia rooms. The empty list Draygon's room loads once its boss is dead is the one the Mother Brain room loads once the main area boss is dead.</summary>
internal static partial class MaridiaRoomEnemyPopulationDefinitions
{
    /// <summary>The enemy population of the Mt. Everest room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition MtEverest { get; } = new("MtEverest",
    [
        new(EnemyDefinitionId.Powamp, EnemyPlacing.At(new(512, 384)), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new PowampBalloonSpawnSettings(GrappleTravelDistance: 112, Contact: PowampContact.Refuses)),
        new(EnemyDefinitionId.Powamp, EnemyPlacing.At(new(512, 384)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new PowampBodySpawnSettings(Contact: PowampContact.Accepts)),
        new(EnemyDefinitionId.Powamp, EnemyPlacing.At(new(776, 512)), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new PowampBalloonSpawnSettings(GrappleTravelDistance: 288, Contact: PowampContact.Refuses)),
        new(EnemyDefinitionId.Powamp, EnemyPlacing.At(new(776, 512)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new PowampBodySpawnSettings(Contact: PowampContact.Accepts)),
        new(EnemyDefinitionId.Powamp, EnemyPlacing.At(new(1024, 560)), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new PowampBalloonSpawnSettings(GrappleTravelDistance: 48, Contact: PowampContact.Refuses)),
        new(EnemyDefinitionId.Powamp, EnemyPlacing.At(new(1024, 560)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new PowampBodySpawnSettings(Contact: PowampContact.Accepts)),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(752, 903)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(552, 15200)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(5, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(360, 576)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnLeftWall, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(960, 952)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(616, 672)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnLeftWall, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(5, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(1177, 856)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnRightWall, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
    ]);

    /// <summary>The enemy population of the Halfie Climb room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition HalfieClimb { get; } = new("HalfieClimb",
    [
        new(EnemyDefinitionId.Oum, EnemyPlacing.At(new(592, 608)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Oum, EnemyPlacing.At(new(720, 608)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Oum, EnemyPlacing.At(new(880, 608)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(160, 568)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(80, 400)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(96, 128)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Watering Hole room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition WateringHole { get; } = new("WateringHole",
    [
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(120, 480)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 5, JumpDelay: 8)),
        new(EnemyDefinitionId.Zeb, EnemyPlacing.At(new(272, 204)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Weak)),
        new(EnemyDefinitionId.Zeb, EnemyPlacing.At(new(400, 204)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Weak)),
    ]);

    /// <summary>The enemy population of the Crab Shaft room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition CrabShaft { get; } = new("CrabShaft",
    [
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(368, 871)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixels(1))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(48, 952)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(224, 871)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(128, 184)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(5, 4))),
    ]);

    /// <summary>The enemy population of the Maridia Elevator room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition MaridiaElevator { get; } = new("MaridiaElevator",
    [
        new(EnemyDefinitionId.Elevator, EnemyPlacing.At(new(128, 704)), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new ElevatorSpawnSettings(Direction: VerticalDirection.Up, ArrivalY: 24)),
        new(EnemyDefinitionId.Ripper, EnemyPlacing.At(new(208, 788)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new RipperSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), Direction: HorizontalDirection.Left)),
        new(EnemyDefinitionId.Ripper, EnemyPlacing.At(new(112, 900)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new RipperSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), Direction: HorizontalDirection.Right)),
        new(EnemyDefinitionId.Ripper, EnemyPlacing.At(new(128, 1012)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new RipperSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), Direction: HorizontalDirection.Left)),
        new(EnemyDefinitionId.Ripper, EnemyPlacing.At(new(144, 1108)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new RipperSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), Direction: HorizontalDirection.Left)),
        new(EnemyDefinitionId.Ripper, EnemyPlacing.At(new(64, 1224)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new RipperSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), Direction: HorizontalDirection.Left)),
        new(EnemyDefinitionId.Ripper, EnemyPlacing.At(new(56, 720)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new RipperSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), Direction: HorizontalDirection.Left)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(152, 1480)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingLeft, UndergroundWait: 128, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 32)),
    ]);

    /// <summary>The enemy population of the Colosseum room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Colosseum { get; } = new("Colosseum",
    [
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(128, 120)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(656, 104)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(1104, 176)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(1168, 96)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(1632, 136)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(168, 416)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(360, 344)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(1584, 416)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Aqueduct Save room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition AqueductSave { get; } = new("AqueductSave");

    /// <summary>The enemy population of the Precious room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition ThePrecious { get; } = new("ThePrecious");

    /// <summary>The enemy population of the Botwoon Energy Tank room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition BotwoonEnergyTank { get; } = new("BotwoonEnergyTank",
    [
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(288, 128)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 0, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(400, 112)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 0, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(496, 128)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 0, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(592, 128)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 0, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(1008, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 16, HopDistance: 22)),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(1376, 216)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(1376, 224)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(1376, 232)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(1376, 240)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(1376, 248)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Draygon Save room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition DraygonSave { get; } = new("DraygonSave");

    /// <summary>The enemy population of the Maridia Missile Refill room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition MaridiaMissileRefill { get; } = new("MaridiaMissileRefill");

    /// <summary>The enemy population of the Plasma Beach Quicksand room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition PlasmaBeachQuicksand { get; } = new("PlasmaBeachQuicksand",
    [
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(32, 56)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(4, 1), MaximumSpeed: SignedEightEight.FromPixelFraction(1023, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(224, 120)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(4, 1), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(88, 200)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(8, 3), MaximumSpeed: SignedEightEight.FromPixelFraction(2815, 256))),
    ]);

    /// <summary>The enemy population of the Botwoon Quicksand room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition BotwoonQuicksand { get; } = new("BotwoonQuicksand",
    [
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(72, 32)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(4, 1), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(72, 104)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(6, 2), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(240, 144)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(8, 3), MaximumSpeed: SignedEightEight.FromPixelFraction(2559, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(72, 208)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(4, 1), MaximumSpeed: SignedEightEight.FromPixelFraction(2815, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(256, 56)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(5, 2), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(440, 40)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(4, 1), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(456, 104)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(6, 2), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(480, 192)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(4, 1), MaximumSpeed: SignedEightEight.FromPixelFraction(2815, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(256, 224)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(5, 2), MaximumSpeed: SignedEightEight.FromPixelFraction(2815, 256))),
    ]);

    /// <summary>The enemy population of the Shaktool room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Shaktool { get; } = new("Shaktool",
    [
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.LeadingSaw)),
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.LeadingOuterArm)),
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.LeadingInnerArm)),
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.Head)),
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.TrailingInnerArm)),
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.TrailingOuterArm)),
        new(EnemyDefinitionId.Shaktool, EnemyPlacing.At(new(168, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ShaktoolSpawnSettings(Motion: ShaktoolChainMotion.CurlingClockwise, Segment: ShaktoolSegmentDefinitions.TrailingSaw)),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(920, 184)), EnemyContact.SolidToSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnFloorMovingLeft, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(984, 80)), EnemyContact.SolidToSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnRightWallMovingUp, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
    ]);

    /// <summary>The enemy population of the Draygon room in its default state.</summary>
    internal static PlacedRoomEnemyPopulationDefinition DraygonDefault { get; } = new("DraygonDefault",
    [
        new(EnemyDefinitionId.DraygonBody, EnemyPlacing.At(OffRoomPlaces.Placed(new Offset16<RoomPixels>(-80, -80))), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
        new(EnemyDefinitionId.DraygonEye, EnemyPlacing.At(OffRoomPlaces.Placed(new Offset16<RoomPixels>(-80, -80))), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
        new(EnemyDefinitionId.DraygonTail, EnemyPlacing.At(OffRoomPlaces.Placed(new Offset16<RoomPixels>(-80, -80))), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
        new(EnemyDefinitionId.DraygonArms, EnemyPlacing.At(OffRoomPlaces.Placed(new Offset16<RoomPixels>(-80, -80))), EnemyContact.IgnoresSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, true, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Aqueduct room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Aqueduct { get; } = new("Aqueduct",
    [
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(1348, 472)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnFloorMovingRight, CrawlSpeed: SignedEightEight.FromPixelFraction(5, 4))),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(544, 660)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnFloorMovingLeft, CrawlSpeed: SignedEightEight.FromPixels(1))),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(1056, 612)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnCeilingMovingLeft, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 2))),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(472, 304)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnRightWallMovingDown, CrawlSpeed: SignedEightEight.FromPixels(2))),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(1360, 696)), EnemyContact.SolidToSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnCeilingMovingLeft, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
    ]);

    /// <summary>The enemy population of the Red Fish room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition RedFish { get; } = new("RedFish",
    [
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(704, 432)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), StartDirection: HorizontalDirection.Right, Radius: 1, AngleStep: RotationAngle.FromSteps(16))),
        new(EnemyDefinitionId.Zebbo, EnemyPlacing.At(new(136, 204)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Strong)),
        new(EnemyDefinitionId.Zebbo, EnemyPlacing.At(new(136, 212)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Strong)),
        new(EnemyDefinitionId.Zebbo, EnemyPlacing.At(new(136, 220)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Strong)),
    ]);

    /// <summary>The enemy population of the Plasma room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Plasma { get; } = new("Plasma",
    [
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(256, 128)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Right, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 32)),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(128, 464)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Left, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 48)),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(432, 464)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Right, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 48)),
        new(EnemyDefinitionId.PirateMagentaWall, EnemyPlacing.At(new(48, 384)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WallSpacePirateSpawnSettings(Wall: HorizontalDirection.Left, LaserSpeed: PirateLaserSpeed.Fast, JumpSpeed: WallSpacePirateJumpSpeed.Fast, JumpSpan: 416)),
        new(EnemyDefinitionId.PirateMagentaWall, EnemyPlacing.At(new(464, 304)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WallSpacePirateSpawnSettings(Wall: HorizontalDirection.Right, LaserSpeed: PirateLaserSpeed.Fast, JumpSpeed: WallSpacePirateJumpSpeed.Fast, JumpSpan: 416)),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(120, 640)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Right, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 128)),
    ]);

    /// <summary>The enemy population of the Space Jump room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition SpaceJump { get; } = new("SpaceJump");

    /// <summary>The enemy population of the Pants room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Pants { get; } = new("Pants",
    [
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(80, 80)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(48, 120)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(184, 80)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(368, 668)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 128, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(352, 508)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 128, HopDistance: 22)),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(368, 120)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(408, 112)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(144, 112)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(448, 732)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(384, 812)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 48, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(416, 412)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(336, 1008)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 16, HopDistance: 8)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(432, 1008)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 8, HopDistance: 8)),
    ]);

    /// <summary>The enemy population of the Glass Tunnel Save room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition GlassTunnelSave { get; } = new("GlassTunnelSave");

    /// <summary>The enemy population of the Glass Tunnel room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition GlassTunnel { get; } = new("GlassTunnel",
    [
        new(EnemyDefinitionId.NoobTubeCrack, EnemyPlacing.At(new(128, 256)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Deleted, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the West Tunnel room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition WestTunnel { get; } = new("WestTunnel");

    /// <summary>The enemy population of the East Tunnel room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition EastTunnel { get; } = new("EastTunnel",
    [
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(136, 192)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 10, JumpHeight: 64, TriggerDistance: 8)),
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(488, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 10, JumpHeight: 48, TriggerDistance: 8)),
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(536, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 10, JumpHeight: 64, TriggerDistance: 32)),
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(632, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 10, JumpHeight: 96, TriggerDistance: 8)),
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(728, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 16, JumpHeight: 96, TriggerDistance: 8)),
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(776, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 10, JumpHeight: 96, TriggerDistance: 8)),
        new(EnemyDefinitionId.Boyon, EnemyPlacing.At(new(872, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new BoyonSpawnSettings(SpeedMultiplier: 10, JumpHeight: 48, TriggerDistance: 8)),
        new(EnemyDefinitionId.Zebbo, EnemyPlacing.At(new(184, 200)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Strong)),
        new(EnemyDefinitionId.Zebbo, EnemyPlacing.At(new(680, 200)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Strong)),
        new(EnemyDefinitionId.Zebbo, EnemyPlacing.At(new(584, 200)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, new BrinstarPipeBugSpawnSettings(Kind: BrinstarPipeBugKind.Strong)),
    ]);

    /// <summary>The enemy population of the Mama Turtle room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition MamaTurtle { get; } = new("MamaTurtle",
    [
        new(EnemyDefinitionId.MamaTurtle, EnemyPlacing.At(new(472, 973)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.BabyTurtle, EnemyPlacing.At(new(432, 973)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BabyTurtleSpawnSettings(Heading: HorizontalDirection.Left)),
        new(EnemyDefinitionId.BabyTurtle, EnemyPlacing.At(new(472, 973)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BabyTurtleSpawnSettings(Heading: HorizontalDirection.Left)),
        new(EnemyDefinitionId.BabyTurtle, EnemyPlacing.At(new(488, 973)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BabyTurtleSpawnSettings(Heading: HorizontalDirection.Right)),
        new(EnemyDefinitionId.BabyTurtle, EnemyPlacing.At(new(536, 973)), EnemyContact.SolidToSamus, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BabyTurtleSpawnSettings(Heading: HorizontalDirection.Right)),
    ]);

    /// <summary>The enemy population of the Crab Tunnel room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition CrabTunnel { get; } = new("CrabTunnel",
    [
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(128, 71)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(304, 135)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(448, 200)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixels(1))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(512, 71)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(688, 200)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(880, 71)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
    ]);

    /// <summary>The enemy population of the Northwest Maridia Bug room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition NorthwestMaridiaBug { get; } = new("NorthwestMaridiaBug",
    [
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(64, 456)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 16)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(184, 456)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingLeft, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), TravelDistance: 32)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(368, 456)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingLeft, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), TravelDistance: 64)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(408, 456)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 128, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 32)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(656, 440)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), TravelDistance: 16)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(776, 456)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingLeft, UndergroundWait: 192, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 32)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(888, 456)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 192, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), TravelDistance: 32)),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(32, 272)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(24, 320)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(16, 368)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(752, 352)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.MaridiaFly, EnemyPlacing.At(new(864, 320)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Pseudo Plasma Spark room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition PseudoPlasmaSpark { get; } = new("PseudoPlasmaSpark",
    [
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(384, 696)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), TravelDistance: 48)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(240, 420)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 3, JumpDelay: 2)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(528, 380)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 4, JumpDelay: 4)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(680, 316)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Wide, PatternLoops: 2, JumpDelay: 16)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(784, 220)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 2, JumpDelay: 8)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(872, 156)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 2, JumpDelay: 4)),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(112, 600)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(448, 640)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Left, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(952, 480)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 5, JumpDelay: 8)),
    ]);

    /// <summary>The enemy population of the West Sand Hall Tunnel room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition WestSandHallTunnel { get; } = new("WestSandHallTunnel",
    [
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(136, 103)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(5, 4))),
    ]);

    /// <summary>The enemy population of the Plasma Tutorial room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition PlasmaTutorial { get; } = new("PlasmaTutorial",
    [
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(87, 156)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 3840, HopDistance: 0)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(98, 156)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 3840, HopDistance: 0)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(105, 156)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 3840, HopDistance: 0)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(91, 152)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 3584, HopDistance: 0)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(101, 152)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 3584, HopDistance: 0)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(97, 148)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 3328, HopDistance: 0)),
    ]);

    /// <summary>The enemy population of the Thread the Needle room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition ThreadTheNeedle { get; } = new("ThreadTheNeedle",
    [
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(280, 140)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(324, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(708, 140)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(1528, 108)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 48, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(1040, 108)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(1136, 140)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(1088, 92)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 16, HopDistance: 22)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(216, 140)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 1, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(432, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 2, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(792, 108)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 1, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(1304, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 2, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(1448, 140)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Wide, PatternLoops: 2, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(632, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 3, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(936, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 3, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(1628, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 2, JumpDelay: 0)),
    ]);

    /// <summary>The enemy population of the Plasma Spark room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition PlasmaSpark { get; } = new("PlasmaSpark",
    [
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(848, 1272)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingLeft, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 64)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(824, 1272)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 48)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(368, 1384)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 128, Speed: SignedSixteenSixteen.FromPixelFraction(1, 8), TravelDistance: 16)),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(416, 1480)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 192, Speed: SignedSixteenSixteen.FromPixelFraction(1, 4), TravelDistance: 48)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(256, 668)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 1, JumpDelay: 16)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(560, 924)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 5, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(768, 932)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 7, JumpDelay: 0)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(480, 172)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 1, JumpDelay: 16)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(624, 236)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Normal, PatternLoops: 1, JumpDelay: 16)),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(768, 1056)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(624, 1160)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Left, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
    ]);

    /// <summary>The enemy population of the Toilet room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Toilet { get; } = new("Toilet",
    [
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(160, 904)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(100, 856)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 16, HopDistance: 4)),
        new(EnemyDefinitionId.Yard, EnemyPlacing.At(new(48, 1688)), EnemyContact.SolidToSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new YardSpawnSettings(Direction: YardDirection.OnFloorMovingLeft, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
    ]);

    /// <summary>The enemy population of the West Sand Hall room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition WestSandHall { get; } = new("WestSandHall",
    [
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(504, 160)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Body, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), DirectionChangePeriod: 248)),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(504, 160)), EnemyContact.IgnoresSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Arms, Speed: SignedSixteenSixteen.Zero, DirectionChangePeriod: 0)),
        new(EnemyDefinitionId.EvirProjectile, EnemyPlacing.At(new(504, 160)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(736, 120)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Body, Speed: SignedSixteenSixteen.FromPixelFraction(3, 4), DirectionChangePeriod: 208)),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(736, 120)), EnemyContact.IgnoresSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Arms, Speed: SignedSixteenSixteen.Zero, DirectionChangePeriod: 0)),
        new(EnemyDefinitionId.EvirProjectile, EnemyPlacing.At(new(736, 120)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(832, 160)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Body, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), DirectionChangePeriod: 248)),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(832, 160)), EnemyContact.IgnoresSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Arms, Speed: SignedSixteenSixteen.Zero, DirectionChangePeriod: 0)),
        new(EnemyDefinitionId.EvirProjectile, EnemyPlacing.At(new(832, 160)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Oasis room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition Oasis { get; } = new("Oasis");

    /// <summary>The enemy population of the East Sand Hall room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition EastSandHall { get; } = new("EastSandHall",
    [
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(168, 160)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Body, Speed: SignedSixteenSixteen.FromPixelFraction(1, 2), DirectionChangePeriod: 248)),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(168, 160)), EnemyContact.IgnoresSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Arms, Speed: SignedSixteenSixteen.Zero, DirectionChangePeriod: 0)),
        new(EnemyDefinitionId.EvirProjectile, EnemyPlacing.At(new(168, 160)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(256, 120)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Body, Speed: SignedSixteenSixteen.FromPixelFraction(3, 4), DirectionChangePeriod: 208)),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(256, 120)), EnemyContact.IgnoresSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Arms, Speed: SignedSixteenSixteen.Zero, DirectionChangePeriod: 0)),
        new(EnemyDefinitionId.EvirProjectile, EnemyPlacing.At(new(256, 120)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(544, 120)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Body, Speed: SignedSixteenSixteen.FromPixelFraction(3, 4), DirectionChangePeriod: 208)),
        new(EnemyDefinitionId.Evir, EnemyPlacing.At(new(544, 120)), EnemyContact.IgnoresSamus, EnemyProcessing.Animates, EnemyPresence.None, false, new EvirSpawnSettings(Part: EvirBodyPart.Arms, Speed: SignedSixteenSixteen.Zero, DirectionChangePeriod: 0)),
        new(EnemyDefinitionId.EvirProjectile, EnemyPlacing.At(new(544, 120)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the West Aqueduct Quicksand room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition WestAqueductQuicksand { get; } = new("WestAqueductQuicksand",
    [
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(40, 184)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(11, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(72, 312)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(11, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(184, 280)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(9, 3), MaximumSpeed: SignedEightEight.FromPixelFraction(1023, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(168, 376)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(10, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(216, 104)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(13, 5), MaximumSpeed: SignedEightEight.FromPixelFraction(1023, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(40, 56)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(13, 5), MaximumSpeed: SignedEightEight.FromPixelFraction(1023, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(112, 440)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(10, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
    ]);

    /// <summary>The enemy population of the East Aqueduct Quicksand room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition EastAqueductQuicksand { get; } = new("EastAqueductQuicksand",
    [
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(56, 216)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(12, 5), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(216, 152)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(13, 5), MaximumSpeed: SignedEightEight.FromPixelFraction(1279, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(88, 376)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(10, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(184, 312)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(11, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(40, 40)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(13, 5), MaximumSpeed: SignedEightEight.FromPixelFraction(1023, 256))),
        new(EnemyDefinitionId.Bull, EnemyPlacing.At(new(152, 456)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BullSpawnSettings(Intervals: new BullSpeedIntervals(10, 4), MaximumSpeed: SignedEightEight.FromPixelFraction(1535, 256))),
    ]);

    /// <summary>The enemy population of the Butterfly room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Butterfly { get; } = new("Butterfly",
    [
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(152, 216)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(104, 216)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(152, 224)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Botwoon Hallway room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition BotwoonHallway { get; } = new("BotwoonHallway",
    [
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(48, 72)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(192, 144)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(368, 72)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(664, 152)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Mochtroid, EnemyPlacing.At(new(752, 1920)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(608, 88)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 8)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(864, 88)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 8)),
    ]);

    /// <summary>The enemy population of the East Pants room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition EastPants { get; } = new("EastPants",
    [
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(128, 556)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 48, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(192, 476)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 32, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(112, 412)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 128, HopDistance: 22)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(80, 752)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 16, HopDistance: 8)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(176, 752)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 8, HopDistance: 8)),
    ]);

    /// <summary>The enemy population of the Springball room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition Springball { get; } = new("Springball");

    /// <summary>The enemy population of the Below Botwoon Energy Tank room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition BelowBotwoonEnergyTank { get; } = new("BelowBotwoonEnergyTank",
    [
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(696, 200)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(456, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(456, 216)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(952, 216)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(456, 224)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.Owtch, EnemyPlacing.At(new(192, 168)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new OwtchSpawnSettings(InitialBehavior: OwtchBehaviorState.MovingRight, UndergroundWait: 64, Speed: SignedSixteenSixteen.FromPixelFraction(7, 4), TravelDistance: 64)),
    ]);

    /// <summary>The enemy population of the Kassiuz room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Kassiuz { get; } = new("Kassiuz",
    [
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(112, 188)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 3, JumpDelay: 16)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(144, 476)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.VeryWide, PatternLoops: 2, JumpDelay: 16)),
        new(EnemyDefinitionId.Choot, EnemyPlacing.At(new(96, 716)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new ChootSpawnSettings(FallingPath: ChootFallingPath.Wide, PatternLoops: 4, JumpDelay: 16)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(216, 700)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 8)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(56, 460)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 8)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(212, 892)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 8)),
        new(EnemyDefinitionId.Puyo, EnemyPlacing.At(new(168, 940)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new PuyoSpawnSettings(HopCooldown: 64, HopDistance: 8)),
    ]);

    /// <summary>The enemy population of the Forgotten Highway Save room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition ForgottenHighwaySave { get; } = new("ForgottenHighwaySave");

    /// <summary>The enemy population of the Maridia Energy Refill room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition MaridiaEnergyRefill { get; } = new("MaridiaEnergyRefill");

    /// <summary>The enemy population of the Maridia Map room.</summary>
    internal static EmptyRoomEnemyPopulationDefinition MaridiaMap { get; } = new("MaridiaMap");

    /// <summary>The enemy population of the Crab Hole room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition CrabHole { get; } = new("CrabHole",
    [
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(96, 55)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(118, 232)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnLeftWall, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(5, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(118, 256)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnLeftWall, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(128, 440)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
    ]);

    /// <summary>The enemy population of the Botwoon room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition Botwoon { get; } = new("Botwoon",
    [
        new(EnemyDefinitionId.Botwoon, EnemyPlacing.At(new(128, 128)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, EnemySpawnSettings.None),
    ]);

    /// <summary>The enemy population of the Main Street room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition MainStreet { get; } = new("MainStreet",
    [
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(256, 416)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(240, 984)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(288, 1264)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(208, 1440)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(256, 1828)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(144, 280)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(240, 664)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixels(1))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(248, 1159)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(264, 1624)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnFloor, BlockSide: CrawlerSurfaceOrientation.OnRightWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(360, 599)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(352, 71)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnCeiling, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(3, 4))),
        new(EnemyDefinitionId.Sciser, EnemyPlacing.At(new(151, 1952)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new CrawlerSpawnSettings(Orientation: CrawlerSurfaceOrientation.OnLeftWall, BlockSide: CrawlerSurfaceOrientation.OnLeftWall, CrawlSpeed: SignedEightEight.FromPixelFraction(1, 2))),
    ]);

    /// <summary>The enemy population of the Bug Sand Hole room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition BugSandHole { get; } = new("BugSandHole",
    [
        new(EnemyDefinitionId.YappingMaw, EnemyPlacing.At(new(176, 240)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new YappingMawSpawnSettings(ActivationDistance: 64, Attack: VerticalDirection.Up)),
        new(EnemyDefinitionId.Zoa, EnemyPlacing.At(new(128, 220)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.Hidden | EnemyPresence.RespawnsIfKilled, false, EnemySpawnSettings.None),
        new(EnemyDefinitionId.YappingMaw, EnemyPlacing.At(new(77, 240)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new YappingMawSpawnSettings(ActivationDistance: 64, Attack: VerticalDirection.Up)),
    ]);

    /// <summary>The enemy population of the East Sand Hole room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition EastSandHole { get; } = new("EastSandHole",
    [
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(400, 160)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 114, TriggerReach: 4, Start: new BoulderStart.FallsFrom(114), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(336, 192)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 152, TriggerReach: 4, Start: new BoulderStart.FallsFrom(162), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(208, 208)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 192, TriggerReach: 4, Start: new BoulderStart.FallsFrom(162), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
    ]);

    /// <summary>The enemy population of the West Sand Hole room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition WestSandHole { get; } = new("WestSandHole",
    [
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(464, 144)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 80, TriggerReach: 4, Start: new BoulderStart.FallsFrom(98), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(176, 320)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 128, TriggerReach: 4, Start: new BoulderStart.FallsFrom(160), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(240, 352)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 240, TriggerReach: 4, Start: new BoulderStart.FallsFrom(240), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
        new(EnemyDefinitionId.Boulder, EnemyPlacing.At(new(48, 144)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new BoulderSpawnSettings(TriggerHeight: 64, TriggerReach: 4, Start: new BoulderStart.FallsFrom(82), Roll: HorizontalDirection.Left, FirstImpact: BoulderImpact.Breaks)),
    ]);

    /// <summary>The enemy population of the West Cactus Alley room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition WestCactusAlley { get; } = new("WestCactusAlley",
    [
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(72, 180)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Right, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(176, 308)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Right, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(104, 436)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Left, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(160, 74)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Left, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Ceiling, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
    ]);

    /// <summary>The enemy population of the East Cactus Alley room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition EastCactusAlley { get; } = new("EastCactusAlley",
    [
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(384, 148)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Right, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(656, 164)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Left, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(912, 260)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Right, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(720, 436)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Left, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Floor, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(240, 346)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Right, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Ceiling, TravelDistance: 16, Speed: SignedSixteenSixteen.Zero)),
        new(EnemyDefinitionId.Cacatac, EnemyPlacing.At(new(720, 362)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new CacatacSpawnSettings(Direction: HorizontalDirection.Left, Start: CacatacAction.Patrolling, Mounting: CacatacMounting.Ceiling, TravelDistance: 64, Speed: SignedSixteenSixteen.FromPixelFraction(1, 8))),
    ]);

    /// <summary>The enemy population of the Fish Tank room.</summary>
    internal static PlacedRoomEnemyPopulationDefinition FishTank { get; } = new("FishTank",
    [
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(112, 152)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Left, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(184, 680)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(400, 240)), EnemyContact.None, EnemyProcessing.OffScreen | EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(424, 672)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Left, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 24)),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(400, 320)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Right, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 8)),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(672, 208)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Left, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 8)),
        new(EnemyDefinitionId.PirateMagentaWalking, EnemyPlacing.At(new(888, 432)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, true, new WalkingSpacePirateSpawnSettings(Facing: HorizontalDirection.Right, LaserSpeed: PirateLaserSpeed.Slow, ShotWatch: WalkingSpacePirateShotWatch.FlinchesFromShots, PatrolReach: 40)),
        new(EnemyDefinitionId.Skultera, EnemyPlacing.At(new(872, 184)), EnemyContact.None, EnemyProcessing.Animates, EnemyPresence.None, false, new SkulteraSpawnSettings(Speed: SignedSixteenSixteen.FromWholePixels(1), StartDirection: HorizontalDirection.Right, Radius: 16, AngleStep: RotationAngle.FromSteps(2))),
    ]);

    /// <summary>The enemy population of the Draygon room once Maridia's boss is dead: none.</summary>
    internal static EmptyRoomEnemyPopulationDefinition DraygonWhenAreaBossDead { get; } = new("DraygonWhenAreaBossDead");
}
