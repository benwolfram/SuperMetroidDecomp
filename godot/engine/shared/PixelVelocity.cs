namespace Engine.Shared;

/// <summary>An exact, signed speed in two dimensions: how far something moves in one update.</summary>
/// <param name="X">The distance moved rightward each update; negative is leftward.</param>
/// <param name="Y">The distance moved downward each update; negative is upward.</param>
public readonly record struct PixelVelocity(Pixels X, Pixels Y)
{
    /// <summary>At rest.</summary>
    public static PixelVelocity Zero => default;

    /// <summary>
    /// The speed <paramref name="speed"/> along <paramref name="heading"/>, in 256ths of a turn (0 to the right, a quarter
    /// turn straight down), split across and down by its cosine and its sine (<see cref="Turns.CoarseSine"/>), in whole
    /// numbers alone, so the same on every machine.
    /// </summary>
    public static PixelVelocity AlongHeading(Pixels speed, int heading) =>
        new(Share(speed, Turns.CoarseSine(heading + (Turns.PerTurn / 4))), Share(speed, Turns.CoarseSine(heading)));

    /// <summary><paramref name="value"/> times <paramref name="in256ths"/> 256ths, what is finer than a part of a pixel dropped toward nothing.</summary>
    public static Pixels Share(Pixels value, int in256ths)
    {
        long fractions = ((long)value.Whole * Pixels.FractionsPerPixel) + value.Fraction;
        long shared = fractions * in256ths / 256;
        long whole = Math.DivRem(shared, Pixels.FractionsPerPixel, out long rest);
        if (rest < 0)
        {
            whole--;
            rest += Pixels.FractionsPerPixel;
        }

        return Pixels.FromParts(checked((int)whole), (int)rest);
    }

    /// <summary>How far this speed carries something in one update.</summary>
    public PixelOffset OverOneUpdate => new(X, Y);

    /// <summary>This speed with its horizontal part replaced.</summary>
    public PixelVelocity WithX(Pixels x) => this with { X = x };

    /// <summary>This speed with its vertical part replaced.</summary>
    public PixelVelocity WithY(Pixels y) => this with { Y = y };
}
