using OggVorbisEncoder;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tree's sounds and music: each an Ogg Vorbis file, of one channel where both of the sound's are the same and of
/// two where they differ, which says where it loops when it does (#4081).
/// </summary>
internal sealed partial class EngineAssetTree
{
    /// <summary>
    /// The comment of a looping sound's file that holds the frame it loops back to from its end, counted from its
    /// start. The game reads it where it loads the sound (<c>ContentLibrary.LoadSound</c>).
    /// </summary>
    internal const string LoopStartComment = "LOOPSTART";

    /// <summary>
    /// The quality the sounds are encoded at, on libvorbis's scale from -0.1 to 1. At 0.8, about 256 kbit/s for the
    /// game's music, nobody is expected to hear it from the samples it was made from; the whole of the game's audio
    /// comes to about a ninth of its uncompressed size.
    /// </summary>
    private const float Quality = 0.8f;

    /// <summary>The frames handed to the encoder at a time.</summary>
    private const int EncodeBlockFrames = 4096;

    /// <summary>
    /// Encodes a sound as Ogg Vorbis. One that goes on and on says so in its file (<see cref="EncodedSound.File"/>): from a
    /// count of frames from its start to its end it is played over and over.
    /// </summary>
    /// <remarks>
    /// An Ogg Vorbis file holds exactly its frames: its last page's granule position is their count, which the decoder
    /// cuts the last block to, and the first frame decoded is the first one encoded. Godot's player (4.7.2,
    /// <c>AudioStreamPlaybackOggVorbis::_mix_internal</c>) plays to the end of the stream and then seeks to the loop's
    /// start, counting frames from the granule positions, so the loop is played frame for frame. A sound whose left and
    /// right are the same in every frame, as most of the old game's are, is written with that one channel, which Godot's
    /// player plays on both sides: the same sound in nearly half the bytes and half the encoding.
    /// </remarks>
    /// <param name="name">What the sound is called in a failure: the clip it is encoded from.</param>
    /// <param name="sampleRate">How many frames of it are played a second.</param>
    /// <param name="samples">Its samples, left then right for each frame.</param>
    /// <returns>The sound encoded, whose file (<see cref="EncodedSound.File"/>) says where it loops.</returns>
    /// <exception cref="ArgumentException">The samples are not whole frames, or there are none.</exception>
    internal static EncodedSound EncodeSound(string name, int sampleRate, ReadOnlySpan<short> samples)
    {
        const int given = 2;
        if (samples.Length == 0 || samples.Length % given != 0)
            throw new ArgumentException($"The sound {name} has {samples.Length} samples, which is no whole number of stereo frames.", nameof(samples));
        int frames = samples.Length / given;
        int channels = SameOnBothSides(samples) ? 1 : 2;

        VorbisInfo info = VorbisInfo.InitVariableBitRate(channels, sampleRate, Quality);
        var packets = new List<OggPacket>();

        void Packets(ProcessingState state)
        {
            while (state.PacketOut(out OggPacket packet))
                packets.Add(packet);
        }

        var encoding = ProcessingState.Create(info);
        float[][] block = new float[channels][];
        for (int channel = 0; channel < channels; channel++)
            block[channel] = new float[EncodeBlockFrames];
        for (int at = 0; at < frames; at += EncodeBlockFrames)
        {
            int count = Math.Min(EncodeBlockFrames, frames - at);
            for (int channel = 0; channel < channels; channel++)
            {
                for (int frame = 0; frame < count; frame++)
                    block[channel][frame] = samples[(at + frame) * given + channel] / 32768f;
            }

            encoding.WriteData(block, count);
            Packets(encoding);
        }

        encoding.WriteEndOfStream();
        Packets(encoding);
        return new EncodedSound(name, frames, HeaderPacketBuilder.BuildInfoPacket(info), HeaderPacketBuilder.BuildBooksPacket(info), packets);
    }

    /// <summary>Writes the sound at <paramref name="path"/>, as <see cref="EncodedSound.File"/> gives it.</summary>
    /// <exception cref="ArgumentException">The path is not an Ogg file's.</exception>
    internal void WriteSound(string path, byte[] encoded)
    {
        if (!path.EndsWith(".ogg", StringComparison.Ordinal))
            throw new ArgumentException($"A sound is written as an Ogg Vorbis file, which {path} is not named as.", nameof(path));
        Write(path, encoded);
    }

    /// <summary>Whether every frame of <paramref name="samples"/>, left then right, has its left the same as its right.</summary>
    private static bool SameOnBothSides(ReadOnlySpan<short> samples)
    {
        for (int sample = 0; sample < samples.Length; sample += 2)
        {
            if (samples[sample] != samples[sample + 1])
                return false;
        }

        return true;
    }
}
