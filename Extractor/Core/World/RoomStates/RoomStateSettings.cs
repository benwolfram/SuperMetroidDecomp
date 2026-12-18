using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// The settings one state of a room loads with: its level, graphics set, music, effects, enemies, scrolling, X-ray
/// overlay, room behaviours, room objects and background, as loading the state copies them.
/// </summary>
public sealed partial record RoomStateSettings(
    string Name,
    RoomLevelId Level,
    RoomGraphicsSet GraphicsSet,
    RoomMusic Music,
    SuperMetroid.Core.Fx.RoomFxSelection? Fx,
    Enemies.RoomEnemyPopulationDefinition EnemyPopulation,
    SuperMetroid.Core.Rooms.Scrolling.BackgroundScrollModes BackgroundScrollModes,
    SuperMetroid.Core.Rooms.Scrolling.RoomScrollDefinition Scroll,
    SuperMetroid.Core.Rooms.Xray.XrayRoomOverlayDefinition? XrayOverlay,
    RoomMainBehavior MainBehavior,
    SuperMetroid.Core.Rooms.RoomObjects.RoomObjectPopulation ObjectPopulation,
    SuperMetroid.Core.Rooms.Backgrounds.LibraryBackground? Background,
    RoomSetupBehavior SetupBehavior)
{
    /// <summary>The state's name.</summary>
    public string Name { get; init; } = Ensure.NotNull(Name);

    /// <summary>The level the state loads: its initial blocks, block types and background blocks, shared with the room's other states that load the same one.</summary>
    public RoomLevelId Level { get; init; } = Level;

    /// <summary>The graphics set the state draws its rooms with.</summary>
    public RoomGraphicsSet GraphicsSet { get; init; } = GraphicsSet;

    /// <summary>The room's song, and the set of music it plays from.</summary>
    public RoomMusic Music { get; init; } = Music;

    /// <summary>
    /// The turning floor the state shows (#1649, #2287), authored on the state for the extractor that installs floors and the
    /// room load that binds one alike: the elevator shaft's states show the shaft's floor, whose screen is that floor alone
    /// (#1647); the Ceres Ridley fight's state shows the floor his getaway flies over; every other state shows none.
    /// </summary>
    public RoomTurningFloor TurningFloor { get; init; } = RoomTurningFloor.None;
}
