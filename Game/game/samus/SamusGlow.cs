namespace Game;

/// <summary>One step of a glow of Samus's: the colouring it shows, by name, and how many updates it shows for.</summary>
/// <param name="Shade">The colouring shown.</param>
/// <param name="Updates">How many updates it shows for.</param>
public readonly record struct SamusGlowStep(string Shade, int Updates);

/// <summary>
/// One of Samus's glows: the colourings it shows in turn, and the step it goes back to after its last if it goes
/// round. Her data lists them (<see cref="SamusColours"/>); what makes her glow keeps its own place in one.
/// </summary>
/// <remarks>
/// <code>
/// { "steps": [ { "shade": "stored_shine_power_0", "updates": 1 } ], "loops_from": 0 }
/// </code>
/// A glow with no "loops_from" ends after its last step. "past_end", which most glows have none of, lists the
/// colourings a place past the last step reads (<see cref="SamusGlow.PastEnd"/>).
/// </remarks>
/// <param name="Steps">Its steps, in order.</param>
/// <param name="LoopsFrom">The step it goes back to after its last; null for one that ends there.</param>
public sealed record SamusGlow(IReadOnlyList<SamusGlowStep> Steps, int? LoopsFrom)
{
    /// <summary>The glow <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">It has no step, a step that shows for no updates, or goes back to a step it does not have.</exception>
    public static SamusGlow From(SamusGlowData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        SamusGlowStep[] steps = [.. data.Steps.Select(step => new SamusGlowStep(step.Shade, step.Updates))];
        int? loopsFrom = data.LoopsFrom;
        if (steps.Length == 0 || steps.Any(step => step.Updates < 1))
            throw new InvalidDataException("A glow of Samus's has no step, or a step that shows for no updates.");
        if (loopsFrom is < 0 || loopsFrom >= steps.Length)
            throw new InvalidDataException($"A glow of Samus's goes back to its step {loopsFrom}, which it does not have.");
        SamusGlowStep[] pastEnd = [.. data.PastEnd.Select(step => new SamusGlowStep(step.Shade, step.Updates))];
        if (pastEnd.Any(step => step.Updates < 1))
            throw new InvalidDataException("A glow of Samus's has a colouring past its end that shows for no updates.");
        return new SamusGlow(steps, loopsFrom) { PastEnd = pastEnd };
    }

    /// <summary>
    /// The colourings a place past its last step reads, in order from the first such place: what the cartridge finds
    /// past the end of the glow's table, where another glow sharing its place has left that place further on.
    /// </summary>
    public IReadOnlyList<SamusGlowStep> PastEnd { get; init; } = [];

    /// <summary>
    /// The step <paramref name="place"/> reads, for something that keeps the place and the step's updates itself: past
    /// its last step what lies past it (<see cref="PastEnd"/>), and beyond that its last step.
    /// </summary>
    public SamusGlowStep At(int place) =>
        place < Steps.Count ? Steps[place] : place - Steps.Count < PastEnd.Count ? PastEnd[place - Steps.Count] : Steps[^1];

    /// <summary>
    /// The place after <paramref name="place"/> for something that keeps it itself: the next step, and after its last,
    /// or after a place past it, the step it goes back to, or for one that ends its last, where it rests.
    /// </summary>
    public int After(int place) => place + 1 < Steps.Count ? place + 1 : LoopsFrom ?? Steps.Count - 1;

    /// <summary>
    /// The colouring shown next from <paramref name="place"/> by something that shows one on every update, whatever
    /// the steps' own lengths: the place is moved past it. Null once a glow that ends has ended. A place kept in one
    /// glow goes on in another of as many steps, as her glow in one suit goes on from where it stood in another.
    /// </summary>
    public string? Next(ref int place) => NextStep(ref place)?.Shade;

    /// <summary>
    /// The step that follows <paramref name="place"/>, which is moved past it: for something that holds each
    /// colouring for its own updates and keeps the place itself. Null once a glow that ends has ended.
    /// </summary>
    public SamusGlowStep? NextStep(ref int place)
    {
        if (place >= Steps.Count)
        {
            if (LoopsFrom is not { } from)
                return null;
            place = from;
        }

        return Steps[place++];
    }
}
