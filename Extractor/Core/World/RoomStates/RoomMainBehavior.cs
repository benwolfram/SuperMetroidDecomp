using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// What a room state runs on every gameplay update with the room's own update, after gameplay drawing and the HUD and
/// before the room shakes (#2287). Each is a behaviour object: a room's load composes the main its state names into the
/// room, with the state that main keeps, and the room runs it once an update; <see cref="None"/> composes nothing. Only
/// the extractor oracle relates each to the original game.
/// </summary>
public abstract partial class RoomMainBehavior
{
    /// <summary>Names the behaviour.</summary>
    /// <param name="name">The behaviour's name, as the room states author it.</param>
    private protected RoomMainBehavior(string name) => Name = Ensure.NotNull(name);

    /// <summary>The behaviour's name, as the room states author it.</summary>
    public string Name { get; }

    /// <inheritdoc/>
    public override string ToString() => Name;

    /// <summary>
    /// These rooms run no room-specific behaviour each update (#1787, #2287).
    /// </summary>
    public static RoomMainBehavior None { get; } = new NoRoomMain();

    /// <summary>Updates the land scrolling sky.</summary>
    public static RoomMainBehavior ScrollingSkyLand { get; } =
        new ScrollingSkyRoomMain(nameof(ScrollingSkyLand), ScrollingSky.Land, null);

    /// <summary>Updates the ocean scrolling sky.</summary>
    public static RoomMainBehavior ScrollingSkyOcean { get; } =
        new ScrollingSkyRoomMain(nameof(ScrollingSkyOcean), ScrollingSky.Ocean, null);

    /// <summary>Updates the land sky and sets off the escape's random explosions.</summary>
    public static RoomMainBehavior ScrollingSkyLandWithEscapeExplosions { get; } =
        new ScrollingSkyRoomMain(nameof(ScrollingSkyLandWithEscapeExplosions), ScrollingSky.Land,
            EscapeExplosionSite.Outdoors);

    /// <summary>Applies escape shaking and random explosions.</summary>
    public static RoomMainBehavior ShakeScreenWithRandomExplosions { get; } =
        new EscapeRoomMain(nameof(ShakeScreenWithRandomExplosions), EscapeExplosionSite.Outdoors, null);

    /// <summary>Advances the Maridia elevatube room behavior.</summary>
    public static RoomMainBehavior MaridiaElevatube { get; } = new MaridiaElevatubeRoomMain();

    /// <summary>Advances the Ceres shaft elevator behavior.</summary>
    public static RoomMainBehavior CeresElevatorShaft { get; } = new CeresElevatorShaftRoomMain();

    /// <summary>Spawns falling debris in the Ceres pre-elevator hall.</summary>
    public static RoomMainBehavior SpawnCeresPreElevatorHallFallingDebris { get; } = new CeresFallingDebrisRoomMain();

    /// <summary>Advances Ridley's Ceres getaway cutscene.</summary>
    public static RoomMainBehavior CeresRidleyGetaway { get; } = new CeresRidleyGetawayRoomMain();

    /// <summary>Alternates light horizontal and medium diagonal shaking.</summary>
    public static RoomMainBehavior ShakeScreenLightHorizontalAndMediumDiagonal { get; } =
        new EscapeRoomMain(nameof(ShakeScreenLightHorizontalAndMediumDiagonal), EscapeExplosionSite.Indoors,
            ZebesEscapeDefinitions.LightShakingTurnsMediumDiagonal);

    /// <summary>Sets off the escape's random indoor explosions at their cadence.</summary>
    public static RoomMainBehavior RandomEscapeExplosions { get; } =
        new EscapeRoomMain(nameof(RandomEscapeExplosions), EscapeExplosionSite.Indoors, null);

    /// <summary>Alternates medium horizontal and strong diagonal shaking.</summary>
    public static RoomMainBehavior ShakeScreenMediumHorizontalAndStrongDiagonal { get; } =
        new EscapeRoomMain(nameof(ShakeScreenMediumHorizontalAndStrongDiagonal), EscapeExplosionSite.Indoors,
            ZebesEscapeDefinitions.MediumShakingTurnsStrongDiagonal);

    /// <summary>Applies the Crocomire room's encounter-dependent shaking.</summary>
    public static RoomMainBehavior CrocomireRoomShaking { get; } = new CrocomireRoomShakingRoomMain();

    /// <summary>Moves the Dachora room's camera toward its shaft while the shaft stands open (#2293).</summary>
    public static RoomMainBehavior DachoraShaftCamera { get; } = new DachoraShaftCameraRoomMain();

    /// <summary>The main that runs nothing: the room composes no main.</summary>
    private sealed partial class NoRoomMain() : RoomMainBehavior(nameof(None))
    {
    }

    /// <summary>
    /// A main that scrolls a sky behind the room, and for the escape's Landing Site also sets off its outdoor explosions.
    /// The sky's bands drift only where the room's effect or its setup spawns them.
    /// </summary>
    private sealed partial class ScrollingSkyRoomMain
        : RoomMainBehavior
    {
        /// <summary>sky</summary>
        private readonly ScrollingSky sky;

        /// <summary>explosions</summary>
        private readonly EscapeExplosionSite? explosions;

        /// <summary>Creates a <see cref="ScrollingSkyRoomMain"/>.</summary>
        /// <param name="name">name</param>
        /// <param name="sky">sky</param>
        /// <param name="explosions">explosions</param>
        public ScrollingSkyRoomMain(string name, ScrollingSky sky, EscapeExplosionSite? explosions)
            : base(name)
        {
            this.sky = sky;
            this.explosions = explosions;
        }
    }

    /// <summary>An escape room's main: its explosions, and for two rooms its shaking turning diagonal now and then.</summary>
    private sealed partial class EscapeRoomMain
        : RoomMainBehavior
    {
        /// <summary>site</summary>
        private readonly EscapeExplosionSite site;

        /// <summary>diagonal</summary>
        private readonly EscapeDiagonalShaking? diagonal;

        /// <summary>Creates an <see cref="EscapeRoomMain"/>.</summary>
        /// <param name="name">name</param>
        /// <param name="site">site</param>
        /// <param name="diagonal">diagonal</param>
        public EscapeRoomMain(string name, EscapeExplosionSite site, EscapeDiagonalShaking? diagonal)
            : base(name)
        {
            this.site = site;
            this.diagonal = diagonal;
        }
    }

    /// <summary>The Maridia elevatube's ride, which the tube's doors start.</summary>
    private sealed partial class MaridiaElevatubeRoomMain() : RoomMainBehavior(nameof(MaridiaElevatube))
    {
    }

    /// <summary>
    /// The Ceres elevator shaft's turn and its elevator, composed only when the room is entered through the elevator
    /// door, whose room event starts the turn (#2485); entered otherwise the shaft never turns.
    /// </summary>
    private sealed partial class CeresElevatorShaftRoomMain() : RoomMainBehavior(nameof(CeresElevatorShaft))
    {
    }

    /// <summary>The Ceres pre-elevator hall's falling debris, counting down from what the previous room's main left.</summary>
    private sealed partial class CeresFallingDebrisRoomMain() : RoomMainBehavior(nameof(SpawnCeresPreElevatorHallFallingDebris))
    {
    }

    /// <summary>
    /// Ceres Ridley's getaway, which his encounter runs over the arena's turning floor, composed only in the state that
    /// shows the floor; the arena after his escape shows none, and there he never flies the getaway.
    /// </summary>
    private sealed partial class CeresRidleyGetawayRoomMain() : RoomMainBehavior(nameof(CeresRidleyGetaway))
    {
    }

    /// <summary>
    /// The Crocomire room's rumble while his death uncovers the hidden wall, composed with the room's Crocomire once the
    /// room's enemies have set him up (#2486): both of the room's states place him, his corpse in the room after his defeat.
    /// </summary>
    private sealed partial class CrocomireRoomShakingRoomMain() : RoomMainBehavior(nameof(CrocomireRoomShaking)), IRoomMainOverRoomEnemies
    {
    }

    /// <summary>The Dachora room's camera, moved toward its shaft while the shaft stands open.</summary>
    private sealed partial class DachoraShaftCameraRoomMain() : RoomMainBehavior(nameof(DachoraShaftCamera))
    {
    }
}
