using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Fx;

/// <summary>
/// Game-owned room effect the room's effect selection shows for the door Samus entered by.
/// </summary>
/// <remarks>
/// The room's liquid has a level, a target level it moves toward, a speed and a wait before it moves. The room effect's
/// load gives them, and a room with no effect has neither level nor target. Room objects and enemies then move the liquid
/// with its own operations (<c>SetLiquidLevel</c>, <c>SetLiquidSpeed</c>, <c>MoveLiquidAfter</c>,
/// <c>MoveLiquidTo</c>, <c>EndLiquidWaitNextUpdate</c>, <c>HaltLiquid</c>), whatever the effect
/// shows on its overlay; the liquid's motion acts on them on its next pass.
/// The overlay effects are lava, acid, water, spores, Landing Site rain, and Climb fog.
/// </remarks>
public sealed partial class RoomFxOverlayState : IGameplayShadingSource
{
    /// <summary>Whether a room of effect <paramref name="type"/> shows the effect's liquid or atmosphere on the effect overlay.</summary>
    public static bool ShowsOnOverlay(RoomFxType type) => RoomFxTypes.Of(type).Overlay != RoomFxOverlayMotion.None;
}
