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
