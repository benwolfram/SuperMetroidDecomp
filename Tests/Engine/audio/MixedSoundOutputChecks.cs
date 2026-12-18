using Engine.Audio;
using Engine.Tests.Content;
using Godot;

namespace Engine.Tests.Audio;

/// <summary>Checks of the sound output a recording mixes itself: what it plays is in its mix, and a sound that ends stops.</summary>
public sealed class MixedSoundOutputChecks
{
    [Check]
    public void ASoundPlayedIsInTheMixUntilItEnds()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        var output = new MixedSoundOutput();
        output.Play("player", assets.Library.LoadSound("sounds/beep.ogg"));

        // The fixture is 100 frames of a tone: the first 200 frames of the mix hold it, the next are silent.
        var first = new short[400];
        output.Mix(200, first);
        var after = new short[400];
        output.Mix(200, after);

        Expect.True(first.Take(200).Any(sample => sample != 0));
        Expect.True(after.All(sample => sample == 0));
    }

    [Check]
    public void MusicTheGameMadeItselfPlaysAtTheMusicsVolumeNotTheSounds()
    {
        using var assets = new TempAssets().WithBytes("sounds/theme.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        short[] Mixed(bool music, float musicVolume, float soundVolume)
        {
            var output = new MixedSoundOutput();
            output.SetVolumes(musicVolume, soundVolume);
            output.Play("title", assets.Library.LoadSound("sounds/theme.ogg"), music);
            var mix = new short[200];
            output.Mix(100, mix);
            return mix;
        }

        Expect.True(Mixed(music: true, musicVolume: 0, soundVolume: 1).All(sample => sample == 0));
        Expect.True(Mixed(music: true, musicVolume: 1, soundVolume: 0).Any(sample => sample != 0));
        Expect.True(Mixed(music: false, musicVolume: 1, soundVolume: 0).All(sample => sample == 0));
    }

    [Check]
    public void ASoundGivenAGainIsHeardThatMuchLouder()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        short[] Mixed(float gain)
        {
            var output = new MixedSoundOutput();
            output.Play("player", assets.Library.LoadSound("sounds/beep.ogg"), gain: gain);
            var mix = new short[200];
            output.Mix(100, mix);
            return mix;
        }

        short[] plain = Mixed(1), louder = Mixed(2);
        int at = Array.FindIndex(plain, sample => Math.Abs((int)sample) > 100);
        Expect.True(at >= 0);
        Expect.True(Math.Abs(louder[at] - 2 * plain[at]) <= 2);
    }

    [Check]
    public void AChannelsGainChangedAsItPlaysIsHeardSoFromThenOn()
    {
        using var assets = new TempAssets().WithBytes("sounds/hum.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"));
        short[] Mixed(float later)
        {
            var output = new MixedSoundOutput();
            output.Play("player", assets.Library.LoadSound("sounds/hum.ogg"), gain: 2);
            var first = new short[200];
            output.Mix(100, first);
            output.SetGain("player", later);
            var then = new short[200];
            output.Mix(100, then);
            return [.. first, .. then];
        }

        short[] kept = Mixed(2), halved = Mixed(1);
        Expect.True(kept.Take(200).SequenceEqual(halved.Take(200)));
        int at = Array.FindIndex(kept, 200, sample => Math.Abs((int)sample) > 100);
        Expect.True(at >= 200);
        Expect.True(Math.Abs(kept[at] - 2 * halved[at]) <= 2);
    }

    [Check]
    public void ASoundPlayedFromPartWayInIsHeardFromThere()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        int LastHeard(double from)
        {
            var output = new MixedSoundOutput();
            output.Play("player", assets.Library.LoadSound("sounds/beep.ogg"), from: from);
            var mix = new short[400];
            output.Mix(200, mix);
            return Array.FindLastIndex(mix, sample => sample != 0) / 2;
        }

        // The fixture is 100 frames of a tone: from 50 frames in, it ends 50 frames sooner.
        int whole = LastHeard(0), rest = LastHeard(50.0 / MixedSoundOutput.SampleRate);
        Expect.True(whole >= 90);
        Expect.True(rest > 0 && Math.Abs(whole - rest - 50) <= 4);
    }

    [Check]
    public void StoppingTheChannelsLeavesTheMusic()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/theme.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"));
        var output = new MixedSoundOutput();
        output.Play("player", assets.Library.LoadSound("sounds/hum.ogg"));
        output.PlayMusic(assets.Library.LoadSound("music/theme.ogg"), null);
        var both = new short[200];
        output.Mix(100, both);

        output.StopChannel("player");
        var music = new short[200];
        output.Mix(100, music);
        output.PlayMusic(null, null);
        var none = new short[200];
        output.Mix(100, none);

        Expect.True(music.Any(sample => sample != 0));
        Expect.True(both.Zip(music).Any(pair => pair.First != pair.Second));
        Expect.True(none.All(sample => sample == 0));
    }

    [Check]
    public void TheMusicsSoundEffectsPlayAtTheSoundsVolumeAndOutlastStoppedChannels()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/blasts.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/theme.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"));
        MixedSoundOutput Playing(float music, float sounds)
        {
            var output = new MixedSoundOutput();
            output.SetVolumes(music, sounds);
            output.PlayMusic(assets.Library.LoadSound("music/theme.ogg"), assets.Library.LoadSound("sounds/blasts.ogg"));
            return output;
        }

        short[] Mixed(MixedSoundOutput output)
        {
            var mix = new short[200];
            output.Mix(100, mix);
            return mix;
        }

        // The music and its sound effects are the same fixture: either alone at full mixes the same.
        short[] soundEffectsAlone = Mixed(Playing(0, 1));
        short[] musicAlone = Mixed(Playing(1, 0));
        MixedSoundOutput stopped = Playing(0, 1);
        stopped.StopChannel("player");

        Expect.True(soundEffectsAlone.Any(sample => sample != 0));
        Expect.True(soundEffectsAlone.SequenceEqual(musicAlone));
        Expect.True(Mixed(Playing(0, 0)).All(sample => sample == 0));
        Expect.True(Mixed(stopped).SequenceEqual(soundEffectsAlone));
    }

    [Check]
    public void TheMusicAndTheSoundsPlayAtTheirOwnVolumes()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/theme.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"));
        short[] Mixed(float music, float sounds, bool withMusic, bool withSound)
        {
            var output = new MixedSoundOutput();
            output.SetVolumes(music, sounds);
            if (withSound)
                output.Play("player", assets.Library.LoadSound("sounds/hum.ogg"));
            if (withMusic)
                output.PlayMusic(assets.Library.LoadSound("music/theme.ogg"), null);
            var mix = new short[200];
            output.Mix(100, mix);
            return mix;
        }

        short[] fullSound = Mixed(1, 1, withMusic: false, withSound: true);
        short[] halfSound = Mixed(1, 0.5f, withMusic: false, withSound: true);
        Expect.True(fullSound.Any(sample => sample != 0));
        Expect.True(fullSound.Zip(halfSound).All(pair => Math.Abs(pair.First / 2.0 - pair.Second) <= 1), "the sounds at half volume are half as loud");

        // The music's volume leaves the sounds alone, and silences the music at none.
        Expect.True(Mixed(0, 0.5f, withMusic: false, withSound: true).SequenceEqual(halfSound), "the music's volume does not touch the sounds");
        Expect.True(Mixed(0, 1, withMusic: true, withSound: false).All(sample => sample == 0), "music at no volume is silent");
    }

    [Check]
    public void AChannelPannedIsMixedAsGodotsPannerPansIt()
    {
        using var assets = new TempAssets().WithBytes("sounds/hum.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"));
        short[] Mixed(float? pan)
        {
            var output = new MixedSoundOutput();
            if (pan is { } set)
                output.SetPan("player", set);
            output.Play("player", assets.Library.LoadSound("sounds/hum.ogg"));
            var mix = new short[200];
            output.Mix(100, mix);
            return mix;
        }

        short[] plain = Mixed(null);
        short[] right = Mixed(1);
        short[] left = Mixed(-1);
        Expect.True(plain.Any(sample => sample != 0));
        Expect.True(Mixed(0).SequenceEqual(plain), "a channel at the middle is mixed as it is");

        // All the way to one side, that side has both halves of the sound and the other none.
        for (int frame = 0; frame < 100; frame++)
        {
            int both = plain[frame * 2] + plain[frame * 2 + 1];
            Expect.Equal((short)0, right[frame * 2]);
            Expect.True(Math.Abs(both - right[frame * 2 + 1]) <= 1, $"frame {frame} right holds the whole sound");
            Expect.Equal((short)0, left[frame * 2 + 1]);
            Expect.True(Math.Abs(both - left[frame * 2]) <= 1, $"frame {frame} left holds the whole sound");
        }
    }

    [Check]
    public void AMixOfTheWrongLengthIsAnError()
    {
        var output = new MixedSoundOutput();

        Expect.Throws<ArgumentException>(() => output.Mix(100, new short[100]));
    }
}
