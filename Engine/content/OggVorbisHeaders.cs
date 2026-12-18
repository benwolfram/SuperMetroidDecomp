using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace Engine.Content;

/// <summary>
/// What an Ogg Vorbis file says of itself in its first two headers: how many frames a second it plays, and its
/// comments. A sound's file says in a comment where it loops from (<see cref="LoopStartComment"/>), which Godot's own
/// loader does not read.
/// </summary>
public sealed class OggVorbisHeaders
{
    /// <summary>The comment that gives the frame a looping sound goes back to from its end, counted from its start.</summary>
    public const string LoopStartComment = "LOOPSTART";

    /// <summary>The comments, each a name and its value; names are matched without regard to case, as Vorbis has them.</summary>
    private readonly Dictionary<string, string> _comments;

    private OggVorbisHeaders(int sampleRate, Dictionary<string, string> comments)
    {
        SampleRate = sampleRate;
        _comments = comments;
    }

    /// <summary>How many frames of the sound are played a second.</summary>
    public int SampleRate { get; }

    /// <summary>
    /// The frame the sound loops back to from its end, or null for a sound played once.
    /// </summary>
    /// <exception cref="InvalidDataException">The comment is there but is no frame of the sound's.</exception>
    public long? LoopStart
    {
        get
        {
            if (!_comments.TryGetValue(LoopStartComment, out string? text))
                return null;
            return long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out long frame)
                ? frame
                : throw new InvalidDataException($"The comment {LoopStartComment} is \"{text}\", which is no frame.");
        }
    }

    /// <summary>Reads the headers at the start of the Ogg Vorbis file <paramref name="file"/>.</summary>
    /// <exception cref="InvalidDataException">The file does not begin with an Ogg Vorbis identification and comment header.</exception>
    public static OggVorbisHeaders Read(ReadOnlySpan<byte> file)
    {
        List<byte[]> packets = FirstPackets(file, 2);
        ReadOnlySpan<byte> identification = packets[0];
        byte[] comment = packets[1];
        if (identification.Length < 30 || identification[0] != 1 || !identification[1..7].SequenceEqual("vorbis"u8))
            throw new InvalidDataException("The file's first packet is no Vorbis identification header.");
        if (comment.Length < 7 || comment[0] != 3 || !comment.AsSpan(1, 6).SequenceEqual("vorbis"u8))
            throw new InvalidDataException("The file's second packet is no Vorbis comment header.");
        int sampleRate = BinaryPrimitives.ReadInt32LittleEndian(identification[12..]);
        if (sampleRate <= 0)
            throw new InvalidDataException($"The file plays {sampleRate} frames a second.");

        var comments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        int at = 7;
        int Length()
        {
            if (at + 4 > comment.Length)
                throw new InvalidDataException("The comment header ends inside a length.");
            int length = BinaryPrimitives.ReadInt32LittleEndian(comment.AsSpan(at));
            at += 4;
            if (length < 0 || length > comment.Length - at)
                throw new InvalidDataException("The comment header gives a length past its end.");
            return length;
        }

        // The vendor's name, read past. Length moves on past the length it reads, so it is called before the sum.
        int vendor = Length();
        at += vendor;
        int count = Length();
        for (int index = 0; index < count; index++)
        {
            int length = Length();
            string text = Encoding.UTF8.GetString(comment, at, length);
            at += length;
            int equals = text.IndexOf('=', StringComparison.Ordinal);
            if (equals <= 0)
                throw new InvalidDataException($"The comment \"{text}\" names nothing.");
            comments[text[..equals]] = text[(equals + 1)..];
        }

        return new OggVorbisHeaders(sampleRate, comments);
    }

    /// <summary>The first <paramref name="count"/> packets of the file's stream, joined across the pages they lie on.</summary>
    private static List<byte[]> FirstPackets(ReadOnlySpan<byte> file, int count)
    {
        var packets = new List<byte[]>(count);
        var packet = new List<byte>();
        int at = 0;
        while (packets.Count < count)
        {
            if (at + 27 > file.Length || !file.Slice(at, 4).SequenceEqual("OggS"u8))
                throw new InvalidDataException($"The file has no Ogg page at byte {at}, before its first {count} packets end.");
            int segments = file[at + 26];
            int body = at + 27 + segments;
            if (body > file.Length)
                throw new InvalidDataException($"The Ogg page at byte {at} ends inside its table of segments.");
            for (int segment = 0; segment < segments && packets.Count < count; segment++)
            {
                int lace = file[at + 27 + segment];
                if (body + lace > file.Length)
                    throw new InvalidDataException($"The Ogg page at byte {at} ends inside a packet.");
                packet.AddRange(file.Slice(body, lace));
                body += lace;
                if (lace < 255)
                {
                    packets.Add([.. packet]);
                    packet.Clear();
                }
            }

            int laced = 0;
            for (int segment = 0; segment < segments; segment++)
                laced += file[at + 27 + segment];
            at += 27 + segments + laced;
        }

        return packets;
    }
}
