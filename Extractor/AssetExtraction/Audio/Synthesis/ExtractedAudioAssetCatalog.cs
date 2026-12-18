using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// Immutable collection of extracted SPC upload streams keyed by <see cref="AudioBank"/>.
/// The audio's cartridge data (#1693): the manifest names each upload by its cartridge address; loading maps it to the
/// bank identity once. Only the clip export and its checks read it; the assets hold the clips rendered from it.
/// </summary>
public sealed partial class ExtractedAudioAssetCatalog
{
    /// <summary>Opaque SPC upload bytes indexed by their original cartridge command address.</summary>
    private readonly IReadOnlyDictionary<AudioBank, byte[]> streams;
    /// <summary>Canonical replaceable PCM samples associated with each upload address.</summary>
    internal readonly IReadOnlyDictionary<AudioBank, ManagedPcmSampleBank> sampleBanks;
    /// <summary>Validated six-byte instrument definitions selected by each music upload.</summary>
    private readonly IReadOnlyDictionary<AudioBank, IReadOnlyList<AudioInstrumentMetadata>>
        instrumentBanks;
    /// <summary>Compiled track, phrase, and channel definitions for each music upload.</summary>
    private readonly IReadOnlyDictionary<AudioBank, AudioBankMetadata> musicBanks;
    /// <summary>Each music upload's compiled definition bytes by APU RAM address, compiled once at load.</summary>
    private readonly IReadOnlyDictionary<AudioBank, IReadOnlyDictionary<int, byte>> compiledMusicBanks;

    /// <summary>Retains the validated stream, sample, instrument, music, and SFX catalogs as one selected extraction.</summary>
    private ExtractedAudioAssetCatalog(ExtractedAudioAssetParts parts)
    {
        this.streams = parts.Streams;
        this.sampleBanks = parts.SampleBanks;
        this.instrumentBanks = parts.InstrumentBanks;
        this.musicBanks = parts.MusicBanks;
        this.compiledMusicBanks = parts.CompiledMusicBanks;
        SoundPrograms = parts.SoundPrograms;
        SoundLibraries = parts.SoundLibraries;
        SoundEffectImage = parts.SoundEffectImage;
    }

    /// <summary>The catalog of cartridge data decoded in memory (<see cref="SpcAudioAssetExtractor.Decode(CartridgeAddressSpace)"/>), validated as a loaded one is.</summary>
    /// <exception cref="InvalidDataException">The required bank identities, sample aliases, or authored definitions are invalid.</exception>
    internal static ExtractedAudioAssetCatalog Compile(ExtractedAudioAssets assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        return Build(assets.Manifest,
            entry => assets.Streams[entry.StreamFile],
            definition => (definition.WavFile, InstrumentSampleFormat.StockSampleRate, assets.Samples[definition.WavFile]));
    }

    /// <summary>
    /// Validates <paramref name="manifest"/> and every stream and sample it names, read by <paramref name="stream"/> and
    /// <paramref name="readSample"/>, which gives each sample's rate and PCM with where it was read from.
    /// </summary>
    internal static ExtractedAudioAssetCatalog Build(AudioAssetManifest manifest, Func<AudioUploadManifestEntry, byte[]> stream,
        Func<AudioCanonicalSampleMetadata, (string Where, int SampleRate, short[] Pcm)> readSample)
    {
        Dictionary<AudioBank, byte[]> loaded = [];
        foreach (AudioUploadManifestEntry entry in manifest.Uploads)
        {
            byte[] bytes = stream(entry);
            AudioBank uploadBank = AudioAssetCatalogDefinitions.ResolveSnesAddress(entry.SnesAddress).AudioSet;
            if (!loaded.TryAdd(uploadBank, bytes))
                throw new InvalidDataException($"Audio manifest repeats SNES upload address ${entry.SnesAddress:X6}.");
        }

        int[] missing = AudioAssetCatalogDefinitions.All
            .Where(definition => !loaded.ContainsKey(definition.AudioSet))
            .Select(definition => definition.SnesAddress)
            .ToArray();
        if (missing.Length != 0)
        {
            throw new InvalidDataException(
                $"Audio manifest omits required upload addresses: {string.Join(", ", missing.Select(address => $"${address:X6}"))}.");
        }
        Dictionary<string, ManagedPcmSample> canonicalSamples =
            LoadCanonicalSamples(manifest.CanonicalSamples, readSample);
        Dictionary<AudioBank, ManagedPcmSampleBank> banks = [];
        Dictionary<AudioBank, IReadOnlyList<AudioInstrumentMetadata>> instruments = [];
        Dictionary<AudioBank, AudioBankMetadata> musicBanks = [];
        Dictionary<AudioBank, IReadOnlyDictionary<int, byte>> compiledMusicBanks = [];
        foreach (AudioBankMetadata bank in manifest.Banks)
        {
            AudioUploadAssetDefinition definition = AudioAssetCatalogDefinitions.All.SingleOrDefault(
                candidate => candidate.SnesAddress == bank.SnesAddress)
                ?? throw new InvalidDataException(
                    $"Audio manifest contains unknown PCM bank address ${bank.SnesAddress:X6}.");
            if (bank.Name != definition.Name || bank.DataIndex != definition.DataIndex)
            {
                throw new InvalidDataException(
                    $"PCM bank ${bank.SnesAddress:X6} identity '{bank.Name}'/${bank.DataIndex:X2} " +
                    $"does not match '{definition.Name}'/${definition.DataIndex:X2}.");
            }
            Dictionary<int, ManagedPcmSample> sources = [];
            foreach (AudioSampleMetadata mapping in bank.Samples)
            {
                if (!canonicalSamples.TryGetValue(mapping.SampleId, out ManagedPcmSample? sample))
                {
                    throw new InvalidDataException(
                        $"Audio bank '{bank.Name}' source ${mapping.Source:X2} names unknown sample '{mapping.SampleId}'.");
                }
                if (!sources.TryAdd(mapping.Source, sample))
                    throw new InvalidDataException($"Audio bank '{bank.Name}' repeats source ${mapping.Source:X2}.");
            }
            Dictionary<int, int> loopEntries = [];
            foreach (AudioSampleMetadata mapping in bank.Samples)
            {
                // A non-looping WAV still has a native DIR loop address. A live
                // SRCN change can enter that address without keying on this WAV.
                // Explicit WAV loops (including replacements) retain their own entry.
                if (sources[mapping.Source].LoopSampleIndex.HasValue)
                    continue;
                AudioSampleMetadata[] targets = bank.Samples
                    .Where(candidate => candidate.StartAddress == mapping.LoopAddress).ToArray();
                if (targets.Length == 0)
                    continue;
                if (targets.Any(target => target.SampleId != targets[0].SampleId))
                    throw new InvalidDataException($"PCM bank '{bank.Name}' has ambiguous loop entry ${mapping.LoopAddress:X4}.");
                loopEntries.Add(mapping.Source, targets[0].Source);
            }
            if (!banks.TryAdd(definition.AudioSet, new ManagedPcmSampleBank(bank.Name, definition.AudioSet, sources, loopEntries)))
                throw new InvalidDataException($"Audio manifest repeats sample bank address ${bank.SnesAddress:X6}.");
            if (!instruments.TryAdd(definition.AudioSet, ValidateInstruments(bank)))
                throw new InvalidDataException($"Audio manifest repeats instrument bank address ${bank.SnesAddress:X6}.");
            IReadOnlyDictionary<int, byte> compiled = ValidateMusicBank(bank, definition.DataSet);
            if (!musicBanks.TryAdd(definition.AudioSet, bank))
                throw new InvalidDataException($"Audio manifest repeats music bank address ${bank.SnesAddress:X6}.");
            compiledMusicBanks.Add(definition.AudioSet, compiled);
        }
        int[] missingBanks = AudioAssetCatalogDefinitions.All
            .Where(definition => !banks.ContainsKey(definition.AudioSet))
            .Select(definition => definition.SnesAddress)
            .ToArray();
        if (missingBanks.Length != 0)
        {
            throw new InvalidDataException(
                $"Audio manifest omits required PCM banks: {string.Join(", ", missingBanks.Select(address => $"${address:X6}"))}.");
        }
        HashSet<string> referencedIds = banks.Values
            .SelectMany(bank => bank.Samples.Values)
            .Select(sample => sample.Id)
            .ToHashSet(StringComparer.Ordinal);
        string[] unreferenced = canonicalSamples.Keys
            .Where(id => !referencedIds.Contains(id))
            .ToArray();
        if (unreferenced.Length != 0)
        {
            throw new InvalidDataException(
                $"Audio manifest contains unreferenced canonical samples: {string.Join(", ", unreferenced)}.");
        }
        (IReadOnlyList<AudioSoundProgramMetadata> soundPrograms,
            IReadOnlyList<AudioSoundLibraryMetadata> soundLibraries) =
            ValidateSoundDefinitions(manifest);
        var soundEffectImage = new SpcSoundEffectImage(soundPrograms, soundLibraries);
        return new ExtractedAudioAssetCatalog(new ExtractedAudioAssetParts { Streams = loaded, SampleBanks = banks, InstrumentBanks = instruments, MusicBanks = musicBanks, CompiledMusicBanks = compiledMusicBanks, SoundPrograms = soundPrograms, SoundLibraries = soundLibraries, SoundEffectImage = soundEffectImage });
    }

    /// <summary>Returns the exact terminated upload stream of one bank.</summary>
    /// <exception cref="InvalidDataException"><paramref name="bank"/> is not a loaded bank.</exception>
    public ReadOnlyMemory<byte> GetUpload(AudioBank bank) =>
        streams.TryGetValue(bank, out byte[]? bytes)
            ? bytes
            : throw new InvalidDataException($"Audio references unmapped extracted upload {bank}.");

    /// <summary>Returns the replaceable PCM source map extracted by the same upload.</summary>
    /// <exception cref="InvalidDataException"><paramref name="bank"/> is not a loaded bank.</exception>
    public ManagedPcmSampleBank GetSampleBank(AudioBank bank) =>
        sampleBanks.TryGetValue(bank, out ManagedPcmSampleBank? samples)
            ? samples
            : throw new InvalidDataException($"Audio references unmapped PCM bank {bank}.");

    /// <summary>
    /// Returns the editable instrument table extracted after the corresponding opaque
    /// upload. The ordered records retain the SPC driver's native six-byte identities.
    /// </summary>
    /// <exception cref="InvalidDataException"><paramref name="bank"/> is not a loaded bank.</exception>
    public IReadOnlyList<AudioInstrumentMetadata> GetInstrumentBank(AudioBank bank) =>
        instrumentBanks.TryGetValue(bank, out IReadOnlyList<AudioInstrumentMetadata>? instruments)
            ? instruments
            : throw new InvalidDataException($"Audio references unmapped instrument bank {bank}.");

    /// <summary>Returns the decoded authored music definitions extracted by one upload.</summary>
    /// <exception cref="InvalidDataException"><paramref name="bank"/> is not a loaded bank.</exception>
    public AudioBankMetadata GetMusicBank(AudioBank bank) =>
        musicBanks.TryGetValue(bank, out AudioBankMetadata? music)
            ? music
            : throw new InvalidDataException($"Audio references unmapped music bank {bank}.");

    /// <summary>
    /// Returns the bytes one upload's music definitions compile to, by APU RAM address. They were
    /// compiled once when the catalog loaded; every load of the bank writes the same bytes.
    /// </summary>
    /// <exception cref="InvalidDataException"><paramref name="bank"/> is not a loaded bank.</exception>
    internal IReadOnlyDictionary<int, byte> GetCompiledMusicBank(AudioBank bank) =>
        compiledMusicBanks.TryGetValue(bank, out IReadOnlyDictionary<int, byte>? compiled)
            ? compiled
            : throw new InvalidDataException($"Audio references unmapped music bank {bank}.");

    /// <summary>Decoded, address-stable authored SFX channel programs.</summary>
    public IReadOnlyList<AudioSoundProgramMetadata> SoundPrograms { get; }

    /// <summary>Stable SFX command IDs and their compiled routing/allocation metadata.</summary>
    public IReadOnlyList<AudioSoundLibraryMetadata> SoundLibraries { get; }

    /// <summary>The SFX programs' encoded bytes and routes, compiled once at load and extracted by every bank load.</summary>
    internal SpcSoundEffectImage SoundEffectImage { get; }

    /// <summary>Orders every required instrument by native index and rejects duplicates or inconsistent noise markers.</summary>
    private static System.Collections.ObjectModel.ReadOnlyCollection<AudioInstrumentMetadata>
        ValidateInstruments(
        AudioBankMetadata bank)
    {
        if (bank.Instruments.Count != SpcDriverDefinitions.Ram.InstrumentCount)
        {
            throw new InvalidDataException(
                $"Audio bank '{bank.Name}' defines {bank.Instruments.Count} instruments; " +
                $"expected {SpcDriverDefinitions.Ram.InstrumentCount}.");
        }

        Dictionary<int, AudioInstrumentMetadata> byId = [];
        foreach (AudioInstrumentMetadata instrument in bank.Instruments)
        {
            if ((uint)instrument.Instrument >= SpcDriverDefinitions.Ram.InstrumentCount)
            {
                throw new InvalidDataException(
                    $"Audio bank '{bank.Name}' instrument {instrument.Instrument} is outside " +
                    $"0..{SpcDriverDefinitions.Ram.InstrumentCount - 1}.");
            }
            if (instrument.UsesNoise !=
                ((instrument.SourceOrNoiseRate & SpcDriverDefinitions.Instruments.NoiseMarker) != 0))
            {
                throw new InvalidDataException(
                    $"Audio bank '{bank.Name}' instrument {instrument.Instrument} has inconsistent " +
                    "usesNoise and sourceOrNoiseRate fields.");
            }
            if (!byId.TryAdd(instrument.Instrument, instrument))
            {
                throw new InvalidDataException(
                    $"Audio bank '{bank.Name}' repeats instrument {instrument.Instrument}.");
            }
        }

        var ordered = new AudioInstrumentMetadata[SpcDriverDefinitions.Ram.InstrumentCount];
        for (int instrument = 0; instrument < ordered.Length; instrument++)
        {
            if (!byId.TryGetValue(instrument, out AudioInstrumentMetadata? definition))
                throw new InvalidDataException($"Audio bank '{bank.Name}' omits instrument {instrument}.");
            ordered[instrument] = definition;
        }
        return Array.AsReadOnly(ordered);
    }

    /// <summary>Loads hashed mono PCM WAVs, validates rate and length, and rejects duplicate decoded sample/loop pairs.</summary>
    private static Dictionary<string, ManagedPcmSample> LoadCanonicalSamples(
        IReadOnlyList<AudioCanonicalSampleMetadata> definitions,
        Func<AudioCanonicalSampleMetadata, (string Where, int SampleRate, short[] Pcm)> read)
    {
        Dictionary<string, ManagedPcmSample> samples = new(StringComparer.Ordinal);
        HashSet<string> logicalContent = new(StringComparer.Ordinal);
        foreach (AudioCanonicalSampleMetadata definition in definitions)
        {
            (string path, int sampleRate, short[] pcm) = read(definition);
            if (sampleRate != definition.SampleRate || pcm.Length != definition.SampleCount)
            {
                throw new InvalidDataException(
                    $"PCM sample '{path}' is {sampleRate} Hz/{pcm.Length} samples; manifest declares " +
                    $"{definition.SampleRate} Hz/{definition.SampleCount} samples.");
            }
            var sample = new ManagedPcmSample(
                definition.Id, sampleRate, pcm, definition.LoopSampleIndex);
            if (!samples.TryAdd(definition.Id, sample))
                throw new InvalidDataException($"Audio manifest repeats canonical sample ID '{definition.Id}'.");
            byte[] pcmBytes = new byte[checked(pcm.Length * sizeof(short))];
            Buffer.BlockCopy(pcm, 0, pcmBytes, 0, pcmBytes.Length);
            string signature = $"{sampleRate}:{definition.LoopSampleIndex?.ToString() ?? "-"}:" +
                Convert.ToHexString(Sha256Hash.HashData(pcmBytes));
            if (!logicalContent.Add(signature))
            {
                throw new InvalidDataException(
                    $"Canonical sample '{definition.Id}' duplicates another WAV/loop pair instead of aliasing it.");
            }
        }
        return samples;
    }

    /// <summary>Checks stable track, phrase, and program addresses, then compiles an authored SPC music bank.</summary>
    /// <returns>The bank's compiled definition bytes by APU RAM address.</returns>
    /// <param name="bank">The bank's extracted music.</param>
    /// <param name="dataSet">The music data set the bank uploads, which numbers its songs; none for the driver's own upload.</param>
    private static IReadOnlyDictionary<int, byte> ValidateMusicBank(AudioBankMetadata bank, MusicDataSet? dataSet)
    {
        if (bank.TrackPointers is null || bank.MusicTracks is null ||
            bank.MusicPhrases is null || bank.MusicPrograms is null)
            throw new InvalidDataException($"Audio bank '{bank.Name}' has an incomplete music catalog.");
        int playingSlots = bank.TrackPointers.Count(pointer => pointer != 0);
        if (playingSlots != bank.MusicTracks.Count)
        {
            throw new InvalidDataException(
                $"Audio bank '{bank.Name}' has {playingSlots} track slots that play a song but " +
                $"{bank.MusicTracks.Count} decoded tracks.");
        }
        // Phrases and programs are named by their place among the bank's in their slots' order, never by a slot (#2548).
        Dictionary<string, AudioMusicPhraseMetadata> phrases = new(StringComparer.Ordinal);
        for (int place = 0; place < bank.MusicPhrases.Count; place++)
        {
            AudioMusicPhraseMetadata phrase = bank.MusicPhrases[place];
            if (phrase.Id != SpcMusicDefinitionCodec.PhraseId(bank.DataIndex, place) ||
                (place > 0 && phrase.Address <= bank.MusicPhrases[place - 1].Address) || !phrases.TryAdd(phrase.Id, phrase))
                throw new InvalidDataException($"Audio bank '{bank.Name}' has invalid phrase identity '{phrase.Id}'.");
        }
        Dictionary<int, AudioMusicProgramMetadata> programs = [];
        for (int place = 0; place < bank.MusicPrograms.Count; place++)
        {
            AudioMusicProgramMetadata program = bank.MusicPrograms[place];
            if (program.Id != SpcMusicDefinitionCodec.ProgramId(bank.DataIndex, place) || !programs.TryAdd(program.Address, program) ||
                (place > 0 && program.Address <= bank.MusicPrograms[place - 1].Address))
                throw new InvalidDataException($"Audio bank '{bank.Name}' has invalid program identity '{program.Id}'.");
        }
        var songs = new HashSet<MusicTrack>();
        foreach (AudioMusicTrackMetadata track in bank.MusicTracks)
        {
            if (!songs.Add(track.Song) || track.Address != bank.TrackPointers[MusicTrackNumbers.Number(dataSet, track.Song)])
                throw new InvalidDataException($"Audio bank '{bank.Name}' has invalid track '{track.Song}'.");
            _ = SpcMusicDefinitionCodec.EncodeTrack(track, phrases);
        }
        foreach (AudioMusicProgramMetadata program in bank.MusicPrograms)
        {
            _ = SpcMusicDefinitionCodec.EncodeProgram(program);
            foreach (AudioMusicInstructionMetadata instruction in program.Instructions)
            {
                if (instruction.Opcode != SpcMusicDefinitionCodec.EffectOpcode(SpcMusicEffect.CallPattern))
                    continue;
                int target = unchecked(
                    LittleEndianBytes.Word(instruction.Arguments[0], instruction.Arguments[1]));
                if (!programs.ContainsKey(target))
                {
                    throw new InvalidDataException(
                        $"Music program '{program.Id}' calls missing program ${target:X4}.");
                }
            }
        }
        return SpcMusicDefinitionCodec.CompileBank(bank);
    }

    /// <summary>
    /// Validates bounded SFX program slots and each library's fixed command routing and voice
    /// allocation; <see cref="SpcSoundEffectImage"/> then encodes the programs into their slots.
    /// </summary>
    private static SoundDefinitionMetadata ValidateSoundDefinitions(
        AudioAssetManifest manifest)
    {
        if (manifest.SoundPrograms is null)
            throw new InvalidDataException("Audio manifest has no decoded sound-program catalog.");
        if (manifest.SoundLibraries is null)
            throw new InvalidDataException("Audio manifest has no sound-library catalog.");
        Dictionary<string, AudioSoundProgramMetadata> programsById = new(StringComparer.Ordinal);
        HashSet<int> addresses = [];
        foreach (AudioSoundProgramMetadata program in manifest.SoundPrograms)
        {
            if (string.IsNullOrWhiteSpace(program.Id))
                throw new InvalidDataException("Audio manifest contains a sound program with no stable ID.");
            if (!programsById.TryAdd(program.Id, program))
                throw new InvalidDataException($"Audio manifest repeats sound program ID '{program.Id}'.");
            if (!addresses.Add(program.Address))
                throw new InvalidDataException($"Audio manifest repeats sound program address ${program.Address:X4}.");
            if (program.ByteCapacity <= 0 || program.Address + program.ByteCapacity > SpcDriverDefinitions.ApuRamSize)
            {
                throw new InvalidDataException(
                    $"Audio sound program '{program.Id}' has invalid fixed slot " +
                    $"${program.Address:X4}+{program.ByteCapacity}.");
            }
        }

        if (manifest.SoundLibraries.Count != SuperMetroid.Core.Audio.SoundEffectLibraries.Count)
        {
            throw new InvalidDataException(
                $"Audio manifest defines {manifest.SoundLibraries.Count} SFX libraries; " +
                $"expected {SuperMetroid.Core.Audio.SoundEffectLibraries.Count}.");
        }
        if (!manifest.SoundLibraries.Select(library => library.Library).SequenceEqual(SoundLibraryNumbers.InNumberOrder.Select(SoundLibraryNumbers.Number)))
            throw new InvalidDataException("Audio manifest does not list each SFX library once, in number order.");
        foreach (AudioSoundLibraryMetadata library in manifest.SoundLibraries)
        {
            if (library.Effects is null)
                throw new InvalidDataException($"Audio SFX library {library.Library} has no effect list.");
            SoundEffectLibrary soundLibrary = SoundLibraryNumbers.Decode(library.Library);
            int commandCount = SpcSoundEffectTables.CommandCount(soundLibrary);
            if (library.Effects.Count != commandCount)
            {
                throw new InvalidDataException(
                    $"Audio SFX library {library.Library} defines {library.Effects.Count} effects; " +
                    $"expected {commandCount}.");
            }
            for (int effectIndex = 0; effectIndex < library.Effects.Count; effectIndex++)
            {
                AudioSoundEffectMetadata effect = library.Effects[effectIndex];
                if (effect.ChannelPrograms is null)
                    throw new InvalidDataException($"Audio effect '{effect.Id}' has no channel-program list.");
                int command = effectIndex + 1;
                string id = $"sfx-{library.Library}-{command:x2}";
                if (effect.Command != command || effect.Id != id ||
                    effect.StreamPointer != SpcSoundEffectTables.StreamPointer(soundLibrary, command) ||
                    effect.Policy != SpcSoundEffectTables.PolicyKey(soundLibrary, command))
                {
                    throw new InvalidDataException(
                        $"Audio effect {library.Library}:${command:X2} changes compiled identity, " +
                        "routing pointer, or voice-allocation configuration.");
                }
                int channelCount = SpcSoundEffectTables.VoiceCount(soundLibrary, effect.Policy);
                if (effect.ChannelPrograms.Count != channelCount)
                {
                    throw new InvalidDataException(
                        $"Audio effect '{effect.Id}' names {effect.ChannelPrograms.Count} channel programs; " +
                        $"its compiled allocation requires {channelCount}.");
                }
                foreach (string programId in effect.ChannelPrograms)
                {
                    if (!programsById.ContainsKey(programId))
                    {
                        throw new InvalidDataException(
                            $"Audio effect '{effect.Id}' references unknown sound program '{programId}'.");
                    }
                }
            }
        }
        return new SoundDefinitionMetadata(Array.AsReadOnly(manifest.SoundPrograms.ToArray()),
            Array.AsReadOnly(manifest.SoundLibraries.ToArray()));
    }
}
