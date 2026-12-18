namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// Where a looping track's clip is taken to loop (#4081). Every track of the game plays its top-level records once
/// through, after an intro of its own where it has one, and then jumps back to the first record of its loop; the first
/// pass starts from what the intro, or a fresh start, leaves the driver holding, and every later pass from what the end
/// of the loop leaves (notes still releasing, the echo's settings, a channel's fade). The two are the same music.
/// </summary>
internal enum MusicLoopPoint
{
    /// <summary>
    /// Where the driver's whole state at a record's start comes round again: sample for sample what the cartridge plays
    /// at every turn, but a pass later than the music repeats, since the first pass starts from other leftovers than the
    /// rest. The clip holds the lead-in, the first pass and the second.
    /// </summary>
    RepeatedState,

    /// <summary>
    /// Where the song comes round to a record it has played, at the same count of a repeated section: one pass after the
    /// loop's first record first started. The clip holds the lead-in and one pass, about half as much music; at each
    /// turn the moments after the seam are the first pass's opening, from the intro's leftovers, in place of the
    /// cartridge's later passes', from the loop's own.
    /// </summary>
    RepeatedRecord,
}
