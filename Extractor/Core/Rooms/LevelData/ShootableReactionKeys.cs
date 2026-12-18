namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>
/// The written key of each <see cref="ShootableReaction"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ShootableReactionKeys
{
    /// <summary>Each ShootableReaction member's written key.</summary>
    internal static WrittenKeys<ShootableReaction> Written { get; } = new(new Dictionary<ShootableReaction, string>
    {
        [ShootableReaction.RespawningBreak1x1] = "RespawningBreak1x1",
        [ShootableReaction.RespawningBreak2x1] = "RespawningBreak2x1",
        [ShootableReaction.RespawningBreak1x2] = "RespawningBreak1x2",
        [ShootableReaction.RespawningBreak2x2] = "RespawningBreak2x2",
        [ShootableReaction.PermanentBreak1x1] = "PermanentBreak1x1",
        [ShootableReaction.PermanentBreak2x1] = "PermanentBreak2x1",
        [ShootableReaction.PermanentBreak1x2] = "PermanentBreak1x2",
        [ShootableReaction.PermanentBreak2x2] = "PermanentBreak2x2",
        [ShootableReaction.RespawningPowerBombBlock] = "RespawningPowerBombBlock",
        [ShootableReaction.PermanentPowerBombBlock] = "PermanentPowerBombBlock",
        [ShootableReaction.RespawningSuperMissileBlock] = "RespawningSuperMissileBlock",
        [ShootableReaction.PermanentSuperMissileBlock] = "PermanentSuperMissileBlock",
        [ShootableReaction.Nothing] = "Nothing",
        [ShootableReaction.CollisionProbe] = "CollisionProbe",
        [ShootableReaction.IgnoresShots] = "IgnoresShots",
        [ShootableReaction.BlueDoorCapLeft] = "BlueDoorCapLeft",
        [ShootableReaction.BlueDoorCapRight] = "BlueDoorCapRight",
        [ShootableReaction.BlueDoorCapUp] = "BlueDoorCapUp",
        [ShootableReaction.BlueDoorCapDown] = "BlueDoorCapDown",
        [ShootableReaction.ResidentObjectTrigger] = "ResidentObjectTrigger",
        [ShootableReaction.CollectibleTrigger] = "CollectibleTrigger",
        [ShootableReaction.GateTriggerBlueLeft] = "GateTriggerBlueLeft",
        [ShootableReaction.GateTriggerBlueRight] = "GateTriggerBlueRight",
        [ShootableReaction.GateTriggerRedLeft] = "GateTriggerRedLeft",
        [ShootableReaction.GateTriggerRedRight] = "GateTriggerRedRight",
        [ShootableReaction.GateTriggerGreenLeft] = "GateTriggerGreenLeft",
        [ShootableReaction.GateTriggerGreenRight] = "GateTriggerGreenRight",
        [ShootableReaction.GateTriggerYellowLeft] = "GateTriggerYellowLeft",
        [ShootableReaction.GateTriggerYellowRight] = "GateTriggerYellowRight",
        [ShootableReaction.AnimalEscape] = "AnimalEscape",
        [ShootableReaction.NothingWhenSolid] = "NothingWhenSolid",
    });

    /// <summary>The ShootableReaction members in the order the assets and a kind's reaction list name them (#2567), written out beside the keys so reordering the members never reorders them.</summary>
    internal static IReadOnlyList<ShootableReaction> ListedOrder { get; } =
    [
        ShootableReaction.RespawningBreak1x1,
        ShootableReaction.RespawningBreak2x1,
        ShootableReaction.RespawningBreak1x2,
        ShootableReaction.RespawningBreak2x2,
        ShootableReaction.PermanentBreak1x1,
        ShootableReaction.PermanentBreak2x1,
        ShootableReaction.PermanentBreak1x2,
        ShootableReaction.PermanentBreak2x2,
        ShootableReaction.RespawningPowerBombBlock,
        ShootableReaction.PermanentPowerBombBlock,
        ShootableReaction.RespawningSuperMissileBlock,
        ShootableReaction.PermanentSuperMissileBlock,
        ShootableReaction.Nothing,
        ShootableReaction.CollisionProbe,
        ShootableReaction.IgnoresShots,
        ShootableReaction.BlueDoorCapLeft,
        ShootableReaction.BlueDoorCapRight,
        ShootableReaction.BlueDoorCapUp,
        ShootableReaction.BlueDoorCapDown,
        ShootableReaction.ResidentObjectTrigger,
        ShootableReaction.CollectibleTrigger,
        ShootableReaction.GateTriggerBlueLeft,
        ShootableReaction.GateTriggerBlueRight,
        ShootableReaction.GateTriggerRedLeft,
        ShootableReaction.GateTriggerRedRight,
        ShootableReaction.GateTriggerGreenLeft,
        ShootableReaction.GateTriggerGreenRight,
        ShootableReaction.GateTriggerYellowLeft,
        ShootableReaction.GateTriggerYellowRight,
        ShootableReaction.AnimalEscape,
        ShootableReaction.NothingWhenSolid,
    ];
}
