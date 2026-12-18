using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// The emulated SPC sequencer and S-DSP driven by the session's audio events (#1304): it installs
/// extracted banks, latches music commands, and runs the translated driver at the tick offsets
/// and sound-effect starts the session's <see cref="SoundAcceptanceClock{TLibrary, TSound}"/> published. One owner must
/// call it in update order.
/// </summary>
public sealed partial class ManagedSpcAudioBackend
{
    /// <summary>Decoded cartridge uploads, instruments, music, sound programs, and sample banks.</summary>
    private readonly ExtractedAudioAssetCatalog assets;
    /// <summary>Reusable driver schedule rebuilt from each update's tick events.</summary>
    private readonly SoundClockStep<SoundEffectLibrary, byte>[] schedule = new SoundClockStep<SoundEffectLibrary, byte>[SoundClockTiming.MaximumStepsPerUpdate];
    /// <summary>
    /// The data set the last bank load extracted, or null while only the shared songs are loaded: the driver plays a song by
    /// its number in the loaded set (#1748). A continued player starts with none known, so it selects only shared songs
    /// until a bank loads.
    /// </summary>
    private MusicDataSet? loadedDataSet;

    /// <summary>Creates the backend over a catalog, continuing an existing player or creating a new one.</summary>
    /// <param name="assets">Upload, instrument, music, sound-program, and sample definitions extracted by bank loads.</param>
    /// <param name="player">Existing player continued without reset, such as one restored with a debugger state; null creates a fresh player.</param>
    /// <exception cref="ArgumentNullException"><paramref name="assets"/> is null.</exception>
    public ManagedSpcAudioBackend(ExtractedAudioAssetCatalog assets, ManagedSpcPlayer? player = null)
    {
        this.assets = Ensure.NotNull(assets);
        Player = player ?? new ManagedSpcPlayer();
    }

    /// <summary>The emulated driver this backend plays through.</summary>
    internal ManagedSpcPlayer Player { get; }

    /// <summary>Renders the update into native 32.04-kHz PCM, the offline clip renderer's output (#1305).</summary>
    /// <exception cref="InvalidDataException">An event is malformed or out of order, or the driver cannot synthesize it.</exception>
    internal void RenderNative(in AudioFrameEvents frame, Span<short> native) =>
        Player.GenerateNativeFrame(Schedule(frame), native);

    /// <summary>Applies the update to the driver without clocking the DSP; driver state evolves exactly as in <see cref="RenderNative"/> (#1305).</summary>
    /// <exception cref="InvalidDataException">An event is malformed or out of order.</exception>
    internal void AdvanceSequencer(in AudioFrameEvents frame) =>
        Player.AdvanceSequencer(Schedule(frame));

    /// <summary>Applies the update's bank loads and music commands, and builds its driver schedule with each sound-effect start at its poll.</summary>
    private ReadOnlySpan<SoundClockStep<SoundEffectLibrary, byte>> Schedule(in AudioFrameEvents frame)
    {
        IReadOnlyList<AudioEvent> events = Ensure.NotNull(frame.Events);
        int ticks = 0;
        foreach (AudioEvent audioEvent in events)
        {
            switch (audioEvent)
            {
                case AudioEvent.ChangeMusicDataSet change:
                    RequireBeforeTicks(ticks, audioEvent);
                    Install(change.DataSet);
                    break;
                case AudioEvent.InstallSharedSounds:
                    RequireBeforeTicks(ticks, audioEvent);
                    Install(null);
                    break;
                case AudioEvent.SelectMusicTrack selection:
                    RequireBeforeTicks(ticks, audioEvent);
                    Player.WriteMusicPort(checked((byte)MusicTrackNumbers.Number(loadedDataSet, selection.Track)));
                    break;
                case AudioEvent.StopMusic:
                    RequireBeforeTicks(ticks, audioEvent);
                    Player.WriteMusicPort(MusicTrackNumbers.Silence);
                    break;
                case AudioEvent.ClockStep step:
                    if (ticks == schedule.Length)
                        throw new InvalidDataException($"An update holds more than {schedule.Length} driver ticks.");
                    schedule[ticks++] = new SoundClockStep<SoundEffectLibrary, byte>(step.SampleOffset, step.Steps,
                        step.ChecksRequests ? new SoundRequestChecks<SoundEffectLibrary, byte>(SoundEffectLibraries.InQueueOrder, _ => default) : null);
                    break;
                case AudioEvent.StartSoundEffect startSoundEffect:
                    if (ticks == 0 || schedule[ticks - 1].Checks is not { } polled ||
                        schedule[ticks - 1].SampleOffset != startSoundEffect.SampleOffset)
                        throw new InvalidDataException($"{audioEvent} does not follow its polling driver tick.");
                    schedule[ticks - 1] = StartAt(schedule[ticks - 1], polled, startSoundEffect.SoundEffect);
                    break;
                default:
                    throw new InvalidDataException($"Unknown audio event {audioEvent}.");
            }
        }
        // The frame's loads are done: a render keeping its footprint reads from here on.
        if (footprint is { Begun: false })
            footprint.Begin(Player);
        return schedule.AsSpan(0, ticks);
    }

    /// <summary>What the render reads of the state its loads leave, kept from the end of the first frame's loads; null for none.</summary>
    private RenderFootprint? footprint;

    /// <summary>Keeps in <paramref name="kept"/> what the render reads once the next frame's loads are done.</summary>
    /// <exception cref="InvalidOperationException">A footprint is already being kept.</exception>
    internal void KeepFootprint(RenderFootprint kept)
    {
        if (footprint is not null)
            throw new InvalidOperationException("This render already keeps a footprint.");
        footprint = Ensure.NotNull(kept);
    }

    /// <summary>
    /// Loads <paramref name="dataSet"/>'s bank, or the shared sounds' upload for none, and makes it the loaded set, as a
    /// bank-load event does.
    /// </summary>
    /// <exception cref="InvalidOperationException">The render keeping a footprint has begun: what it read no longer holds.</exception>
    internal void Install(MusicDataSet? dataSet)
    {
        if (footprint is { Begun: true })
            throw new InvalidOperationException("A bank loaded after the render keeping its footprint began.");
        LoadBank(AudioAssetCatalogDefinitions.BankOf(dataSet));
        loadedDataSet = dataSet;
    }

    /// <summary>Installs one bank's upload and its decoded definitions, as the cartridge upload does.</summary>
    private void LoadBank(AudioBank bank)
    {
        Player.Uploads.Upload(assets.GetUpload(bank).Span);
        Player.Uploads.ApplyInstrumentDefinitions(assets.GetInstrumentBank(bank));
        Player.Uploads.ApplyMusicDefinitions(assets.GetMusicBank(bank), AudioAssetCatalogDefinitions.Get(bank).DataSet, assets.GetCompiledMusicBank(bank));
        Player.Uploads.ApplySoundEffectDefinitions(assets.SoundEffectImage);
        Player.SetSampleBank(assets.GetSampleBank(bank));
    }

    /// <summary>Bank loads and music commands precede the update's cycles; one after a tick is malformed.</summary>
    private static void RequireBeforeTicks(int ticks, AudioEvent audioEvent)
    {
        if (ticks != 0)
            throw new InvalidDataException($"{audioEvent} follows a driver tick; it must precede the update's ticks.");
    }

    /// <summary>Marks <paramref name="soundEffect"/>'s library as acting on a changed request at <paramref name="tick"/>'s poll.</summary>
    private static SoundClockStep<SoundEffectLibrary, byte> StartAt(SoundClockStep<SoundEffectLibrary, byte> tick,
        SoundRequestChecks<SoundEffectLibrary, byte> polled, SoundEffectId soundEffect)
    {
        // The emulated driver reads the request number the sound has in its library.
        SoundRequestCheck<byte> start = new SoundRequestCheck<byte>(new RequestedSound<byte>(checked((byte)SoundEffectCommands.Command(soundEffect))), Changed: true);
        SoundEffectLibrary started = soundEffect.Library;
        if (!SoundEffectLibraries.InQueueOrder.Contains(started))
            throw new ArgumentOutOfRangeException(nameof(soundEffect), started, "The tick's checks hold no check for this library.");
        return tick with
        {
            Checks = new SoundRequestChecks<SoundEffectLibrary, byte>(SoundEffectLibraries.InQueueOrder,
                library => library == started ? start : polled[library]),
        };
    }
}
