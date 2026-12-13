using Godot;

namespace Game;

/// <summary>
/// A shoulder button of the pause screen's bar drawn pressed (the owner's, 2026-12-13: "pressed and lit", in orange): it
/// sinks a pixel into its well and lights up, its body in <c>lit</c> and its lower edge in <c>litEdge</c>, which the
/// pause screen's data gives as the orange and dark orange of the bar's lit page names, its shine and letter as they
/// are. It is made from the bar's picture, its body the colour found there, so it follows whatever art the
/// bar is drawn with.
/// </summary>
public static class PressedShoulder
{
    /// <summary>The grey the bar's art draws a shoulder button's well in: how the well is found, not a colour shown.</summary>
    private static readonly Color WellGrey = Color.Color8(99, 99, 99);

    /// <summary>
    /// The button lying in <paramref name="area"/> of <paramref name="bar"/>, the bar's picture, drawn pressed and lit
    /// in <paramref name="lit"/> and <paramref name="litEdge"/>, and where in the picture to draw it; none where the area
    /// shows no button in a well.
    /// </summary>
    public static (Image Picture, Vector2I At)? Of(Image bar, Rect2I area, Color lit, Color litEdge)
    {
        ArgumentNullException.ThrowIfNull(bar);
        Image image = (Image)bar.Duplicate();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        area = area.Intersection(new Rect2I(Vector2I.Zero, image.GetSize()));

        // The well is the grey the bar's art draws it in; the button is what is in it that is neither that nor its black
        // outline, its body the colour it shows most of.
        Color wellColour = WellGrey;
        Rect2I? well = Bounds(image, area, colour => Same(colour, wellColour));
        if (well is not { } inWell)
            return null;
        Rect2I? found = Bounds(image, inWell.Grow(-1), colour => !Same(colour, wellColour) && !Same(colour, Colors.Black));
        if (found is not { } button || MostOf(image, button, colour => !Same(colour, wellColour) && !Same(colour, Colors.Black)) is not { } body)
            return null;

        // The button with its outline, and a row below it for it to sink into.
        var drawn = new Rect2I(button.Position - Vector2I.One, button.Size + new Vector2I(2, 3));
        drawn = drawn.Intersection(inWell.Grow(1));
        Image pressed = Image.CreateEmpty(drawn.Size.X, drawn.Size.Y, false, Image.Format.Rgba8);
        for (int y = 0; y < drawn.Size.Y; y++)
        {
            for (int x = 0; x < drawn.Size.X; x++)
            {
                Color colour = y == 0 ? wellColour : image.GetPixel(drawn.Position.X + x, drawn.Position.Y + y - 1);
                bool onButton = x >= 1 && x <= button.Size.X && y >= 2 && y <= button.Size.Y + 1;
                if (onButton && Same(colour, body))
                    colour = lit;
                else if (onButton && Same(colour, wellColour) && y >= button.Size.Y)
                    colour = litEdge;
                pressed.SetPixel(x, y, colour);
            }
        }

        return (pressed, drawn.Position);
    }

    /// <summary>The bounds within <paramref name="area"/> of the pixels that <paramref name="match"/>, or none.</summary>
    private static Rect2I? Bounds(Image image, Rect2I area, Func<Color, bool> match)
    {
        int left = int.MaxValue, top = int.MaxValue, right = -1, bottom = -1;
        for (int y = area.Position.Y; y < area.End.Y; y++)
        {
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                if (!match(image.GetPixel(x, y)))
                    continue;
                (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
            }
        }

        return right < 0 ? null : new Rect2I(left, top, right - left + 1, bottom - top + 1);
    }

    /// <summary>The colour that shows most within <paramref name="area"/>, of those <paramref name="counted"/>; none where none does.</summary>
    private static Color? MostOf(Image image, Rect2I area, Func<Color, bool> counted)
    {
        var counts = new Dictionary<Color, int>();
        for (int y = area.Position.Y; y < area.End.Y; y++)
        {
            for (int x = area.Position.X; x < area.End.X; x++)
            {
                Color colour = image.GetPixel(x, y);
                if (colour.A8 > 0 && counted(colour))
                    counts[colour] = counts.GetValueOrDefault(colour) + 1;
            }
        }

        return counts.Count == 0 ? null : counts.MaxBy(count => count.Value).Key;
    }

    private static bool Same(Color a, Color b) => a.A8 > 0 && a.R8 == b.R8 && a.G8 == b.G8 && a.B8 == b.B8;
}
