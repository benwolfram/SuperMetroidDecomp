using Engine.World;
using static Engine.World.PlacedKind;

namespace Game.Rooms;

/// <summary>The kinds of thing of this game's own that its rooms place by name: its ways out, its rooms' looks, and the sequences that belong to one room.</summary>
public static class RoomKinds
{
    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<PlacedKind> All { get; } =
    [
        Of<Effects.BoilingLiquid>(),
        Of<Effects.DrippingWater>(),
        Of<Effects.FallingSpores>(),
        Of<Effects.FirefleaDarkness>(),
        Of<Effects.HeatGlow>(),
        Of<Effects.HeatShimmer>(),
        Of<Effects.ParticleRain>(),
        Of<Effects.RealFog>(),
        Of<Effects.RealWater>(),
        Of<Rooms.EscapeRoom>(),
        Of<Rooms.LavaBubbling>(),
        Of<Rooms.OpenedDoorway>(),
        Of<Rooms.RisingLiquidQuake>(),
        Of<Rooms.RoomWatch>(),
        Of<Rooms.TypedWarning>(),
        Of<Rooms.WidenedDoorway>(),
        Of<Rooms.Brinstar.DachoraShaftCamera>(),
        Of<Rooms.Brinstar.KraidRoomColours>(),
        Of<Rooms.Brinstar.SamusEaters>(),
        Of<Rooms.Ceres.CeresArrival>(),
        Of<Rooms.Ceres.CeresDebris>(),
        Of<Rooms.Ceres.CeresDoorColours>(),
        Of<Rooms.Ceres.CeresGetaway>(),
        Of<Rooms.Ceres.CeresShaft>(),
        Of<Rooms.Ceres.CeresShaking>(),
        Of<Rooms.EscapeShaftWall>(),
        Of<Rooms.Crateria.GunshipLanding>(),
        Of<Rooms.Crateria.TourianStatueHall>(),
        Of<Rooms.Crateria.ZebesDeparture>(),
        Of<Door>() with { Exit = Door.Authored },
        Of<Rooms.ShaktoolPath>(),
        Of<Rooms.Maridia.TubeRide>(),
        Of<Rooms.Norfair.CrocomireRoomShaking>(),
        Of<Rooms.Norfair.SpeedBoosterLavaquake>(),
        Of<Rooms.ObjectiveBarriers>(),
    ];

    /// <summary>The scenes whose root is an item (<see cref="Engine.World.Objects.Item"/>).</summary>
    public static IReadOnlySet<string> ItemScenes { get; } = new HashSet<string>(StringComparer.Ordinal) { "res://game/objects/item/item.tscn" };

    /// <summary>The scenes whose root is a barrier (<see cref="Engine.World.Objects.Barrier"/>).</summary>
    public static IReadOnlySet<string> BarrierScenes { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "res://game/objects/ceres_door/ceres_door.tscn",
        "res://game/objects/door_cap/door_cap.tscn",
        "res://game/objects/gate/gate.tscn",
        "res://game/objects/gate/gate_switch.tscn",
        "res://game/objects/item_shell/item_shell.tscn",
    };
}
