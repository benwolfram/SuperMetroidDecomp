using Engine.Ui;

namespace Engine.Tests.Ui;

/// <summary>Checks of the sound a visor band makes as it closes.</summary>
public sealed class VisorSoundsChecks
{
    [Check]
    public void TheClosingSoundIsShort()
    {
        Expect.Equal(VisorSounds.Rate * 6 / 10, VisorSounds.ClosingSamples().Length);
    }

    [Check]
    public void TheClosingSoundIsHeardAndStaysUnderHalfOfFullScale()
    {
        foreach (short[] samples in new[] { VisorSounds.ClosingSamples() })
        {
            int peak = samples.Max(sample => Math.Abs((int)sample));
            Expect.True(peak > short.MaxValue / 8, $"heard: a peak of {peak}");
            Expect.True(peak <= short.MaxValue / 2, $"under half of full scale: a peak of {peak}");
        }
    }

    [Check]
    public void TheClosingSoundEndsInSilence()
    {
        foreach (short[] samples in new[] { VisorSounds.ClosingSamples() })
            Expect.True(samples[^200..].All(sample => sample == 0), "the last samples are silent, so the sound ends without a click");
    }
}
