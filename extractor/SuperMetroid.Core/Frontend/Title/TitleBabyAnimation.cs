using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Frontend.Title.TitleBabyPose;

namespace SuperMetroid.Core.Frontend.Title;

/// <summary>
/// The animation of the Baby Metroid in its tube on the title's floor ($8B:A12B): it pulses twice and cries, pulses four
/// times and cries, pulses three times and cries, then starts again. It squirms as it cries, each cry heard as its squirm
/// begins.
/// </summary>
internal static partial class TitleBabyAnimation
{
    /// <summary>The animation's looks and cries.</summary>
    internal static AnimationSegments<TitleBabySegment, TitleBabyLook, SoundEffectId> Segments { get; } = new(
        new Dictionary<TitleBabySegment, AnimationBeat<TitleBabyLook, SoundEffectId>[]>
        {
            [TitleBabySegment.Crying] =
            [
                .. Pulsing(), .. Pulsing(), .. Crying(RoomSound.BabyMetroidHighCry),
                .. Pulsing(), .. Pulsing(), .. Pulsing(), .. Pulsing(), .. Crying(RoomSound.BabyMetroidHitchedCry),
                .. Pulsing(), .. Pulsing(), .. Pulsing(), .. Crying(RoomSound.BabyMetroidLowCry),
            ],
        });

    /// <summary>The animation the Baby plays for as long as the title shows: every look and cry, again and again.</summary>
    internal static Animation<TitleBabySegment> Playing { get; } =
        Animation<TitleBabySegment>.Looping([Segments.Whole(TitleBabySegment.Crying)]);

    /// <summary>The Baby pulsing once: closed, middle, open and middle again, in its own colours.</summary>
    private static AnimationBeat<TitleBabyLook, SoundEffectId>[] Pulsing() =>
    [
        Show(P.Closed, false, 10),
        Show(P.Middle, false, 10),
        Show(P.Open, false, 10),
        Show(P.Middle, false, 10),
    ];

    /// <summary>
    /// The Baby crying <paramref name="cry"/>, heard first: its poses three times through in their cry colours, quickening
    /// and then slowing to almost its pulse again.
    /// </summary>
    private static AnimationBeat<TitleBabyLook, SoundEffectId>[] Crying(SoundEffectId cry) =>
    [
        new AnimationBeat<TitleBabyLook, SoundEffectId>.Event(cry),
        Show(P.Closed, true, 6),
        Show(P.Middle, true, 5),
        Show(P.Open, true, 4),
        Show(P.Middle, true, 3),
        Show(P.Closed, true, 2),
        Show(P.Middle, true, 3),
        Show(P.Open, true, 4),
        Show(P.Middle, true, 5),
        Show(P.Closed, true, 6),
        Show(P.Middle, true, 7),
        Show(P.Open, true, 8),
        Show(P.Middle, true, 9),
    ];

    /// <summary>Shows <paramref name="pose"/>, in its cry colours if <paramref name="crying"/>, for <paramref name="duration"/> updates.</summary>
    private static AnimationBeat<TitleBabyLook, SoundEffectId> Show(P pose, bool crying, int duration) =>
        new AnimationBeat<TitleBabyLook, SoundEffectId>.Frame(new(pose, crying), duration);
}
