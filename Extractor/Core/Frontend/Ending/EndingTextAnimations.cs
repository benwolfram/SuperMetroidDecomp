using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Frontend.Intro;
using B = SuperMetroid.Core.Frontend.Intro.CinematicBeats<SuperMetroid.Core.Frontend.Ending.EndingTextTyping, SuperMetroid.Core.Frontend.Ending.EndingSceneCue>;
using D = SuperMetroid.Core.Frontend.Ending.EndingTypedTextDefinitions;
using K = SuperMetroid.Core.Frontend.Ending.EndingSceneCue;
using T = SuperMetroid.Core.Frontend.Ending.EndingTypedText;

namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>
/// The animations of the ending's typed texts (#1513, #2195, #2197): each types its text one letter a step, as a title
/// card does, its frames the text typed so far, then publishes the cues that follow it and rests on the whole text.
/// </summary>
internal static partial class EndingTextAnimations
{
    /// <summary>The sprite family whose sheet pictures the typed texts' letters: the result text's.</summary>
    internal const EndingSpriteFamily Family = EndingSpriteFamily.EndingCompletionText;

    /// <summary>How many letters <paramref name="text"/> types: its spelling's letters, without its spaces.</summary>
    internal static int Letters(EndingTypedText text) => D.Spellings[text].Count(letter => letter != ' ');

    /// <summary>What <paramref name="text"/> shows as it types, in typing order: its text typed as far as each letter.</summary>
    internal static IReadOnlyList<EndingTextTyping> Typings(EndingTypedText text) =>
        [.. Enumerable.Range(1, Letters(text)).Select(letters => new EndingTextTyping(text, letters))];
}
