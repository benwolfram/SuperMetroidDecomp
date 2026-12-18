using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Earthquakes;
using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// What a room state does while its room loads (#2287): a behaviour object, run once at each point of the load it acts at.
/// Once the room's effect is loaded and before the room composes its main, it composes its own parts into the room: the
/// scrolling sky's drifting bands, the Ceres haze or the Tourian statues' room (<c>Compose</c>, #2485). While the
/// room's objects are placed, once its own room objects and the door's setup are in and before the door closes behind
/// Samus and the room's enemies load, it may place a room object or hand Samus the area's map
/// (<c>PlaceRoomObjects</c>). Its earthquakes and the projectile one spawns belong to the room's enemies, so they
/// start once the enemies are loaded (<c>StartWithRoomEnemies</c>). <see cref="None"/> does nothing. Only the
/// import oracle relates each to the original game.
/// </summary>
public abstract partial class RoomSetupBehavior
{
    /// <summary>Names the behaviour.</summary>
    /// <param name="name">The behaviour's name, as the room states author it.</param>
    private protected RoomSetupBehavior(string name) => Name = Ensure.NotNull(name);

    /// <summary>The behaviour's name, as the room states author it.</summary>
    public string Name { get; }

    /// <inheritdoc/>
    public override string ToString() => Name;

    /// <summary>
    /// These rooms run no room-specific setup as they load (#1787); Draygon's room draws without the display effects
    /// its unpausing would restore, so it runs none either (#1827).
    /// </summary>
    public static RoomSetupBehavior None { get; } = new NoRoomSetup();

    /// <summary>Clears the rescued animals' exit blocks and starts shaking.</summary>
    public static RoomSetupBehavior OpenRescuedAnimalsPassageAndQuake { get; } = new MainstreetEscapeSetup();

    /// <summary>
    /// Places the fake wall of the old Tourian escape shaft, which destroys itself during the escape; the spawn silently
    /// drops it when every room-object place is taken.
    /// </summary>
    public static RoomSetupBehavior AutoDestroyWallDuringEscape { get; } = new OldTourianEscapeShaftWallSetup();

    /// <summary>
    /// Spawns the room object that turns the animals' rescue wall into shootable blocks (#2495); the spawn drops it, setup
    /// and all, when every room-object place is taken.
    /// </summary>
    public static RoomSetupBehavior TurnWallIntoShotBlocksDuringEscape { get; } = new EscapeAnimalWallSetup();

    /// <summary>Starts the landing site's escape quake and sets up the land scrolling sky with its bands.</summary>
    public static RoomSetupBehavior LandSkyWithLandingSiteQuake { get; } = new LandingSiteEscapeSetup();

    /// <summary>
    /// Spawns the scrolling sky's drifting bands, whichever door the room is entered through. The land and the ocean
    /// skies' setups are this one: which sky the bands drift over is the room's main's (#2485).
    /// </summary>
    public static RoomSetupBehavior SpawnScrollingSkyBands { get; } = new SkyBandsSetup();

    /// <summary>Starts the statue-unlocking animations during room setup.</summary>
    public static RoomSetupBehavior RunStatueUnlockingAnimations { get; } = new StatueUnlockingSetup();

    /// <summary>
    /// Holds an enemy-projectile place in the pre-Phantoon room for its first projectile updates
    /// (<c>PrePhantoonRoomHeldProjectilePlace</c>).
    /// </summary>
    public static RoomSetupBehavior HoldPrePhantoonProjectilePlace { get; } = new PrePhantoonProjectileSetup();

    /// <summary>Spawns Shaktool's room controller, which opens the room's first screen and closes the others.</summary>
    public static RoomSetupBehavior SpawnShaktoolController { get; } = new ShaktoolControllerSetup();

    /// <summary>Marks the room's area map as collected, as a map station would (#1799).</summary>
    public static RoomSetupBehavior SetCollectedMap { get; } = new CollectedMapSetup();

    /// <summary>Sets the timebomb event and starts light horizontal shaking.</summary>
    public static RoomSetupBehavior SetZebesTimebombEventAndLightHorizontalShaking { get; } = new TimebombEscapeSetup();

    /// <summary>Starts light horizontal escape-room shaking, clearing the diagonal quake the previous room's main left.</summary>
    public static RoomSetupBehavior SetLightHorizontalRoomShaking { get; } = new DiagonalClearingEscapeQuakeSetup(
        nameof(SetLightHorizontalRoomShaking), ZebesEscapeDefinitions.LightHorizontal);

    /// <summary>Starts medium horizontal escape-room shaking.</summary>
    public static RoomSetupBehavior SetMediumHorizontalRoomShaking { get; } = new EscapeQuakeSetup(
        nameof(SetMediumHorizontalRoomShaking), ZebesEscapeDefinitions.MediumHorizontal);

    /// <summary>
    /// Starts medium horizontal shaking in the escape room before the old Tourian escape shaft, clearing the diagonal quake
    /// the previous room's main left, and places the room object that starts its acid rising once Samus passes its trigger
    /// point (#1800).
    /// </summary>
    public static RoomSetupBehavior MediumHorizontalShakingWithRisingAcid { get; } = new RisingAcidEscapeSetup();

    /// <summary>
    /// Spawns the Ceres room haze during setup. Ceres Ridley's arena runs this setup too: its walls show the artwork its
    /// room loads for his fight, which the extractor pictures for the arena's states, and nothing the simulation does tells it
    /// from this one (#1791, #2485).
    /// </summary>
    public static RoomSetupBehavior SpawnCeresHaze { get; } = new CeresHazeSetup();

    /// <summary>
    /// The elevator shaft's setup once Ceres Ridley is dead (#2494): it spawns the Ceres haze, and places the room object
    /// that turns the blocks of the shaft's door solid, so Samus cannot walk back out through it during the escape.
    /// </summary>
    public static RoomSetupBehavior SealCeresElevatorDoorAndSpawnHaze { get; } = new CeresElevatorEscapeSetup();

    /// <summary>The setup that does nothing.</summary>
    private sealed partial class NoRoomSetup() : RoomSetupBehavior(nameof(None));

    /// <summary>A scrolling sky's setup, which spawns its bands.</summary>
    private sealed partial class SkyBandsSetup() : RoomSetupBehavior(nameof(SpawnScrollingSkyBands))
    {
    }

    /// <summary>
    /// A Ceres room's setup, which spawns its haze: red once Ceres Ridley is dead, and shown at once in a room loaded on its
    /// first view rather than through a door.
    /// </summary>
    private sealed partial class CeresHazeSetup() : RoomSetupBehavior(nameof(SpawnCeresHaze))
    {
    }

    /// <summary>
    /// The elevator shaft's escape setup: the Ceres haze, and while the room's objects are placed, the seal of the shaft's
    /// door (#2494).
    /// </summary>
    private sealed partial class CeresElevatorEscapeSetup() : RoomSetupBehavior(nameof(SealCeresElevatorDoorAndSpawnHaze))
    {
    }

    /// <summary>
    /// The statue room's setup, which starts the statues' unlocking: it composes their room over the room effect's water,
    /// whose statues' enemies take it and whose sequence the room's load builds once its enemies are in (#2287, #2382).
    /// </summary>
    private sealed partial class StatueUnlockingSetup() : RoomSetupBehavior(nameof(RunStatueUnlockingAnimations))
    {
    }

    /// <summary>An escape room's setup that starts its quake once the room's enemies are loaded.</summary>
    private sealed partial class EscapeQuakeSetup : RoomSetupBehavior
    {
        /// <summary>quake</summary>
        private readonly EarthquakeShake quake;

        /// <summary>Creates an <see cref="EscapeQuakeSetup"/>.</summary>
        /// <param name="name">name</param>
        /// <param name="quake">quake</param>
        public EscapeQuakeSetup(string name, EarthquakeShake quake)
            : base(name)
        {
            this.quake = quake;
        }
    }

    /// <summary>
    /// An escape room's setup that, once the room's enemies are loaded, clears the diagonal quake the previous room's main
    /// left and starts its own quake.
    /// </summary>
    private sealed partial class DiagonalClearingEscapeQuakeSetup : RoomSetupBehavior
    {
        /// <summary>quake</summary>
        private readonly EarthquakeShake quake;

        /// <summary>Creates a <see cref="DiagonalClearingEscapeQuakeSetup"/>.</summary>
        /// <param name="name">name</param>
        /// <param name="quake">quake</param>
        public DiagonalClearingEscapeQuakeSetup(string name, EarthquakeShake quake)
            : base(name)
        {
            this.quake = quake;
        }
    }

    /// <summary>The Landing Site's escape setup: its sky's bands, and its quake once the room's enemies are loaded.</summary>
    private sealed partial class LandingSiteEscapeSetup() : RoomSetupBehavior(nameof(LandSkyWithLandingSiteQuake))
    {
    }

    /// <summary>The first escape room's setup: once the room's enemies are loaded, its light quake, then the timebomb set.</summary>
    private sealed partial class TimebombEscapeSetup() : RoomSetupBehavior(nameof(SetZebesTimebombEventAndLightHorizontalShaking))
    {
    }

    /// <summary>
    /// The escape room before the old Tourian escape shaft: it places the room object that raises its acid, then, once
    /// the room's enemies are loaded, clears the diagonal quake and starts its medium horizontal quake (#1800).
    /// </summary>
    private sealed partial class RisingAcidEscapeSetup() : RoomSetupBehavior(nameof(MediumHorizontalShakingWithRisingAcid))
    {
    }

    /// <summary>Mainstreet's escape setup: it places the rescued animals' passage, then starts the room's strong quake.</summary>
    private sealed partial class MainstreetEscapeSetup() : RoomSetupBehavior(nameof(OpenRescuedAnimalsPassageAndQuake))
    {
    }

    /// <summary>The Climb's escape setup, which places the old Tourian escape shaft's fake wall.</summary>
    private sealed partial class OldTourianEscapeShaftWallSetup() : RoomSetupBehavior(nameof(AutoDestroyWallDuringEscape))
    {
    }

    /// <summary>The rescued animals' room's escape setup, which spawns the room object that turns their wall into shootable blocks.</summary>
    private sealed partial class EscapeAnimalWallSetup() : RoomSetupBehavior(nameof(TurnWallIntoShotBlocksDuringEscape))
    {
    }

    /// <summary>Shaktool's room's setup, which spawns Shaktool's room controller.</summary>
    private sealed partial class ShaktoolControllerSetup() : RoomSetupBehavior(nameof(SpawnShaktoolController))
    {
    }

    /// <summary>Tourian's first room's setup, which hands Samus its area's map as a map station would (#1799).</summary>
    private sealed partial class CollectedMapSetup() : RoomSetupBehavior(nameof(SetCollectedMap))
    {
    }

    /// <summary>The pre-Phantoon room's setup, which holds its projectile place in the pool the enemies' load has just cleared.</summary>
    private sealed partial class PrePhantoonProjectileSetup() : RoomSetupBehavior(nameof(HoldPrePhantoonProjectilePlace))
    {
    }
}
