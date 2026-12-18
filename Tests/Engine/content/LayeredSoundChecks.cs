using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>
/// Checks of the sounds a library loads: Ogg Vorbis files, one that says where it loops going on from there over and
/// over; and a sound with others numbered beside it played as all of them together, each looping on its own (an old
/// game's channels), one with none beside it played as itself; and a player's MSU-1 track or WAV file beside a sound
/// played in its place, looping where the sound loops and the track gives a loop.
/// </summary>
public sealed class LayeredSoundChecks
{
    /// <summary>
    /// A sound of the fixtures folder: 100 frames of a tone at 48 kHz, as the asset extractor encodes a sound (#4081),
    /// <c>tone.ogg</c> played once and <c>tone-loops-from-40.ogg</c> saying in its comments that it loops from frame 40.
    /// </summary>
    public static byte[] Fixture(string name) =>
        File.ReadAllBytes(ProjectSettings.GlobalizePath($"res://engine_tests/content/fixtures/{name}"));

    [Check]
    public void ASoundWithLayersBesideItIsThemAllTogether()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/hum.1.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/hum.2.ogg", Fixture("tone-loops-from-40.ogg"));

        AudioStream sound = assets.Library.LoadSound("sounds/hum.ogg");

        Expect.True(sound is AudioStreamSynchronized);
        var together = (AudioStreamSynchronized)sound;
        Expect.Equal(3, together.StreamCount);
        for (int layer = 0; layer < 3; layer++)
            Expect.True(together.GetSyncStream(layer) is AudioStreamOggVorbis { Loop: true });
    }

    [Check]
    public void ASoundGivenAsAListOfLayersIsThemAllTogether()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/hum.1.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/caves/hum.0.ogg", Fixture("tone.ogg"))
            .With("sounds/caves/hum.layers.json", """{ "layers": ["sounds/caves/hum.0.ogg", "sounds/hum.1.ogg"] }""");

        AudioStream sound = assets.Library.LoadSound("sounds/caves/hum.ogg");

        Expect.True(sound is AudioStreamSynchronized);
        var together = (AudioStreamSynchronized)sound;
        Expect.Equal(2, together.StreamCount);
        Expect.True(together.GetSyncStream(0) is AudioStreamOggVorbis { Loop: false });
        Expect.True(together.GetSyncStream(1) is AudioStreamOggVorbis { Loop: true });
    }

    [Check]
    public void ASoundListedAsOneLayerIsThatLayer()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/beep.ogg", Fixture("tone.ogg"))
            .With("sounds/caves/beep.layers.json", """{ "layers": ["sounds/beep.ogg"] }""");

        Expect.True(assets.Library.LoadSound("sounds/caves/beep.ogg") is AudioStreamOggVorbis);
    }

    [Check]
    public void ASoundThatIsBothAFileAndAListIsAnError()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/beep.ogg", Fixture("tone.ogg"))
            .With("sounds/beep.layers.json", """{ "layers": ["sounds/beep.ogg"] }""");

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("sounds/beep.ogg"));
    }

    [Check]
    public void ASoundWithNoLayersBesideItIsItself()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", Fixture("tone.ogg"));

        AudioStream sound = assets.Library.LoadSound("sounds/beep.ogg");

        Expect.True(sound is AudioStreamOggVorbis);
    }

    [Check]
    public void ASoundThatSaysNothingOfALoopIsPlayedOnce()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", Fixture("tone.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadSound("sounds/beep.ogg");

        Expect.False(sound.Loop);
        Expect.Equal(100, (int)Math.Round(sound.GetLength() * 48000));
    }

    [Check]
    public void ASoundThatSaysWhereItLoopsGoesBackToThatFrame()
    {
        using var assets = new TempAssets().WithBytes("sounds/hum.ogg", Fixture("tone-loops-from-40.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadSound("sounds/hum.ogg");

        Expect.True(sound.Loop);
        // Godot's player goes back to the frame the offset's seconds make, rounded down.
        Expect.Equal(40L, (long)(sound.LoopOffset * 48000));
    }

    [Check]
    public void TheHeadersGiveTheRateAndTheLoop()
    {
        OggVorbisHeaders looping = OggVorbisHeaders.Read(Fixture("tone-loops-from-40.ogg"));
        OggVorbisHeaders once = OggVorbisHeaders.Read(Fixture("tone.ogg"));

        Expect.Equal(48000, looping.SampleRate);
        Expect.Equal(40L, looping.LoopStart);
        Expect.Equal(null, once.LoopStart);
    }

    [Check]
    public void MusicThatLoopsWithNoLoopInItsFileLoopsFromItsStart()
    {
        using var assets = new TempAssets().WithBytes("music/theme.ogg", Fixture("tone.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadMusic("music/theme.ogg", loops: true);

        Expect.True(sound.Loop);
        Expect.Equal(0.0, sound.LoopOffset);
    }

    [Check]
    public void MusicThatLoopsGoesBackToTheFrameItsFileGives()
    {
        using var assets = new TempAssets().WithBytes("music/theme.ogg", Fixture("tone-loops-from-40.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadMusic("music/theme.ogg", loops: true);

        Expect.True(sound.Loop);
        Expect.Equal(40L, (long)(sound.LoopOffset * 48000));
    }

    [Check]
    public void MusicPlayedOnceIsPlayedOnceWhateverItsFileSays()
    {
        using var assets = new TempAssets().WithBytes("music/fanfare.ogg", Fixture("tone-loops-from-40.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadMusic("music/fanfare.ogg", loops: false);

        Expect.False(sound.Loop);
    }

    /// <summary>An MSU-1 track of <paramref name="frames"/> silent frames, saying it loops from <paramref name="loopStart"/>.</summary>
    private static byte[] Msu1Track(int frames, uint loopStart)
    {
        var file = new byte[8 + frames * 4];
        "MSU1"u8.CopyTo(file);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(4), loopStart);
        return file;
    }

    [Check]
    public void MusicTellsWhetherAPlayersTrackLiesBesideIt()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone.ogg"))
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 120))
            .WithBytes("music/theme.ogg", Fixture("tone.ogg"));

        Expect.True(assets.Library.HasPlayersTrack("music/hum.ogg"));
        Expect.False(assets.Library.HasPlayersTrack("music/theme.ogg"));
    }

    /// <summary>The music's own file says nothing of a loop: whether it loops is the game's to say (#4781).</summary>
    [Check]
    public void AnMsu1TrackBesideMusicThatLoopsIsPlayedInItsPlaceLoopingFromItsOwnFrame()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone.ogg"))
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 120));

        var sound = (AudioStreamWav)assets.Library.LoadMusic("music/hum.ogg", loops: true);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
        Expect.Equal(120, sound.LoopBegin);
        Expect.Equal(300, sound.LoopEnd);
        Expect.Equal(44100, sound.MixRate);
        Expect.True(sound.Stereo);
        Expect.Equal(AudioStreamWav.FormatEnum.Format16Bits, sound.Format);
        Expect.Equal(1200, sound.Data.Length);
    }

    /// <summary>A pack's one-shot track may give a loop past its end (Nova pasta's item fanfare, #4780): it is never read.</summary>
    [Check]
    public void AnMsu1TrackForMusicPlayedOnceIsPlayedOnceWhateverItsHeaderSays()
    {
        using var assets = new TempAssets()
            .WithBytes("music/fanfare.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/fanfare.pcm", Msu1Track(frames: 300, loopStart: 918749));

        var sound = (AudioStreamWav)assets.Library.LoadMusic("music/fanfare.ogg", loops: false);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Disabled, sound.LoopMode);
        Expect.Equal(1200, sound.Data.Length);
    }

    [Check]
    public void AnMsu1TrackForMusicThatLoopsThatLoopsFromPastItsEndIsAnError()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone.ogg"))
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 300));

        Expect.Throws<ContentException>(() => assets.Library.LoadMusic("music/hum.ogg", loops: true));
    }

    [Check]
    public void AnMsu1TrackIsPlayedWithNoFileOfTheGamesBesideIt()
    {
        using var assets = new TempAssets().WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 0));

        var sound = (AudioStreamWav)assets.Library.LoadMusic("music/hum.ogg", loops: true);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
    }

    /// <summary>
    /// A WAV file of <paramref name="frames"/> silent 16-bit stereo frames at 44100 Hz, with a loop marker from
    /// <paramref name="loopStart"/> to its last frame where one is given.
    /// </summary>
    private static byte[] Wav(int frames, int? loopStart)
    {
        using var file = new MemoryStream();
        using var writer = new BinaryWriter(file);
        writer.Write("RIFF"u8);
        writer.Write(0);
        writer.Write("WAVE"u8);
        writer.Write("fmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)2);
        writer.Write(44100);
        writer.Write(44100 * 4);
        writer.Write((short)4);
        writer.Write((short)16);
        if (loopStart is { } start)
        {
            writer.Write("smpl"u8);
            writer.Write(36 + 24);
            for (int field = 0; field < 7; field++)
                writer.Write(0);
            writer.Write(1);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);
            writer.Write(start);
            writer.Write(frames - 1);
            writer.Write(0);
            writer.Write(0);
        }

        writer.Write("data"u8);
        writer.Write(frames * 4);
        writer.Write(new byte[frames * 4]);
        writer.Flush();
        byte[] bytes = file.ToArray();
        System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(4), bytes.Length - 8);
        return bytes;
    }

    [Check]
    public void AWavFileWithALoopMarkerBesideMusicThatLoopsLoopsFromItsMarker()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone.ogg"))
            .WithBytes("music/hum.wav", Wav(frames: 300, loopStart: 120));

        var sound = (AudioStreamWav)assets.Library.LoadMusic("music/hum.ogg", loops: true);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
        Expect.Equal(120, sound.LoopBegin);
        Expect.Equal(AudioStreamWav.FormatEnum.Format16Bits, sound.Format);
        Expect.True(sound.Stereo);
        Expect.Equal(44100, sound.MixRate);
        Expect.Equal(1200, sound.Data.Length);
    }

    [Check]
    public void AWavFileWithNoLoopMarkerBesideMusicThatLoopsLoopsWhole()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone.ogg"))
            .WithBytes("music/hum.wav", Wav(frames: 300, loopStart: null));

        var sound = (AudioStreamWav)assets.Library.LoadMusic("music/hum.ogg", loops: true);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
        Expect.Equal(0, sound.LoopBegin);
        Expect.Equal(300, sound.LoopEnd);
    }

    [Check]
    public void AWavFileForMusicPlayedOnceIsPlayedOnceWhateverItsMarkerSays()
    {
        using var assets = new TempAssets()
            .WithBytes("music/fanfare.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/fanfare.wav", Wav(frames: 300, loopStart: 120));

        var sound = (AudioStreamWav)assets.Library.LoadMusic("music/fanfare.ogg", loops: false);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Disabled, sound.LoopMode);
    }

    [Check]
    public void MusicWithBothAnMsu1TrackAndAWavFileBesideItIsAnError()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone.ogg"))
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 0))
            .WithBytes("music/hum.wav", Wav(frames: 300, loopStart: null));

        Expect.Throws<ContentException>(() => assets.Library.LoadMusic("music/hum.ogg", loops: true));
    }

    [Check]
    public void AFileThatIsNoOggVorbisSoundIsAnError()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", "RIFF...."u8.ToArray());

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("sounds/beep.ogg"));
    }
}
