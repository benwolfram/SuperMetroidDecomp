namespace Game.Tools;

/// <summary>
/// Where a recording's frames go (<see cref="Recording"/>): a video (<see cref="FfmpegVideo"/>), the frames' hashes
/// (<see cref="FrameHashes"/>), or both. Each frame is given as the reader read it back (<see cref="GlFrameReader"/>):
/// a word a pixel, ten bits a colour with red lowest and the top two bits unused, row by row from the top. Frames are
/// given in order, one at a time, on the recording's writer thread.
/// </summary>
public interface IFrameSink
{
    /// <summary>What it writes, for the recording's summary.</summary>
    string Name { get; }

    /// <summary>
    /// Takes the frame of <paramref name="bytes"/> at <paramref name="frame"/>. The memory is the reader's, given back
    /// once every sink has taken the frame: a sink keeps nothing of it past this call.
    /// </summary>
    void Take(nint frame, int bytes);

    /// <summary>Ends: every frame taken is written. Called once, after the last frame.</summary>
    void Finish();
}
