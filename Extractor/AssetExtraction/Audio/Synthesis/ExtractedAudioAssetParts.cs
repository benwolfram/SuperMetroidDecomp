namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>The extracted audio streams, sample banks, metadata and identity an audio asset catalog is built from (#633).</summary>
internal sealed partial record ExtractedAudioAssetParts
{
    /// <summary>Streams.</summary>
    public required IReadOnlyDictionary<AudioBank, byte[]> Streams { get; init; }

    /// <summary>Sample banks.</summary>
    public required IReadOnlyDictionary<AudioBank, ManagedPcmSampleBank> SampleBanks { get; init; }

    /// <summary>Instrument banks.</summary>
    public required IReadOnlyDictionary<AudioBank, IReadOnlyList<AudioInstrumentMetadata>> InstrumentBanks { get; init; }

    /// <summary>Music banks.</summary>
    public required IReadOnlyDictionary<AudioBank, AudioBankMetadata> MusicBanks { get; init; }

    /// <summary>Each music bank's compiled definition bytes by APU RAM address.</summary>
    public required IReadOnlyDictionary<AudioBank, IReadOnlyDictionary<int, byte>> CompiledMusicBanks { get; init; }

    /// <summary>Decoded, address-stable authored SFX channel programs.</summary>
    public required IReadOnlyList<AudioSoundProgramMetadata> SoundPrograms { get; init; }

    /// <summary>Stable SFX command IDs and their compiled routing/allocation metadata.</summary>
    public required IReadOnlyList<AudioSoundLibraryMetadata> SoundLibraries { get; init; }

    /// <summary>The SFX programs' encoded bytes and routes.</summary>
    public required SpcSoundEffectImage SoundEffectImage { get; init; }
}
