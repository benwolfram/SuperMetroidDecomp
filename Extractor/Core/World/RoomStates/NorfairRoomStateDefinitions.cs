using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>The initialization settings of each Norfair room state, named for their rooms.</summary>
public static partial class NorfairRoomStateDefinitions
{
    /// <summary>The Ice Beam Acid room's state.</summary>
    public static RoomStateSettings IceBeamAcid { get; } =
        new("IceBeamAcid", RoomLevelDefinitions.IceBeamAcid, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.IceBeamAcid, RoomEnemyPopulationDefinitions.IceBeamAcid, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.IceBeamAcid, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurpleBright, RoomSetupBehavior.None);


    /// <summary>The Cathedral room's state.</summary>
    public static RoomStateSettings Cathedral { get; } =
        new("Cathedral", RoomLevelDefinitions.Cathedral, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Cathedral, RoomEnemyPopulationDefinitions.Cathedral, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Cathedral, null, RoomSetupBehavior.None);


    /// <summary>The Cathedral Entrance room's state.</summary>
    public static RoomStateSettings CathedralEntrance { get; } =
        new("CathedralEntrance", RoomLevelDefinitions.CathedralEntrance, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.CathedralEntrance, RoomEnemyPopulationDefinitions.CathedralEntrance, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.CathedralEntrance, null, RoomSetupBehavior.None);


    /// <summary>The Business Center room's state.</summary>
    public static RoomStateSettings BusinessCenter { get; } =
        new("BusinessCenter", RoomLevelDefinitions.BusinessCenter, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.BusinessCenter, RoomEnemyPopulationDefinitions.BusinessCenter, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BusinessCenter, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVertical, RoomSetupBehavior.None);


    /// <summary>The Ice Beam Gate room's state.</summary>
    public static RoomStateSettings IceBeamGate { get; } =
        new("IceBeamGate", RoomLevelDefinitions.IceBeamGate, RoomGraphicsSet.UnheatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.IceBeamGate, RoomEnemyPopulationDefinitions.IceBeamGate, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.IceBeamGate, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.IceBeamGate, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Ice Beam Tutorial room's state.</summary>
    public static RoomStateSettings IceBeamTutorial { get; } =
        new("IceBeamTutorial", RoomLevelDefinitions.IceBeamTutorial, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.IceBeamTutorial, RoomEnemyPopulationDefinitions.IceBeamTutorial, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.IceBeamTutorial, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurpleBright, RoomSetupBehavior.None);


    /// <summary>The Ice Beam room's state.</summary>
    public static RoomStateSettings IceBeam { get; } =
        new("IceBeam", RoomLevelDefinitions.IceBeam, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.IceBeam, RoomEnemyPopulationDefinitions.IceBeam, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.IceBeam, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Ice Beam Snake room's state.</summary>
    public static RoomStateSettings IceBeamSnake { get; } =
        new("IceBeamSnake", RoomLevelDefinitions.IceBeamSnake, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.IceBeamSnake, RoomEnemyPopulationDefinitions.IceBeamSnake, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.IceBeamSnake, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.IceBeamSnake, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Crumble Shaft room's state.</summary>
    public static RoomStateSettings CrumbleShaft { get; } =
        new("CrumbleShaft", RoomLevelDefinitions.CrumbleShaft, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.CrumbleShaft, RoomEnemyPopulationDefinitions.CrumbleShaft, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.CrumbleShaft, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVertical, RoomSetupBehavior.None);


    /// <summary>The Crocomire Speedway room's state.</summary>
    public static RoomStateSettings CrocomireSpeedway { get; } =
        new("CrocomireSpeedway", RoomLevelDefinitions.CrocomireSpeedway, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.CrocomireSpeedway, RoomEnemyPopulationDefinitions.CrocomireSpeedway, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.CrocomireSpeedway, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.CrocomireSpeedway, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Crocomire room's default state.</summary>
    public static RoomStateSettings CrocomireDefault { get; } =
        new("CrocomireDefault", RoomLevelDefinitions.Crocomire, RoomGraphicsSet.Crocomire, new RoomMusic(MusicDataSet.KraidAndPhantoonBattles, RoomMusicTrack.Plays(MusicTrack.KraidAndPhantoonBattle)), SuperMetroid.Core.Fx.RoomFxDefinitions.Crocomire, RoomEnemyPopulationDefinitions.Crocomire, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Crocomire, null, RoomMainBehavior.CrocomireRoomShaking, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Crocomire, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.BossBody, RoomSetupBehavior.None);


    /// <summary>The Crocomire room's state once the area's mini-boss is dead.</summary>
    public static RoomStateSettings CrocomireWhenAreaMiniBossDead { get; } =
        new("CrocomireWhenAreaMiniBossDead", RoomLevelDefinitions.Crocomire, RoomGraphicsSet.Crocomire, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Crocomire, RoomEnemyPopulationDefinitions.Crocomire, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Crocomire, null, RoomMainBehavior.CrocomireRoomShaking, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Crocomire, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.BossBody, RoomSetupBehavior.None);


    /// <summary>The Hi Jump Boots room's state.</summary>
    public static RoomStateSettings HiJumpBoots { get; } =
        new("HiJumpBoots", RoomLevelDefinitions.HiJumpBoots, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.HiJumpBoots, RoomEnemyPopulationDefinitions.HiJumpBoots, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.HiJumpBoots, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurpleBright, RoomSetupBehavior.None);


    /// <summary>The Crocomire Escape room's state.</summary>
    public static RoomStateSettings CrocomireEscape { get; } =
        new("CrocomireEscape", RoomLevelDefinitions.CrocomireEscape, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.CrocomireEscape, RoomEnemyPopulationDefinitions.CrocomireEscape, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.CrocomireEscape, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.CrocomireEscape, null, RoomSetupBehavior.None);


    /// <summary>The Hi Jump Energy Tank room's state.</summary>
    public static RoomStateSettings HiJumpEnergyTank { get; } =
        new("HiJumpEnergyTank", RoomLevelDefinitions.HiJumpEnergyTank, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.HiJumpEnergyTank, RoomEnemyPopulationDefinitions.HiJumpEnergyTank, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.HiJumpEnergyTank, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.HiJumpEnergyTank, null, RoomSetupBehavior.None);


    /// <summary>The Post Crocomire Farming room's state.</summary>
    public static RoomStateSettings PostCrocomireFarming { get; } =
        new("PostCrocomireFarming", RoomLevelDefinitions.PostCrocomireFarming, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.PostCrocomireFarming, RoomEnemyPopulationDefinitions.PostCrocomireFarming, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.PostCrocomireFarming, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PostCrocomireFarming, null, RoomSetupBehavior.None);


    /// <summary>The Post Crocomire Save room's state.</summary>
    public static RoomStateSettings PostCrocomireSave { get; } =
        new("PostCrocomireSave", RoomLevelDefinitions.SaveRoomDoorOnLeft, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.PostCrocomireSave, RoomEnemyPopulationDefinitions.PostCrocomireSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PostCrocomireSave, null, RoomSetupBehavior.None);


    /// <summary>The Post Crocomire Power Bombs room's state.</summary>
    public static RoomStateSettings PostCrocomirePowerBombs { get; } =
        new("PostCrocomirePowerBombs", RoomLevelDefinitions.PostCrocomirePowerBombs, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.PostCrocomirePowerBombs, RoomEnemyPopulationDefinitions.PostCrocomirePowerBombs, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PostCrocomirePowerBombs, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Post Crocomire Shaft room's state.</summary>
    public static RoomStateSettings PostCrocomireShaft { get; } =
        new("PostCrocomireShaft", RoomLevelDefinitions.PostCrocomireShaft, RoomGraphicsSet.UnheatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.PostCrocomireShaft, RoomEnemyPopulationDefinitions.PostCrocomireShaft, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.PostCrocomireShaft, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PostCrocomireShaft, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVertical, RoomSetupBehavior.None);


    /// <summary>The Post Crocomire Missile room's state.</summary>
    public static RoomStateSettings PostCrocomireMissile { get; } =
        new("PostCrocomireMissile", RoomLevelDefinitions.PostCrocomireMissile, RoomGraphicsSet.UnheatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.PostCrocomireMissile, RoomEnemyPopulationDefinitions.PostCrocomireMissile, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PostCrocomireMissile, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Grapple Tutorial 3 room's state.</summary>
    public static RoomStateSettings GrappleTutorial3 { get; } =
        new("GrappleTutorial3", RoomLevelDefinitions.GrappleTutorial3, RoomGraphicsSet.UnheatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.GrappleTutorial3, RoomEnemyPopulationDefinitions.GrappleTutorial3, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GrappleTutorial3, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Post Crocomire Jump room's state.</summary>
    public static RoomStateSettings PostCrocomireJump { get; } =
        new("PostCrocomireJump", RoomLevelDefinitions.PostCrocomireJump, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.PostCrocomireJump, RoomEnemyPopulationDefinitions.PostCrocomireJump, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.PostCrocomireJump, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PostCrocomireJump, null, RoomSetupBehavior.None);


    /// <summary>The Grapple Tutorial 2 room's state.</summary>
    public static RoomStateSettings GrappleTutorial2 { get; } =
        new("GrappleTutorial2", RoomLevelDefinitions.GrappleTutorial2, RoomGraphicsSet.UnheatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.GrappleTutorial2, RoomEnemyPopulationDefinitions.GrappleTutorial2, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.GrappleTutorial2, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GrappleTutorial2, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVertical, RoomSetupBehavior.None);


    /// <summary>The Grapple Tutorial 1 room's state.</summary>
    public static RoomStateSettings GrappleTutorial1 { get; } =
        new("GrappleTutorial1", RoomLevelDefinitions.GrappleTutorial1, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.GrappleTutorial1, RoomEnemyPopulationDefinitions.GrappleTutorial1, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GrappleTutorial1, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Grapple Beam room's state.</summary>
    public static RoomStateSettings GrappleBeam { get; } =
        new("GrappleBeam", RoomLevelDefinitions.GrappleBeam, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.GrappleBeam, RoomEnemyPopulationDefinitions.GrappleBeam, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.GrappleBeam, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GrappleBeam, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVertical, RoomSetupBehavior.None);


    /// <summary>The Norfair Reserve Tank room's state.</summary>
    public static RoomStateSettings NorfairReserveTank { get; } =
        new("NorfairReserveTank", RoomLevelDefinitions.NorfairReserveTank, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.NorfairReserveTank, RoomEnemyPopulationDefinitions.NorfairReserveTank, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.NorfairReserveTank, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairPurplePatches, RoomSetupBehavior.None);


    /// <summary>The Green Bubbles Missiles room's state.</summary>
    public static RoomStateSettings GreenBubblesMissiles { get; } =
        new("GreenBubblesMissiles", RoomLevelDefinitions.GreenBubblesMissiles, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.GreenBubblesMissiles, RoomEnemyPopulationDefinitions.GreenBubblesMissiles, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.GreenBubblesMissiles, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GreenBubblesMissiles, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairBubbles, RoomSetupBehavior.None);


    /// <summary>The Bubble Mountain room's state.</summary>
    public static RoomStateSettings BubbleMountain { get; } =
        new("BubbleMountain", RoomLevelDefinitions.BubbleMountain, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.BubbleMountain, RoomEnemyPopulationDefinitions.BubbleMountain, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.BubbleMountain, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BubbleMountain, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairBubbles, RoomSetupBehavior.None);


    /// <summary>The Speed Booster Hall room's state.</summary>
    public static RoomStateSettings SpeedBoosterHall { get; } =
        new("SpeedBoosterHall", RoomLevelDefinitions.SpeedBoosterHall, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.SpeedBoosterHall, RoomEnemyPopulationDefinitions.SpeedBoosterHall, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.SpeedBoosterHall, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Speed Booster room's state.</summary>
    public static RoomStateSettings SpeedBooster { get; } =
        new("SpeedBooster", RoomLevelDefinitions.SpeedBooster, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.SpeedBooster, RoomEnemyPopulationDefinitions.SpeedBooster, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.SpeedBooster, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurpleBright, RoomSetupBehavior.None);


    /// <summary>The Single Chamber room's state.</summary>
    public static RoomStateSettings SingleChamber { get; } =
        new("SingleChamber", RoomLevelDefinitions.SingleChamber, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.SingleChamber, RoomEnemyPopulationDefinitions.SingleChamber, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.SingleChamber, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.SingleChamber, null, RoomSetupBehavior.None);


    /// <summary>The Double Chamber room's state.</summary>
    public static RoomStateSettings DoubleChamber { get; } =
        new("DoubleChamber", RoomLevelDefinitions.DoubleChamber, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.DoubleChamber, RoomEnemyPopulationDefinitions.DoubleChamber, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.DoubleChamber, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.DoubleChamber, null, RoomSetupBehavior.None);


    /// <summary>The Wave Beam room's state.</summary>
    public static RoomStateSettings WaveBeam { get; } =
        new("WaveBeam", RoomLevelDefinitions.WaveBeam, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.WaveBeam, RoomEnemyPopulationDefinitions.WaveBeam, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.WaveBeam, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Spiky Platforms Tunnel room's state.</summary>
    public static RoomStateSettings SpikyPlatformsTunnel { get; } =
        new("SpikyPlatformsTunnel", RoomLevelDefinitions.SpikyPlatformsTunnel, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.SpikyPlatformsTunnel, RoomEnemyPopulationDefinitions.SpikyPlatformsTunnel, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.SpikyPlatformsTunnel, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Volcano room's state.</summary>
    public static RoomStateSettings Volcano { get; } =
        new("Volcano", RoomLevelDefinitions.Volcano, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Volcano, RoomEnemyPopulationDefinitions.Volcano, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Volcano, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Volcano, null, RoomSetupBehavior.None);


    /// <summary>The Kronic Boost room's state.</summary>
    public static RoomStateSettings KronicBoost { get; } =
        new("KronicBoost", RoomLevelDefinitions.KronicBoost, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.KronicBoost, RoomEnemyPopulationDefinitions.KronicBoost, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.KronicBoost, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.KronicBoost, null, RoomSetupBehavior.None);


    /// <summary>The Magdollite Tunnel room's state.</summary>
    public static RoomStateSettings MagdolliteTunnel { get; } =
        new("MagdolliteTunnel", RoomLevelDefinitions.MagdolliteTunnel, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.MagdolliteTunnel, RoomEnemyPopulationDefinitions.MagdolliteTunnel, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MagdolliteTunnel, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Purple Shaft room's state.</summary>
    public static RoomStateSettings PurpleShaft { get; } =
        new("PurpleShaft", RoomLevelDefinitions.PurpleShaft, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.PurpleShaft, RoomEnemyPopulationDefinitions.PurpleShaft, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.PurpleShaft, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PurpleShaft, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairPurplePatches, RoomSetupBehavior.None);


    /// <summary>The Lava Dive room's state.</summary>
    public static RoomStateSettings LavaDive { get; } =
        new("LavaDive", RoomLevelDefinitions.LavaDive, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.LavaDive, RoomEnemyPopulationDefinitions.LavaDive, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LavaDive, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Elevator room's state.</summary>
    public static RoomStateSettings LowerNorfairElevator { get; } =
        new("LowerNorfairElevator", RoomLevelDefinitions.LowerNorfairElevator, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairElevator, RoomEnemyPopulationDefinitions.LowerNorfairElevator, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.LowerNorfairElevator, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairElevator, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Upper Norfair Farming room's state.</summary>
    public static RoomStateSettings UpperNorfairFarming { get; } =
        new("UpperNorfairFarming", RoomLevelDefinitions.UpperNorfairFarming, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.UpperNorfairFarming, RoomEnemyPopulationDefinitions.UpperNorfairFarming, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.UpperNorfairFarming, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.UpperNorfairFarming, null, RoomSetupBehavior.None);


    /// <summary>The Rising Tide room's state.</summary>
    public static RoomStateSettings RisingTide { get; } =
        new("RisingTide", RoomLevelDefinitions.RisingTide, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.RisingTide, RoomEnemyPopulationDefinitions.RisingTide, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.RisingTide, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Acid Snakes Tunnel room's state.</summary>
    public static RoomStateSettings AcidSnakesTunnel { get; } =
        new("AcidSnakesTunnel", RoomLevelDefinitions.AcidSnakesTunnel, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.AcidSnakesTunnel, RoomEnemyPopulationDefinitions.AcidSnakesTunnel, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.AcidSnakesTunnel, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Spiky Acid Snakes Tunnel room's state.</summary>
    public static RoomStateSettings SpikyAcidSnakesTunnel { get; } =
        new("SpikyAcidSnakesTunnel", RoomLevelDefinitions.SpikyAcidSnakesTunnel, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.SpikyAcidSnakesTunnel, RoomEnemyPopulationDefinitions.SpikyAcidSnakesTunnel, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.SpikyAcidSnakesTunnel, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernStalactites, RoomSetupBehavior.None);


    /// <summary>The Upper Norfair Refill room's state.</summary>
    public static RoomStateSettings UpperNorfairRefill { get; } =
        new("UpperNorfairRefill", RoomLevelDefinitions.UpperNorfairRefill, RoomGraphicsSet.BlueRefill, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.UpperNorfairRefill, RoomEnemyPopulationDefinitions.UpperNorfairRefill, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.UpperNorfairRefill, null, RoomSetupBehavior.None);


    /// <summary>The Purple Farming room's state.</summary>
    public static RoomStateSettings PurpleFarming { get; } =
        new("PurpleFarming", RoomLevelDefinitions.PurpleFarming, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.PurpleFarming, RoomEnemyPopulationDefinitions.PurpleFarming, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.PurpleFarming, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairPurplePatches, RoomSetupBehavior.None);


    /// <summary>The Bat Cave room's state.</summary>
    public static RoomStateSettings BatCave { get; } =
        new("BatCave", RoomLevelDefinitions.BatCave, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.BatCave, RoomEnemyPopulationDefinitions.BatCave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.BatCave, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BatCave, null, RoomSetupBehavior.None);


    /// <summary>The Norfair Map room's state.</summary>
    public static RoomStateSettings NorfairMap { get; } =
        new("NorfairMap", RoomLevelDefinitions.MapStationRoomDoorOnRight, RoomGraphicsSet.MapStatues, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.NorfairMap, RoomEnemyPopulationDefinitions.NorfairMap, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.NorfairMap, null, RoomSetupBehavior.None);


    /// <summary>The Bubble Mountain Save room's state.</summary>
    public static RoomStateSettings BubbleMountainSave { get; } =
        new("BubbleMountainSave", RoomLevelDefinitions.SaveRoomDoorOnRight, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.BubbleMountainSave, RoomEnemyPopulationDefinitions.BubbleMountainSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BubbleMountainSave, null, RoomSetupBehavior.None);


    /// <summary>The Frog Speedway room's state.</summary>
    public static RoomStateSettings FrogSpeedway { get; } =
        new("FrogSpeedway", RoomLevelDefinitions.FrogSpeedway, RoomGraphicsSet.UnheatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.FrogSpeedway, RoomEnemyPopulationDefinitions.FrogSpeedway, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.FrogSpeedway, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.FrogSpeedway, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurpleBright, RoomSetupBehavior.None);


    /// <summary>The Red Pirate Shaft room's state.</summary>
    public static RoomStateSettings RedPirateShaft { get; } =
        new("RedPirateShaft", RoomLevelDefinitions.RedPirateShaft, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.RedPirateShaft, RoomEnemyPopulationDefinitions.RedPirateShaft, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.RedPirateShaft, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.RedPirateShaft, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVertical, RoomSetupBehavior.None);


    /// <summary>The Frog Save room's state.</summary>
    public static RoomStateSettings FrogSave { get; } =
        new("FrogSave", RoomLevelDefinitions.SaveRoomDoorsOnBothSides, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.FrogSave, RoomEnemyPopulationDefinitions.FrogSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.FrogSave, null, RoomSetupBehavior.None);


    /// <summary>The Crocomire Save room's state.</summary>
    public static RoomStateSettings CrocomireSave { get; } =
        new("CrocomireSave", RoomLevelDefinitions.SaveRoomDoorOnLeft, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.CrocomireSave, RoomEnemyPopulationDefinitions.CrocomireSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.CrocomireSave, null, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Elevator Save room's state.</summary>
    public static RoomStateSettings LowerNorfairElevatorSave { get; } =
        new("LowerNorfairElevatorSave", RoomLevelDefinitions.SaveRoomDoorOnRight, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.UpperNorfair, RoomMusicTrack.Plays(MusicTrack.UpperNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairElevatorSave, RoomEnemyPopulationDefinitions.LowerNorfairElevatorSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.LowerNorfairElevatorSave, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairElevatorSave, null, RoomSetupBehavior.None);


    /// <summary>The Acid Statue room's state.</summary>
    public static RoomStateSettings AcidStatue { get; } =
        new("AcidStatue", RoomLevelDefinitions.AcidStatue, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.AcidStatue, RoomEnemyPopulationDefinitions.AcidStatue, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.AcidStatue, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.AcidStatue, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Main Hall room's state.</summary>
    public static RoomStateSettings MainHall { get; } =
        new("MainHall", RoomLevelDefinitions.MainHall, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.MainHall, RoomEnemyPopulationDefinitions.MainHall, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.MainHall, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MainHall, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVerticalRuins, RoomSetupBehavior.None);


    /// <summary>The Golden Torizo room's default state.</summary>
    public static RoomStateSettings GoldenTorizoDefault { get; } =
        new("GoldenTorizoDefault", RoomLevelDefinitions.GoldenTorizo, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.RidleyAndDraygonBattles, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.GoldenTorizo, RoomEnemyPopulationDefinitions.GoldenTorizo, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.GoldenTorizo, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GoldenTorizo, null, RoomSetupBehavior.None);


    /// <summary>The Golden Torizo room's state once the area's Torizo is dead.</summary>
    public static RoomStateSettings GoldenTorizoWhenAreaTorizoDead { get; } =
        new("GoldenTorizoWhenAreaTorizoDead", RoomLevelDefinitions.GoldenTorizo, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.GoldenTorizo, RoomEnemyPopulationDefinitions.GoldenTorizo, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.GoldenTorizo, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GoldenTorizo, null, RoomSetupBehavior.None);


    /// <summary>The Fast Ripper room's state.</summary>
    public static RoomStateSettings FastRipper { get; } =
        new("FastRipper", RoomLevelDefinitions.FastRipper, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.FastRipper, RoomEnemyPopulationDefinitions.FastRipper, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.FastRipper, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVerticalRuins, RoomSetupBehavior.None);


    /// <summary>The Golden Torizo Energy Refill room's state.</summary>
    public static RoomStateSettings GoldenTorizoEnergyRefill { get; } =
        new("GoldenTorizoEnergyRefill", RoomLevelDefinitions.EnergyRefillRoomDoorOnLeft, RoomGraphicsSet.BlueRefill, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.GoldenTorizoEnergyRefill, RoomEnemyPopulationDefinitions.GoldenTorizoEnergyRefill, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.GoldenTorizoEnergyRefill, null, RoomSetupBehavior.None);


    /// <summary>The Ridley room's default state.</summary>
    public static RoomStateSettings RidleyDefault { get; } =
        new("RidleyDefault", RoomLevelDefinitions.Ridley, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.RidleyAndDraygonBattles, RoomMusicTrack.Plays(MusicTrack.StatueHall)), SuperMetroid.Core.Fx.RoomFxDefinitions.Ridley, RoomEnemyPopulationDefinitions.Ridley, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Ridley, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Ridley, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Ridley room's state once the area's boss is dead.</summary>
    public static RoomStateSettings RidleyWhenAreaBossDead { get; } =
        new("RidleyWhenAreaBossDead", RoomLevelDefinitions.Ridley, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.Ridley, RoomEnemyPopulationDefinitions.Ridley, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Ridley, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Ridley, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Farming room's state.</summary>
    public static RoomStateSettings LowerNorfairFarming { get; } =
        new("LowerNorfairFarming", RoomLevelDefinitions.LowerNorfairFarming, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairFarming, RoomEnemyPopulationDefinitions.LowerNorfairFarming, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairFarming, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairRoomStatues, RoomSetupBehavior.None);


    /// <summary>The Fast Pillars Setup room's state.</summary>
    public static RoomStateSettings FastPillarsSetup { get; } =
        new("FastPillarsSetup", RoomLevelDefinitions.FastPillarsSetup, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.FastPillarsSetup, RoomEnemyPopulationDefinitions.FastPillarsSetup, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.FastPillarsSetup, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.FastPillarsSetup, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairVerticalPatternBrick, RoomSetupBehavior.None);


    /// <summary>The Mickey Mouse room's state.</summary>
    public static RoomStateSettings MickeyMouse { get; } =
        new("MickeyMouse", RoomLevelDefinitions.MickeyMouse, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.MickeyMouse, RoomEnemyPopulationDefinitions.MickeyMouse, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.MickeyMouse, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MickeyMouse, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairPurplePatches, RoomSetupBehavior.None);


    /// <summary>The Pillar room's state.</summary>
    public static RoomStateSettings Pillar { get; } =
        new("Pillar", RoomLevelDefinitions.Pillar, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Pillar, RoomEnemyPopulationDefinitions.Pillar, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Pillar, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernVerticalRuins, RoomSetupBehavior.None);


    /// <summary>The Plowerhouse room's state.</summary>
    public static RoomStateSettings Plowerhouse { get; } =
        new("Plowerhouse", RoomLevelDefinitions.Plowerhouse, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Plowerhouse, RoomEnemyPopulationDefinitions.Plowerhouse, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Plowerhouse, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairRoomStatues, RoomSetupBehavior.None);


    /// <summary>The Worst Room In The Game room's state.</summary>
    public static RoomStateSettings WorstRoomInTheGame { get; } =
        new("WorstRoomInTheGame", RoomLevelDefinitions.WorstRoomInTheGame, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.WorstRoomInTheGame, RoomEnemyPopulationDefinitions.WorstRoomInTheGame, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.WorstRoomInTheGame, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.WorstRoomInTheGame, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernHorizontalRuins, RoomSetupBehavior.None);


    /// <summary>The Amphitheatre room's state.</summary>
    public static RoomStateSettings Amphitheatre { get; } =
        new("Amphitheatre", RoomLevelDefinitions.Amphitheatre, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Amphitheatre, RoomEnemyPopulationDefinitions.Amphitheatre, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Amphitheatre, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Spring Ball Maze room's state.</summary>
    public static RoomStateSettings LowerNorfairSpringBallMaze { get; } =
        new("LowerNorfairSpringBallMaze", RoomLevelDefinitions.LowerNorfairSpringBallMaze, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.PlaysAreaTheme), SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairSpringBallMaze, RoomEnemyPopulationDefinitions.LowerNorfairSpringBallMaze, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.LowerNorfairSpringBallMaze, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairSpringBallMaze, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairPurplePatches, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Escape Power Bombs room's state.</summary>
    public static RoomStateSettings LowerNorfairEscapePowerBombs { get; } =
        new("LowerNorfairEscapePowerBombs", RoomLevelDefinitions.LowerNorfairEscapePowerBombs, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairEscapePowerBombs, RoomEnemyPopulationDefinitions.LowerNorfairEscapePowerBombs, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairEscapePowerBombs, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Red Kihunter Shaft room's state.</summary>
    public static RoomStateSettings RedKihunterShaft { get; } =
        new("RedKihunterShaft", RoomLevelDefinitions.RedKihunterShaft, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.RedKihunterShaft, RoomEnemyPopulationDefinitions.RedKihunterShaft, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.RedKihunterShaft, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.RedKihunterShaft, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairSmallPatternBrownPurple, RoomSetupBehavior.None);


    /// <summary>The Wasteland room's state.</summary>
    public static RoomStateSettings Wasteland { get; } =
        new("Wasteland", RoomLevelDefinitions.Wasteland, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Wasteland, RoomEnemyPopulationDefinitions.Wasteland, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Wasteland, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Wasteland, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Metal Pirates room's state.</summary>
    public static RoomStateSettings MetalPirates { get; } =
        new("MetalPirates", RoomLevelDefinitions.MetalPirates, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.MetalPirates, RoomEnemyPopulationDefinitions.MetalPirates, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MetalPirates, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairRoomStatues, RoomSetupBehavior.None);


    /// <summary>The Three Musketeers room's state.</summary>
    public static RoomStateSettings ThreeMusketeers { get; } =
        new("ThreeMusketeers", RoomLevelDefinitions.ThreeMusketeers, RoomGraphicsSet.HeatedNorfair, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.ThreeMusketeers, RoomEnemyPopulationDefinitions.ThreeMusketeers, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.ThreeMusketeers, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.ThreeMusketeers, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairPurplePatches, RoomSetupBehavior.None);


    /// <summary>The Ridley Energy Tank room's state.</summary>
    public static RoomStateSettings RidleyEnergyTank { get; } =
        new("RidleyEnergyTank", RoomLevelDefinitions.RidleyEnergyTank, RoomGraphicsSet.HeatedNorfair, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.RidleyEnergyTank, RoomEnemyPopulationDefinitions.RidleyEnergyTank, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.Fixed, RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.RidleyEnergyTank, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Screw Attack room's state.</summary>
    public static RoomStateSettings ScrewAttack { get; } =
        new("ScrewAttack", RoomLevelDefinitions.ScrewAttack, RoomGraphicsSet.HeatedNorfair, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.ScrewAttack, RoomEnemyPopulationDefinitions.ScrewAttack, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.ScrewAttack, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.NorfairCavernRoomPillars, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Fireflea room's state.</summary>
    public static RoomStateSettings LowerNorfairFireflea { get; } =
        new("LowerNorfairFireflea", RoomLevelDefinitions.LowerNorfairFireflea, RoomGraphicsSet.UnheatedNorfair, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairFireflea, RoomEnemyPopulationDefinitions.LowerNorfairFireflea, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.LowerNorfairFireflea, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairFireflea, null, RoomSetupBehavior.None);


    /// <summary>The Lower Norfair Save room's state.</summary>
    public static RoomStateSettings LowerNorfairSave { get; } =
        new("LowerNorfairSave", RoomLevelDefinitions.SaveRoomDoorOnLeft, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.LowerNorfair, RoomMusicTrack.Plays(MusicTrack.LowerNorfair)), SuperMetroid.Core.Fx.RoomFxDefinitions.LowerNorfairSave, RoomEnemyPopulationDefinitions.LowerNorfairSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.OpenWithTopAlignedBottomRow, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.LowerNorfairSave, null, RoomSetupBehavior.None);
}
