namespace Game.Sprites;

/// <summary>
/// The colours a sprite sheet of Samus made for the cartridge writes into the cartridge, as SpriteSomething patches
/// them in (#4757): from the sheet's palette block, each of her palettes it rewrites, word by word, by the address of the
/// word. Every rule here is SpriteSomething's, its arithmetic too: colours are worked in fractions, cut to whole numbers
/// from 0 to 255 at the end, and written as the cartridge's colour words, each channel a value's eighth.
/// </summary>
public static class SpriteSheetPalettes
{
    /// <summary>A colour as SpriteSomething works it: red, green and blue, in fractions.</summary>
    private readonly record struct Rgb(double R, double G, double B);

    /// <summary>
    /// Every word the sheet writes, by its address, from the sheet's palette block (<paramref name="block"/>, read row by
    /// row): her suits' palettes and their glows, the loading's, the heat's, the sepia's, the death's, the crystal flash's,
    /// the x-ray visor's, the hyper beam's, the doors' visor and the file select's.
    /// </summary>
    public static IReadOnlyDictionary<int, int> Writes(SheetPixels block)
    {
        ArgumentNullException.ThrowIfNull(block);
        var master = new List<Rgb>();
        for (int y = 0; y < block.Height; y++)
        {
            for (int x = 0; x < block.Width; x++)
            {
                (int r, int g, int b, _) = block.Colour(x, y);
                master.Add(new Rgb(r, g, b));
            }
        }

        Rgb[] Of(int from, int to) => [.. master.Take(to).Skip(from)];
        Rgb[] power = Of(0, 15), varia = Of(15, 30), gravity = Of(30, 45), death = Of(45, 60), flash = Of(60, 75);
        Rgb[] fileSelect = Of(75, 90), xray = Of(91, 94);
        (Rgb[] Colours, int Standard, int Loader, int Heat, int Charge, int Boost, int Squat, int Spark, int Screw)[] suits =
        [
            (power, 0x9B9400, 0x8DDB62, 0x8DE45E, 0x9B9820, 0x9B9B20, 0x9B9BA0, 0x9B9C20, 0x9B9CA0),
            (varia, 0x9B9520, 0x8DDCC8, 0x8DE68A, 0x9B9920, 0x9B9D20, 0x9B9DA0, 0x9B9E20, 0x9B9EA0),
            (gravity, 0x9B9800, 0x8DDE2E, 0x8DE8B6, 0x9B9A20, 0x9B9F20, 0x9B9FA0, 0x9BA020, 0x9BA0A0),
        ];

        var words = new Dictionary<int, int>();
        void Write(int address, IReadOnlyList<Rgb> colours)
        {
            for (int i = 0; i < colours.Count; i++)
                words[address + 2 * i] = Word(colours[i]);
        }

        // The visor inside doors.
        Write(0x82E52C, [power[3]]);

        foreach ((Rgb[] suit, int standard, int loader, int heat, int charge, int boost, int squat, int spark, int screw) in suits)
        {
            Write(standard + 2, suit);

            // The loading: the suit and its glows taken in turn, those of them the cartridge keeps written over theirs.
            var loading = new List<Rgb[]>();
            for (int i = 0; i < 0x27; i++)
                loading.AddRange([suit, Shifted(suit, 0, 80, 120)]);
            for (int i = 0; i < 3; i++)
                loading.AddRange([suit, Shifted(suit, 0, 40, 120)]);
            for (int i = 0; i < 2; i++)
                loading.AddRange([suit, Shifted(suit, 0, 0, 80)]);
            loading.Add(suit);
            foreach ((int offset, int step) in (ReadOnlySpan<(int, int)>)[(0x009, 0x00), (0x02D, 0x01), (0x058, 0x48), (0x07C, 0x49),
                (0x0A7, 0x4E), (0x0CB, 0x4F), (0x0F6, 0x54), (0x11A, 0x55), (0x142, 0x58)])
                Write(loader + 2 + offset, loading[step]);

            // The heat: each step's fifteen colours after its timer.
            int[] heatReds = [0, 8, 8, 16, 16, 24, 24, 40, 40, 24, 24, 16, 16, 8, 8, 8];
            for (int i = 0; i < heatReds.Length; i++)
                Write(heat + 0x0A + 0x22 * i, Shifted(suit, heatReds[i], 0, 0));

            for (int i = 0; i < 8; i++)
                Write(charge + 2 + 0x20 * i, Pulled(suit, White, i / 8.0));
            (int, int, int)[] boosts = [(0, 0, 0), (0, 0, 80), (0, 40, 160), (20, 100, 240)];
            for (int i = 0; i < 4; i++)
                Write(boost + 2 + 0x20 * i, Shifted(suit, boosts[i].Item1, boosts[i].Item2, boosts[i].Item3));
            for (int i = 0; i < 4; i++)
                Write(squat + 2 + 0x20 * i, Pulled(suit, White, i / 4.0));
            (int, int, int)[] sparks = [(0, 0, 0), (64, 64, 32), (104, 104, 0), (176, 176, 64)];
            for (int i = 0; i < 4; i++)
                Write(spark + 2 + 0x20 * i, Shifted(suit, sparks[i].Item1, sparks[i].Item2, sparks[i].Item3));
            (int, int, int)[] screws = [(0, 0, 0), (0, 64, 0), (0, 128, 0), (0, 192, 40)];
            for (int i = 0; i < 4; i++)
                Write(screw + 2 + 0x20 * i, Shifted(suit, screws[i].Item1, screws[i].Item2, screws[i].Item3));
        }

        // The sepia of the intro and the ending, and hurt.
        Rgb[] sepia = Sepia(power);
        Write(0x8CE569 + 2, sepia);
        Write(0x9BA3A0 + 2, sepia);
        Write(0x9BA380 + 2, Pulled(sepia, White, 0.6));

        // Her death, flesh and all, going to white.
        for (int i = 0; i < 9; i++)
            Write(0x9BA120 + 2 + 0x20 * i, Pulled(death, White, i / 8.0));

        // The crystal flash: its first nine colours brightening and dimming, its last six going round.
        int[] flashes = [0, 24, 56, 88, 56, 24];
        for (int i = 0; i < flashes.Length; i++)
        {
            Rgb[] round = flash[9..];
            int from = flashes.Length - i;
            Write(0x9B96C0 + 2 + 0x20 * i, [.. Shifted(flash[..9], flashes[i], flashes[i], flashes[i]), .. round[from..], .. round[..from]]);
        }

        // The x-ray visor's colours, as it widens and as it holds.
        Write(0x9BA3C0, xray);
        Write(0x9BA3C6, xray);

        // The hyper beam: the gravity suit in greys, darkened, under each tint, written last first.
        (int, int, int)[] tints = [(0xE0, 0x20, 0x20), (0xE0, 0x68, 0x10), (0xE0, 0xE0, 0x00), (0x58, 0xE0, 0x00), (0x00, 0xE0, 0x00),
            (0x08, 0x85, 0x40), (0x08, 0x60, 0x80), (0x50, 0x30, 0x90), (0x90, 0x00, 0x90), (0xA8, 0x10, 0x58)];
        Rgb[] faded = Pulled(Greyed(gravity), new Rgb(0, 0, 0), 2.0 / 3.0);
        for (int i = 0; i < tints.Length; i++)
        {
            (int r, int g, int b) = tints[tints.Length - 1 - i];
            Write(0x9BA240 + 2 + 0x20 * i, Shifted(faded, r, g, b));
        }

        Write(0x8EE5E0 + 2, fileSelect);
        return words;
    }

    private static readonly Rgb White = new(0xFF, 0xFF, 0xFF);

    /// <summary>The colours moved by so much in each channel.</summary>
    private static Rgb[] Shifted(Rgb[] colours, double r, double g, double b) => [.. colours.Select(c => new Rgb(c.R + r, c.G + g, c.B + b))];

    /// <summary>The colours pulled toward <paramref name="to"/> by <paramref name="bias"/>, nothing at 0 and wholly at 1.</summary>
    private static Rgb[] Pulled(Rgb[] colours, Rgb to, double bias) =>
        [.. colours.Select(c => new Rgb(c.R * (1 - bias) + to.R * bias, c.G * (1 - bias) + to.G * bias, c.B * (1 - bias) + to.B * bias))];

    /// <summary>The colours in greys by SpriteSomething's brightness, the visor's as bright as its brightest channel.</summary>
    private static Rgb[] Greyed(Rgb[] colours)
    {
        Rgb[] grey = [.. colours.Select(c => 0.31 * c.R + 0.52 * c.G + 0.17 * c.B).Select(x => new Rgb(x, x, x))];
        double visor = Math.Max(colours[3].R, Math.Max(colours[3].G, colours[3].B));
        grey[3] = new Rgb(visor, visor, visor);
        return grey;
    }

    /// <summary>The colours in greys, their blue at thirteen sixteenths.</summary>
    private static Rgb[] Sepia(Rgb[] colours) => [.. Greyed(colours).Select(c => new Rgb(c.R, c.G, c.B * 13.0 / 16.0))];

    /// <summary>A colour as the cartridge's word: each channel cut to a whole number from 0 to 255, then its eighth.</summary>
    private static int Word(Rgb colour)
    {
        static int Level(double value) => Math.Clamp((int)value, 0, 255) / 8;
        return (Level(colour.B) << 10) | (Level(colour.G) << 5) | Level(colour.R);
    }

    /// <summary>
    /// The colour the cartridge's colour word <paramref name="word"/> shows, as six hexadecimal digits: each level of a
    /// channel eight values apart, its quarter added, so the brightest is 255.
    /// </summary>
    public static string Shown(int word)
    {
        static int Channel(int level) => level * 8 + level / 4;
        return $"{Channel(word & 31):x2}{Channel((word >> 5) & 31):x2}{Channel((word >> 10) & 31):x2}";
    }
}
