using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>The initialization settings of each Tourian room state, named for their rooms.</summary>
public static partial class TourianRoomStateDefinitions
{
    /// <summary>The Tourian First room's state.</summary>
    public static RoomStateSettings TourianFirst { get; } =
        new("TourianFirst", RoomLevelDefinitions.TourianFirst, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.TourianFirst, RoomEnemyPopulationDefinitions.TourianFirst, new BackgroundScrollModes(BackgroundAxisScroll.Fixed, BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianFirst, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianFirst, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoom, RoomSetupBehavior.SetCollectedMap);


    /// <summary>The Metroids 1 room's default state.</summary>
    public static RoomStateSettings Metroids1Default { get; } =
        new("Metroids1Default", RoomLevelDefinitions.Metroids1, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids1, RoomEnemyPopulationDefinitions.Metroids1Default, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids1, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids1, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoomLetterbox, RoomSetupBehavior.None);


    /// <summary>The Metroids 1 room's state once the first Metroid hall is cleared.</summary>
    public static RoomStateSettings Metroids1WhenFirstMetroidHallCleared { get; } =
        new("Metroids1WhenFirstMetroidHallCleared", RoomLevelDefinitions.Metroids1, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids1, RoomEnemyPopulationDefinitions.Metroids1WhenFirstMetroidHallCleared, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids1, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids1, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoomLetterbox, RoomSetupBehavior.None);


    /// <summary>The Metroids 2 room's default state.</summary>
    public static RoomStateSettings Metroids2Default { get; } =
        new("Metroids2Default", RoomLevelDefinitions.Metroids2, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids2, RoomEnemyPopulationDefinitions.Metroids2Default, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids2, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids2, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoom, RoomSetupBehavior.None);


    /// <summary>The Metroids 2 room's state once the first Metroid shaft is cleared.</summary>
    public static RoomStateSettings Metroids2WhenFirstMetroidShaftCleared { get; } =
        new("Metroids2WhenFirstMetroidShaftCleared", RoomLevelDefinitions.Metroids2, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids2, RoomEnemyPopulationDefinitions.Metroids2WhenFirstMetroidShaftCleared, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids2, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids2, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoom, RoomSetupBehavior.None);


    /// <summary>The Metroids 3 room's default state.</summary>
    public static RoomStateSettings Metroids3Default { get; } =
        new("Metroids3Default", RoomLevelDefinitions.Metroids3, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids3, RoomEnemyPopulationDefinitions.Metroids3Default, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids3, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids3, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoomLetterbox, RoomSetupBehavior.None);


    /// <summary>The Metroids 3 room's state once the second Metroid hall is cleared.</summary>
    public static RoomStateSettings Metroids3WhenSecondMetroidHallCleared { get; } =
        new("Metroids3WhenSecondMetroidHallCleared", RoomLevelDefinitions.Metroids3, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids3, RoomEnemyPopulationDefinitions.Metroids3WhenSecondMetroidHallCleared, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids3, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids3, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoomLetterbox, RoomSetupBehavior.None);


    /// <summary>The Metroids 4 room's default state.</summary>
    public static RoomStateSettings Metroids4Default { get; } =
        new("Metroids4Default", RoomLevelDefinitions.Metroids4, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids4, RoomEnemyPopulationDefinitions.Metroids4Default, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids4, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids4, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoom, RoomSetupBehavior.None);


    /// <summary>The Metroids 4 room's state once the second Metroid shaft is cleared.</summary>
    public static RoomStateSettings Metroids4WhenSecondMetroidShaftCleared { get; } =
        new("Metroids4WhenSecondMetroidShaftCleared", RoomLevelDefinitions.Metroids4, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.Metroids4, RoomEnemyPopulationDefinitions.Metroids4WhenSecondMetroidShaftCleared, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Metroids4, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Metroids4, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianMechanicalRoom, RoomSetupBehavior.None);


    /// <summary>The Blue Hopper room's default state.</summary>
    public static RoomStateSettings BlueHopperDefault { get; } =
        new("BlueHopperDefault", RoomLevelDefinitions.BlueHopper, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.BabyMetroidEncounter, RoomMusicTrack.Plays(MusicTrack.BabyMetroidTheme)), SuperMetroid.Core.Fx.RoomFxDefinitions.BlueHopper, RoomEnemyPopulationDefinitions.BlueHopper, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.BlueHopper, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BlueHopper, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Blue Hopper room's state once the Baby Metroid encounter's music is skipped.</summary>
    public static RoomStateSettings BlueHopperWhenBabyMetroidEncounterMusicSkipped { get; } =
        new("BlueHopperWhenShitroidEncounterMusicSkipped", RoomLevelDefinitions.BlueHopper, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.BlueHopper, RoomEnemyPopulationDefinitions.BlueHopper, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.BlueHopper, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BlueHopper, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Dust Torizo room's default state.</summary>
    public static RoomStateSettings DustTorizoDefault { get; } =
        new("DustTorizoDefault", RoomLevelDefinitions.DustTorizo, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.BabyMetroidEncounter, RoomMusicTrack.Plays(MusicTrack.BabyMetroidTheme)), SuperMetroid.Core.Fx.RoomFxDefinitions.DustTorizo, RoomEnemyPopulationDefinitions.DustTorizo, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.DustTorizo, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.DustTorizo, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Dust Torizo room's state once the Baby Metroid encounter's music is skipped.</summary>
    public static RoomStateSettings DustTorizoWhenBabyMetroidEncounterMusicSkipped { get; } =
        new("DustTorizoWhenShitroidEncounterMusicSkipped", RoomLevelDefinitions.DustTorizo, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.DustTorizo, RoomEnemyPopulationDefinitions.DustTorizo, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.DustTorizo, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.DustTorizo, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Big Boy room's default state.</summary>
    public static RoomStateSettings BigBoyDefault { get; } =
        new("BigBoyDefault", RoomLevelDefinitions.BigBoy, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.BigBoy, RoomEnemyPopulationDefinitions.BigBoy, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.BigBoy, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BigBoy, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Big Boy room's state once the Baby Metroid encounter's music is skipped.</summary>
    public static RoomStateSettings BigBoyWhenBabyMetroidEncounterMusicSkipped { get; } =
        new("BigBoyWhenShitroidEncounterMusicSkipped", RoomLevelDefinitions.BigBoy, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.BigBoy, RoomEnemyPopulationDefinitions.BigBoy, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.BigBoy, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.BigBoy, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Seaweed room's state.</summary>
    public static RoomStateSettings Seaweed { get; } =
        new("Seaweed", RoomLevelDefinitions.Seaweed, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.Seaweed, RoomEnemyPopulationDefinitions.Seaweed, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.Seaweed, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.Seaweed, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Tourian Recharge room's state.</summary>
    public static RoomStateSettings TourianRecharge { get; } =
        new("TourianRecharge", RoomLevelDefinitions.TourianRecharge, RoomGraphicsSet.YellowRefill, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.TourianRecharge, RoomEnemyPopulationDefinitions.TourianRecharge, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianRecharge, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianRecharge, null, RoomSetupBehavior.None);


    /// <summary>The Mother Brain room's default state.</summary>
    public static RoomStateSettings MotherBrainDefault { get; } =
        new("MotherBrainDefault", RoomLevelDefinitions.MotherBrain, RoomGraphicsSet.MotherBrain, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.MotherBrain, RoomEnemyPopulationDefinitions.MotherBrainBeforeDefeat, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.MotherBrain, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MotherBrain, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoomDark, RoomSetupBehavior.None);


    /// <summary>The Mother Brain room's state once Mother Brain's glass is destroyed.</summary>
    public static RoomStateSettings MotherBrainWhenMotherBrainGlassDestroyed { get; } =
        new("MotherBrainWhenMotherBrainGlassDestroyed", RoomLevelDefinitions.MotherBrain, RoomGraphicsSet.MotherBrain, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.MotherBrain, RoomEnemyPopulationDefinitions.MotherBrainBeforeDefeat, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.MotherBrain, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MotherBrain, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoomDark, RoomSetupBehavior.None);


    /// <summary>The Mother Brain room's state once the area's boss, Mother Brain, is dead.</summary>
    public static RoomStateSettings MotherBrainWhenAreaBossDead { get; } =
        new("MotherBrainWhenAreaBossDead", RoomLevelDefinitions.MotherBrain, RoomGraphicsSet.MotherBrain, new RoomMusic(null, RoomMusicTrack.Plays(MusicTrack.Elevator)), SuperMetroid.Core.Fx.RoomFxDefinitions.MotherBrainWhenAreaBossDead, RoomEnemyPopulationDefinitions.MotherBrainWhenAreaBossDead, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.MotherBrain, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MotherBrain, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoomDark, RoomSetupBehavior.None);


    /// <summary>The Tourian Eye Door room's state.</summary>
    public static RoomStateSettings TourianEyeDoor { get; } =
        new("TourianEyeDoor", RoomLevelDefinitions.TourianEyeDoor, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.TourianEyeDoor, RoomEnemyPopulationDefinitions.TourianEyeDoor, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianEyeDoor, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianEyeDoor, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianVerticalStructures, RoomSetupBehavior.None);


    /// <summary>The Rinka Shaft room's state.</summary>
    public static RoomStateSettings RinkaShaft { get; } =
        new("RinkaShaft", RoomLevelDefinitions.RinkaShaft, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.RinkaShaft, RoomEnemyPopulationDefinitions.RinkaShaft, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.RinkaShaft, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.RinkaShaft, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoomVerticalSeparation, RoomSetupBehavior.None);


    /// <summary>The Mother Brain Save room's state.</summary>
    public static RoomStateSettings MotherBrainSave { get; } =
        new("MotherBrainSave", RoomLevelDefinitions.SaveRoomDoorOnRight, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.MotherBrainSave, RoomEnemyPopulationDefinitions.MotherBrainSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.MotherBrainSave, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.MotherBrainSave, null, RoomSetupBehavior.None);


    /// <summary>The Tourian Escape 1 room's state.</summary>
    public static RoomStateSettings TourianEscape1 { get; } =
        new("TourianEscape1", RoomLevelDefinitions.TourianEscape1, RoomGraphicsSet.Tourian, new RoomMusic(MusicDataSet.RidleyAndDraygonBattles, RoomMusicTrack.Plays(MusicTrack.Escape)), SuperMetroid.Core.Fx.RoomFxDefinitions.TourianEscape1, RoomEnemyPopulationDefinitions.TourianEscape1, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianEscape1, null, RoomMainBehavior.RandomEscapeExplosions, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianEscape1, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoomLetterbox, RoomSetupBehavior.SetZebesTimebombEventAndLightHorizontalShaking);


    /// <summary>The Tourian Escape 2 room's state.</summary>
    public static RoomStateSettings TourianEscape2 { get; } =
        new("TourianEscape2", RoomLevelDefinitions.TourianEscape2, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.TourianEscape2, RoomEnemyPopulationDefinitions.TourianEscape2, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianEscape2, null, RoomMainBehavior.ShakeScreenLightHorizontalAndMediumDiagonal, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianEscape2, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoomVerticalSeparation, RoomSetupBehavior.SetLightHorizontalRoomShaking);


    /// <summary>The Tourian Escape 3 room's state.</summary>
    public static RoomStateSettings TourianEscape3 { get; } =
        new("TourianEscape3", RoomLevelDefinitions.TourianEscape3, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.TourianEscape3, RoomEnemyPopulationDefinitions.TourianEscape3, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianEscape3, null, RoomMainBehavior.RandomEscapeExplosions, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianEscape3, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoom, RoomSetupBehavior.SetMediumHorizontalRoomShaking);


    /// <summary>The Tourian Escape 4 room's state.</summary>
    public static RoomStateSettings TourianEscape4 { get; } =
        new("TourianEscape4", RoomLevelDefinitions.TourianEscape4, RoomGraphicsSet.Tourian, RoomMusic.Inherited, SuperMetroid.Core.Fx.RoomFxDefinitions.TourianEscape4, RoomEnemyPopulationDefinitions.TourianEscape4, new BackgroundScrollModes(BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), BackgroundAxisScroll.ParallaxAt(ParallaxRate.Of(3, 4)), RoomBackgroundSource.Placed), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.TourianEscape4, null, RoomMainBehavior.ShakeScreenMediumHorizontalAndStrongDiagonal, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.TourianEscape4, SuperMetroid.Core.Rooms.Backgrounds.LibraryBackgroundDefinitions.TourianPipeRoom, RoomSetupBehavior.MediumHorizontalShakingWithRisingAcid);


    /// <summary>The Upper Tourian Save room's state.</summary>
    public static RoomStateSettings UpperTourianSave { get; } =
        new("UpperTourianSave", RoomLevelDefinitions.SaveRoomDoorOnLeft, RoomGraphicsSet.SaveStation, new RoomMusic(MusicDataSet.Tourian, RoomMusicTrack.Plays(MusicTrack.Tourian)), SuperMetroid.Core.Fx.RoomFxDefinitions.UpperTourianSave, RoomEnemyPopulationDefinitions.UpperTourianSave, new BackgroundScrollModes(BackgroundAxisScroll.FollowsForeground, BackgroundAxisScroll.FollowsForeground, RoomBackgroundSource.Level), SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinitions.UpperTourianSave, null, RoomMainBehavior.None, SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulationDefinitions.UpperTourianSave, null, RoomSetupBehavior.None);
}
