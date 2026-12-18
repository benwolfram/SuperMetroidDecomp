using System.Globalization;
using OggVorbisEncoder;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// A sound encoded (<see cref="EngineAssetTree.EncodeSound"/>), all but where it loops, which only its file says and the
/// encoding has no part in: so the sound is encoded once, and its samples are let go of, however many files hold it and
/// wherever each loops.
/// </summary>
/// <param name="Name">What the sound is called in a failure.</param>
/// <param name="Frames">How many frames it plays.</param>
/// <param name="Info">The header that says how it is encoded.</param>
/// <param name="Books">The header its packets are decoded by.</param>
/// <param name="Packets">The sound itself, in order.</param>
internal sealed partial record EncodedSound(string Name, int Frames, OggPacket Info, OggPacket Books, IReadOnlyList<OggPacket> Packets)
{
    /// <summary>The bytes of the sound's file, which says it loops back to the frame <paramref name="loopStart"/> from its end, or nothing for a sound played once.</summary>
    /// <exception cref="ArgumentException">The loop starts outside the sound.</exception>
    internal byte[] File(long? loopStart)
    {
        if (loopStart is { } start && (start < 0 || start >= Frames))
            throw new ArgumentException($"The sound {Name} loops from frame {start} of {Frames}.", nameof(loopStart));
        var comments = new Comments();
        if (loopStart is { } loopsFrom)
            comments.AddTag(EngineAssetTree.LoopStartComment, loopsFrom.ToString(CultureInfo.InvariantCulture));
        var stream = new OggStream(1);
        using var file = new MemoryStream();

        void Pages(bool flush)
        {
            while (stream.PageOut(out OggPage page, flush))
            {
                file.Write(page.Header, 0, page.Header.Length);
                file.Write(page.Body, 0, page.Body.Length);
            }
        }

        // The three headers on pages of their own, so the first page of sound is where its first frame is.
        stream.PacketIn(Info);
        stream.PacketIn(HeaderPacketBuilder.BuildCommentsPacket(comments));
        stream.PacketIn(Books);
        Pages(flush: true);
        foreach (OggPacket packet in Packets)
        {
            stream.PacketIn(packet);
            Pages(flush: false);
        }

        Pages(flush: true);
        return file.ToArray();
    }
}
