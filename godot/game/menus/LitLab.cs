namespace Game.Menus;

/// <summary>
/// What the title's lit entrance (<see cref="TitleEntranceLight"/>) needs to know of the lab, found in the floor's
/// picture as the title shows it, by where each part lies and by its colours, never kept: which pixels are the screens'
/// green glass, the capsule's hot lamps and the screens' cases; and how much of each of the lab's lights reaches each
/// pixel past what stands between, the screens' cases and glass. The shaft falls from high on the left, across the open
/// room above the screens, onto the capsule (<see cref="Shaft"/>). Everything is placed in the lab's points: the floor's, from
/// the left edge of a display 320 wide showing the title at rest (<see cref="Left"/>), where the larva's capsule
/// stands in the middle, at 160.
/// </summary>
public static class LitLab
{
    /// <summary>The floor's point the lab's points start from across: the left edge of a display 320 wide.</summary>
    public const int Left = -32;

    /// <summary>Where the larva's glow, the capsule's two lamps and the shaft's light come from, in the lab's points.</summary>
    public static readonly (float X, float Y) Larva = (160, 145), TopLamp = (160, 108), BottomLamp = (160, 166), Shaft = (40, -20);

    /// <summary>How many points along its way to a light a pixel looks for what stands between, and how far out it starts.</summary>
    private const int Looks = 28, Out = 3;

    /// <summary>
    /// The parts and the light reaching each pixel, from the floor's picture as <paramref name="rgba"/>, a byte of red,
    /// green, blue and opacity for each pixel, <paramref name="width"/> by <paramref name="height"/>, its corner at the
    /// floor's point (<paramref name="cornerX"/>, <paramref name="cornerY"/>). Each is the picture's size, four bytes to
    /// a pixel: the parts, in full or not at all, as red for the screens' glass (half red for its writing), green for the lamps and blue for the
    /// screens' cases; and the light, from none to full, as red from the larva, green from the top lamp, blue from the
    /// bottom one and the last byte from the shaft.
    /// </summary>
    public static (byte[] Parts, byte[] Light) Of(ReadOnlySpan<byte> rgba, int width, int height, int cornerX, int cornerY)
    {
        if (rgba.Length != width * height * 4)
            throw new ArgumentException($"A picture {width} by {height} has {width * height * 4} bytes, not {rgba.Length}.", nameof(rgba));
        byte[] parts = new byte[width * height * 4];

        // What stands in a light's way: the screens' cases and glass.
        byte[] screens = new byte[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int at = (y * width + x) * 4;
                (int r, int g, int b) = (rgba[at], rgba[at + 1], rgba[at + 2]);
                int labX = x + cornerX - Left, labY = y + cornerY;
                bool glass = IsGlass(labX, labY, r, g, b), lamp = IsLamp(labX, labY, r, g, b), cased = IsCase(labX, labY, r, g, b);
                parts[at] = glass ? byte.MaxValue : (byte)0;
                parts[at + 1] = lamp ? byte.MaxValue : (byte)0;
                parts[at + 2] = cased ? byte.MaxValue : (byte)0;
                parts[at + 3] = byte.MaxValue;
                screens[y * width + x] = glass || cased ? (byte)1 : (byte)0;
            }
        }

        // What the glass shows, its writing, is a part of its own, half red: whatever its bright green has on every
        // side of it, near. Lit, it is lit as a case is; dark, it goes dark with the glass.
        bool[] bright = new bool[width * height];
        for (int i = 0; i < bright.Length; i++)
            bright[i] = parts[i * 4] != 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (bright[y * width + x] || !Enclosed(bright, width, height, x, y))
                    continue;
                int at = (y * width + x) * 4;
                parts[at] = Writing;
            }
        }

        byte[] light = new byte[width * height * 4];
        (float X, float Y)[] lights = [Larva, TopLamp, BottomLamp, Shaft];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // From the pixel's middle, in the lab's points.
                float labX = x + cornerX - Left + 0.5f, labY = y + cornerY + 0.5f;
                for (int source = 0; source < lights.Length; source++)
                {
                    float reaches = Reaches(labX, labY, lights[source], screens, width, height, cornerX, cornerY);
                    light[(y * width + x) * 4 + source] = (byte)Math.Round(reaches * byte.MaxValue);
                }
            }
        }

        return (parts, light);
    }

    /// <summary>
    /// How much of a light from <paramref name="source"/> reaches the lab's point (<paramref name="x"/>, <paramref name="y"/>):
    /// what stands at points along the way to it, from a few points out so that an edge facing the light keeps a thin skin
    /// of it, is added up, and the light is gone once enough stands between.
    /// </summary>
    private static float Reaches(float x, float y, (float X, float Y) source, byte[] screens, int width, int height, int cornerX, int cornerY)
    {
        float dx = source.X - x, dy = source.Y - y;
        float length = MathF.Sqrt(dx * dx + dy * dy);
        if (length < 4)
            return 1;
        float stepX = dx / length, stepY = dy / length;
        float standing = 0;
        for (int look = 0; look < Looks; look++)
        {
            float along = Out + look * (length - Out) / Looks;
            int pictureX = (int)MathF.Floor(x + stepX * along) + Left - cornerX, pictureY = (int)MathF.Floor(y + stepY * along) - cornerY;
            if (pictureX < 0 || pictureY < 0 || pictureX >= width || pictureY >= height)
                break;
            int at = pictureY * width + pictureX;
            standing += screens[at];
        }

        // Gone smoothly from none standing between to five.
        float part = Math.Clamp(standing / 5, 0, 1);
        return 1 - part * part * (3 - 2 * part);
    }

    /// <summary>The red a pixel of the glass's writing is given among the parts: half the glass's.</summary>
    public const byte Writing = 128;

    /// <summary>How near, in pixels, the bright glass must lie on every side of a pixel for it to be the glass's writing.</summary>
    private const int WritingReach = 12;

    /// <summary>Whether bright glass lies within <see cref="WritingReach"/> of the pixel at (<paramref name="x"/>, <paramref name="y"/>) to its left and right and above and below it.</summary>
    private static bool Enclosed(bool[] bright, int width, int height, int x, int y)
    {
        bool Any(int dx, int dy)
        {
            for (int step = 1; step <= WritingReach; step++)
            {
                int px = x + dx * step, py = y + dy * step;
                if (px < 0 || py < 0 || px >= width || py >= height)
                    return false;
                if (bright[py * width + px])
                    return true;
            }

            return false;
        }

        return Any(-1, 0) && Any(1, 0) && Any(0, -1) && Any(0, 1);
    }

    /// <summary>Whether a pixel is a screen's green glass: bright green, about the two screens.</summary>
    public static bool IsGlass(int x, int y, int r, int g, int b) => In(x, y, 80, 130, 245, 175) && g > 170 && b < 140 && r < 230;

    /// <summary>Whether a pixel is one of the capsule's lamps: hot red and orange, above and below the larva.</summary>
    public static bool IsLamp(int x, int y, int r, int g, int b) => In(x, y, 140, 100, 180, 175) && r > 150 && b < 90 && r > g;

    /// <summary>Whether a pixel is a screen's case: whatever is not dark about either screen, but its glass and the column.</summary>
    public static bool IsCase(int x, int y, int r, int g, int b) =>
        (In(x, y, 82, 133, 130, 192) || In(x, y, 190, 133, 240, 192)) && !In(x, y, 120, 0, 200, 224) && !IsGlass(x, y, r, g, b) && Math.Max(r, Math.Max(g, b)) >= 64;

    private static bool In(int x, int y, int left, int top, int right, int bottom) => x >= left && x < right && y >= top && y < bottom;
}
