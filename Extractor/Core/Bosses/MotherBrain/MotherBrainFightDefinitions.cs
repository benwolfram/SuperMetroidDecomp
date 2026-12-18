using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core.Earthquakes;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// Where Mother Brain's fight plays and what it starts from (#2216): her health at each stage, where her body stands and
/// rises, the limits of her walks, the wall sealed behind Samus, her body's push and the touch that hurts, where her mouth,
/// laser, bomb and breath leave her head, her drool, and the stages of her drain by the Baby.
/// </summary>
internal static partial class MotherBrainFightDefinitions
{
    /// <summary>The health of her brain in the glass, her first phase.</summary>
    internal const int FirstPhaseHealth = 3000;

    /// <summary>The health her brain takes as her second phase sets up, before she rises.</summary>
    internal const int SecondPhaseHealth = 18000;

    /// <summary>The health her brain takes once the Baby has drained her to grey, for her third phase.</summary>
    internal const int ThirdPhaseHealth = 36000;

    /// <summary>The health at or above which her second phase chooses its moves at full strength.</summary>
    internal const int FullStrengthHealth = 4500;

    /// <summary>Where the dust puffs show as the first phase's end seals the wall behind Samus, in the order they burst.</summary>
    internal static IReadOnlyList<Position16<RoomPixels>> SealedWallDust { get; } = [new(248, 72), new(248, 152)];

    /// <summary>The wall blocks the first phase's end fills behind Samus, in the order they fill.</summary>
    internal static IReadOnlyList<RoomObjectSpawnRequest<MotherBrainRoomMutation>> SealedWall { get; } =
    [
        new(new(15, 4), MotherBrainRoomMutation.FillWall),
        new(new(15, 9), MotherBrainRoomMutation.FillWall),
    ];

    /// <summary>The height her falling drool splashes at, on the floor.</summary>
    internal const int DroolFloorY = 215;

    /// <summary>How far above the floor her drool's splash shows.</summary>
    internal const int DroolSplashRise = 4;

    /// <summary>How far her released drool drops before its first falling frame.</summary>
    internal const int DroolReleaseDrop = 12;

    /// <summary>The updates each step of her turn to grey lasts.</summary>
    internal const int GreyStepUpdates = 17;
}
