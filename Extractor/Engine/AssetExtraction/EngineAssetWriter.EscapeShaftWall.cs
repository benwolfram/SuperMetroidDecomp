using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.OldTourianWall;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Engine;

public sealed partial class EngineAssetWriter
{
    /// <summary>The data file of the blast the old Tourian shaft's wall leaves as it gives way in the escape.</summary>
    internal const string EscapeShaftWallBlastFile = "rooms/escape_shaft_wall_blast.json";

    /// <summary>
    /// Writes the blast the old Tourian shaft's wall leaves as it gives way in the escape: one of the enemies' shots
    /// that plays out where it is, by the old explosion's own animation, which stops it, throws it by chance, sounds,
    /// shows its pictures and ends it.
    /// </summary>
    private void WriteEscapeShaftWallBlast()
    {
        string timelineFile = EscapeShaftWallBlastFile[..EscapeShaftWallBlastFile.LastIndexOf('.')] + "_timeline.json";
        (List<IAnimationBeat<EnemyProjectileFrameId, OldTourianWallExplosionCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, OldTourianWallExplosionCue>>? cycle) =
            EngineTimelines.Played(OldTourianWallExplosionAnimations.AllSegments, OldTourianWallExplosionAnimations.AllAnimations[OldTourianWallExplosionSegment.Start]);
        EnemyProjectileScatter scatter = OldTourianEscapeShaftWallExplosionAnimationDefinitions.Scatter;
        string Cue(OldTourianWallExplosionCue cue) => cue switch
        {
            OldTourianWallExplosionCue.StopMoving => "stop",
            OldTourianWallExplosionCue.Scatter => $"scatter:{scatter.Span.X}:{scatter.Span.Y}:{scatter.Center.X}:{scatter.Center.Y}",
            OldTourianWallExplosionCue.ExplosionSound => "sound:" + EngineNames.Sound(
                OldTourianEscapeShaftWallExplosionAnimationDefinitions.ExplosionSound, OldTourianEscapeShaftWallExplosionAnimationDefinitions.ExplosionSoundPriority),
            OldTourianWallExplosionCue.Delete => "end",
            _ => throw new InvalidDataException($"The escape shaft's wall's blast raises {cue}, which this does not know."),
        };
        _tree.WriteData(timelineFile, SharedTimeline(timelineFile, lead, cycle, EnemySheetDefinitions.ProjectileFrameName, Cue).Serialize());

        EnemyProjectileDefinition old = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.OldTourianEscapeShaftFakeWallExplosion];
        var projectile = new ProjectileData
        {
            // Something of no size still lies somewhere: one pixel.
            Width = Math.Max(1, old.Radius.X * 2),
            Height = Math.Max(1, old.Radius.Y * 2),
            MeetingTarget = old.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? ProjectileTarget.PassesThroughAndRehits : ProjectileTarget.Ends,
            MetByShot = old.Properties.HasFlag(EnemyProjectilePropertyFlags.BlocksShots) ? ProjectileMetBy.Destroyed : ProjectileMetBy.Ignored,
            ViewMargin = -1,
            Standing = EngineEnemy.StandingOf(old),
            Timeline = timelineFile,
            PictureOffset = EngineEnemy.NoOffset(),
            MeetingTerrain = ProjectileTerrain.PassesThrough,
        };
        if (old.Properties.HasFlag(EnemyProjectilePropertyFlags.HarmlessToSamus))
            projectile.DeliversHit = false;
        _tree.WriteData(EscapeShaftWallBlastFile, new ShotData
        {
            Damage = old.Damage,
            Projectile = projectile,
            Scene = "res://game/rooms/crateria/escape_shaft_wall_blast.tscn",
        }.Serialize());
    }
}
