namespace SuperMetroid.Core.Audio;

/// <summary>The update counts of the game's music queue and its three sound queues.</summary>
public static partial class AudioQueueDefinitions
{
    /// <summary>
    /// The data set the game's songs are asked of from power-on until it loads its first set: the title sequence's, which
    /// the title loads before it asks for any song, so no song or area theme is ever asked of the shared sounds alone.
    /// </summary>
    public const MusicDataSet PowerOnDataSet = MusicDataSet.TitleSequence;

    /// <summary>The shortest music delay, in music-queue passes; shorter requested delays are lengthened to it.</summary>
    public const int MinimumMusicDelayPasses = 8;

    /// <summary>The song a permanent item's fanfare plays.</summary>
    public const MusicTrack PermanentItemTrack = MusicTrack.ItemFanfare;
}
