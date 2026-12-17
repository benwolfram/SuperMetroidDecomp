namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// A small offline renderer of sounds made from code: oscillators, noise, filters and gains whose values move over time,
/// played into stereo buses, as a Web Audio graph renders offline. It follows the Web Audio specification where the
/// sounds it makes depend on it: an automated value's set, linear and exponential ramps, the biquad filters' cookbook
/// coefficients with a lowpass's and a highpass's Q in decibels, the equal-power stereo panner, and the convolver's
/// normalized impulse response. Its noise is seeded, so each render is the same.
/// </summary>
internal sealed class SoundSketch
{
    /// <summary>The frames rendered a second.</summary>
    public const int Rate = 48000;

    /// <summary>A render of <paramref name="seconds"/> seconds.</summary>
    public SoundSketch(double seconds) => Frames = (int)Math.Round(seconds * Rate);

    /// <summary>How many frames the render lasts.</summary>
    public int Frames { get; }

    /// <summary>The frame at <paramref name="seconds"/>, the first whose time is not before it, within the render.</summary>
    public int FrameAt(double seconds) => Math.Clamp((int)Math.Ceiling(seconds * Rate - 1e-9), 0, Frames);

    /// <summary>An oscillator's wave, each starting at phase 0 as Web Audio's do: sine, square, sawtooth or triangle.</summary>
    public enum Wave
    {
        Sine,
        Square,
        Sawtooth,
        Triangle,
    }

    /// <summary>The frames rendered at a time, as Chrome renders them (<see cref="Tone"/>).</summary>
    private const int Block = 128;

    /// <summary>An oscillator's frequency until it is set otherwise, in Hz, as Web Audio's.</summary>
    public const double DefaultHz = 440;

    /// <summary>A biquad filter's kind.</summary>
    public enum Filter
    {
        Lowpass,
        Highpass,
        Bandpass,
        Peaking,
    }

    /// <summary>
    /// A value that moves over time as an AudioParam's does: its own value until its first event, then held at each set
    /// value, or carried from the event before to a ramp's value by its time, linearly or exponentially.
    /// </summary>
    public sealed class Param(double value)
    {
        private readonly List<(double Time, double Value, int Kind)> _events = [];

        /// <summary>Holds <paramref name="value"/> from <paramref name="time"/>.</summary>
        public Param Set(double time, double value) => Add(time, value, 0);

        /// <summary>Goes in a straight line to <paramref name="value"/> by <paramref name="time"/>.</summary>
        public Param Linear(double time, double value) => Add(time, value, 1);

        /// <summary>Goes exponentially to <paramref name="value"/> by <paramref name="time"/>.</summary>
        public Param Exponential(double time, double value) => Add(time, value, 2);

        private Param Add(double time, double value, int kind)
        {
            _events.Add((time, value, kind));
            return this;
        }

        /// <summary>Whether it ever moves.</summary>
        public bool Moves => _events.Count > 0;

        /// <summary>Its value at <paramref name="time"/> seconds.</summary>
        public double At(double time)
        {
            int next = 0;
            while (next < _events.Count && _events[next].Time <= time)
                next++;
            (double fromTime, double fromValue) = next == 0 ? (0.0, value) : (_events[next - 1].Time, _events[next - 1].Value);
            if (next == _events.Count || _events[next].Kind == 0)
                return fromValue;
            (double toTime, double toValue, int kind) = _events[next];
            double part = toTime > fromTime ? (time - fromTime) / (toTime - fromTime) : 1;
            return kind == 1 ? fromValue + (toValue - fromValue) * part : fromValue * Math.Pow(toValue / fromValue, part);
        }
    }

    /// <summary>A stretch of sound from frame <see cref="From"/>: one side, or two.</summary>
    public sealed class Signal
    {
        public Signal(int from, int length, bool stereo)
        {
            From = from;
            Left = new double[Math.Max(0, length)];
            Right = stereo ? new double[Left.Length] : null;
        }

        public int From { get; }

        public double[] Left { get; }

        public double[]? Right { get; }

        public int Length => Left.Length;

        /// <summary>Each of its sides, the one of a mono signal once.</summary>
        public IEnumerable<double[]> Sides => Right is null ? [Left] : [Left, Right];
    }

    /// <summary>A stereo bus the sounds are played into, the length of the render.</summary>
    public sealed class Bus(int frames)
    {
        public double[] Left { get; } = new double[frames];

        public double[] Right { get; } = new double[frames];

        /// <summary>Whether anything was played into it.</summary>
        public bool Used { get; private set; }

        /// <summary>Plays <paramref name="signal"/> into it, a mono one on both sides, <paramref name="gain"/> times as loud.</summary>
        public void Add(Signal signal, double gain = 1)
        {
            Used = true;
            double[] right = signal.Right ?? signal.Left;
            for (int i = 0; i < signal.Length; i++)
            {
                int at = signal.From + i;
                if (at >= Left.Length)
                    break;
                Left[at] += signal.Left[i] * gain;
                Right[at] += right[i] * gain;
            }
        }
    }

    /// <summary>
    /// An oscillator from <paramref name="start"/> to <paramref name="stop"/> seconds at <paramref name="frequency"/>,
    /// plus <paramref name="modulation"/> Hz at each frame of it where given. Its square and sawtooth are band-limited and,
    /// as Web Audio's built-in waves are normalized to peak at one, a little under one.
    /// </summary>
    /// <remarks>
    /// Chrome, which the sounds were made and approved in, renders in blocks of 128 frames, and an oscillator that
    /// starts within one reads its frequency for the rest of that block from the block's start: where its frequency is
    /// set at its start, it plays its own value until then, 440 Hz unless given (<see cref="DefaultHz"/>). Its phase
    /// from then on, and so how it sums with what else plays, follows from that, and is kept.
    /// </remarks>
    public Signal Tone(Wave wave, Param frequency, double start, double stop, Func<double, double>? modulation = null)
    {
        const double normalized = 0.848;
        int from = FrameAt(start);
        var signal = new Signal(from, FrameAt(stop) - from, stereo: false);
        double phase = 0;
        int late = from % Block;
        for (int i = 0; i < signal.Length; i++)
        {
            double time = (double)(from + i - (late > 0 && i < Block - late ? late : 0)) / Rate, hz = frequency.At(time) + (modulation?.Invoke(time) ?? 0), step = hz / Rate;
            signal.Left[i] = wave switch
            {
                Wave.Sine => Math.Sin(2 * Math.PI * phase),
                Wave.Square => normalized * ((phase < 0.5 ? 1 : -1) + Blep(phase, step) - Blep(Fraction(phase + 0.5), step)),
                Wave.Sawtooth => normalized * (2 * Fraction(phase + 0.5) - 1 - Blep(Fraction(phase + 0.5), step)),
                _ => 1 - 4 * Math.Abs(Fraction(phase + 0.25) - 0.5),
            };
            phase = Fraction(phase + step);
        }

        return signal;
    }

    private static double Fraction(double value) => value - Math.Floor(value);

    /// <summary>The polynomial correction that takes the alias off a step at phase 0, given the phase moved a frame.</summary>
    private static double Blep(double phase, double step)
    {
        if (step <= 0)
            return 0;
        if (phase < step)
        {
            double t = phase / step;
            return t + t - t * t - 1;
        }

        if (phase > 1 - step)
        {
            double t = (phase - 1) / step;
            return t * t + t + t + 1;
        }

        return 0;
    }

    private double[]? _monoNoise;
    private double[][]? _stereoNoise;

    /// <summary>
    /// Noise from <paramref name="start"/> to <paramref name="stop"/> seconds, looping a two-second buffer from its
    /// start: one buffer shared by every mono noise, so two started together are the same, and another of two unlike
    /// sides for a stereo one.
    /// </summary>
    public Signal Noise(double start, double stop, bool stereo = false)
    {
        _monoNoise ??= Random(1, 2 * Rate);
        _stereoNoise ??= [Random(2, 2 * Rate), Random(3, 2 * Rate)];
        int from = FrameAt(start);
        var signal = new Signal(from, FrameAt(stop) - from, stereo);
        for (int i = 0; i < signal.Length; i++)
        {
            int at = i % (2 * Rate);
            if (stereo)
            {
                signal.Left[i] = _stereoNoise[0][at];
                signal.Right![i] = _stereoNoise[1][at];
            }
            else
            {
                signal.Left[i] = _monoNoise[at];
            }
        }

        return signal;
    }

    /// <summary><paramref name="length"/> samples of even noise from -1 to 1, the same for the same <paramref name="seed"/>.</summary>
    private static double[] Random(uint seed, int length)
    {
        var samples = new double[length];
        uint state = seed * 2654435761u + 1;
        for (int i = 0; i < length; i++)
        {
            state = state * 1664525u + 1013904223u;
            samples[i] = (state >> 8) / (double)(1 << 24) * 2 - 1;
        }

        return samples;
    }

    /// <summary>
    /// Filters <paramref name="signal"/> in place through a biquad at <paramref name="frequency"/> Hz, plus
    /// <paramref name="modulation"/> Hz at each frame where given, of <paramref name="q"/>: a lowpass's or a highpass's
    /// resonance in decibels, a bandpass's or a peaking filter's width. A peaking filter lifts by <paramref name="gain"/> decibels.
    /// </summary>
    public static void Through(Signal signal, Filter kind, Param frequency, double q = 1, double gain = 0, Func<double, double>? modulation = null)
    {
        bool fixedCoefficients = !frequency.Moves && modulation is null;
        foreach (double[] side in signal.Sides)
        {
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            (double b0, double b1, double b2, double a1, double a2) c = Coefficients(kind, frequency.At(0), q, gain);
            for (int i = 0; i < side.Length; i++)
            {
                if (!fixedCoefficients)
                {
                    double time = (double)(signal.From + i) / Rate;
                    c = Coefficients(kind, frequency.At(time) + (modulation?.Invoke(time) ?? 0), q, gain);
                }

                double x = side[i], y = c.b0 * x + c.b1 * x1 + c.b2 * x2 - c.a1 * y1 - c.a2 * y2;
                (x2, x1, y2, y1) = (x1, x, y1, y);
                side[i] = y;
            }
        }
    }

    /// <summary>Filters a whole bus in place, as <see cref="Through(Signal, Filter, Param, double, double, Func{double, double}?)"/>.</summary>
    public static void Through(Bus bus, Filter kind, double frequency, double q = 1)
    {
        foreach (double[] side in new[] { bus.Left, bus.Right })
        {
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            (double b0, double b1, double b2, double a1, double a2) = Coefficients(kind, frequency, q, 0);
            for (int i = 0; i < side.Length; i++)
            {
                double x = side[i], y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                (x2, x1, y2, y1) = (x1, x, y1, y);
                side[i] = y;
            }
        }
    }

    /// <summary>A biquad's coefficients, divided through by a0, as the Web Audio specification gives them.</summary>
    private static (double, double, double, double, double) Coefficients(Filter kind, double frequency, double q, double gain)
    {
        double w0 = 2 * Math.PI * Math.Clamp(frequency, 0, Rate / 2.0) / Rate, cos = Math.Cos(w0), sin = Math.Sin(w0);
        double b0, b1, b2, a0, a1, a2;
        switch (kind)
        {
            case Filter.Lowpass or Filter.Highpass:
                {
                    double alpha = sin / (2 * Math.Pow(10, q / 20)), sign = kind == Filter.Lowpass ? 1 : -1;
                    b0 = (1 - sign * cos) / 2;
                    b1 = sign * (1 - sign * cos);
                    b2 = b0;
                    (a0, a1, a2) = (1 + alpha, -2 * cos, 1 - alpha);
                    break;
                }

            case Filter.Bandpass:
                {
                    double alpha = sin / (2 * q);
                    (b0, b1, b2) = (alpha, 0, -alpha);
                    (a0, a1, a2) = (1 + alpha, -2 * cos, 1 - alpha);
                    break;
                }

            default:
                {
                    double alpha = sin / (2 * q), a = Math.Pow(10, gain / 40);
                    (b0, b1, b2) = (1 + alpha * a, -2 * cos, 1 - alpha * a);
                    (a0, a1, a2) = (1 + alpha / a, -2 * cos, 1 - alpha / a);
                    break;
                }
        }

        return (b0 / a0, b1 / a0, b2 / a0, a1 / a0, a2 / a0);
    }

    /// <summary>Multiplies <paramref name="signal"/> in place by <paramref name="gain"/>, plus <paramref name="modulation"/> at each frame where given.</summary>
    public static void Times(Signal signal, Param gain, double[]? modulation = null)
    {
        for (int i = 0; i < signal.Length; i++)
        {
            double g = gain.At((double)(signal.From + i) / Rate) + (modulation?[i] ?? 0);
            foreach (double[] side in signal.Sides)
                side[i] *= g;
        }
    }

    /// <summary>A mono <paramref name="signal"/> placed between the left, at -1, and the right, at 1, at equal power.</summary>
    public static Signal Panned(Signal signal, double pan)
    {
        double x = (pan + 1) / 2, left = Math.Cos(x * Math.PI / 2), right = Math.Sin(x * Math.PI / 2);
        var placed = new Signal(signal.From, signal.Length, stereo: true);
        for (int i = 0; i < signal.Length; i++)
        {
            placed.Left[i] = signal.Left[i] * left;
            placed.Right![i] = signal.Left[i] * right;
        }

        return placed;
    }

    /// <summary>
    /// A dark room's reverb of <paramref name="input"/>, <paramref name="seconds"/> long: an impulse of seeded noise on
    /// each side dying away as the cube of what is left, scaled as Web Audio's convolver normalizes it.
    /// </summary>
    public Bus Room(Bus input, double seconds)
    {
        int length = (int)Math.Floor(Rate * seconds);
        double[][] impulse = [Random(4, length), Random(5, length)];
        double power = 0;
        foreach (double[] side in impulse)
        {
            for (int i = 0; i < length; i++)
            {
                side[i] *= Math.Pow(1 - (double)i / length, 3);
                power += side[i] * side[i];
            }
        }

        double scale = 1 / Math.Max(Math.Sqrt(power / (2.0 * length)), 0.000125) * Math.Pow(10, -58 * 0.05) * 44100.0 / Rate;
        var output = new Bus(input.Left.Length);
        Convolve(input.Left, impulse[0], scale, output.Left);
        Convolve(input.Right, impulse[1], scale, output.Right);
        return output;
    }

    /// <summary>Writes <paramref name="signal"/> convolved with <paramref name="impulse"/>, times <paramref name="scale"/>, into <paramref name="output"/>, cut to its length.</summary>
    private static void Convolve(double[] signal, double[] impulse, double scale, double[] output)
    {
        int size = 1;
        while (size < signal.Length + impulse.Length)
            size <<= 1;
        double[] re = new double[size], im = new double[size], hre = new double[size], him = new double[size];
        signal.CopyTo(re, 0);
        impulse.CopyTo(hre, 0);
        Fft(re, im, inverse: false);
        Fft(hre, him, inverse: false);
        for (int i = 0; i < size; i++)
            (re[i], im[i]) = (re[i] * hre[i] - im[i] * him[i], re[i] * him[i] + im[i] * hre[i]);
        Fft(re, im, inverse: true);
        for (int i = 0; i < output.Length; i++)
            output[i] = re[i] / size * scale;
    }

    /// <summary>An in-place radix-2 fast Fourier transform, unscaled either way.</summary>
    private static void Fft(double[] re, double[] im, bool inverse)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }

        for (int length = 2; length <= n; length <<= 1)
        {
            double angle = (inverse ? 2 : -2) * Math.PI / length, wr = Math.Cos(angle), wi = Math.Sin(angle);
            for (int start = 0; start < n; start += length)
            {
                double cr = 1, ci = 0;
                for (int k = 0; k < length / 2; k++)
                {
                    int a = start + k, b = a + length / 2;
                    double tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                    (re[b], im[b]) = (re[a] - tr, im[a] - ti);
                    re[a] += tr;
                    im[a] += ti;
                    (cr, ci) = (cr * wr - ci * wi, cr * wi + ci * wr);
                }
            }
        }
    }
}
