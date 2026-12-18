using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>The terrain change of each of Mother Brain's room mutations.</summary>
internal static partial class MotherBrainRoomMutationDefinitions
{
    /// <summary>
    /// The change each mutation makes: its layout, drawn on the mutation's first update; it is gone on the next.
    /// </summary>
    internal static readonly IdentityTable<MotherBrainRoomMutation, TerrainChange> Changes = new(new Dictionary<MotherBrainRoomMutation, TerrainChange>
        {
            [MotherBrainRoomMutation.FillWall] = Drawn(MotherBrainFakeDeathDraw.FillWall),
            [MotherBrainRoomMutation.EscapeDoor] = Drawn(MotherBrainFakeDeathDraw.EscapeDoor),
            [MotherBrainRoomMutation.ClearCeilingBlock] = Drawn(MotherBrainFakeDeathDraw.ClearCeilingBlock),
            [MotherBrainRoomMutation.ClearCeilingTube] = Drawn(MotherBrainFakeDeathDraw.ClearCeilingTube),
            [MotherBrainRoomMutation.ClearBottomMiddleSideTube] = Drawn(MotherBrainFakeDeathDraw.ClearBottomMiddleSideTube),
            [MotherBrainRoomMutation.ClearBottomMiddleTubes] = Drawn(MotherBrainFakeDeathDraw.ClearBottomMiddleTubes),
            [MotherBrainRoomMutation.ClearBottomLeftTube] = Drawn(MotherBrainFakeDeathDraw.ClearBottomLeftTube),
            [MotherBrainRoomMutation.ClearBottomRightTube] = Drawn(MotherBrainFakeDeathDraw.ClearBottomRightTube),
        });

    /// <summary>The change that draws <paramref name="layout"/> once.</summary>
    private static TerrainChange Drawn(MotherBrainFakeDeathDraw layout) => TerrainChange.DrawnOnce(MotherBrainFakeDeathDraws.Family.Of(layout));
}
