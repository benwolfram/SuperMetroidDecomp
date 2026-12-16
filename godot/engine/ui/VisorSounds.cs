using Godot;

namespace Engine.Ui;

/// <summary>
/// The sound a visor band makes as it closes, made here rather than read from the game's sounds: a falling sweep
/// and a low tick, heard through an echo, softened and cut to seven bits, as the console's sound chip would give it.
/// The band opens to the item's own fanfare alone.
/// </summary>
public static class VisorSounds
{
    /// <summary>How many samples a second the sounds are made at.</summary>
    public const int Rate = 32000;

    private const float Loudness = 0.5f;

    /// <summary>One tone: when it starts and how long it lasts, in seconds; the notes it sweeps between; how loud; how much of each cycle is high.</summary>
    private readonly record struct Tone(float Start, float Length, int From, int To, float Amplitude, float Duty);

    private static AudioStreamWav? _closing;

    /// <summary>The closing sound, made once.</summary>
    public static AudioStreamWav Closing => _closing ??= Stream(ClosingSamples());

    /// <summary>The closing sound's samples.</summary>
    public static short[] ClosingSamples() => Finish(Render(
    [
        new Tone(0, 0.17f, 91, 67, 0.22f, 0.25f),
        new Tone(0.03f, 0.14f, 86, 62, 0.1f, 0.125f),
        new Tone(0.17f, 0.05f, 55, 50, 0.2f, 0.5f),
    ], 0.6f));

    /// <summary>The tones summed over <paramref name="seconds"/>, each a square wave that sweeps by its notes and fades out.</summary>
    private static float[] Render(IEnumerable<Tone> tones, float seconds)
    {
        var sound = new float[(int)(Rate * seconds)];
        foreach (Tone tone in tones)
        {
            int start = (int)(Rate * tone.Start), length = (int)(Rate * tone.Length);
            double from = Frequency(tone.From), to = Frequency(tone.To), phase = 0;
            for (int i = 0; i < length && start + i < sound.Length; i++)
            {
                double along = (double)i / length;
                phase += from * Math.Pow(to / from, along) / Rate;
                double envelope = Math.Min(1, i / (Rate * 0.002)) * Math.Pow(1 - along, 0.6);
                sound[start + i] += (float)(tone.Amplitude * envelope * (phase % 1 < tone.Duty ? 1 : -1));
            }
        }

        return sound;
    }

    /// <summary>The sound through an echo, softened, cut to seven bits and turned to sixteen-bit samples.</summary>
    private static short[] Finish(float[] sound)
    {
        int delay = (int)(Rate * 0.075);
        for (int i = delay; i < sound.Length; i++)
            sound[i] += sound[i - delay] * 0.35f;
        var samples = new short[sound.Length];
        float soft = 0;
        for (int i = 0; i < sound.Length; i++)
        {
            soft += (sound[i] - soft) * 0.45f;
            float cut = Math.Clamp(MathF.Round(soft * 64) / 64, -1, 1);
            samples[i] = (short)(cut * short.MaxValue * Loudness);
        }

        return samples;
    }

    private static double Frequency(int note) => 440 * Math.Pow(2, (note - 69) / 12.0);

    private static AudioStreamWav Stream(short[] samples)
    {
        var data = new byte[samples.Length * 2];
        Buffer.BlockCopy(samples, 0, data, 0, data.Length);
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = Rate, Stereo = false, Data = data };
    }
}
