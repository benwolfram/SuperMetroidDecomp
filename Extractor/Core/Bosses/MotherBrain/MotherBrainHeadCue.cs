namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>A gameplay cue of Mother Brain's brain animations.</summary>
internal abstract partial record MotherBrainHeadCue
{
    /// <summary>Closes the hierarchy to the cues declared here.</summary>
    private MotherBrainHeadCue()
    {
    }

    /// <summary>Requests a sound: a roar, an attack cry or the onion rings.</summary>
    /// <param name="Effect">The sound requested.</param>
    internal sealed partial record PlaySound(SoundEffectId Effect) : MotherBrainHeadCue
    {
    }

    /// <summary>Lobs a bomb with its afterburn count.</summary>
    /// <param name="Afterburns">The afterburn count the bomb lobs with.</param>
    internal sealed partial record SpawnBomb(int Afterburns) : MotherBrainHeadCue
    {
    }

    /// <summary>A cue that signals what it does and carries nothing else.</summary>
    /// <param name="Kind">What the cue does.</param>
    internal sealed partial record Signal(MotherBrainHeadCueKind Kind) : MotherBrainHeadCue
    {
    }

    /// <summary>A cue that carries no values.</summary>
    internal static MotherBrainHeadCue Of(MotherBrainHeadCueKind kind) => new Signal(kind);

    /// <summary>Requests <paramref name="sound"/>.</summary>
    internal static MotherBrainHeadCue Sound(SoundEffectId sound) => new PlaySound(sound);

    /// <summary>Lobs a bomb with <paramref name="afterburns"/> afterburns.</summary>
    internal static MotherBrainHeadCue Bomb(int afterburns) => new SpawnBomb(afterburns);
}
