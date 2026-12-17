using Engine.Audio;
using Engine.Core;
using Engine.Shared;
using Engine.Tests.Content;
using Engine.Tests.Core;
using Godot;

namespace Engine.Tests.Audio;

/// <summary>Checks of where the director has each channel heard from: toward what made its sound, across the display.</summary>
public sealed class AudioDirectorChecks
{
    [Check]
    public void AChannelIsHeardFromWhereItsSoundsMakerStandsAcrossTheDisplay()
    {
        using var game = new StandInGame();
        game.Assets.WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        var output = new HeardPans();
        var director = new AudioDirector(game.Session, output);
        PixelRect shown = game.Session.Shown.RectOf(game.Session.Camera);
        var maker = new Maker { Position = PixelPosition.FromWhole(shown.Right, shown.Top) };

        game.Session.Sounds.Request("beep", channel: "enemies", from: maker);
        game.Session.Sounds.Request("beep", channel: "room");
        director.Step();
        Expect.Equal(1f, output.Pans["enemies"]);
        Expect.Equal(0f, output.Pans["room"]);

        // It is followed as it moves, a quarter of the way across being halfway to the left.
        maker.Position = PixelPosition.FromWhole(shown.Left + shown.Width / 4, shown.Top);
        director.Step();
        Expect.Equal(-0.5f, output.Pans["enemies"]);

        // Far past the edge it is all the way to that side, no further.
        maker.Position = PixelPosition.FromWhole(shown.Left - shown.Width * 3, shown.Top);
        director.Step();
        Expect.Equal(-1f, output.Pans["enemies"]);

        // A sound of no one place on the channel takes its place, heard as it is.
        game.Session.Sounds.Request("beep", channel: "enemies");
        director.Step();
        Expect.Equal(0f, output.Pans["enemies"]);
    }

    [Check]
    public void SoundsMadeWithNothingToTakeThemKeepOnlyTheLastForEachChannel()
    {
        using var game = new StandInGame();
        game.Assets.WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        AudioStream beep = game.Session.Content.LoadSound("sounds/beep.ogg");
        for (int i = 0; i < 100; i++)
            game.Session.Sounds.PlayMade("buzz", beep);
        game.Session.Sounds.PlayMade("cry", beep, gain: 2);
        game.Session.Sounds.StopMade("buzz");

        var made = game.Session.Sounds.TakeMade();
        Expect.Equal(2, made.Count);
        Expect.Equal(("cry", 2f), (made[0].Channel, made[0].Gain));
        Expect.Equal("buzz", made[1].Channel);
        Expect.True(made[1].Sound is null);
    }

    [Check]
    public void AMadeChannelsGainChangeIsHeardAndASoundPlayedAfterItKeepsItsOwn()
    {
        using var game = new StandInGame();
        game.Assets.WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        AudioStream beep = game.Session.Content.LoadSound("sounds/beep.ogg");
        var output = new HeardPans();
        var director = new AudioDirector(game.Session, output);
        game.Session.Sounds.PlayMade("theme", beep, gain: 2);
        game.Session.Sounds.ChangeMadeGain("theme", 0.5f);
        game.Session.Sounds.ChangeMadeGain("cry", 3);
        game.Session.Sounds.PlayMade("cry", beep, gain: 4);
        director.Step();
        Expect.Equal(0.5f, output.Gains["theme"]);
        Expect.False(output.Gains.ContainsKey("cry"));
        Expect.Equal(0, game.Session.Sounds.TakeMadeGains().Count);
    }

    [Check]
    public void WithoutStereoEveryChannelIsHeardAsItIs()
    {
        using var game = new StandInGame();
        game.Assets.WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        var output = new HeardPans();
        var director = new AudioDirector(game.Session, output);
        PixelRect shown = game.Session.Shown.RectOf(game.Session.Camera);
        var maker = new Maker { Position = PixelPosition.FromWhole(shown.Right, shown.Top) };
        var definition = (StandInDefinition)game.Session.Definition;

        definition.Stereo = false;
        game.Session.Sounds.Request("beep", channel: "enemies", from: maker);
        director.Step();
        Expect.Equal(0f, output.Pans["enemies"]);

        definition.Stereo = true;
        director.Step();
        Expect.Equal(1f, output.Pans["enemies"]);
    }

    [Check]
    public void EachChannelOfThePlayersIsPannedOnABusOfItsOwnRemovedWithTheDirector()
    {
        using var game = new StandInGame();
        game.Assets.WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        var director = new AudioDirector(game.Session);
        TestRunner.Stage.AddChild(director);
        PixelRect shown = game.Session.Shown.RectOf(game.Session.Camera);
        var maker = new Maker { Position = PixelPosition.FromWhole(shown.Right, shown.Top) };

        game.Session.Sounds.Request("beep", channel: "enemies", from: maker);
        director.Step();
        string bus = director.GetNode<AudioStreamPlayer>("Channel0").Bus;
        int index = AudioServer.GetBusIndex(bus);
        Expect.True(index > 0);
        Expect.Equal(AudioServer.GetBusName(0), AudioServer.GetBusSend(index).ToString());
        Expect.Equal(1f, ((AudioEffectPanner)AudioServer.GetBusEffect(index, 0)).Pan);

        director.GetParent().RemoveChild(director);
        director.Free();
        Expect.Equal(-1, AudioServer.GetBusIndex(bus));
    }

    /// <summary>Something a sound is made by, standing wherever the check puts it.</summary>
    private sealed class Maker : ISoundSource
    {
        /// <inheritdoc/>
        public PixelPosition Position { get; set; }
    }

    /// <summary>An output that plays nothing and keeps the pan each channel was last given.</summary>
    private sealed class HeardPans : ISoundOutput
    {
        /// <summary>Each channel's pan, as last given.</summary>
        public Dictionary<string, float> Pans { get; } = [];

        /// <inheritdoc/>
        public void Play(string channel, AudioStream sound, bool music = false, float gain = 1, double from = 0)
        {
        }

        /// <inheritdoc/>
        public void SetGain(string channel, float gain) => Gains[channel] = gain;

        /// <summary>Each channel's gain, as last changed.</summary>
        public Dictionary<string, float> Gains { get; } = [];

        /// <inheritdoc/>
        public void SetPan(string channel, float pan) => Pans[channel] = pan;

        /// <inheritdoc/>
        public void StopChannel(string channel)
        {
        }

        /// <inheritdoc/>
        public void Stop(string channel)
        {
        }

        /// <inheritdoc/>
        public void PlayMusic(AudioStream? music, AudioStream? soundEffects)
        {
        }

        /// <inheritdoc/>
        public void SetVolumes(float music, float sounds)
        {
        }
    }
}
