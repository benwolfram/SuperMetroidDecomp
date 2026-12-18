namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>The shootable reactions the shot-block response handles, and what it does with each.</summary>
public static partial class ShotBlockReactionDefinitions
{
    /// <summary>
    /// What the shot-block response does with each shootable reaction it handles: the respawning and permanent breaks of every size,
    /// the Power Bomb and Super Missile blocks, the empty reactions and the collision probe. The blocks that ignore shots,
    /// and the blocks that react only when solid, set off the same one-update object as the empty reaction.
    /// </summary>
    public static readonly IReadOnlyDictionary<ShootableReaction, ShotBlockReaction> Handled =
        new Dictionary<ShootableReaction, ShotBlockReaction>
        {
            [ShootableReaction.RespawningBreak1x1] = ShotBlockReaction.RespawningBreak,
            [ShootableReaction.RespawningBreak2x1] = ShotBlockReaction.RespawningBreak,
            [ShootableReaction.RespawningBreak1x2] = ShotBlockReaction.RespawningBreak,
            [ShootableReaction.RespawningBreak2x2] = ShotBlockReaction.RespawningBreak,
            [ShootableReaction.PermanentBreak1x1] = ShotBlockReaction.PermanentBreak,
            [ShootableReaction.PermanentBreak2x1] = ShotBlockReaction.PermanentBreak,
            [ShootableReaction.PermanentBreak1x2] = ShotBlockReaction.PermanentBreak,
            [ShootableReaction.PermanentBreak2x2] = ShotBlockReaction.PermanentBreak,
            [ShootableReaction.RespawningPowerBombBlock] = ShotBlockReaction.RespawningPowerBombBreak,
            [ShootableReaction.PermanentPowerBombBlock] = ShotBlockReaction.PermanentPowerBombBreak,
            [ShootableReaction.RespawningSuperMissileBlock] = ShotBlockReaction.RespawningSuperMissileBreak,
            [ShootableReaction.PermanentSuperMissileBlock] = ShotBlockReaction.PermanentSuperMissileBreak,
            [ShootableReaction.Nothing] = ShotBlockReaction.Nothing,
            [ShootableReaction.CollisionProbe] = ShotBlockReaction.CollisionProbe,
            [ShootableReaction.IgnoresShots] = ShotBlockReaction.Nothing,
            [ShootableReaction.NothingWhenSolid] = ShotBlockReaction.Nothing,
        };
}
