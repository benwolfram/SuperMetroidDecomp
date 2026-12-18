namespace Fonts;

/// <summary>
/// A glyph's contours as polygons. Each curve is cut into <see cref="Steps"/> straight lines, or, where it is none, taken
/// as a line to its end.
/// </summary>
internal sealed class Outline(int steps) : IPen
{
    private List<(double X, double Y)> _points = [];

    public int Steps { get; } = steps;

    public List<List<(double X, double Y)>> Contours { get; } = [];

    public void MoveTo((double X, double Y) point) => _points = [point];

    public void LineTo((double X, double Y) point) => _points.Add(point);

    public void QCurveTo((double X, double Y) control, (double X, double Y) end)
    {
        if (Steps <= 1)
        {
            _points.Add(end);
            return;
        }
        (double X, double Y) start = _points[^1];
        for (int step = 1; step <= Steps; step++)
        {
            double t = (double)step / Steps;
            _points.Add(((1 - t) * (1 - t) * start.X + 2 * (1 - t) * t * control.X + t * t * end.X,
                         (1 - t) * (1 - t) * start.Y + 2 * (1 - t) * t * control.Y + t * t * end.Y));
        }
    }

    public void ClosePath()
    {
        Contours.Add(_points);
        _points = [];
    }

    public static Outline Of(TrueTypeFont font, int glyph, int steps)
    {
        var outline = new Outline(steps);
        font.Draw(glyph, outline);
        return outline;
    }

    /// <summary>Whether (x, y) is inside the contours, by their winding.</summary>
    public static bool Inside(List<List<(double X, double Y)>> contours, double x, double y)
    {
        int winding = 0;
        foreach (List<(double X, double Y)> contour in contours)
        {
            for (int index = 0; index < contour.Count; index++)
            {
                (double x0, double y0) = contour[index];
                (double x1, double y1) = contour[(index + 1) % contour.Count];
                double side = (x1 - x0) * (y - y0) - (x - x0) * (y1 - y0);
                if (y0 <= y && y < y1 && side > 0)
                    winding++;
                else if (y1 <= y && y < y0 && side < 0)
                    winding--;
            }
        }
        return winding != 0;
    }

    public static int Gcd(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return Math.Abs(a);
    }
}
