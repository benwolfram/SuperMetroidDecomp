using Rebirth.Values;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What a thing of several parts adds: where its parts are in each of its poses, and its pictures in its other colours.</summary>
internal static partial class EngineEnemy
{
    /// <summary>The cue that puts a thing's parts where one of its poses has them.</summary>
    internal const string PoseCue = "pose:";

    /// <summary>The name of the pose that goes with one of an enemy's frames: the frame's name as its picture's file has it.</summary>
    internal static string PoseName(EnemyFrameId frame) => EngineSheets.FileName(EnemySheetDefinitions.FrameName(frame));

    /// <summary>
    /// Gives every step of a timeline that shows a picture the cue of the pose named as the picture's file is, ahead
    /// of the step's other cues: the old game's hitboxes belong to the frame shown, and the Godot game's parts are
    /// moved by cues.
    /// </summary>
    internal static TimelineData WithPoseCues(TimelineData timeline)
    {
        foreach (TimelineStepData step in timeline.Steps)
        {
            if (step.Picture is not { Length: > 0 } picture)
                continue;
            string name = picture[(picture.LastIndexOf('/') + 1)..picture.LastIndexOf('.')];
            step.Cues = [PoseCue + name, .. step.Cues ?? []];
        }

        return timeline;
    }

    /// <summary>
    /// One of the old game's frame hitboxes as the hurtbox a shot meets on the same pixels. The old probe meets a shot
    /// on the box's left and top edges and not on its right and bottom ones (EnemyHitboxProbe.Overlaps), where the
    /// Godot rectangles are half-open the other way: the hurtbox is a pixel more at the left and at the top.
    /// </summary>
    internal static Box ShotRect(EnemyCollisionHitbox hitbox) => ShotRect(hitbox.Left, hitbox.Top, hitbox.Right, hitbox.Bottom);

    /// <summary>The hurtbox a shot meets on the pixels the old probe meets it on a frame box with these edges.</summary>
    internal static Box ShotRect(int left, int top, int right, int bottom) => Box(left - 1, top - 1, right - left + 1, bottom - top + 1);

    /// <summary>
    /// One of the old game's frame hitboxes as the hitbox Samus's touch meets on the same pixels: the old probe meets
    /// her on the box's right and bottom edges and not on its left and top ones, so the hitbox is a pixel more at
    /// the right and at the bottom.
    /// </summary>
    internal static Box TouchRect(EnemyCollisionHitbox hitbox) => TouchRect(hitbox.Left, hitbox.Top, hitbox.Right, hitbox.Bottom);

    /// <summary>The hitbox Samus's touch meets on the pixels the old probe meets her on a frame box with these edges.</summary>
    internal static Box TouchRect(int left, int top, int right, int bottom) => Box(left, top, right - left + 1, bottom - top + 1);
}

/// <summary>What a thing of several parts adds: where its parts are in each of its poses, and its pictures in its other colours.</summary>
internal sealed partial class EngineEnemy<TValues>
    where TValues : EnemyValues, new()
{

    /// <summary>
    /// Makes the enemy one that is met through the boxes of the picture it shows, as the old game's frame hitboxes
    /// are: every step of the timelines it has so far takes the pose of its picture, and each pose puts the scene's
    /// hurtboxes "Part1", "Part2" and so on, and its hitboxes "Part1Touch", "Part2Touch" and so on, where the old
    /// frame has its boxes: the one for a shot, the other for Samus's touch, which the old probe meets on different
    /// edges (<see cref="ShotRect"/>, <see cref="TouchRect"/>). A picture whose frame the old game gives no boxes is
    /// a pose with none. Where <paramref name="shot"/> is given, each pose says under "shots" what
    /// it names each box's reaction to a shot, and where <paramref name="touch"/> is given, under "touches" what it
    /// names each box's reaction to Samus's touch, both by the part's name. <paramref name="pose"/> makes the pose of
    /// the class its type reads from its colliders, shots and touches, and <paramref name="poses"/> are where they go.
    /// </summary>
    internal EngineEnemy<TValues> PosedByFrame<TPose>(EnemyFrameCollision<EnemyCollisionHitbox> frames, Func<TValues, Dictionary<string, TPose>> poses,
        Func<Dictionary<string, Box>, Dictionary<string, string>?, Dictionary<string, string>?, TPose> pose, Func<EnemyReaction, string>? shot = null,
        Func<EnemyReaction, string>? touch = null)
    {
        var shown = new HashSet<string>(StringComparer.Ordinal);
        foreach (TimelineData timeline in _timelines.Values)
        {
            foreach (TimelineStepData step in EngineEnemy.WithPoseCues(timeline).Steps)
            {
                if (step.Cues is [{ } first, ..] && first.StartsWith(EngineEnemy.PoseCue, StringComparison.Ordinal))
                    shown.Add(first[EngineEnemy.PoseCue.Length..]);
            }
        }

        Dictionary<string, TPose> into = poses(Data);
        foreach ((EnemyFrameId frame, EnemyCollisionHitbox[] boxes) in frames)
        {
            if (frame == EnemyFrameId.PointAtOrigin || !shown.Remove(EngineEnemy.PoseName(frame)))
                continue;
            Dictionary<string, Box> colliders = new(StringComparer.Ordinal);
            Dictionary<string, string>? shots = shot is null ? null : new(StringComparer.Ordinal);
            Dictionary<string, string>? touches = touch is null ? null : new(StringComparer.Ordinal);
            foreach (EnemyCollisionHitbox box in boxes)
            {
                string part = $"Part{colliders.Count / 2 + 1}";
                colliders[part] = EngineEnemy.ShotRect(box);
                colliders[part + "Touch"] = EngineEnemy.TouchRect(box);
                if (shots is not null)
                    shots[part] = shot!(box.Shot);
                if (touches is not null)
                    touches[part] = touch!(box.Touch);
            }

            into[EngineEnemy.PoseName(frame)] = pose(colliders, shots, touches);
        }

        foreach (string bare in shown)
            into[bare] = pose(new(StringComparer.Ordinal), null, null);
        return this;
    }

    /// <summary>
    /// Cuts the pictures of one of its timelines of what it spawns (<see cref="SpawnedLook{TFrame, TEvent}"/>) again
    /// in one of their sheet's shades, into the folder a set of its pictures named <paramref name="after"/> keeps them in.
    /// </summary>
    internal EngineEnemy<TValues> ShadedSpawnedSet(string after, string name, IEnumerable<EnemyProjectileFrameId> frames, string shade)
    {
        // They lie under the set's folder, and so flash in the colours written for the set (ShadedSet): what it spawns
        // is drawn in its own colours, and the sheet they are cut from holds other things' colours beside.
        _sheets.CutSpawnedShade(_tree, $"{Folder}{after}/{name}", EnemyDefinitionIdKeys.Written.Of(_id), frames.Select(EnemySheetDefinitions.ProjectileFrameName), shade);
        return this;
    }
}
