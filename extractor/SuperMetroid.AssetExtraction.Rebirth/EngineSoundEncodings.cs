using System.Collections.Concurrent;
using SuperMetroid.AssetExtraction.Audio;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The encodings of the game's sounds and music (<see cref="EngineAssetTree.EncodeSound"/>), each made as soon as the
/// render it encodes is, so that the render's samples, ten times the encoding's size, are let go of at once: no more of
/// them are held at a time than there are renders being made (#4898). Each clip is encoded once however many files hold it.
/// </summary>
/// <param name="sampleRate">The rate the clips are rendered at, in frames a second.</param>
/// <param name="scheduler">Where the encodings run.</param>
internal sealed partial class EngineSoundEncodings(int sampleRate, TaskScheduler scheduler)
{
    /// <summary>Each clip rendered and not yet encoded, its interleaved stereo samples by the path the clips' index names it at.</summary>
    private readonly ConcurrentDictionary<string, short[]> _clips = new(StringComparer.Ordinal);

    /// <summary>Each clip's encoding, by the clip's path.</summary>
    private readonly ConcurrentDictionary<string, Lazy<Task<EncodedSound>>> _encodings = new(StringComparer.Ordinal);

    /// <summary>The file of one silent frame: a sound the old game plays with nothing to hear, or a request that only stops sounds.</summary>
    private readonly Lazy<byte[]> _silence = new(() =>
        EngineAssetTree.EncodeSound("of silence", sampleRate, new short[PcmSampleFormat.StereoChannelCount]).File(null));

    /// <summary>The file of one silent frame (<see cref="_silence"/>).</summary>
    internal byte[] Silence => _silence.Value;

    /// <summary>Keeps a clip as it is rendered, to be encoded (<see cref="AudioClipExporter.Render"/>).</summary>
    /// <exception cref="InvalidOperationException">A clip of that path was kept before.</exception>
    internal void Keep(string clip, short[] samples)
    {
        if (_encodings.ContainsKey(clip) || !_clips.TryAdd(clip, samples))
            throw new InvalidOperationException($"The audio clip {clip} was rendered twice.");
    }

    /// <summary>
    /// Encodes <paramref name="clip"/>, unless it is encoded, and lets its samples go: done as this returns, on the
    /// calling thread where it is the scheduler's.
    /// </summary>
    internal void Encode(AudioClipFile clip) => _ = Encoding(clip).GetAwaiter().GetResult();

    /// <summary>The file of <paramref name="clip"/>, looping from <paramref name="loopStart"/>.</summary>
    internal byte[] Of(AudioClipFile clip, long? loopStart) => Encoding(clip).GetAwaiter().GetResult().File(loopStart);

    /// <summary>
    /// Waits for every encoding begun, and lets them all go: their files are written by now, and the last piece of
    /// work the renders' threads ran still holds this, measured, and with it every sound encoded, 60 MB, for as long
    /// as the rest of the assets take (#4898).
    /// </summary>
    /// <exception cref="AggregateException">Some failed: each of their failures.</exception>
    internal void Finish()
    {
        try
        {
            Task.WaitAll([.. _encodings.Values.Select(begun => begun.Value)]);
        }
        finally
        {
            _encodings.Clear();
            _clips.Clear();
        }
    }

    /// <summary>The encoding of <paramref name="clip"/>, begun the first time it is asked for.</summary>
    private Task<EncodedSound> Encoding(AudioClipFile clip) =>
        _encodings.GetOrAdd(clip.Path, path => new Lazy<Task<EncodedSound>>(() => Task.Factory.StartNew(
            () => EngineAssetTree.EncodeSound(path, sampleRate, Taken(path)), CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler))).Value;

    /// <summary>The samples of the clip at <paramref name="path"/>, as it was rendered, which are kept here no longer.</summary>
    /// <exception cref="InvalidOperationException">The clip was not rendered.</exception>
    private short[] Taken(string path) =>
        _clips.TryRemove(path, out short[]? samples) ? samples : throw new InvalidOperationException($"The audio clip {path} was never rendered.");
}
