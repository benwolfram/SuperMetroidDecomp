using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Validates an extracted overread document and builds the Samus overread services from it (#1474).</summary>
internal static partial class SamusOverreadServicesReader
{
    /// <summary>
    /// The step a cue value's frame of <paramref name="animation"/> reads, from its decoded kind and the values it names; a
    /// frame it names is a named frame of the animation.
    /// </summary>
    /// <exception cref="InvalidDataException">The step lacks a value its kind needs, or carries one it does not.</exception>
    internal static SamusPoseAnimationStep CueValueStep(SamusPoseAnimation animation, SamusOverreadDocument.CueValueStep step)
    {
        Ensure.NotNull(animation);
        Ensure.NotNull(step);
        SamusOverreadDocument.CueValueStepKind kind = Parse(CueValueStepKindKeys.Written, step.Kind, "cue-value step kind");
        SamusPoseId Pose(int index, int count) =>
            step.Poses is { } poses && poses.Count == count
                ? Parse(SamusPoseIdKeys.Written, poses[index], $"{kind} pose")
                : throw new InvalidDataException($"Samus overread file's {kind} cue-value step names {step.Poses?.Count} poses, not {count}.");
        SamusAnimationFrame Frame(int index, int count) =>
            step.Frames is { } frames && frames.Count == count
                ? animation.FrameNamed(frames[index])
                : throw new InvalidDataException($"Samus overread file's {kind} cue-value step names no valid frame {index} of {count}.");
        SamusEquipmentFlags Items() => (step.Items is { } items && items.Count >= 0 ? items
                : throw new InvalidDataException($"Samus overread file's {kind} cue-value step names no items."))
            .Aggregate(SamusEquipmentFlags.None, (items, name) => items | Parse(SamusEquipmentFlagsKeys.Written, name, "cue-value step item"));
        return kind switch
        {
            SamusOverreadDocument.CueValueStepKind.Delay => step.Ticks is >= 0 and <= SamusAnimationDelay.LongestTicks
                ? new SamusAnimationDelay(step.Ticks.Value)
                : throw new InvalidDataException($"Samus overread file's cue-value delay holds {step.Ticks} ticks."),
            SamusOverreadDocument.CueValueStepKind.Hold => new SamusAnimationHold(),
            SamusOverreadDocument.CueValueStepKind.LoopUnlessLowEnergy => new SamusAnimationLoopUnlessLowEnergy(),
            SamusOverreadDocument.CueValueStepKind.InstallDrainedFall => new SamusAnimationInstallDrainedFall(),
            SamusOverreadDocument.CueValueStepKind.TurnTransition => new SamusAnimationTurnTransition(Pose(0, 1)),
            SamusOverreadDocument.CueValueStepKind.ItemAirborneTransition =>
                new SamusAnimationItemAirborneTransition(Items(), Pose(0, 4), Pose(1, 4), Pose(2, 4), Pose(3, 4)),
            SamusOverreadDocument.CueValueStepKind.VerticalSpeedTransition => new SamusAnimationVerticalSpeedTransition(Pose(0, 2), Pose(1, 2)),
            SamusOverreadDocument.CueValueStepKind.WallJumpSelect => new SamusAnimationWallJumpSelect(Frame(0, 3), Frame(1, 3), Frame(2, 3)),
            SamusOverreadDocument.CueValueStepKind.ItemTransition => new SamusAnimationItemTransition(Items(), Pose(0, 2), Pose(1, 2)),
            SamusOverreadDocument.CueValueStepKind.Transition => new SamusAnimationTransition(Pose(0, 1)),
            SamusOverreadDocument.CueValueStepKind.Repeat => new SamusAnimationRepeat(Frame(0, 1)),
            SamusOverreadDocument.CueValueStepKind.Restart => new SamusAnimationRestart(),
            _ => throw new InvalidDataException($"Samus overread file names cue-value step kind {kind}, which has no step."),
        };
    }

    /// <summary>Parses the member <paramref name="keys"/> spells <paramref name="name"/> by.</summary>
    internal static T Parse<T>(WrittenKeys<T> keys, string? name, string what) where T : struct, Enum =>
        keys.TryParse(name, out T value)
            ? value
            : throw new InvalidDataException($"Samus overread file names no {what} '{name}'.");
}
