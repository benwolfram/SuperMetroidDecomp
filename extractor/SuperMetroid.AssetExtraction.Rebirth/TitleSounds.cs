using static SuperMetroid.AssetExtraction.Engine.SoundSketch;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The title's own sounds, made from code at extraction (<see cref="SoundSketch"/>), none from the cartridge or from
/// anywhere else: each played into a dark room through a long reverb and an echo, scaled so its loudest sample sits at
/// its peak below full, set for how it sits over the cartridge's title music, and written as an Ogg Vorbis file in
/// <see cref="Folder"/>, named as <see cref="Sounds"/> names it.
/// </summary>
public static class TitleSounds
{
    /// <summary>The folder of the asset tree the title's sounds are written in.</summary>
    public const string Folder = "menus/title/sounds";

    /// <summary>
    /// Each sound: its name; what it plays, the whole entrance (null), one of its cues alone from its start (a number)
    /// or one sound alone (a name); its loudest sample, in decibels below full; seconds cut off its start; and its
    /// length, or to its tail where none.
    /// </summary>
    public static readonly IReadOnlyList<(string Name, object? Which, double Peak, double From, double? Seconds)> Sounds =
    [
        ("title_entrance", null, -3, 0, 13),
        ("title_entrance_lamps", 3, -14, 0, null),
        ("title_entrance_buzz", 4, -19.4, 0, null),
        ("title_entrance_buzz_left", "buzzLeft", -31, 0, null),
        ("title_monitor_dies_right", "diesRight", -17, 0, null),
        ("title_monitor_dies_left", "diesLeft", -15.9, 0, null),
        ("title_entrance_heave", 6, -6, 0.4, null),
        ("title_entrance_logo", 7, -9, 0, null),
        ("title_entrance_vent", "vent", -20, 0, null),
        ("title_entrance_stir", "stir", -23, 0, null),
        ("title_entrance_reveal_dark", "revealDark", -9, 0, null),
        ("title_entrance_reveal_swell", "revealSwell", -6, 0, null),
    ];

    /// <summary>Writes every sound into the tree.</summary>
    internal static void Write(EngineAssetTree tree)
    {
        foreach ((string name, _, _, _, _) in Sounds)
            tree.WriteSound($"{Folder}/{name}.ogg", EngineAssetTree.EncodeSound(name, Rate, Render(name)).File(null));
    }

    /// <summary>The sound named <paramref name="name"/>, as 16-bit samples, left then right for each frame, at <see cref="SoundSketch.Rate"/>.</summary>
    /// <exception cref="ArgumentException">No sound is named so.</exception>
    public static short[] Render(string name)
    {
        (string Name, object? Which, double Peak, double From, double? Seconds) sound = Sounds.FirstOrDefault(listed => listed.Name == name);
        if (sound.Name is null)
            throw new ArgumentException($"The title has no sound named {name}.", nameof(name));
        var sketch = new SoundSketch(sound.Which is null ? 14 : 12);
        var room = new Room(sketch);
        switch (sound.Which)
        {
            case null:
                foreach ((double time, Cue[] cues) in Entrance)
                    PlayAll(room, cues, time);
                break;
            case int cue:
                PlayAll(room, Entrance[cue].Cues, 0);
                break;
            case string alone:
                PlayAll(room, Alone[alone], 0);
                break;
        }

        (double[] left, double[] right) = room.Mixed();
        return Finished(left, right, sound.Peak, sound.From, sound.Seconds);
    }

    /// <summary>A sound played at <see cref="At"/> seconds past its cue's time.</summary>
    private sealed record Cue(Action<Room, double> Play, double At);

    private static void PlayAll(Room room, IEnumerable<Cue> cues, double time)
    {
        foreach (Cue cue in cues)
            cue.Play(room, time + cue.At);
    }

    /// <summary>The whole entrance without its music: each cue's time, in seconds, and what plays from it.</summary>
    private static readonly (double Time, Cue[] Cues)[] Entrance =
    [
        (0.8, []),
        // The larva cries, alone in the dark.
        (1.05, [new((r, t) => Chirp(r, t), 0)]),
        // Its heartbeat; the station's hum fades in under it.
        (2.7, [new((r, t) => Heart(r, t), 0), new((r, t) => Heart(r, t), 1.3), new((r, t) => Drone(r, t, 6.6), 0.2)]),
        // The capsule's lamps stutter on: relays, and the rise of their power.
        (3.2, [new((r, t) => Clunk(r, t), 0), new((r, t) => Clunk(r, t), 0.13), new((r, t) => Clunk(r, t), 0.25), new((r, t) => Rise(r, t, 1.6), 0.25)]),
        // The monitors stutter on.
        (4.0, [new((r, t) => Buzz(r, t, 0.05), 0), new((r, t) => Buzz(r, t, 0.08), 0.3)]),
        (4.6, []),
        // The wall's strips power on outward from the column, under a heartbeat.
        (5.0, [new((r, t) => Heart(r, t), 0.4)]),
        // The logo opens: a breath, then a bell.
        (5.6, [new((r, t) => Swell(r, t, 0.6), 0)]),
        // REBIRTH strikes in under it.
        (7.4, [new((r, t) => Strike(r, t), 0)]),
        (8.3, []),
    ];

    /// <summary>Sounds heard outside the entrance's timeline, each made alone by name.</summary>
    private static readonly Dictionary<string, Cue[]> Alone = new()
    {
        // The left monitor of the monitors' scene catching after the right: its own buzz, a little lower and duller, in
        // three bursts as it stutters on at 1.2, 1.34 and 1.5 s into the scene.
        ["buzzLeft"] = [new((r, t) => Buzz(r, t, 0.04, 107, 760), 0), new((r, t) => Buzz(r, t, 0.03, 107, 760), 0.14), new((r, t) => Buzz(r, t, 0.09, 107, 760), 0.3)],
        // Each monitor of the monitors' scene glitching out and dying at its end, timed from its first going off: the
        // right at 2.3 s into the scene, the left at 2.2 s, the left lower and duller as its buzz is.
        ["diesRight"] = [new((r, t) => Dies(r, t, 120, 900, 640, [0, 0.1], [0.06, 0.2], 0.67), 0)],
        ["diesLeft"] = [new((r, t) => Dies(r, t, 107, 760, 520, [0, 0.14], [0.1, 0.26], 0.77), 0)],
        // The larva coming up in the entrance: a dark swell under the theme as it dips, and a swell of air into a boom
        // as the larva shows, on the theme's beat.
        ["revealDark"] = [new((r, t) => RevealDark(r, t), 0)],
        ["revealSwell"] = [new((r, t) => RevealSwell(r, t), 0)],
        // The capsule venting as it depressurizes in the opening's first scene: a burst of steam held half a second,
        // its tail drawn out over three, darkening a little as it empties.
        ["vent"] = [new((r, t) => Hiss(r, t, hold: 0.5, fall: 3.0, peak: 5000, drop: 0.75, width: 0.25, rag: 0.08), 0)],
        // The tank's fluid barely stirring under the opening's first scene.
        ["stir"] = [new((r, t) => Stir(r, t), 0)],
    };

    /// <summary>
    /// The dark room the sounds play in: a bus for each layer of them, each heard dry, through a 3.5-second reverb and
    /// through an echo a quarter of a second long, in its own measure; the larva's cry heard as from far off.
    /// </summary>
    private sealed class Room(SoundSketch sketch)
    {
        public SoundSketch Sketch { get; } = sketch;

        /// <summary>The layers: each one's bus, its level, how much of it goes to the reverb and how much to the echo.</summary>
        private readonly Dictionary<string, (Bus Bus, double Level, double Reverb, double Echo)> _layers = new()
        {
            ["hum"] = (new Bus(sketch.Frames), 1, 0.3, 0),
            ["air"] = (new Bus(sketch.Frames), 1, 0.4, 0),
            ["pulse"] = (new Bus(sketch.Frames), 1, 0.6, 0.15),
            ["cry"] = (new Bus(sketch.Frames), 1, 1, 1),
            ["machines"] = (new Bus(sketch.Frames), 0.8, 0.6, 0.3),
            ["drips"] = (new Bus(sketch.Frames), 1, 1, 0.7),
            ["logo"] = (new Bus(sketch.Frames), 1, 0.8, 0.2),
            ["rebirth"] = (new Bus(sketch.Frames), 1, 0.9, 0.35),
        };

        public Bus this[string layer] => _layers[layer].Bus;

        /// <summary>Every layer mixed through the room, left and right.</summary>
        public (double[] Left, double[] Right) Mixed()
        {
            const double distance = 0.6;
            int frames = Sketch.Frames;
            Bus dry = new(frames), toReverb = new(frames), toEcho = new(frames);
            foreach ((string name, (Bus bus, double level, double reverb, double echo)) in _layers)
            {
                if (!bus.Used)
                    continue;
                bool cry = name == "cry";
                if (cry)
                    Through(bus, Filter.Lowpass, 7000 - 5600 * distance);
                Add(dry, bus, level * (cry ? 0.85 - 0.65 * distance : 0.75));
                Add(toReverb, bus, level * reverb * (cry ? 0.5 + 0.8 * distance : 1) * 0.55);
                Add(toEcho, bus, level * echo * 0.5);
            }

            Bus wet = Sketch.Room(toReverb, 3.5);
            Add(dry, wet, 1);
            Echo(toEcho, dry);
            Through(dry, Filter.Lowpass, 18000, 0.5);
            for (int i = 0; i < frames; i++)
            {
                dry.Left[i] *= 0.8;
                dry.Right[i] *= 0.8;
            }

            return (dry.Left, dry.Right);
        }

        private static void Add(Bus into, Bus from, double gain)
        {
            for (int i = 0; i < into.Left.Length; i++)
            {
                into.Left[i] += from.Left[i] * gain;
                into.Right[i] += from.Right[i] * gain;
            }
        }

        /// <summary>Plays <paramref name="input"/> into <paramref name="output"/> as an echo: a quarter-second delay fed back through a 2200 Hz lowpass at 0.45.</summary>
        private static void Echo(Bus input, Bus output)
        {
            int delay = Rate / 4;
            foreach ((double[] from, double[] into) in new[] { (input.Left, output.Left), (input.Right, output.Right) })
            {
                var line = new double[from.Length];
                double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
                double w0 = 2 * Math.PI * 2200 / Rate, cos = Math.Cos(w0), alpha = Math.Sin(w0) / (2 * Math.Pow(10, 1 / 20.0)), a0 = 1 + alpha;
                double b0 = (1 - cos) / 2 / a0, b1 = (1 - cos) / a0, a1 = -2 * cos / a0, a2 = (1 - alpha) / a0;
                for (int i = 0; i < from.Length; i++)
                {
                    double x = i >= delay ? line[i - delay] : 0, y = b0 * x + b1 * x1 + b0 * x2 - a1 * y1 - a2 * y2;
                    (x2, x1, y2, y1) = (x1, x, y1, y);
                    into[i] += y;
                    line[i] = from[i] + 0.45 * y;
                }
            }
        }
    }

    /// <summary>A gain that swells from nothing to <paramref name="peak"/> over <paramref name="attack"/> seconds and dies away over <paramref name="decay"/>, both exponentially.</summary>
    private static Param Envelope(double at, double attack, double peak, double decay) =>
        new Param(1).Set(at, 0.0001).Exponential(at + attack, peak).Exponential(at + attack + decay, 0.0001);

    /// <summary>An oscillator heard through an envelope, its pitch gliding to <paramref name="to"/> over it where given.</summary>
    private static void Osc(Room room, string layer, Wave wave, double hz, double at, double attack, double peak, double decay, double to = 0)
    {
        var frequency = new Param(DefaultHz).Set(at, hz);
        if (to != 0)
            frequency.Exponential(at + attack + decay, to);
        Signal tone = room.Sketch.Tone(wave, frequency, at, at + attack + decay + 0.05);
        Times(tone, Envelope(at, attack, peak, decay));
        room[layer].Add(tone);
    }

    /// <summary>Noise through a filter, heard through an envelope, the filter gliding to <paramref name="to"/> over it where given.</summary>
    private static void Noise(Room room, string layer, Filter kind, double hz, double at, double attack, double peak, double decay, double to = 0, double q = 1)
    {
        var frequency = new Param(hz).Set(at, hz);
        if (to != 0)
            frequency.Exponential(at + attack + decay, to);
        Signal noise = room.Sketch.Noise(at, at + attack + decay + 0.05);
        Through(noise, kind, frequency, q);
        Times(noise, Envelope(at, attack, peak, decay));
        room[layer].Add(noise);
    }

    /// <summary>A low, slightly beating hum of the empty station, swelling in over 4.5 seconds and held <paramref name="lasting"/> seconds.</summary>
    private static void Drone(Room room, double at, double lasting)
    {
        const double hz = 41.2;
        double stop = at + lasting + 2.1;
        var sum = new Signal(room.Sketch.FrameAt(at), room.Sketch.FrameAt(stop) - room.Sketch.FrameAt(at), stereo: false);
        foreach ((double f, Wave wave) in new[] { (hz, Wave.Sine), (hz * 1.017, Wave.Sine), (hz * 2, Wave.Triangle), (hz * 3, Wave.Sawtooth) })
        {
            Signal tone = room.Sketch.Tone(wave, new Param(f), at, stop);
            for (int i = 0; i < tone.Length; i++)
                sum.Left[i] += tone.Left[i];
        }

        Through(sum, Filter.Lowpass, new Param(220), modulation: time => 90 * Math.Sin(2 * Math.PI * 0.15 * (time - at)));
        Times(sum, new Param(1).Set(at, 0.0001).Exponential(at + 4.5, 0.1).Set(at + lasting, 0.1).Exponential(at + lasting + 2, 0.0001));
        room["hum"].Add(sum);
    }

    /// <summary>A heartbeat: two low thumps dropping in pitch.</summary>
    private static void Heart(Room room, double at)
    {
        Osc(room, "pulse", Wave.Sine, 62, at, 0.01, 0.55, 0.22, 38);
        Osc(room, "pulse", Wave.Sine, 55, at + 0.24, 0.01, 0.35, 0.25, 34);
    }

    /// <summary>The larva's squeal: a fluttering high cry, mostly heard as its echo.</summary>
    private static void Chirp(Room room, double at)
    {
        foreach ((double after, double from, double to, double lasting, double peak) in new[] { (0.0, 2600.0, 1700.0, 0.42, 0.05), (0.5, 2300.0, 1500.0, 0.3, 0.035) })
        {
            double start = at + after;
            Signal tone = room.Sketch.Tone(
                Wave.Square, new Param(DefaultHz).Set(start, from).Exponential(start + lasting, to), start, start + lasting + 0.1,
                time => 140 * Math.Sin(2 * Math.PI * 28 * (time - start)));
            Through(tone, Filter.Bandpass, new Param(2200), 3);
            Times(tone, Envelope(start, 0.03, peak, lasting));
            room["cry"].Add(tone);
        }
    }

    /// <summary>A rise of power: low noise opening up under a low tone, over <paramref name="lasting"/> seconds.</summary>
    private static void Rise(Room room, double at, double lasting)
    {
        Noise(room, "machines", Filter.Lowpass, 70, at, lasting * 0.85, 0.3, lasting * 0.4, 700);
        Osc(room, "machines", Wave.Sine, 49, at, lasting * 0.8, 0.25, lasting * 0.5, 55);
    }

    /// <summary>A relay's clunk.</summary>
    private static void Clunk(Room room, double at)
    {
        Noise(room, "machines", Filter.Lowpass, 420, at, 0.003, 0.45, 0.09);
        Osc(room, "machines", Wave.Sine, 80, at, 0.004, 0.45, 0.16, 38);
    }

    /// <summary>A monitor's buzz for <paramref name="lasting"/> seconds: its mains at <paramref name="hz"/>, its tone at <paramref name="band"/>.</summary>
    private static void Buzz(Room room, double at, double lasting, double hz = 120, double band = 900)
    {
        Signal tone = room.Sketch.Tone(Wave.Sawtooth, new Param(hz), at, at + lasting + 0.05);
        Through(tone, Filter.Bandpass, new Param(band), 2);
        Times(tone, new Param(1).Set(at, 0.0001).Linear(at + 0.01, 0.09).Set(at + lasting, 0.09).Linear(at + lasting + 0.02, 0.0001));
        room["machines"].Add(tone);
        Noise(room, "machines", Filter.Highpass, 3000, at, 0.002, 0.08, 0.03);
    }

    /// <summary>
    /// A monitor glitching out and dying: a pop as it cuts out at each of <paramref name="offs"/>, a stab of its buzz as
    /// it catches again at each of <paramref name="ons"/> but the last, and from the last its buzz sagging in pitch and
    /// dulling as the picture fades, gone at <paramref name="end"/> with a small collapse.
    /// </summary>
    private static void Dies(Room room, double at, double hz, double band, double pop, double[] offs, double[] ons, double end)
    {
        foreach (double off in offs)
        {
            Osc(room, "machines", Wave.Sine, pop, at + off, 0.002, 0.12, 0.04, pop / 4);
            Noise(room, "machines", Filter.Bandpass, band * 1.4, at + off, 0.001, 0.06, 0.02, 0, 1.5);
        }

        foreach (double on in ons[..^1])
            Buzz(room, at + on, 0.03, hz, band);
        double from = at + ons[^1], gone = at + end;
        Signal tone = room.Sketch.Tone(Wave.Sawtooth, new Param(DefaultHz).Set(from, hz).Exponential(gone, hz * 0.55), from, gone + 0.05);
        Through(tone, Filter.Bandpass, new Param(band).Set(from, band).Exponential(gone, band * 0.4), 2);
        Times(tone, new Param(1).Set(from, 0.0001).Linear(from + 0.01, 0.09).Exponential(gone, 0.0001));
        room["machines"].Add(tone);
        Osc(room, "machines", Wave.Sine, pop * 0.15, gone - 0.04, 0.004, 0.14, 0.18, pop * 0.06);
    }

    /// <summary>A cold breath that swells into the logo over <paramref name="lasting"/> seconds, then a low bell.</summary>
    private static void Swell(Room room, double at, double lasting)
    {
        Noise(room, "logo", Filter.Bandpass, 300, at, lasting, 0.22, 0.25, 5000, 0.8);
        Osc(room, "logo", Wave.Sine, 110, at + lasting, 0.01, 0.22, 3.5);
        Osc(room, "logo", Wave.Sine, 164.8, at + lasting, 0.01, 0.12, 3);
        Osc(room, "logo", Wave.Sine, 233, at + lasting, 0.01, 0.05, 2.5);
    }

    /// <summary>REBIRTH: a low strike under the logo's bell, a fifth below it, with a ring that falls away into the dark.</summary>
    private static void Strike(Room room, double at)
    {
        Osc(room, "rebirth", Wave.Sine, 70, at, 0.004, 0.45, 0.55, 33);
        Osc(room, "rebirth", Wave.Sine, 82.4, at + 0.02, 0.01, 0.2, 3.4);
        Osc(room, "rebirth", Wave.Triangle, 123.5, at + 0.02, 0.01, 0.045, 2.4);
        Noise(room, "rebirth", Filter.Bandpass, 2600, at, 0.004, 0.1, 0.7, 420, 1.4);
    }

    /// <summary>
    /// A steam release: bright, near-mono hiss, most of it between 1.5 and 10 kHz with almost nothing low, in at once
    /// over 80 ms, held <paramref name="hold"/> seconds, then falling away evenly in decibels over
    /// <paramref name="fall"/>; its brightest, at <paramref name="peak"/> Hz, sliding to <paramref name="drop"/> of it as
    /// the pressure goes. <paramref name="width"/> is how wide it is heard and <paramref name="rag"/> how much its
    /// loudness wanders.
    /// </summary>
    private static void Hiss(Room room, double at, double hold, double fall, double peak, double drop, double width, double rag)
    {
        double held = at + 0.08 + hold, end = held + fall;
        SoundSketch sketch = room.Sketch;
        Signal mid = sketch.Noise(at, end + 0.05), side = sketch.Noise(at, end + 0.05, stereo: true), wobble = sketch.Noise(at, end + 0.05);
        var mix = new Signal(mid.From, mid.Length, stereo: true);
        for (int i = 0; i < mix.Length; i++)
        {
            mix.Left[i] = mid.Left[i] + side.Left[i] * width;
            mix.Right![i] = mid.Left[i] + side.Right![i] * width;
        }

        Through(mix, Filter.Highpass, new Param(1400), 0.7);
        Through(mix, Filter.Highpass, new Param(700), 0.5);
        Through(mix, Filter.Peaking, new Param(peak).Set(at, peak).Set(held, peak).Exponential(end, peak * drop), 0.8, 5);
        Through(mix, Filter.Lowpass, new Param(9000).Set(held, 9000).Exponential(end, 9000 * drop), 0.5);
        Through(wobble, Filter.Lowpass, new Param(9));
        for (int i = 0; i < wobble.Length; i++)
            wobble.Left[i] *= rag * 8;
        Times(mix, new Param(1), wobble.Left);
        Times(mix, new Param(1).Set(at, 0.0001).Exponential(at + 0.08, 0.5).Set(held, 0.5).Exponential(end - 0.15, 0.004).Linear(end, 0));
        room["air"].Add(mix);
    }

    /// <summary>
    /// The tank's fluid barely stirring, under the first scene: a few small bubbles drifting up over a faint, slow surge,
    /// fading in over a second and gone by the scene's cut at 5.1 s.
    /// </summary>
    private static void Stir(Room room, double at)
    {
        uint seed = 11;
        double Next() => (seed = seed * 1664525u + 1013904223u) / 4294967296.0;
        for (int i = 0; i < 14; i++)
        {
            double t = at + 0.6 + 4.0 * Next(), hz = 220 + 520 * Next(), peak = 0.02 + 0.035 * Next(), lasting = 0.03 + 0.04 * Next();
            Signal bubble = room.Sketch.Tone(Wave.Sine, new Param(DefaultHz).Set(t, hz).Exponential(t + lasting, hz * 1.9), t, t + lasting + 0.02);
            Times(bubble, new Param(1).Set(t, 0.0001).Exponential(t + 0.006, peak).Exponential(t + lasting, 0.0001));
            room["drips"].Add(Panned(bubble, Next() * 0.8 - 0.4));
        }

        Signal surge = room.Sketch.Noise(at, at + 5.2);
        Through(surge, Filter.Lowpass, new Param(110).Set(at, 110).Linear(at + 2.4, 240).Linear(at + 5, 130), 2);
        Times(surge, new Param(1).Set(at, 0.0001).Exponential(at + 1.2, 0.25).Set(at + 3.6, 0.25).Exponential(at + 5.1, 0.0001));
        room["drips"].Add(surge);
    }

    /// <summary>A sub boom: a deep sine dropping from 58 to 30 Hz, felt more than heard, under a soft low thud, ringing out over 2 s.</summary>
    private static void RevealBoom(Room room, double at)
    {
        Osc(room, "pulse", Wave.Sine, 58, at, 0.012, 0.7, 2.0, 30);
        Osc(room, "pulse", Wave.Sine, 87, at, 0.01, 0.16, 0.7, 45);
        Noise(room, "pulse", Filter.Lowpass, 260, at, 0.004, 0.3, 0.35, 80, 0.7);
    }

    /// <summary>A swell into a hit: air and a low tone rising together over 0.9 s, cut off by a boom as the larva shows.</summary>
    private static void RevealSwell(Room room, double at)
    {
        double hit = at + 0.9;
        Signal air = room.Sketch.Noise(at, hit + 0.05, stereo: true);
        Through(air, Filter.Bandpass, new Param(220).Set(at, 220).Exponential(hit, 2400), 1.2);
        Times(air, new Param(1).Set(at, 0.0001).Exponential(hit - 0.01, 0.3).Linear(hit + 0.02, 0.0001));
        room["pulse"].Add(air);
        Signal tone = room.Sketch.Tone(Wave.Triangle, new Param(DefaultHz).Set(at, 55).Exponential(hit, 110), at, hit + 0.05);
        Times(tone, new Param(1).Set(at, 0.0001).Exponential(hit - 0.01, 0.18).Linear(hit + 0.02, 0.0001));
        room["pulse"].Add(tone);
        RevealBoom(room, hit);
    }

    /// <summary>
    /// A dark swell: a low, uneasy pair a half step apart, 55 and 58.3 Hz with their octaves, swelling in over a second
    /// and fading over two, for the music to dip under.
    /// </summary>
    private static void RevealDark(Room room, double at)
    {
        double stop = at + 3.3;
        var sum = new Signal(room.Sketch.FrameAt(at), room.Sketch.FrameAt(stop) - room.Sketch.FrameAt(at), stereo: false);
        foreach ((double hz, Wave wave, double level) in new[] { (55, Wave.Sawtooth, 0.5), (58.3, Wave.Sawtooth, 0.4), (110, Wave.Triangle, 0.3), (116.5, Wave.Triangle, 0.25) })
        {
            Signal tone = room.Sketch.Tone(wave, new Param(hz), at, stop);
            for (int i = 0; i < tone.Length; i++)
                sum.Left[i] += tone.Left[i] * level;
        }

        Through(sum, Filter.Lowpass, new Param(150).Set(at, 150).Exponential(at + 1.0, 900).Exponential(at + 3, 200), 1);
        Times(sum, new Param(1).Set(at, 0.0001).Exponential(at + 1.0, 0.4).Exponential(at + 3.2, 0.0001));
        room["hum"].Add(sum);
        Osc(room, "hum", Wave.Sine, 58, at, 0.012, 0.35, 1.6, 32);
    }

    /// <summary>
    /// The render as 16-bit samples, never limited or clipped: scaled so its loudest sample sits <paramref name="peak"/>
    /// decibels below full, <paramref name="from"/> seconds cut off its start, cut to <paramref name="seconds"/> or to 50
    /// ms past its last frame above -70 dB of its loudest, and faded over its last 20 ms.
    /// </summary>
    private static short[] Finished(double[] left, double[] right, double peak, double from, double? seconds)
    {
        double loudest = 0;
        for (int i = 0; i < left.Length; i++)
            loudest = Math.Max(loudest, Math.Max(Math.Abs(left[i]), Math.Abs(right[i])));
        if (loudest == 0)
            throw new InvalidOperationException("A title sound rendered silent.");
        double gain = Math.Pow(10, peak / 20) / loudest;
        int first = (int)Math.Round(from * Rate), end = left.Length;
        if (seconds is { } lasting)
        {
            end = Math.Min(end, first + (int)Math.Round(lasting * Rate));
        }
        else
        {
            double quiet = loudest * Math.Pow(10, -70 / 20.0);
            while (end > first && Math.Abs(left[end - 1]) < quiet && Math.Abs(right[end - 1]) < quiet)
                end--;
            end = Math.Min(left.Length, end + (int)Math.Round(0.05 * Rate));
        }

        int frames = end - first, fade = (int)Math.Round(0.02 * Rate);
        var samples = new short[frames * 2];
        for (int n = 0; n < frames; n++)
        {
            double g = gain * Math.Min(1, (double)(frames - n) / fade);
            samples[2 * n] = (short)Math.Round(left[first + n] * g * 32767);
            samples[2 * n + 1] = (short)Math.Round(right[first + n] * g * 32767);
        }

        return samples;
    }
}
