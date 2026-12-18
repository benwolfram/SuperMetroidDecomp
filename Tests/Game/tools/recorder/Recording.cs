using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Engine.Audio;
using Godot;

namespace Game.Tools;

/// <summary>
/// A recording of the game as fast as the machine draws it: each frame the window draws, read back and handed to each of
/// its sinks (<see cref="IFrameSink"/>: a video, the frames' hashes), and the game's sound, mixed an update at a time
/// (<see cref="MixedSoundOutput"/>) and, where a file is given for it, written to a WAV file beside it. A frame is read
/// back without waiting for the card (<see cref="GlFrameReader"/>) and handed to the sinks straight from where it was
/// read into, on a thread of its own. The game is run one update a frame, each frame a fixed sixtieth of a second
/// however long it takes to draw (Godot's <c>--fixed-fps</c>), so pictures and sound keep step: every update is one frame
/// of the recording and one sixtieth of a second of the sound.
/// </summary>
public sealed class Recording
{
    /// <summary>Frames a second of the video, and updates a second of the game.</summary>
    public const int FramesPerSecond = 60;

    /// <summary>
    /// Frames read back and not yet taken by the sinks that the game may run ahead by before it waits: fewer than the
    /// reader's buffers left once those still being copied are counted.
    /// </summary>
    private const int FramesAhead = GlFrameReader.Buffers - GlFrameReader.Lag - 2;

    /// <summary>Sound frames each update is: the mix rate's share of a sixtieth of a second, a whole number.</summary>
    private const int SoundFramesPerUpdate = MixedSoundOutput.SampleRate / FramesPerSecond;

    private readonly Viewport _viewport;
    private readonly Vector2I _size;
    private readonly IReadOnlyList<IFrameSink> _sinks;
    private readonly BlockingCollection<(nint Frame, int Buffer)> _frames = new(FramesAhead);
    private readonly System.Threading.Thread _writer;

    /// <summary>The WAV file the sound is written to; null where the sound is mixed and not kept.</summary>
    private readonly FileStream? _sound;
    private readonly short[] _update = new short[SoundFramesPerUpdate * 2];
    private readonly byte[] _updateBytes = new byte[SoundFramesPerUpdate * 4];
    private Exception? _writeFailed;
    private long _framesRecorded;
    private long _updatesRecorded;

    /// <summary>Godot's own measure of the time spent drawing the frames, on the processor and on the graphics card, in milliseconds.</summary>
    private double _drawingCpu, _drawingGpu;

    /// <summary>Where the recording's time went, for the summary it prints once it is done.</summary>
    private readonly Stopwatch _clock = Stopwatch.StartNew(), _readingBack = new(), _waitingOnSinks = new(), _mixing = new(), _updating = new();

    /// <summary>What reads the frames back from the graphics card, a few frames behind the drawing.</summary>
    private readonly GlFrameReader _reader;

    /// <summary>
    /// The first frame as Godot itself reads it back, kept until the reader gives the same frame: the two must be the
    /// same bytes, or the reader reads the wrong thing (another texture, upside down, another format).
    /// </summary>
    private byte[]? _firstAsGodotReadsIt;

    /// <summary>Frames handed to the sinks.</summary>
    private long _framesHanded;

    /// <summary>
    /// Begins a recording of what <paramref name="viewport"/> draws, which must be <paramref name="size"/>, each frame
    /// handed to every one of <paramref name="sinks"/>, and its sound written to <paramref name="sound"/>, a WAV file of
    /// sixteen-bit stereo, or mixed and not kept where it is null.
    /// </summary>
    /// <exception cref="ArgumentException">No sink is given.</exception>
    public Recording(Viewport viewport, Vector2I size, IReadOnlyList<IFrameSink> sinks, string? sound)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        ArgumentNullException.ThrowIfNull(sinks);
        if (sinks.Count == 0)
            throw new ArgumentException("A recording hands its frames to at least one sink.", nameof(sinks));
        _viewport = viewport;
        _size = size;
        _sinks = sinks;
        _reader = new GlFrameReader(viewport, size);
        RenderingServer.ViewportSetMeasureRenderTime(viewport.GetViewportRid(), true);
        Sound = new MixedSoundOutput();

        _writer = new System.Threading.Thread(Write) { Name = "Recording writer", IsBackground = true };
        _writer.Start();

        if (sound is not null)
        {
            _sound = File.Create(sound);
            // The header is written once the sound's length is known; its room is kept now.
            _sound.Write(new byte[44]);
        }
    }

    /// <summary>The updates recorded so far: the frame drawn after the last is frame <c>UpdatesRecorded - 1</c> of the recording.</summary>
    public long UpdatesRecorded => _updatesRecorded;

    /// <summary>The sound output the game's director plays into, mixed into the recording an update at a time.</summary>
    public MixedSoundOutput Sound { get; }

    /// <summary>Runs one update of the game, <paramref name="update"/>, timed as the game's share of the recording.</summary>
    public void Update(Action update)
    {
        ArgumentNullException.ThrowIfNull(update);
        _updating.Start();
        update();
        _updating.Stop();
    }

    /// <summary>Mixes the sound of the update just run into the recording.</summary>
    public void Updated()
    {
        _mixing.Start();
        Sound.Mix(SoundFramesPerUpdate, _update);
        if (_sound is not null)
        {
            for (int sample = 0; sample < _update.Length; sample++)
                BinaryPrimitives.WriteInt16LittleEndian(_updateBytes.AsSpan(sample * 2), _update[sample]);
            _sound.Write(_updateBytes);
        }

        _updatesRecorded++;
        _mixing.Stop();
    }

    /// <summary>Reads back the frame just drawn and hands it to the sinks, waiting while they are that far behind.</summary>
    /// <exception cref="InvalidDataException">The frame is not of the recording's size.</exception>
    public void Drawn()
    {
        _drawingCpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(_viewport.GetViewportRid()) + RenderingServer.GetFrameSetupTimeCpu();
        _drawingGpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewport.GetViewportRid());
        if (_framesRecorded == 0)
        {
            Image first = _viewport.GetTexture().GetImage();
            if (first.GetSize() != _size)
                throw new InvalidDataException($"The window drew a frame of {first.GetSize()}, not the recording's {_size}; is the screen too small for it?");
            if (first.GetFormat() != Image.Format.Rgba8)
                first.Convert(Image.Format.Rgba8);
            _firstAsGodotReadsIt = first.GetData();
        }

        _readingBack.Start();
        (nint Frame, int Buffer)? given = _reader.Read();
        _readingBack.Stop();
        if (given is { } frame)
            Hand(frame);
        _framesRecorded++;
    }

    /// <summary>Hands a frame read back to the sinks, waiting while they are that far behind.</summary>
    /// <exception cref="InvalidDataException">The first frame read back is not what Godot reads back for it.</exception>
    private void Hand((nint Frame, int Buffer) frame)
    {
        if (_firstAsGodotReadsIt is { } godots)
        {
            var pixels = new byte[_reader.FrameBytes];
            Marshal.Copy(frame.Frame, pixels, 0, pixels.Length);
            // Godot reads it as a byte a colour; the reader gives ten bits a colour, red lowest: the same colours to within
            // the rounding of ten bits to eight.
            for (int pixel = 0; pixel < godots.Length / 4; pixel++)
            {
                uint word = BinaryPrimitives.ReadUInt32LittleEndian(pixels.AsSpan(pixel * 4));
                for (int colour = 0; colour < 3; colour++)
                {
                    int eight = (int)((((word >> (colour * 10)) & 0x3FF) * 255 + 511) / 1023);
                    if (Math.Abs(eight - godots[pixel * 4 + colour]) > 1)
                        throw new InvalidDataException($"The first frame read back is not the frame Godot reads back for it (pixel {pixel}): the recording would be wrong.");
                }
            }
            _firstAsGodotReadsIt = null;
        }

        _waitingOnSinks.Start();
        try
        {
            _frames.Add(frame);
        }
        catch (InvalidOperationException) when (_writeFailed is not null)
        {
            throw new IOException("The sinks stopped taking frames.", _writeFailed);
        }

        _waitingOnSinks.Stop();
        _framesHanded++;
    }

    /// <summary>
    /// Ends the recording: every frame handed to the sinks and each sink done, the sound's header written. Returns what
    /// the recording's time went on.
    /// </summary>
    /// <exception cref="InvalidDataException">The frames and the sound are not of the same number of updates.</exception>
    public string Finish()
    {
        // The last frames, still being read back.
        _readingBack.Start();
        while (_reader.Finish() is { } frame)
        {
            _readingBack.Stop();
            Hand(frame);
            _readingBack.Start();
        }

        _readingBack.Stop();
        if (_framesHanded != _framesRecorded)
            throw new InvalidDataException($"{_framesRecorded} frames were drawn and {_framesHanded} read back.");
        _frames.CompleteAdding();
        _waitingOnSinks.Start();
        _writer.Join();
        if (_writeFailed is not null)
            throw new IOException("Handing the frames to the sinks failed.", _writeFailed);
        foreach (IFrameSink sink in _sinks)
            sink.Finish();
        _waitingOnSinks.Stop();
        if (_sound is not null)
            WriteSoundHeader(_sound);

        if (_framesRecorded != _updatesRecorded)
            throw new InvalidDataException($"The recording drew {_framesRecorded} frames for {_updatesRecorded} updates; each update is one frame.");

        double seconds = _clock.Elapsed.TotalSeconds, played = _framesRecorded / (double)FramesPerSecond;
        return $"Recorded {_framesRecorded} frames ({played:F1} s) in {seconds:F1} s, {played / seconds:F2}x real time. " +
            $"Reading frames back {_readingBack.Elapsed.TotalSeconds:F1} s (asking {_reader.Asking.Elapsed.TotalSeconds:F1} s, " +
            $"waiting for the card {_reader.Waiting.Elapsed.TotalSeconds:F1} s), waiting on the sinks {_waitingOnSinks.Elapsed.TotalSeconds:F1} s, " +
            $"mixing the sound {_mixing.Elapsed.TotalSeconds:F1} s, the game's updates {_updating.Elapsed.TotalSeconds:F1} s; the rest, " +
            $"{(seconds - _readingBack.Elapsed.TotalSeconds - _waitingOnSinks.Elapsed.TotalSeconds - _mixing.Elapsed.TotalSeconds - _updating.Elapsed.TotalSeconds):F1} s, " +
            $"is drawing the frames and Godot's own work between them, of which Godot measured drawing at {_drawingCpu / 1000:F1} s on the processor " +
            $"and {_drawingGpu / 1000:F1} s on the graphics card. Drawn by {RenderingServer.GetVideoAdapterName()} through " +
            $"{RenderingServer.GetCurrentRenderingDriverName()}, vsync {DisplayServer.WindowGetVsyncMode()}, frames a second held to {(Godot.Engine.MaxFps == 0 ? "none" : Godot.Engine.MaxFps)}, " +
            $"handed to {string.Join(" and ", _sinks.Select(sink => sink.Name))}.";
    }

    /// <summary>Writes the WAV header of the sound recorded, now that its length is known, and closes the file.</summary>
    private void WriteSoundHeader(FileStream sound)
    {
        long dataBytes = _updatesRecorded * SoundFramesPerUpdate * 4;
        Span<byte> header = stackalloc byte[44];
        "RIFF"u8.CopyTo(header);
        BinaryPrimitives.WriteUInt32LittleEndian(header[4..], checked((uint)(36 + dataBytes)));
        "WAVEfmt "u8.CopyTo(header[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(header[16..], 16);
        BinaryPrimitives.WriteInt16LittleEndian(header[20..], 1);
        BinaryPrimitives.WriteInt16LittleEndian(header[22..], 2);
        BinaryPrimitives.WriteInt32LittleEndian(header[24..], MixedSoundOutput.SampleRate);
        BinaryPrimitives.WriteInt32LittleEndian(header[28..], MixedSoundOutput.SampleRate * 4);
        BinaryPrimitives.WriteInt16LittleEndian(header[32..], 4);
        BinaryPrimitives.WriteInt16LittleEndian(header[34..], 16);
        "data"u8.CopyTo(header[36..]);
        BinaryPrimitives.WriteUInt32LittleEndian(header[40..], checked((uint)dataBytes));
        sound.Position = 0;
        sound.Write(header);
        sound.Dispose();
    }

    /// <summary>
    /// The writer: hands each frame to every sink as it comes, straight from the reader's buffer, and gives the buffer
    /// back once every sink has taken it.
    /// </summary>
    private void Write()
    {
        try
        {
            foreach ((nint frame, int buffer) in _frames.GetConsumingEnumerable())
            {
                foreach (IFrameSink sink in _sinks)
                    sink.Take(frame, _reader.FrameBytes);
                _reader.Release(buffer);
            }
        }
        catch (Exception exception)
        {
            // Recorded for the game's thread, which throws it on the next frame or at the end; the queue is closed so
            // that the game never waits on a writer that is gone.
            _writeFailed = exception;
            _frames.CompleteAdding();
        }
    }
}
